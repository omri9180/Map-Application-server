using Microsoft.AspNetCore.Mvc;

using MapApplication.Api.DTOs;
using MapApplication.Api.Interfaces;
using MapApplication.Api.Models;

namespace MapApplication.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolygonsController : ControllerBase
{
    private readonly IPolygonService _service;

    public PolygonsController(IPolygonService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Polygon>>> GetAll()
    {
        var polygons = await _service.GetAllAsync();

        return Ok(polygons);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Polygon>> GetById(string id)
    {
        var polygon = await _service.GetByIdAsync(id);

        if (polygon == null)
        {
            return NotFound();
        }

        return Ok(polygon);
    }

    [HttpPost]
    public async Task<ActionResult<List<Polygon>>> Create(
        [FromBody] CreatePolygonDto dto)
    {
        var polygons = await _service.CreateAsync(dto);

        return Ok(polygons);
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

    [HttpDelete]
    public async Task<IActionResult> DeleteAll()
    {
        var deletedCount = await _service.DeleteAllAsync();

        return Ok(new
        {
            deletedCount
        });
    }
}