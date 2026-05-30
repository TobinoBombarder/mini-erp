using System.ComponentModel.DataAnnotations;
using MiniErp.Entities.Enums;

namespace MiniErp.DTOs;

public class UpdateOrderStatusDto
{
    [Required]
    public OrderStatus Status { get; set; }
}
