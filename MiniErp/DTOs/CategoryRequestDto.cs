using System.ComponentModel.DataAnnotations;

namespace MiniErp.DTOs;

public class CategoryRequestDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}
