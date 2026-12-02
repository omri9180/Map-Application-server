using MapApplication.Api.Models;
using MapApplication.Api.DTOs;

namespace MapApplication.Api.Interfaces;

public interface IObjectService
{
    Task<List<MapObject>> GetAllAsync();

    Task<MapObject?> GetByIdAsync(string id);

    Task<List<MapObject>> CreateManyAsync(
        List<CreateObjectDto> dtos);

    Task<bool> DeleteAsync(string id);
}