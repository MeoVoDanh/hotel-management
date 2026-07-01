using Microsoft.AspNetCore.Mvc;
using HotelManagement.Infrastructure.Persistence;
using HotelManagement.Infrastructure.Services;
using HotelManagement.Application.Rooms.Factories;
using HotelManagement.Domain.Services;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Entities.States;
using HotelManagement.Domain.Iterators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelManagement.Booking.Api.Controllers;

[ApiController]
[Route("api/rooms/patterns")]
public class PatternsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PatternsController(AppDbContext context)
    {
        _context = context;
    }
    [HttpGet("singleton")]
    public IActionResult GetSingletonDemo()
    {
        var instance1 = HotelConfigurationManager.Instance;
        var instance2 = HotelConfigurationManager.Instance;

        int hash1 = instance1.GetHashCode();
        int hash2 = instance2.GetHashCode();
        bool isSameInstance = object.ReferenceEquals(instance1, instance2);

        return Ok(new
        {
            Pattern = "Singleton Pattern",
            Class = "HotelConfigurationManager",
            Description = "Đảm bảo class chỉ có duy nhất một instance toàn cục và cung cấp một điểm truy cập toàn cục.",
            Instance1HashCode = hash1,
            Instance2HashCode = hash2,
            IsSameInstance = isSameInstance,
            Configuration = new
            {
                instance1.HotelName,
                instance1.VatRate,
                instance1.StandardCheckInTime
            }
        });
    }

    [HttpGet("factory")]
    public IActionResult GetFactoryDemo([FromQuery] string type = "deluxe", [FromQuery] string roomNumber = "102")
    {
        try
        {
            var room = RoomFactory.CreateRoom(roomNumber, type);
            return Ok(new
            {
                Pattern = "Factory Method Pattern",
                Class = "RoomFactory",
                Description = "Định nghĩa một interface để tạo đối tượng, nhưng để các lớp con quyết định lớp nào được khởi tạo.",
                RoomNumber = room.RoomNumber,
                RoomType = room.Type,
                BasePrice = $"{room.Price:N0} VND",
                Status = room.Status
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("facade")]
    public IActionResult GetFacadeDemo([FromQuery] string roomNumber = "101")
    {
        var room = _context.Rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
        decimal price = room != null ? room.Price : 500000m;
        string type = room != null ? room.Type : "Standard";

        var logs = new List<string>
        {
            $"[Facade] Khởi chạy CheckOutFacade.ProcessCheckOut(RoomNumber: \"{roomNumber}\")...",
            $"[Subsystem 1 - RoomRepository] Đã tải thông tin phòng {roomNumber} từ database (Loại: {type}, Giá: {price:N0} VND).",
            $"[Subsystem 2 - State Pattern] Trạng thái phòng hiện tại: {(room != null ? room.Status : "Occupied")}.",
            $"[Subsystem 2 - State Pattern] Kích hoạt checkout: Chuyển trạng thái sang Cleaning (Đang dọn dẹp).",
            $"[Subsystem 3 - FinanceEngine] Tính số ngày lưu trú và nhân đơn giá ({type}: {price:N0} VND).",
            $"[Subsystem 3 - FinanceEngine] Cộng thêm thuế VAT (10%): +{price * 0.1m:N0} VND.",
            $"[Subsystem 4 - ReceiptRepository] Tạo Hóa đơn điện tử (Receipt) với tổng số tiền: {price * 1.1m:N0} VND.",
            $"[Subsystem 4 - ReceiptRepository] Lưu hóa đơn vào cơ sở dữ liệu và đánh dấu đã thanh toán.",
            $"[Facade] Hoàn thành quy trình Checkout thông qua CheckOutFacade."
        };

        return Ok(new
        {
            Pattern = "Facade Pattern",
            Class = "CheckOutFacade",
            Description = "Gom quy trình Checkout phức tạp gồm nhiều bước (Lấy thông tin -> Cập nhật State -> Tính tiền kèm VAT -> Lưu hóa đơn) vào một hàm duy nhất.",
            RoomNumber = roomNumber,
            AmountPaid = $"{price * 1.1m:N0} VND",
            Steps = logs
        });
    }

    [HttpGet("composite/catalog")]
    public IActionResult GetCompositeCatalog()
    {
        var dbServices = _context.Services.ToList();
        var singleServices = dbServices.Select(s => new SingleService(s.Name, s.Price)).ToList();

        var spa = singleServices.FirstOrDefault(s => s.Name == "Spa & Massage") ?? new SingleService("Spa & Massage", 500000);
        var breakfast = singleServices.FirstOrDefault(s => s.Name == "Breakfast Buffet") ?? new SingleService("Breakfast Buffet", 150000);
        var champagne = singleServices.FirstOrDefault(s => s.Name == "Champagne") ?? new SingleService("Champagne", 2000000);
        var flowers = singleServices.FirstOrDefault(s => s.Name == "Flower Decoration") ?? new SingleService("Flower Decoration", 300000);

        var honeymoonBundle = new ServiceBundle("Honeymoon Combo (Giảm 10%)", discountPercent: 10);
        honeymoonBundle.Add(spa);
        honeymoonBundle.Add(breakfast);

        var luxuryDrinksBundle = new ServiceBundle("Rượu & Hoa Combo (Giảm 5%)", discountPercent: 5);
        luxuryDrinksBundle.Add(champagne);
        luxuryDrinksBundle.Add(flowers);

        honeymoonBundle.Add(luxuryDrinksBundle);

        decimal totalSpaPrice = spa.GetTotalPrice();
        decimal totalDrinksPrice = luxuryDrinksBundle.GetTotalPrice();
        decimal totalHoneymoonPrice = honeymoonBundle.GetTotalPrice();

        return Ok(new
        {
            Pattern = "Composite Pattern",
            Interface = "IHotelService",
            Description = "Đồng nhất hóa dịch vụ đơn lẻ (Leaf) và các gói dịch vụ lồng nhau (Composite), tính giá đệ quy đệ quy.",
            Tree = new
            {
                Name = honeymoonBundle.Name,
                Type = "Composite (Discount 10%)",
                Children = new List<object>
                {
                    new { Name = spa.Name, Type = "Leaf Service", Price = $"{spa.GetTotalPrice():N0} VND" },
                    new { Name = breakfast.Name, Type = "Leaf Service", Price = $"{breakfast.GetTotalPrice():N0} VND" },
                    new {
                        Name = luxuryDrinksBundle.Name,
                        Type = "Composite Bundle (Discount 5%)",
                        Children = new List<object>
                        {
                            new { Name = champagne.Name, Type = "Leaf Service", Price = $"{champagne.GetTotalPrice():N0} VND" },
                            new { Name = flowers.Name, Type = "Leaf Service", Price = $"{flowers.GetTotalPrice():N0} VND" }
                        },
                        TotalPrice = $"{totalDrinksPrice:N0} VND"
                    }
                },
                TotalPrice = $"{totalHoneymoonPrice:N0} VND"
            }
        });
    }

    [HttpGet("state/simulate")]
    public IActionResult SimulateState([FromQuery] string startState, [FromQuery] string action)
    {
        var room = new Room { RoomNumber = "999", Status = startState };
        room.InitializeState();

        string message = "";
        bool isSuccess = false;
        string finalState = startState;

        try
        {
            switch (action.ToLower())
            {
                case "book":
                    room.BookRoom();
                    message = $"Đặt phòng thành công! Trạng thái phòng chuyển sang: {room.Status}.";
                    isSuccess = true;
                    finalState = room.Status;
                    break;
                case "checkin":
                    room.CheckIn();
                    message = $"Nhận phòng (Check-in) thành công! Trạng thái phòng chuyển sang: {room.Status}.";
                    isSuccess = true;
                    finalState = room.Status;
                    break;
                case "checkout":
                    room.CheckOut();
                    message = $"Trả phòng (Check-out) thành công! Trạng thái phòng chuyển sang: {room.Status}.";
                    isSuccess = true;
                    finalState = room.Status;
                    break;
                default:
                    message = $"Hành động '{action}' không hợp lệ.";
                    break;
            }
        }
        catch (InvalidOperationException ex)
        {
            message = $"[State Pattern Blocked] Không cho phép chuyển trạng thái: {ex.Message}";
            isSuccess = false;
        }

        return Ok(new
        {
            Pattern = "State Pattern",
            StartState = startState,
            Action = action,
            IsSuccess = isSuccess,
            FinalState = finalState,
            ResultMessage = message
        });
    }

    [HttpGet("iterator/demo")]
    public IActionResult GetIteratorDemo()
    {
        var dbRooms = _context.Rooms.ToList();
        var collection = new RoomCollection();
        foreach (var r in dbRooms)
        {
            collection.Add(r);
        }

        var iterator = collection.CreateFilteredIterator("Deluxe", 1500000);

        var traversalLogs = new List<string>();
        int index = 0;

        traversalLogs.Add("Đã tải danh sách phòng từ Database và thêm vào RoomCollection...");
        traversalLogs.Add("Khởi tạo FilteredRoomIterator cho phòng Deluxe với giá tối đa 1.500.000 VND...");
        
        while (iterator.HasNext())
        {
            var room = iterator.Next();
            traversalLogs.Add($"[Duyệt {++index}] Phòng {room.RoomNumber} - Loại: {room.Type} - Giá: {room.Price:N0} VND (Thỏa mãn bộ lọc)");
        }
        
        traversalLogs.Add($"Kết thúc vòng lặp duyệt Iterator. Đã duyệt qua tất cả {index} phòng thỏa mãn.");

        return Ok(new
        {
            Pattern = "Iterator Pattern",
            Interface = "IRoomIterator",
            Description = "Duyệt qua danh sách phòng bằng bộ lọc (Type, Price) mà không làm lộ cấu trúc lưu trữ nội bộ.",
            Logs = traversalLogs
        });
    }

    [HttpGet("adapter/pay")]
    public IActionResult GetAdapterDemo([FromQuery] string method = "momo", [FromQuery] decimal amount = 500000)
    {
        IPaymentProcessor processor;
        string adapterClass = "";
        string adapteeClass = "";
        string configTarget = "";

        if (method.ToLower() == "paypal")
        {
            configTarget = "paypal-customer@gmail.com";
            var paypalApi = new PaypalExternalApi();
            processor = new PaypalPaymentAdapter(paypalApi, configTarget);
            adapterClass = "PaypalPaymentAdapter";
            adapteeClass = "PaypalExternalApi";
        }
        else
        {
            configTarget = "0901234567";
            var momoSdk = new MomoLegacySdk();
            processor = new MomoPaymentAdapter(momoSdk, configTarget);
            adapterClass = "MomoPaymentAdapter";
            adapteeClass = "MomoLegacySdk";
        }

        string logResult = processor.ProcessPayment(amount);

        return Ok(new
        {
            Pattern = "Adapter Pattern",
            UnifiedInterface = "IPaymentProcessor",
            AdapterClass = adapterClass,
            AdapteeClass = adapteeClass,
            ConfiguredTarget = configTarget,
            Amount = $"{amount:N0} VND",
            Result = logResult
        });
    }
}
