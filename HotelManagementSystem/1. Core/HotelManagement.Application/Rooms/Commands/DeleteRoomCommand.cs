using System.Threading.Tasks;
using HotelManagement.Domain.Interfaces;

namespace HotelManagement.Application.Rooms.Commands;

public class DeleteRoomCommand
{
    private readonly IRoomRepository _roomRepository;

    public DeleteRoomCommand(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task ExecuteAsync(int roomId)
    {
        await _roomRepository.DeleteAsync(roomId);
    }
}
