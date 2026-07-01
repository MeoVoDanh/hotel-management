using System;
using System.Threading.Tasks;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Interfaces;
using HotelManagement.Domain.Services;

namespace HotelManagement.Application.Receipts.Commands;

public class CheckOutFacade
{
    private readonly IRoomRepository _roomRepository;
    private readonly IReceiptRepository _receiptRepository;

    public CheckOutFacade(IRoomRepository roomRepository, IReceiptRepository receiptRepository)
    {
        _roomRepository = roomRepository;
        _receiptRepository = receiptRepository;
    }

    public async Task<Receipt> ProcessCheckOut(int roomId)
    {
        // 1. Get room
        var room = await _roomRepository.GetByIdAsync(roomId);
        if (room == null) throw new Exception("Room not found");
        
        room.InitializeState();

        // 2. State Pattern check & change state
        room.CheckOut(); // throws exception if empty/cleaning, otherwise changes to CleaningState
        await _roomRepository.UpdateAsync(room);

        // 3. Calculate Total Amount using Composite Pattern for services
        IHotelService billingComposite;
        var roomService = new SingleService($"Room {room.RoomNumber} ({room.Type})", room.Price);

        if (room.Type.Equals("VIP", StringComparison.OrdinalIgnoreCase))
        {
            var vipBundle = new ServiceBundle("VIP CheckOut Bundle (Discount 10%)", discountPercent: 10);
            vipBundle.Add(roomService);
            vipBundle.Add(new SingleService("Spa & Massage", 500000));
            vipBundle.Add(new SingleService("Champagne", 2000000));
            billingComposite = vipBundle;
        }
        else if (room.Type.Equals("Deluxe", StringComparison.OrdinalIgnoreCase))
        {
            var deluxeBundle = new ServiceBundle("Deluxe CheckOut Bundle (Discount 5%)", discountPercent: 5);
            deluxeBundle.Add(roomService);
            deluxeBundle.Add(new SingleService("Breakfast Buffet", 150000));
            deluxeBundle.Add(new SingleService("Swimming Pool Access", 100000));
            billingComposite = deluxeBundle;
        }
        else
        {
            billingComposite = roomService;
        }

        decimal subtotal = billingComposite.GetTotalPrice();
        decimal vatRate = HotelConfigurationManager.Instance.VatRate;
        decimal totalAmount = subtotal * (1.0m + vatRate);

        // 4. Create Receipt
        var receipt = new Receipt
        {
            RoomId = room.Id,
            RoomNumber = room.RoomNumber,
            TotalAmount = Math.Round(totalAmount, 2),
            CreatedDate = DateTime.Now,
            Status = "Paid"
        };
        await _receiptRepository.AddAsync(receipt);

        return receipt;
    }
}
