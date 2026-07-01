using System;

namespace HotelManagement.Infrastructure.Services;

// Unified Payment Interface (Target)
public interface IPaymentProcessor
{
    string ProcessPayment(decimal amount);
}

// ── Adaptee 1: Legacy Momo SDK ──────────────────────────────────────────────
public class MomoLegacySdk
{
    public string ExecuteMomoTransaction(string phoneNumber, double priceInVnd)
    {
        return $"[Momo Legacy SDK] Thanh toán thành công {priceInVnd:N0} VND qua ví MoMo (SĐT liên kết: {phoneNumber}).";
    }
}

// ── Adaptee 2: Paypal REST API ───────────────────────────────────────────────
public class PaypalExternalApi
{
    public string ChargeCreditCard(string email, decimal usdAmount, string memo)
    {
        return $"[Paypal REST API] Đã tính phí ${usdAmount:N2} cho thẻ liên kết với email {email}. Nội dung: {memo}.";
    }
}

// ── Adaptee 3: Hệ thống thu tiền mặt nội bộ ────────────────────────────────
public class CashPaymentSystem
{
    public string RecordCashPayment(string receiptRef, decimal amountVnd, string purpose)
    {
        return $"[Tiền Mặt] Đã thu {amountVnd:N0} VND · Phiếu: {receiptRef} · Mục đích: {purpose} · Thời gian: {DateTime.Now:HH:mm dd/MM/yyyy}.";
    }
}

// ── Adapter 1: Momo ──────────────────────────────────────────────────────────
public class MomoPaymentAdapter : IPaymentProcessor
{
    private readonly MomoLegacySdk _momoSdk;
    private readonly string _phone;

    public MomoPaymentAdapter(MomoLegacySdk momoSdk, string phone)
    {
        _momoSdk = momoSdk;
        _phone = phone;
    }

    public string ProcessPayment(decimal amount)
    {
        return _momoSdk.ExecuteMomoTransaction(_phone, (double)amount);
    }
}

// ── Adapter 2: Paypal ────────────────────────────────────────────────────────
public class PaypalPaymentAdapter : IPaymentProcessor
{
    private readonly PaypalExternalApi _paypalApi;
    private readonly string _email;

    public PaypalPaymentAdapter(PaypalExternalApi paypalApi, string email)
    {
        _paypalApi = paypalApi;
        _email = email;
    }

    public string ProcessPayment(decimal amount)
    {
        // Giả định tỉ giá: 1 USD = 25,000 VND
        decimal usdAmount = amount / 25000m;
        return _paypalApi.ChargeCreditCard(_email, usdAmount, "Thanh toan tien dat phong");
    }
}

// ── Adapter 3: Tiền Mặt (Cash) ───────────────────────────────────────────────
/// <summary>
/// Adapter cho thanh toán tiền mặt tại quầy lễ tân.
/// Giả lập bằng nút "Đã Thanh Toán" — không cần MoMo hay PayPal thật.
/// </summary>
public class CashPaymentAdapter : IPaymentProcessor
{
    private readonly CashPaymentSystem _cashSystem;
    private readonly string _receiptRef;
    private readonly string _purpose;

    public CashPaymentAdapter(CashPaymentSystem cashSystem, string receiptRef, string purpose = "Thanh toán đặt phòng")
    {
        _cashSystem = cashSystem;
        _receiptRef = receiptRef;
        _purpose = purpose;
    }

    public string ProcessPayment(decimal amount)
    {
        return _cashSystem.RecordCashPayment(_receiptRef, amount, _purpose);
    }
}
