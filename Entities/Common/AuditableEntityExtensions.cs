namespace MYAcademy_StayholmProject.Entities.Common;

public static class AuditableEntityExtensions
{
    private const string SystemUser = "System";

    public static void SetCreateAudit(this AuditableEntity entity)
    {
        entity.CreatedAt = DateTime.Now;
        entity.CreatedBy = SystemUser;
    }
    public static void SetUpdateAudit(this AuditableEntity entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = SystemUser;
    }
}
