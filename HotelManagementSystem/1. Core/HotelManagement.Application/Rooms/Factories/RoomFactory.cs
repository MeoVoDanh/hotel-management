using System;
using HotelManagement.Domain.Entities;

namespace HotelManagement.Application.Rooms.Factories;

public class RoomFactory
{
    public static Room CreateRoom(string roomNumber, string type)
    {
        return type.ToLower() switch
        {
            "standard" => new Room { RoomNumber = roomNumber, Type = "Standard", Price = 500000 },
            "deluxe" => new Room { RoomNumber = roomNumber, Type = "Deluxe", Price = 1000000 },
            "vip" => new Room { RoomNumber = roomNumber, Type = "VIP", Price = 2500000 },
            _ => throw new ArgumentException("Invalid room type")
        };
    }
}
