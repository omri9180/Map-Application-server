using MongoDB.Driver;

using MapApplication.Api.Data;
using MapApplication.Api.Models;
using MapApplication.Api.Interfaces;

namespace MapApplication.Api.Repositories;

public class ObjectRepository : IObjectRepository
{
    private readonly IMongoCollection<MapObject> _collection;

    public ObjectRepository(MongoDbContext context)
    {
        _collection = context.Objects;
    }

    public async Task<List<MapObject>> GetAllAsync()
    {
        return await _collection
            .Find(Builders<MapObject>.Filter.Empty)
            .SortBy(mapObject => mapObject.CreatedAt)
            .ToListAsync();
    }

    public async Task<MapObject?> GetByIdAsync(string id)
    {
        return await _collection
            .Find(mapObject => mapObject.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task CreateManyAsync(
        List<MapObject> objects)
    {
        if (objects.Count == 0)
        {
            return;
        }

        await _collection.InsertManyAsync(objects);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(
            mapObject => mapObject.Id == id
        );

        return result.DeletedCount > 0;
    }
}