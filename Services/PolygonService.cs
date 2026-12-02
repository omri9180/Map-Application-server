using MongoDB.Bson;

using MapApplication.Api.DTOs;
using MapApplication.Api.Models;
using MapApplication.Api.Interfaces;
using MapApplication.Api.Validators;

namespace MapApplication.Api.Services;

public class PolygonService : IPolygonService
{
    private readonly IPolygonRepository _repository;

    public PolygonService(IPolygonRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Polygon>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Polygon?> GetByIdAsync(string id)
    {
        ValidateId(id);

        return await _repository.GetByIdAsync(id);
    }

    public async Task<List<Polygon>> CreateAsync(
        CreatePolygonDto dto)
    {
        if (!GeometryValidator.IsValidPolygon(dto.Geometry))
        {
            throw new ArgumentException(
                "Invalid polygon geometry."
            );
        }

        var polygon = new Polygon
        {
            Name = dto.Name.Trim(),
            Geometry = dto.Geometry,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.CreateAsync(polygon);

        return await _repository.GetAllAsync();
    }

    public async Task<bool> DeleteAsync(string id)
    {
        ValidateId(id);

        return await _repository.DeleteAsync(id);
    }

    public async Task<long> DeleteAllAsync()
    {
        return await _repository.DeleteAllAsync();
    }

    private static void ValidateId(string id)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            throw new ArgumentException(
                "Invalid polygon ID."
            );
        }
    }
}