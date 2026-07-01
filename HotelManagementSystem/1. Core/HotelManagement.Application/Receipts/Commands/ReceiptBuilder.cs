using System;
using System.Collections.Generic;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Services;

namespace HotelManagement.Application.Receipts.Commands;

// =====================================================
// BUILDER PATTERN — Creational Pattern
// =====================================================
// Mục đích: Xây dựng đối tượng Receipt phức tạp từng bước,
// cho phép linh hoạt thêm phòng, dịch vụ, VAT, giảm giá
// mà không cần constructor với nhiều tham số.
// =====================================================

/// <summary>
/// Builder interface định nghĩa các bước xây dựng Receipt
/// </summary>
public interface IReceiptBuilder
{
    IReceiptBuilder SetRoomCharge(decimal roomPrice, int nights);
    IReceiptBuilder AddServiceCharge(string serviceName, decimal servicePrice);
    IReceiptBuilder ApplyDiscount(decimal discountPercent);
    IReceiptBuilder ApplyVat(decimal vatRate);
    IReceiptBuilder SetCustomerName(string customerName);
    Receipt Build();
}

/// <summary>
/// Concrete Builder: xây dựng Receipt với đầy đủ thành phần
/// </summary>
public class ReceiptBuilder : IReceiptBuilder
{
    private decimal _roomCharge = 0;
    private decimal _serviceCharge = 0;
    private decimal _discountAmount = 0;
    private decimal _vatAmount = 0;
    private string _customerName = string.Empty;
    private readonly List<string> _serviceDetails = new();

    public IReceiptBuilder SetRoomCharge(decimal roomPrice, int nights)
    {
        _roomCharge = roomPrice * nights;
        return this;
    }

    public IReceiptBuilder AddServiceCharge(string serviceName, decimal servicePrice)
    {
        _serviceCharge += servicePrice;
        _serviceDetails.Add($"{serviceName}: {servicePrice:C}");
        return this;
    }

    public IReceiptBuilder ApplyDiscount(decimal discountPercent)
    {
        var subtotal = _roomCharge + _serviceCharge;
        _discountAmount = subtotal * (discountPercent / 100);
        return this;
    }

    public IReceiptBuilder ApplyVat(decimal vatRate)
    {
        var subtotal = _roomCharge + _serviceCharge - _discountAmount;
        _vatAmount = subtotal * vatRate;
        return this;
    }

    public IReceiptBuilder SetCustomerName(string customerName)
    {
        _customerName = customerName;
        return this;
    }

    public Receipt Build()
    {
        var totalAmount = _roomCharge + _serviceCharge - _discountAmount + _vatAmount;

        return new Receipt
        {
            TotalAmount = Math.Round(totalAmount, 2),
            CreatedDate = DateTime.Now,
            Status = "Paid"
        };
    }
}

/// <summary>
/// Director: điều phối quá trình build theo kịch bản cụ thể
/// </summary>
public class ReceiptDirector
{
    private readonly IReceiptBuilder _builder;

    public ReceiptDirector(IReceiptBuilder builder)
    {
        _builder = builder;
    }

    /// <summary>Tạo hóa đơn đơn giản chỉ có tiền phòng + VAT</summary>
    public Receipt BuildSimpleReceipt(decimal roomPrice, int nights)
    {
        return _builder
            .SetRoomCharge(roomPrice, nights)
            .ApplyVat(HotelConfigurationManager.Instance.VatRate)
            .Build();
    }

    /// <summary>Tạo hóa đơn đầy đủ: phòng + dịch vụ + giảm giá thành viên + VAT</summary>
    public Receipt BuildFullReceipt(decimal roomPrice, int nights, string customerName)
    {
        return _builder
            .SetCustomerName(customerName)
            .SetRoomCharge(roomPrice, nights)
            .AddServiceCharge("Breakfast Buffet", 150000)
            .AddServiceCharge("Airport Pickup", 300000)
            .ApplyDiscount(5)      // giảm 5% cho thành viên
            .ApplyVat(HotelConfigurationManager.Instance.VatRate)       // VAT từ Singleton
            .Build();
    }
}
