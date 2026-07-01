namespace HotelManagement.Infrastructure.Printing;

// =====================================================
// BRIDGE PATTERN — Structural Pattern
// =====================================================
// Mục đích: Tách phần TRỪU TƯỢNG (Abstraction: Invoice)
// khỏi phần HIỆN THỰC (Implementor: IInvoiceRenderer),
// cho phép cả hai thay đổi độc lập nhau.
//
// Abstraction hierarchy:
//   Invoice (abstract)
//     ├── SimpleInvoice       — in hóa đơn cơ bản
//     └── DetailedInvoice     — in hóa đơn chi tiết kèm thông tin khách
//
// Implementor hierarchy:
//   IInvoiceRenderer
//     ├── ConsoleInvoiceRenderer  — in ra console
//     ├── HtmlInvoiceRenderer     — xuất file HTML
//     └── PdfInvoiceRenderer      — xuất file PDF (giả lập)
// =====================================================

/// <summary>
/// Implementor interface — định nghĩa API render độc lập với Invoice
/// </summary>
public interface IInvoiceRenderer
{
    void RenderHeader(string hotelName);
    void RenderLine(string label, string value);
    void RenderDivider();
    void RenderFooter(string message);
}

// ── Concrete Implementors ──────────────────────────────────────────

/// <summary>ConsoleInvoiceRenderer — in ra Console</summary>
public class ConsoleInvoiceRenderer : IInvoiceRenderer
{
    public void RenderHeader(string hotelName)
    {
        Console.WriteLine("========================================");
        Console.WriteLine($"         {hotelName.ToUpper()}         ");
        Console.WriteLine("========================================");
    }

    public void RenderLine(string label, string value) =>
        Console.WriteLine($"  {label,-22}: {value}");

    public void RenderDivider() =>
        Console.WriteLine("----------------------------------------");

    public void RenderFooter(string message) =>
        Console.WriteLine($"\n  {message}\n========================================\n");
}

/// <summary>HtmlInvoiceRenderer — xuất nội dung HTML</summary>
public class HtmlInvoiceRenderer : IInvoiceRenderer
{
    private readonly System.Text.StringBuilder _html = new();

    public void RenderHeader(string hotelName)
    {
        _html.AppendLine("<!DOCTYPE html><html><body style='font-family:Arial'>");
        _html.AppendLine($"<h1 style='color:#0f172a'>{hotelName}</h1><hr/>");
    }

    public void RenderLine(string label, string value) =>
        _html.AppendLine($"<p><strong>{label}:</strong> {value}</p>");

    public void RenderDivider() =>
        _html.AppendLine("<hr/>");

    public void RenderFooter(string message)
    {
        _html.AppendLine($"<p><em>{message}</em></p></body></html>");
        Console.WriteLine("[HTML Output]:");
        Console.WriteLine(_html.ToString());
    }
}

/// <summary>PdfInvoiceRenderer — mô phỏng xuất PDF</summary>
public class PdfInvoiceRenderer : IInvoiceRenderer
{
    public void RenderHeader(string hotelName) =>
        Console.WriteLine($"[PDF] Generating PDF invoice for: {hotelName}");

    public void RenderLine(string label, string value) =>
        Console.WriteLine($"[PDF] Row: {label} = {value}");

    public void RenderDivider() =>
        Console.WriteLine("[PDF] --- separator ---");

    public void RenderFooter(string message) =>
        Console.WriteLine($"[PDF] Footer: {message}\n[PDF] Invoice.pdf saved successfully.");
}

// ── Abstraction ────────────────────────────────────────────────────

/// <summary>
/// Abstraction base — giữ reference tới Implementor (Bridge)
/// </summary>
public abstract class Invoice
{
    protected readonly IInvoiceRenderer _renderer;
    protected readonly string _hotelName;

    protected Invoice(IInvoiceRenderer renderer, string hotelName = "KTTD Hotel")
    {
        _renderer = renderer;
        _hotelName = hotelName;
    }

    /// <summary>Template method — gọi renderer để in hóa đơn</summary>
    public abstract void Print(int receiptId, decimal totalAmount, DateTime createdDate);
}

/// <summary>
/// Refined Abstraction 1 — Hóa đơn đơn giản
/// </summary>
public class SimpleInvoice : Invoice
{
    public SimpleInvoice(IInvoiceRenderer renderer) : base(renderer) { }

    public override void Print(int receiptId, decimal totalAmount, DateTime createdDate)
    {
        _renderer.RenderHeader(_hotelName);
        _renderer.RenderLine("Receipt ID", receiptId.ToString());
        _renderer.RenderLine("Date", createdDate.ToString("dd/MM/yyyy HH:mm"));
        _renderer.RenderDivider();
        _renderer.RenderLine("TOTAL", $"{totalAmount:N0} VND");
        _renderer.RenderFooter("Thank you for staying with us!");
    }
}

/// <summary>
/// Refined Abstraction 2 — Hóa đơn chi tiết kèm thông tin phòng và dịch vụ
/// </summary>
public class DetailedInvoice : Invoice
{
    private readonly string _roomType;
    private readonly int _nights;
    private readonly decimal _roomCharge;
    private readonly decimal _serviceCharge;
    private readonly decimal _vatAmount;

    public DetailedInvoice(
        IInvoiceRenderer renderer,
        string roomType,
        int nights,
        decimal roomCharge,
        decimal serviceCharge,
        decimal vatAmount) : base(renderer)
    {
        _roomType = roomType;
        _nights = nights;
        _roomCharge = roomCharge;
        _serviceCharge = serviceCharge;
        _vatAmount = vatAmount;
    }

    public override void Print(int receiptId, decimal totalAmount, DateTime createdDate)
    {
        _renderer.RenderHeader(_hotelName);
        _renderer.RenderLine("Receipt ID", receiptId.ToString());
        _renderer.RenderLine("Date", createdDate.ToString("dd/MM/yyyy HH:mm"));
        _renderer.RenderDivider();
        _renderer.RenderLine("Room Type", _roomType);
        _renderer.RenderLine("Nights", _nights.ToString());
        _renderer.RenderLine("Room Charge", $"{_roomCharge:N0} VND");
        _renderer.RenderLine("Service Charge", $"{_serviceCharge:N0} VND");
        _renderer.RenderLine("VAT (10%)", $"{_vatAmount:N0} VND");
        _renderer.RenderDivider();
        _renderer.RenderLine("TOTAL", $"{totalAmount:N0} VND");
        _renderer.RenderFooter("Cảm ơn quý khách đã lưu trú tại KTTD Hotel!");
    }
}
