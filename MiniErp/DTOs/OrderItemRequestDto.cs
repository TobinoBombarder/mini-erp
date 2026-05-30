using System.ComponentModel.DataAnnotations;

namespace MiniErp.DTOs;

public class OrderItemRequestDto
{
    [Required]
    public int ProductId { get; set; }

    [Required, Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }
}
