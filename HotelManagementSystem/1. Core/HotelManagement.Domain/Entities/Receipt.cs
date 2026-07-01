using System;
using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Domain.Entities;

public class Receipt
{
    [Key]
    public int Id { get; set; }

    public decimal TotalAmount { get; set; }

    /// <summary>Số tiền đặt cọc khi tạo đơn</summary>
    public decimal DepositAmount { get; set; } = 0;

    public DateTime CreatedDate { get; set; }

    public string Status { get; set; } = "Paid";

    public int? RoomId { get; set; }

    public string? RoomNumber { get; set; } = string.Empty;

    public string? CustomerName { get; set; } = string.Empty;

    public string? CustomerPhone { get; set; } = string.Empty;

    public DateTime? CheckInDate { get; set; }

    public DateTime? CheckOutDate { get; set; }

    /// <summary>Ghi chú kết quả thanh toán từ PaymentAdapter</summary>
    public string? PaymentNote { get; set; } = string.Empty;
}
