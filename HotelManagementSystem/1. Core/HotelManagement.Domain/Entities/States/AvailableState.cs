using System;

namespace HotelManagement.Domain.Entities.States;

public class AvailableState : IRoomState
{
    public void BookRoom(Room room)
    {
        room.SetState(new OccupiedState());
        Console.WriteLine($"Phòng {room.RoomNumber} đã được đặt thành công.");
    }

    public void CheckIn(Room room)
    {
        room.SetState(new OccupiedState());
        Console.WriteLine($"Phòng {room.RoomNumber} đã check-in.");
    }

    public void CheckOut(Room room)
    {
        throw new InvalidOperationException("Phòng đang trống, không thể checkout.");
    }
}
