using System;

namespace HotelManagement.Domain.Entities.States;

public class OccupiedState : IRoomState
{
    public void BookRoom(Room room)
    {
        throw new InvalidOperationException("Phòng đang có khách, không thể đặt!");
    }

    public void CheckIn(Room room)
    {
        throw new InvalidOperationException("Phòng đã check-in rồi!");
    }

    public void CheckOut(Room room)
    {
        room.SetState(new CleaningState());
        Console.WriteLine($"Phòng {room.RoomNumber} đã checkout, chuyển sang dọn dẹp.");
    }
}
