using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelManagement.Domain.Entities;
using HotelManagement.Infrastructure.Persistence;
using HotelManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Booking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReceiptsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReceiptsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> GetReceipts()
    {
        var list = await _context.Receipts.OrderByDescending(r => r.CreatedDate).ToListAsync();
        return Ok(list);
    }

    [HttpGet("customer/{phoneOrEmail}")]
    public async Task<IActionResult> GetReceiptsByCustomer(string phoneOrEmail)
    {
        var list = await _context.Receipts
            .Where(r => r.CustomerPhone == phoneOrEmail || (r.CustomerPhone != null && r.CustomerPhone.Contains(phoneOrEmail)))
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync();
        return Ok(list);
    }

    /// <summary>
    /// [ADAPTER PATTERN] Tạo đơn đặt phòng + đặt cọc qua CashPaymentAdapter.
    /// Sau khi tạo, đơn chuyển sang trạng thái "WaitingCheckIn" (Chờ nhận phòng).
    /// </summary>
    [HttpPost("book")]
    public async Task<ActionResult<Receipt>> BookRoom([FromBody] BookingDto request)
    {
        if (request == null || string.IsNullOrEmpty(request.RoomNumber) || string.IsNullOrEmpty(request.CustomerName) || string.IsNullOrEmpty(request.CustomerPhone))
        {
            return BadRequest(new { message = "Thiếu thông tin phòng hoặc khách hàng" });
        }

        // Try to find the room
        var room = await _context.Rooms.FirstOrDefaultAsync(r => r.RoomNumber == request.RoomNumber);

        // Determine deposit amount
        decimal depositAmount = request.DepositAmount > 0
            ? request.DepositAmount
            : Math.Round(request.TotalAmount * 0.3m, 0); // Default 30%

        // Create the booking receipt
        var receipt = new Receipt
        {
            RoomId = room?.Id,
            RoomNumber = request.RoomNumber,
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            CheckInDate = request.CheckInDate ?? DateTime.Today,
            CheckOutDate = request.CheckOutDate ?? DateTime.Today.AddDays(1),
            TotalAmount = request.TotalAmount,
            DepositAmount = depositAmount,
            CreatedDate = DateTime.Now,
            Status = "WaitingCheckIn" // Chờ nhận phòng sau khi đặt cọc
        };

        if (room != null)
        {
            room.InitializeState();
            try
            {
                room.BookRoom(); // State Pattern: transition from Available to Occupied
                _context.Rooms.Update(room);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = $"Không thể đặt phòng: {ex.Message}" });
            }
        }

        _context.Receipts.Add(receipt);
        await _context.SaveChangesAsync();

        // Adapter Pattern: Process deposit payment via CashPaymentAdapter
        string depositNote = string.Empty;
        if (depositAmount > 0)
        {
            try
            {
                IPaymentProcessor cashProcessor = new CashPaymentAdapter(
                    new CashPaymentSystem(),
                    receiptRef: $"BK{receipt.Id:D4}",
                    purpose: "Đặt cọc phòng"
                );
                depositNote = cashProcessor.ProcessPayment(depositAmount);
                receipt.PaymentNote = depositNote;
                _context.Receipts.Update(receipt);
                await _context.SaveChangesAsync();
                Console.WriteLine($"[Deposit Adapter] {depositNote}");
            }
            catch (Exception ex)
            {
                depositNote = $"[Deposit Failed] {ex.Message}";
                Console.WriteLine(depositNote);
            }
        }

        return CreatedAtAction(nameof(GetReceipts), new { id = receipt.Id }, new
        {
            receipt.Id,
            receipt.RoomNumber,
            receipt.CustomerName,
            receipt.CustomerPhone,
            receipt.TotalAmount,
            receipt.DepositAmount,
            RemainingAmount = receipt.TotalAmount - depositAmount,
            receipt.Status,
            receipt.CreatedDate,
            DepositNote = depositNote
        });
    }

    /// <summary>
    /// [ADAPTER PATTERN] Lễ tân xác nhận thanh toán số tiền còn lại qua CashPaymentAdapter.
    /// Đơn chuyển từ "WaitingCheckIn" → "Confirmed".
    /// </summary>
    [HttpPost("{id}/confirm-payment")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> ConfirmPayment(int id, [FromBody] ConfirmPaymentDto request)
    {
        var receipt = await _context.Receipts.FindAsync(id);
        if (receipt == null)
            return NotFound(new { message = "Không tìm thấy đơn đặt phòng" });

        if (receipt.Status != "WaitingCheckIn")
            return BadRequest(new { message = $"Đơn không ở trạng thái chờ nhận phòng (trạng thái hiện tại: {receipt.Status})" });

        decimal remainingAmount = receipt.TotalAmount - receipt.DepositAmount;

        // Adapter Pattern: Process remaining payment via CashPaymentAdapter
        string paymentNote = string.Empty;
        try
        {
            IPaymentProcessor cashProcessor = new CashPaymentAdapter(
                new CashPaymentSystem(),
                receiptRef: $"BK{receipt.Id:D4}",
                purpose: "Thanh toán số tiền còn lại"
            );
            paymentNote = cashProcessor.ProcessPayment(remainingAmount);
            Console.WriteLine($"[Confirm Payment Adapter] {paymentNote}");
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Lỗi xử lý thanh toán: {ex.Message}" });
        }

        // Update receipt
        receipt.Status = "Confirmed";
        receipt.PaymentNote = (receipt.PaymentNote ?? "") + " | " + paymentNote;
        _context.Receipts.Update(receipt);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Xác nhận thanh toán thành công!",
            receiptId = receipt.Id,
            totalAmount = receipt.TotalAmount,
            depositAmount = receipt.DepositAmount,
            remainingAmount = remainingAmount,
            status = receipt.Status,
            paymentNote = paymentNote
        });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdateDto request)
    {
        var receipt = await _context.Receipts.FindAsync(id);
        if (receipt == null) return NotFound(new { message = "Không tìm thấy đơn đặt phòng" });

        receipt.Status = request.Status;

        if (request.Status == "Cancelled" && receipt.RoomNumber != null)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.RoomNumber == receipt.RoomNumber);
            if (room != null)
            {
                room.Status = "Available";
                _context.Rooms.Update(room);
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Cập nhật trạng thái thành công" });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteReceipt(int id)
    {
        var receipt = await _context.Receipts.FindAsync(id);
        if (receipt == null) return NotFound(new { message = "Không tìm thấy đơn đặt phòng" });

        _context.Receipts.Remove(receipt);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Xóa đơn đặt phòng thành công" });
    }
}

public class BookingDto
{
    public string RoomNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime? CheckInDate { get; set; }
    public DateTime? CheckOutDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DepositAmount { get; set; } = 0;
    public string? Status { get; set; }
    public string? PaymentMethod { get; set; }
    public string? PaymentTarget { get; set; }
}

public class StatusUpdateDto
{
    public string Status { get; set; } = string.Empty;
}

public class ConfirmPaymentDto
{
    /// <summary>Ghi chú thêm từ lễ tân (tuỳ chọn)</summary>
    public string? Note { get; set; }
}
