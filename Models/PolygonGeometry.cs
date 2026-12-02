using MongoDB.Bson.Serialization.Attributes;

namespace MapApplication.Api.Models;

public class PolygonGeometry
{
    [BsonElement("type")]
    public string Type {get; set;} = "Polygon";

    [BsonElement("coordinates")]
    public double[][][] Coordinates {get; set;} = Array.Empty<double[][]>();
}