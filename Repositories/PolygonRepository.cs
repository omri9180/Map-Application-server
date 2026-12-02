using MongoDB.Driver;

using MapApplication.Api.Data;
using MapApplication.Api.Models;
using MapApplication.Api.Interfaces;

namespace MapApplication.Api.Repositories;

public class PolygonRepository : IPolygonRepository
{
    private readonly IMongoCollection<Polygon> _collection;

    public PolygonRepository(MongoDbContext context)
    {
        _collection = context.Polygons;
    }

    public async Task<List<Polygon>> GetAllAsync()
    {
        return await _collection
            .Find(Builders<Polygon>.Filter.Empty)
            .SortBy(polygon => polygon.CreatedAt)
            .ToListAsync();
    }

    public async Task<Polygon?> GetByIdAsync(string id)
    {
        return await _collection
            .Find(polygon => polygon.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(Polygon polygon)
    {
        await _collection.InsertOneAsync(polygon);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(
            polygon => polygon.Id == id
        );

        return result.DeletedCount > 0;
    }

    public async Task<long> DeleteAllAsync()
    {
        var result = await _collection.DeleteManyAsync(
            Builders<Polygon>.Filter.Empty
        );

        return result.DeletedCount;
    }
}