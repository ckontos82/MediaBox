using MediaBox.Data;
using MediaBox.DTOs;
using MediaBox.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace MediaBox.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookmarksController : ControllerBase
{
    private readonly AppDbContext _db;
    public BookmarksController(AppDbContext db) => _db = db;

    private Guid GetUserId()
        => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookmarkResponse>>> GetMine()
    {
        var uid = GetUserId();
        var items = await _db.Bookmarks
            .AsNoTracking()
            .Where(b => b.OwnerId == uid)
            .OrderByDescending(b => b.CreatedAtUtc)
            .Select(b => new BookmarkResponse(b.Id, b.Url, b.Title, b.Type, b.CreatedAtUtc))
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<BookmarkResponse>> Create(BookmarkCreateRequest req)
    {
        var uid = GetUserId();
        var entity = new Bookmark
        {
            Id = Guid.NewGuid(),
            Url = req.Url.Trim(),
            Title = string.IsNullOrWhiteSpace(req.Title) ? req.Url : req.Title!.Trim(),
            Type = string.IsNullOrWhiteSpace(req.Type) ? "generic" : req.Type!.Trim().ToLowerInvariant(),
            OwnerId = uid
        };
        _db.Bookmarks.Add(entity);
        await _db.SaveChangesAsync();

        var dto = new BookmarkResponse(entity.Id, entity.Url, entity.Title, entity.Type, entity.CreatedAtUtc);
        return CreatedAtAction(nameof(GetMine), new { id = entity.Id }, dto);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var uid = GetUserId();
        var item = await _db.Bookmarks.FirstOrDefaultAsync(b => b.Id == id && b.OwnerId == uid);
        if (item == null) return NotFound();
        _db.Bookmarks.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
