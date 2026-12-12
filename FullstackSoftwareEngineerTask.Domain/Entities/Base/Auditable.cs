namespace FullstackSoftwareEngineerTask.Domain.Entities.Base;

public abstract class Auditable : IAuditable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
