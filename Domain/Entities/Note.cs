namespace MCPApp.Domain.Entities;
public sealed record Note
{
    public long Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }

    public override string ToString() => $"Note(Id={Id}, Title={Title}, CreatedAt={CreatedAt:yyyy-MM-dd HH:mm:ss}, UpdatedAt={UpdatedAt:yyyy-MM-dd HH:mm:ss})";
}