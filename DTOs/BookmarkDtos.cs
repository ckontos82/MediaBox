namespace MediaBox.DTOs;

public record BookmarkCreateRequest(string Url, string? Title, string? Type);
public record BookmarkResponse(Guid Id, string Url, string Title, string Type, DateTime CreatedAtUtc);