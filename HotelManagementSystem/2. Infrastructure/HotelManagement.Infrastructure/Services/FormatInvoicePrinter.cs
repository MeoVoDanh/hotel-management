using System;

namespace HotelManagement.Infrastructure.Services;

public class FormatInvoicePrinter
{
    public void PrintReceipt(int receiptId, decimal totalAmount)
    {
        Console.WriteLine("=============================");
        Console.WriteLine("        HOTEL RECEIPT        ");
        Console.WriteLine("=============================");
        Console.WriteLine($"Receipt ID: {receiptId}");
        Console.WriteLine($"Date:       {DateTime.Now}");
        Console.WriteLine($"Total:      {totalAmount:C}");
        Console.WriteLine("=============================");
        Console.WriteLine("Thank you for staying with us!");
    }
}
