namespace HotelManagement.Application.Rooms.Commands;

public interface IRoomServiceCommand
{
    void Execute();
    void Undo();
}
