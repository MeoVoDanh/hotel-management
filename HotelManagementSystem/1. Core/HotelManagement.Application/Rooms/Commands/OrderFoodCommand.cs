using System;

namespace HotelManagement.Application.Rooms.Commands;

public class OrderFoodCommand : IRoomServiceCommand
{
    private readonly string _roomNumber;
    private readonly string _foodItem;

    public OrderFoodCommand(string roomNumber, string foodItem)
    {
        _roomNumber = roomNumber;
        _foodItem = foodItem;
    }

    public void Execute()
    {
        Console.WriteLine($"[Service] Đã giao món {_foodItem} lên phòng {_roomNumber}");
    }

    public void Undo()
    {
        Console.WriteLine($"[Service] Đã hoàn tác món {_foodItem} của phòng {_roomNumber}");
    }
}
