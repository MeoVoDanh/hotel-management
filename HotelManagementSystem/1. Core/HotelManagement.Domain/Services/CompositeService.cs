using System.Collections.Generic;
using HotelManagement.Domain.Entities;

namespace HotelManagement.Domain.Services;

// =====================================================
// COMPOSITE PATTERN — Structural Pattern
// =====================================================
// Mục đích: Cho phép xử lý một dịch vụ đơn lẻ (leaf)
// và một nhóm dịch vụ (ServiceBundle/composite) theo cùng 
// một interface thống nhất IHotelService.
//
// Ví dụ thực tế:
//   - SingleService: Breakfast ($15), Spa ($50)
//   - ServiceBundle "Honeymoon Package": gồm Spa + Breakfast + Flower = $90
//   - ServiceBundle "Family Package": gồm Breakfast x2 + Babysitter = $60
// =====================================================

/// <summary>
/// Component interface — áp dụng cho cả dịch vụ đơn và nhóm dịch vụ
/// </summary>
public interface IHotelService
{
    string Name { get; }
    decimal GetTotalPrice();
    void Display(int depth = 0);
}

/// <summary>
/// Leaf — Dịch vụ đơn lẻ (không có con)
/// </summary>
public class SingleService : IHotelService
{
    public string Name { get; }
    private readonly decimal _price;

    public SingleService(string name, decimal price)
    {
        Name = name;
        _price = price;
    }

    public decimal GetTotalPrice() => _price;

    public void Display(int depth = 0)
    {
        Console.WriteLine($"{new string('-', depth)} [Service] {Name}: {_price:C}");
    }
}

/// <summary>
/// Composite — Gói dịch vụ (chứa nhiều IHotelService con)
/// </summary>
public class ServiceBundle : IHotelService
{
    public string Name { get; }
    private readonly List<IHotelService> _children = new();
    private decimal _discountPercent;

    public ServiceBundle(string name, decimal discountPercent = 0)
    {
        Name = name;
        _discountPercent = discountPercent;
    }

    /// <summary>Thêm dịch vụ hoặc gói dịch vụ con vào bundle</summary>
    public void Add(IHotelService service) => _children.Add(service);

    /// <summary>Xóa dịch vụ khỏi bundle</summary>
    public void Remove(IHotelService service) => _children.Remove(service);

    /// <summary>Tổng giá = tổng giá các con × (1 - discount%)</summary>
    public decimal GetTotalPrice()
    {
        decimal subtotal = 0;
        foreach (var child in _children)
            subtotal += child.GetTotalPrice();

        return subtotal * (1 - _discountPercent / 100);
    }

    public void Display(int depth = 0)
    {
        Console.WriteLine($"{new string('+', depth)} [Bundle] {Name} (Giảm {_discountPercent}%): {GetTotalPrice():C}");
        foreach (var child in _children)
            child.Display(depth + 2);
    }
}

/// <summary>
/// Ví dụ sử dụng Composite Pattern trong hệ thống
/// </summary>
public static class ServiceCatalog
{
    /// <summary>Xây dựng catalog dịch vụ mẫu</summary>
    public static IHotelService BuildHoneymoonPackage()
    {
        var bundle = new ServiceBundle("Honeymoon Package", discountPercent: 10);
        bundle.Add(new SingleService("Spa & Massage", 500000));
        bundle.Add(new SingleService("Breakfast Buffet", 300000));
        bundle.Add(new SingleService("Flower Decoration", 200000));
        bundle.Add(new SingleService("Champagne", 400000));
        return bundle;
    }

    public static IHotelService BuildFamilyPackage()
    {
        var bundle = new ServiceBundle("Family Package", discountPercent: 5);
        bundle.Add(new SingleService("Breakfast Buffet x2", 600000));
        bundle.Add(new SingleService("Babysitter Service", 300000));
        bundle.Add(new SingleService("Swimming Pool Access", 150000));

        // Nested composite: gói vui chơi trẻ em bên trong Family Package
        var kidsBundle = new ServiceBundle("Kids Entertainment", discountPercent: 0);
        kidsBundle.Add(new SingleService("Mini Cinema", 100000));
        kidsBundle.Add(new SingleService("Kids Club", 80000));
        bundle.Add(kidsBundle);

        return bundle;
    }
}
