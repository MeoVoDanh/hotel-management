using System.Collections;
using System.Collections.Generic;
using HotelManagement.Domain.Entities;

namespace HotelManagement.Domain.Iterators;

// =====================================================
// ITERATOR PATTERN — Behavioral Pattern
// =====================================================
// Mục đích: Cung cấp cách duyệt tuần tự qua một tập hợp
// phòng mà không cần lộ ra cấu trúc nội bộ của collection.
//
// Cho phép tạo các iterator có bộ lọc khác nhau:
//   - AvailableRoomIterator : chỉ duyệt phòng trống
//   - FilteredRoomIterator  : duyệt phòng theo loại & giá tối đa
//   - RoomCollection        : aggregate implement IEnumerable<Room>
// =====================================================

/// <summary>
/// Iterator interface — định nghĩa giao thức duyệt
/// </summary>
public interface IRoomIterator
{
    bool HasNext();
    Room Next();
    void Reset();
}

/// <summary>
/// Aggregate interface — tập hợp có thể tạo iterator
/// </summary>
public interface IRoomCollection
{
    IRoomIterator CreateAvailableIterator();
    IRoomIterator CreateFilteredIterator(string? roomType = null, decimal maxPrice = decimal.MaxValue);
}

// ── Concrete Iterators ─────────────────────────────────────────────

/// <summary>
/// AvailableRoomIterator — chỉ duyệt các phòng có Status = "Available"
/// </summary>
public class AvailableRoomIterator : IRoomIterator
{
    private readonly List<Room> _availableRooms;
    private int _currentIndex = 0;

    public AvailableRoomIterator(IEnumerable<Room> rooms)
    {
        _availableRooms = new List<Room>();
        foreach (var room in rooms)
        {
            if (room.Status == "Available")
                _availableRooms.Add(room);
        }
    }

    public bool HasNext() => _currentIndex < _availableRooms.Count;

    public Room Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("No more available rooms.");
        return _availableRooms[_currentIndex++];
    }

    public void Reset() => _currentIndex = 0;
}

/// <summary>
/// FilteredRoomIterator — duyệt phòng theo loại và giá tối đa
/// </summary>
public class FilteredRoomIterator : IRoomIterator
{
    private readonly List<Room> _filteredRooms;
    private int _currentIndex = 0;

    public FilteredRoomIterator(IEnumerable<Room> rooms, string? roomType, decimal maxPrice)
    {
        _filteredRooms = new List<Room>();
        foreach (var room in rooms)
        {
            bool typeMatch = string.IsNullOrEmpty(roomType) ||
                             room.Type.Equals(roomType, StringComparison.OrdinalIgnoreCase);
            bool priceMatch = room.Price <= maxPrice;
            bool isAvailable = room.Status == "Available";

            if (typeMatch && priceMatch && isAvailable)
                _filteredRooms.Add(room);
        }
        // Sắp xếp theo giá tăng dần
        _filteredRooms.Sort((a, b) => a.Price.CompareTo(b.Price));
    }

    public bool HasNext() => _currentIndex < _filteredRooms.Count;

    public Room Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("No more rooms matching filter.");
        return _filteredRooms[_currentIndex++];
    }

    public void Reset() => _currentIndex = 0;
}

// ── Concrete Aggregate ─────────────────────────────────────────────

/// <summary>
/// RoomCollection — tập hợp phòng, có thể tạo các iterator khác nhau
/// Cũng implement IEnumerable để dùng với foreach/LINQ
/// </summary>
public class RoomCollection : IRoomCollection, IEnumerable<Room>
{
    private readonly List<Room> _rooms = new();

    public void Add(Room room) => _rooms.Add(room);
    public void Remove(Room room) => _rooms.Remove(room);
    public int Count => _rooms.Count;

    /// <summary>Tạo iterator chỉ duyệt phòng Available</summary>
    public IRoomIterator CreateAvailableIterator() =>
        new AvailableRoomIterator(_rooms);

    /// <summary>Tạo iterator lọc theo loại phòng và giá tối đa</summary>
    public IRoomIterator CreateFilteredIterator(string? roomType = null, decimal maxPrice = decimal.MaxValue) =>
        new FilteredRoomIterator(_rooms, roomType, maxPrice);

    /// <summary>Hỗ trợ foreach thông thường (duyệt tất cả phòng)</summary>
    public IEnumerator<Room> GetEnumerator() => _rooms.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

// ── Demo Usage ─────────────────────────────────────────────────────

/// <summary>
/// Ví dụ sử dụng Iterator Pattern trong use case tìm kiếm phòng
/// </summary>
public static class RoomSearchDemo
{
    public static void DemoIterators(RoomCollection rooms)
    {
        Console.WriteLine("=== [Iterator Demo] Phòng Available ===");
        var availableIterator = rooms.CreateAvailableIterator();
        while (availableIterator.HasNext())
        {
            var room = availableIterator.Next();
            Console.WriteLine($"  Room {room.RoomNumber} - {room.Type} - {room.Price:N0} VND");
        }

        Console.WriteLine("\n=== [Iterator Demo] Phòng Deluxe giá <= 1.500.000 VND ===");
        var filteredIterator = rooms.CreateFilteredIterator(
            roomType: "Deluxe",
            maxPrice: 1_500_000);
        while (filteredIterator.HasNext())
        {
            var room = filteredIterator.Next();
            Console.WriteLine($"  Room {room.RoomNumber} - {room.Type} - {room.Price:N0} VND");
        }
    }
}
