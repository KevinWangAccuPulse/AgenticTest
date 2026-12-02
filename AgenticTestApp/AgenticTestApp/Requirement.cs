namespace AgenticTestApp;

public sealed record Requirement(int Id, string Title, string Description, DateTimeOffset CreatedAt)
{
    public override string ToString() => $"#{Id} {Title}";
}
