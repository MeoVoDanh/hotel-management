using HotelManagement.Domain.Entities;
using HotelManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelManagement.Auth.Api.Controllers;

[Authorize(Roles = "Admin,Receptionist")]
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _context;

    public CustomersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomers()
    {
        var list = await _context.Customers.ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return NotFound("Không tìm thấy khách hàng.");
        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> CreateCustomer([FromBody] Customer customer)
    {
        customer.PasswordHash = PasswordHelper.HashPassword(customer.PasswordHash);
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] Customer updatedCustomer)
    {
        var existing = await _context.Customers.FindAsync(id);
        if (existing == null) return NotFound("Không tìm thấy khách hàng.");

        existing.Name = updatedCustomer.Name;
        existing.IdentityNumber = updatedCustomer.IdentityNumber;
        existing.Phone = updatedCustomer.Phone;

        await _context.SaveChangesAsync();
        return Ok("Cập nhật thông tin khách hàng thành công.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return NotFound("Không tìm thấy khách hàng.");

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return Ok("Xóa khách hàng thành công.");
    }
}
