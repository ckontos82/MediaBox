namespace MediaBox.Models;

public class Bookmark
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;      // any link (YouTube/Spotify/article)
    public string Title { get; set; } = string.Empty;    // optional human title
    public string Type { get; set; } = "generic";        // e.g., youtube, spotify, article, generic
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public Guid OwnerId { get; set; }
    public AppUser Owner { get; set; } = default!;
}
