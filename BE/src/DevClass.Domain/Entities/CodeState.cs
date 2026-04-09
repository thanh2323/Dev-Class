namespace DevClass.Domain.Entities;

public class CodeState : BaseEntity
{
    public Guid SessionId { get; set; }
    public string Language { get; set; } = string.Empty;
    public string CodeContent { get; set; } = string.Empty;
    public DateTime LastUpdatedAt { get; set; }

    public Session Session { get; set; } = null!;
}