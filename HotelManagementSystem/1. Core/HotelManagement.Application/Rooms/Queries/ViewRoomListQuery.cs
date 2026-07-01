using System.Collections.Generic;
using System.Threading.Tasks;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Interfaces;

namespace HotelManagement.Application.Rooms.Queries;

public class ViewRoomListQuery
{
    private readonly IRoomRepository _roomRepository;

    public ViewRoomListQuery(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<IEnumerable<Room>> ExecuteAsync()
    {
        return await _roomRepository.GetAllAsync();
    }
}
