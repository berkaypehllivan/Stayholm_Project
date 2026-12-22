using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MYAcademy_StayholmProject.Entities.Common;

namespace MYAcademy_StayholmProject.Entities;

public class Reservation : AuditableEntity
{
    public string HouseId { get; set; }
    public string AppUserId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; }

}
