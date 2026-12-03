using System.ComponentModel.DataAnnotations;
using MapApplication.Api.Models;

namespace MapApplication.Api.DTOs;

public class CreateObjectDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(marker|jeep|people|camp)$")]
    public string Type { get; set; } = string.Empty;

    [Required]
    public PointGeometry Geometry { get; set; } = null!;
}