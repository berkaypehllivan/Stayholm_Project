using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MYAcademy_StayholmProject.Entities.Common;
using MYAcademy_StayholmProject.Entities.Enum;

namespace MYAcademy_StayholmProject.Entities;

public class Review : AuditableEntity
{
    public string HouseId { get; set; }
    public string CustomerId { get; set; }
    public string ReservationId { get; set; }
    public string Comment { get; set; }
    public int Rating { get; set; }

    [BsonRepresentation(BsonType.String)]
    public ReviewStatus Status { get; set; }
}
