using System.Threading.Tasks;
using HotelManagement.Domain.Entities;
using HotelManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Booking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SettingsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetSettings()
    {
        var settings = await _context.SystemSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new SystemSettings
            {
                HotelName = "KTTD Hotel",
                Currency = "VND",
                CheckInTime = "14:00",
                CheckOutTime = "12:00",
                Address = "Ho Chi Minh City, Vietnam",
                Email = "kttdhotel@gmail.com",
                Phone = "0901234567",
                Facebook = "",
                Instagram = "",
                Website = ""
            };
            _context.SystemSettings.Add(settings);
            await _context.SaveChangesAsync();
        }
        return Ok(settings);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateSettings([FromBody] SystemSettings updatedSettings)
    {
        var settings = await _context.SystemSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new SystemSettings();
            _context.SystemSettings.Add(settings);
        }

        settings.HotelName = updatedSettings.HotelName;
        settings.Currency = updatedSettings.Currency;
        settings.CheckInTime = updatedSettings.CheckInTime;
        settings.CheckOutTime = updatedSettings.CheckOutTime;
        settings.Address = updatedSettings.Address;
        settings.Email = updatedSettings.Email;
        settings.Phone = updatedSettings.Phone;
        settings.Facebook = updatedSettings.Facebook;
        settings.Instagram = updatedSettings.Instagram;
        settings.Website = updatedSettings.Website;

        await _context.SaveChangesAsync();
        return Ok(settings);
    }
}
