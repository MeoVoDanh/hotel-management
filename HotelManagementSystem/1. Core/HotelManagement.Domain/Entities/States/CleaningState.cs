using System;

namespace HotelManagement.Domain.Entities.States;

public class CleaningState : IRoomState
{
    public void BookRoom(Room room)
    {
        throw new InvalidOperationException("Phòng đang dọn dẹp, không thể đặt!");
    }

    public void CheckIn(Room room)
    {
        throw new InvalidOperationException("Phòng đang dọn dẹp, không thể check-in!");
    }

    public void CheckOut(Room room)
    {
        throw new InvalidOperationException("Phòng đang dọn dẹp, không thể checkout!");
    }

    public void FinishCleaning(Room room)
    {
        room.SetState(new AvailableState());
        Console.WriteLine($"Phòng {room.RoomNumber} đã dọn dẹp xong.");
    }
}
