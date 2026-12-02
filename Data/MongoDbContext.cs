using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

using MapApplication.Api.Configuration;
using MapApplication.Api.Models;

namespace MapApplication.Api.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly MongoDbSettings _settings;

    public MongoDbContext(
        IMongoClient client,
        IOptions<MongoDbSettings> options)
    {
        _settings = options.Value;

        _database = client.GetDatabase(
            _settings.DatabaseName
        );
    }

    public IMongoCollection<Polygon> Polygons =>
        _database.GetCollection<Polygon>(
            _settings.PolygonsCollectionName
        );

    public IMongoCollection<MapObject> Objects =>
        _database.GetCollection<MapObject>(
            _settings.ObjectsCollectionName
        );

    public async Task PingAsync(
        CancellationToken cancellationToken = default)
    {
        await _database.RunCommandAsync<BsonDocument>(
            new BsonDocument("ping", 1),
            cancellationToken: cancellationToken
        );
    }
}