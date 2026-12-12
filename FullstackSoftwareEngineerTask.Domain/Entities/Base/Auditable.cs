namespace FullstackSoftwareEngineerTask.Domain.Entities.Base;

public abstract class Auditable : IAuditable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
