using Microsoft.AspNetCore.Mvc;

using MapApplication.Api.DTOs;
using MapApplication.Api.Interfaces;
using MapApplication.Api.Models;

namespace MapApplication.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ObjectsController : ControllerBase
{
    private readonly IObjectService _service;

    public ObjectsController(IObjectService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<MapObject>>> GetAll()
    {
        var objects = await _service.GetAllAsync();

        return Ok(objects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MapObject>> GetById(string id)
    {
        var mapObject = await _service.GetByIdAsync(id);

        if (mapObject == null)
        {
            return NotFound();
        }

        return Ok(mapObject);
    }

    [HttpPost]
    public async Task<ActionResult<List<MapObject>>> Create(
        [FromBody] List<CreateObjectDto> dtos)
    {
        var objects = await _service.CreateManyAsync(dtos);

        return Ok(objects);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}