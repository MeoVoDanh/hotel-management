using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelManagement.Domain.Entities.States;

namespace HotelManagement.Domain.Entities;

public class Room
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string RoomNumber { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public decimal Price { get; set; }

    [Required]
    public string Status { get; set; } = "Available";

    [NotMapped]
    private IRoomState _state;

    public Room()
    {
        _state = new AvailableState();
    }

    public void InitializeState()
    {
        _state = Status switch
        {
            "Available" => new AvailableState(),
            "Occupied" => new OccupiedState(),
            "Cleaning" => new CleaningState(),
            _ => new AvailableState()
        };
    }

    public void SetState(IRoomState state)
    {
        _state = state;
        Status = state.GetType().Name.Replace("State", ""); 
    }

    public void BookRoom() => _state.BookRoom(this);
    public void CheckIn() => _state.CheckIn(this);
    public void CheckOut() => _state.CheckOut(this);
}
