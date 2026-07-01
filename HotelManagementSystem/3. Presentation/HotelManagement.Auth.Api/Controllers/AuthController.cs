using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using HotelManagement.Domain.Entities;
using HotelManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HotelManagement.Auth.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        string role = "";
        string name = "";
        string email = "";

        if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { message = "Email và mật khẩu không được để trống" });
        }

        // Check Employee (Admin/Receptionist)
        var employee = _context.Employees.FirstOrDefault(u => u.Email == request.Email);
        if (employee != null && PasswordHelper.VerifyPassword(request.Password, employee.PasswordHash))
        {
            role = employee.Role;
            name = employee.Name;
            email = employee.Email;
        }
        else
        {
            // Check Customer
            var customer = _context.Customers.FirstOrDefault(c => c.Email == request.Email);
            if (customer != null && PasswordHelper.VerifyPassword(request.Password, customer.PasswordHash))
            {
                role = "Customer";
                name = customer.Name;
                email = customer.Email;
            }
        }

        if (string.IsNullOrEmpty(role))
            return Unauthorized(new { message = "Email hoặc mật khẩu không chính xác" });

        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var key = System.Text.Encoding.ASCII.GetBytes("SuperSecretKey12345678901234567890!");
        var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
        {
            Subject = new System.Security.Claims.ClaimsIdentity(new[]
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, name),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, role),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, email)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key), Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return Ok(new { token = tokenHandler.WriteToken(token), role = role, name = name, email = email });
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.FirstName) || string.IsNullOrEmpty(request.LastName))
        {
            return BadRequest(new { message = "Vui lòng điền đầy đủ các thông tin bắt buộc" });
        }

        // Check if user exists
        if (_context.Customers.Any(c => c.Email == request.Email) || _context.Employees.Any(e => e.Email == request.Email))
        {
            return Conflict(new { message = "Email này đã được sử dụng" });
        }

        string fullName = $"{request.LastName} {request.FirstName}".Trim();

        var customer = new Customer
        {
            Name = fullName,
            Email = request.Email,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            Phone = request.Phone ?? string.Empty,
            IdentityNumber = request.IdentityNumber ?? string.Empty
        };

        _context.Customers.Add(customer);
        _context.SaveChanges();

        // Issue token automatically
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var key = System.Text.Encoding.ASCII.GetBytes("SuperSecretKey12345678901234567890!");
        var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
        {
            Subject = new System.Security.Claims.ClaimsIdentity(new[]
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, customer.Name),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Customer"),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, customer.Email)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key), Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return Ok(new { token = tokenHandler.WriteToken(token), role = "Customer", name = customer.Name, email = customer.Email });
    }

    [HttpGet("profile")]
    [Authorize]
    public IActionResult GetProfile()
    {
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        if (string.IsNullOrEmpty(email))
        {
            return BadRequest(new { message = "Không tìm thấy email người dùng trong token" });
        }

        var customer = _context.Customers.FirstOrDefault(c => c.Email == email);
        if (customer != null)
        {
            return Ok(new
            {
                role = "Customer",
                name = customer.Name,
                email = customer.Email,
                phone = customer.Phone,
                identityNumber = customer.IdentityNumber
            });
        }

        var employee = _context.Employees.FirstOrDefault(e => e.Email == email);
        if (employee != null)
        {
            return Ok(new
            {
                role = employee.Role,
                name = employee.Name,
                email = employee.Email
            });
        }

        return NotFound(new { message = "Không tìm thấy thông tin tài khoản" });
    }

    [HttpPut("profile")]
    [Authorize]
    public IActionResult UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        if (string.IsNullOrEmpty(email))
        {
            return BadRequest(new { message = "Không tìm thấy email người dùng trong token" });
        }

        var customer = _context.Customers.FirstOrDefault(c => c.Email == email);
        if (customer != null)
        {
            if (!string.IsNullOrEmpty(request.Name)) customer.Name = request.Name;
            if (!string.IsNullOrEmpty(request.Phone)) customer.Phone = request.Phone;
            if (!string.IsNullOrEmpty(request.IdentityNumber)) customer.IdentityNumber = request.IdentityNumber;
            
            _context.SaveChanges();
            return Ok(new { message = "Cập nhật thông tin thành công", name = customer.Name });
        }

        var employee = _context.Employees.FirstOrDefault(e => e.Email == email);
        if (employee != null)
        {
            if (!string.IsNullOrEmpty(request.Name)) employee.Name = request.Name;
            
            _context.SaveChanges();
            return Ok(new { message = "Cập nhật thông tin thành công", name = employee.Name });
        }

        return NotFound(new { message = "Không tìm thấy tài khoản" });
    }

    [HttpPost("change-password")]
    [Authorize]
    public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        if (string.IsNullOrEmpty(email))
        {
            return BadRequest(new { message = "Không tìm thấy email người dùng trong token" });
        }

        if (string.IsNullOrEmpty(request.CurrentPassword) || string.IsNullOrEmpty(request.NewPassword))
        {
            return BadRequest(new { message = "Vui lòng nhập mật khẩu hiện tại và mật khẩu mới" });
        }

        var customer = _context.Customers.FirstOrDefault(c => c.Email == email);
        if (customer != null)
        {
            if (!PasswordHelper.VerifyPassword(request.CurrentPassword, customer.PasswordHash))
            {
                return BadRequest(new { message = "Mật khẩu hiện tại không chính xác" });
            }
            customer.PasswordHash = PasswordHelper.HashPassword(request.NewPassword);
            _context.SaveChanges();
            return Ok(new { message = "Đổi mật khẩu thành công" });
        }

        var employee = _context.Employees.FirstOrDefault(e => e.Email == email);
        if (employee != null)
        {
            if (!PasswordHelper.VerifyPassword(request.CurrentPassword, employee.PasswordHash))
            {
                return BadRequest(new { message = "Mật khẩu hiện tại không chính xác" });
            }
            employee.PasswordHash = PasswordHelper.HashPassword(request.NewPassword);
            _context.SaveChanges();
            return Ok(new { message = "Đổi mật khẩu thành công" });
        }

        return NotFound(new { message = "Không tìm thấy tài khoản" });
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? IdentityNumber { get; set; }
}

public class UpdateProfileRequest
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? IdentityNumber { get; set; }
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public static class PasswordHelper
{
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public static bool VerifyPassword(string password, string hashedPassword)
    {
        return HashPassword(password) == hashedPassword;
    }
}
