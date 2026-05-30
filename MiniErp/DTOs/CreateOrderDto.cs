using System.ComponentModel.DataAnnotations;

namespace MiniErp.DTOs;

public class CreateOrderDto
{
    [Required]
    public int CustomerId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required, MinLength(1, ErrorMessage = "Order must contain at least one item.")]
    public List<OrderItemRequestDto> Items { get; set; } = [];
}
