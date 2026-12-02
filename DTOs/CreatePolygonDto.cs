using System.ComponentModel.DataAnnotations;
using MapApplication.Api.Models;

namespace MapApplication.Api.DTOs;

public class CreatePolygonDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "Polygon";

    [Required]
    public PolygonGeometry Geometry { get; set; } = null!;
}