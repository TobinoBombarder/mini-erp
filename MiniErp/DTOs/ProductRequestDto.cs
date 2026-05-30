using System.ComponentModel.DataAnnotations;

namespace MiniErp.DTOs;

public class ProductRequestDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "LowStockThreshold must be at least 1.")]
    public int LowStockThreshold { get; set; } = 5;

    [Required]
    public int CategoryId { get; set; }
}
