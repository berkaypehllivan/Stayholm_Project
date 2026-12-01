using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MYAcademy_StayholmProject.Entities;

public class Category
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CategoryId{ get; set; }
    public string CategoryName{ get; set; }
    public string CategoryIcon{ get; set; }
    public bool IsActive{ get; set; }
}
