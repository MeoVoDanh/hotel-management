using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Domain.Entities;

public class Service
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }
}
