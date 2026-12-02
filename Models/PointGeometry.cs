using MongoDB.Bson.Serialization.Attributes;

namespace MapApplication.Api.Models;

public class PointGeometry
{
    [BsonElement("type")]
    public string Type{get; set;} = "Point";

    [BsonElement("coordinates")]
    public double[] Coordinates{get; set;} = Array.Empty<double>();
}