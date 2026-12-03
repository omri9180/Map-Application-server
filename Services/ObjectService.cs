using MongoDB.Bson;

using MapApplication.Api.DTOs;
using MapApplication.Api.Models;
using MapApplication.Api.Interfaces;
using MapApplication.Api.Validators;

namespace MapApplication.Api.Services;

public class ObjectService : IObjectService
{
    private readonly IObjectRepository _repository;

    public ObjectService(IObjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<MapObject>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<MapObject?> GetByIdAsync(string id)
    {
        ValidateId(id);

        return await _repository.GetByIdAsync(id);
    }

    public async Task<List<MapObject>> CreateManyAsync(
        List<CreateObjectDto> dtos)
    {
        if (dtos == null || dtos.Count == 0)
        {
            throw new ArgumentException(
                "At least one object is required."
            );
        }

        var objects = new List<MapObject>();

        foreach (var dto in dtos)
        {
            if (dto == null)
            {
                throw new ArgumentException(
                    "Object cannot be null."
                );
            }

            if (!GeometryValidator.IsValidPoint(dto.Geometry))
            {
                throw new ArgumentException(
                    "Invalid object geometry."
                );
            }

            if (dto.Type is not ("marker" or "jeep" or "people" or "camp"))
            {
                throw new ArgumentException(
                    "Invalid object type."
                );
            }

            objects.Add(new MapObject
            {
                Name = dto.Name.Trim(),
                Type = dto.Type,
                Geometry = dto.Geometry,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _repository.CreateManyAsync(objects);

        return await _repository.GetAllAsync();
    }

    public async Task<bool> DeleteAsync(string id)
    {
        ValidateId(id);

        return await _repository.DeleteAsync(id);
    }

    private static void ValidateId(string id)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            throw new ArgumentException(
                "Invalid object ID."
            );
        }
    }
}