using MapApplication.Api.Models;
using MapApplication.Api.DTOs;

namespace MapApplication.Api.Interfaces;

public interface IPolygonService
{
    Task<List<Polygon>> GetAllAsync();

    Task<Polygon?> GetByIdAsync(string id);

    Task<List<Polygon>> CreateAsync(
        CreatePolygonDto dto);

    Task<bool> DeleteAsync(string id);

    Task<long> DeleteAllAsync();
}