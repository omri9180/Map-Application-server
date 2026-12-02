using MapApplication.Api.Models;

namespace MapApplication.Api.Interfaces;

public interface IObjectRepository
{
    Task<List<MapObject>> GetAllAsync();

    Task<MapObject?> GetByIdAsync(string id);

    Task CreateManyAsync(List<MapObject> objects);

    Task<bool> DeleteAsync(string id);
}