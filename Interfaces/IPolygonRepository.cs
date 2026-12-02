using MapApplication.Api.Models;

namespace MapApplication.Api.Interfaces;

public interface IPolygonRepository
{
    Task<List<Polygon>> GetAllAsync();

    Task<Polygon?> GetByIdAsync(string id);

    Task CreateAsync(Polygon polygon);

    Task<bool> DeleteAsync(string id);

    Task<long> DeleteAllAsync();
}