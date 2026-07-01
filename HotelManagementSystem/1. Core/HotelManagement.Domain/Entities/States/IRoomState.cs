namespace HotelManagement.Domain.Entities.States;

public interface IRoomState
{
    void BookRoom(Room room);
    void CheckIn(Room room);
    void CheckOut(Room room);
}
