using HotelManagement.Infrastructure.Persistence;
using HotelManagement.Domain.Services;
using HotelManagement.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace HotelManagement.Report.Api.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenueReport()
    {
        var totalRevenue = await _context.Receipts.SumAsync(r => r.TotalAmount);
        return Ok(new { TotalRevenue = totalRevenue, Currency = "VND" });
    }

    // ── Composite Pattern endpoint ─────────────────────────────────
    /// <summary>
    /// [COMPOSITE PATTERN] Trả về danh mục dịch vụ dạng cây.
    /// ServiceBundle (composite) chứa nhiều SingleService (leaf) và có thể lồng nhau.
    /// Tính tổng giá đệ quy qua GetTotalPrice() của IHotelService.
    /// </summary>
    [HttpGet("services/catalog")]
    public async Task<IActionResult> GetServiceCatalog()
    {
        var dbServices = await _context.Services.ToListAsync();
        if (!dbServices.Any())
        {
            return Ok(new
            {
                Pattern = "Composite Pattern",
                Description = "Dịch vụ đơn (leaf) và gói dịch vụ (composite) lấy dữ liệu từ SQL và tính toán đệ quy",
                Catalog = new List<object>()
            });
        }

        // Map database services to SingleService (Leaf)
        var singleServices = dbServices.Select(s => new SingleService(s.Name, s.Price)).ToList();

        var spa = singleServices.FirstOrDefault(s => s.Name == "Spa & Massage");
        var breakfast = singleServices.FirstOrDefault(s => s.Name == "Breakfast Buffet");
        var flower = singleServices.FirstOrDefault(s => s.Name == "Flower Decoration");
        var champagne = singleServices.FirstOrDefault(s => s.Name == "Champagne");
        var pool = singleServices.FirstOrDefault(s => s.Name == "Swimming Pool Access");
        var miniCinema = singleServices.FirstOrDefault(s => s.Name == "Mini Cinema");
        var kidsClub = singleServices.FirstOrDefault(s => s.Name == "Kids Club");
        var breakfastX2 = singleServices.FirstOrDefault(s => s.Name == "Breakfast Buffet x2");

        var catalogList = new List<object>();

        // Add all single services fetched from SQL
        foreach (var s in singleServices)
        {
            catalogList.Add(new
            {
                Name = s.Name,
                Type = "Single Service (Leaf)",
                Price = $"{s.GetTotalPrice():N0} VND"
            });
        }

        // Add bundles computed via Composite pattern only if they have children
        var honeymoon = new ServiceBundle("Honeymoon Package", discountPercent: 10);
        int honeymoonCount = 0;
        if (spa != null) { honeymoon.Add(spa); honeymoonCount++; }
        if (breakfast != null) { honeymoon.Add(breakfast); honeymoonCount++; }
        if (flower != null) { honeymoon.Add(flower); honeymoonCount++; }
        if (champagne != null) { honeymoon.Add(champagne); honeymoonCount++; }
        if (honeymoonCount > 0)
        {
            catalogList.Add(new
            {
                Name = honeymoon.Name,
                Type = "Service Bundle (Composite, -10%)",
                Price = $"{honeymoon.GetTotalPrice():N0} VND"
            });
        }

        var kidsBundle = new ServiceBundle("Kids Entertainment", discountPercent: 0);
        int kidsCount = 0;
        if (miniCinema != null) { kidsBundle.Add(miniCinema); kidsCount++; }
        if (kidsClub != null) { kidsBundle.Add(kidsClub); kidsCount++; }
        if (kidsCount > 0)
        {
            catalogList.Add(new
            {
                Name = kidsBundle.Name,
                Type = "Service Bundle (Composite, 0%)",
                Price = $"{kidsBundle.GetTotalPrice():N0} VND"
            });
        }

        var family = new ServiceBundle("Family Package", discountPercent: 5);
        int familyCount = 0;
        if (breakfastX2 != null) { family.Add(breakfastX2); familyCount++; }
        if (pool != null) { family.Add(pool); familyCount++; }
        if (kidsCount > 0) { family.Add(kidsBundle); familyCount++; }
        if (familyCount > 0)
        {
            catalogList.Add(new
            {
                Name = family.Name,
                Type = "Service Bundle (Composite, -5%, nested)",
                Price = $"{family.GetTotalPrice():N0} VND"
            });
        }

        return Ok(new
        {
            Pattern = "Composite Pattern",
            Description = "Dịch vụ đơn (leaf) và gói dịch vụ (composite) lấy dữ liệu từ SQL và tính toán đệ quy",
            Catalog = catalogList
        });
    }
}
