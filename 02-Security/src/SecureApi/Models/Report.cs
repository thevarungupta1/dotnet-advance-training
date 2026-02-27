namespace SecureApi.Models;

public record Report(int Id, string Title, string Content, string OwnerId, DateTime CreatedAt);
