using Microsoft.AspNetCore.Identity;

namespace MediaBox.Models;

public class AppUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<RefreshToken> RefreshTokens { get; set; } = new();
    public List<Bookmark> Bookmarks { get; set; } = new();
}
