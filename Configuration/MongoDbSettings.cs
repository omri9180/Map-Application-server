namespace MapApplication.Api.Configuration;

public class MongoDbSettings
{
    public const string SectionName = "MongoDbSettings";

    public string ConnectionString { get; set; }
        = string.Empty;

    public string DatabaseName { get; set; }
        = string.Empty;

    public string PolygonsCollectionName { get; set; }
        = string.Empty;

    public string ObjectsCollectionName { get; set; }
        = string.Empty;
}