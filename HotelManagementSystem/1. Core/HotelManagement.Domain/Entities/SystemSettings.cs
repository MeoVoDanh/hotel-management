using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Domain.Entities;

public class SystemSettings
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string HotelName { get; set; } = "KTTD Hotel";

    [Required]
    public string Currency { get; set; } = "USD";

    [Required]
    public string CheckInTime { get; set; } = "14:00";

    [Required]
    public string CheckOutTime { get; set; } = "12:00";

    [Required]
    public string Address { get; set; } = "Ho Chi Minh City, Vietnam";

    [Required]
    public string Email { get; set; } = "kttdhotel@gmail.com";

    [Required]
    public string Phone { get; set; } = "0901234567";

    public string? Facebook { get; set; } = "";

    public string? Instagram { get; set; } = "";

    public string? Website { get; set; } = "";
}
