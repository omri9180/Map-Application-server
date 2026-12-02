using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MapApplication.Api.Models;

public class Polygon
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = "Polygon";

    [BsonElement("geometry")]
    public PolygonGeometry Geometry { get; set; } = new();

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}