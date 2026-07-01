using System.Threading.Tasks;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Interfaces;

namespace HotelManagement.Application.Rooms.Commands;

public class AddRoomCommand
{
    private readonly IRoomRepository _roomRepository;

    public AddRoomCommand(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task ExecuteAsync(Room room)
    {
        await _roomRepository.AddAsync(room);
    }
}
