using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Entities.Enum;

namespace MYAcademy_StayholmProject.Entities;

public class Cancellation : AuditableEntity
{
    public string ReservationId { get; set; }
    public string Reason { get; set; }
    public decimal RefundAmount { get; set; }
    public RefundStatus RefundStatus { get; set; }
}
