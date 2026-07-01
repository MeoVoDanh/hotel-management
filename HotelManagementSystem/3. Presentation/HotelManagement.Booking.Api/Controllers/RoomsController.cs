using System.Threading.Tasks;
using HotelManagement.Application.Receipts.Commands;
using HotelManagement.Application.Rooms.Commands;
using HotelManagement.Application.Rooms.Queries;
using HotelManagement.Application.Rooms.Factories;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Iterators;
using HotelManagement.Infrastructure.Printing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Linq;

namespace HotelManagement.Booking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly ViewRoomListQuery _viewRoomListQuery;
    private readonly CheckOutFacade _checkOutFacade;
    private readonly HotelManagement.Infrastructure.Persistence.AppDbContext _context;
    private readonly HotelManagement.Domain.Interfaces.IRoomRepository _roomRepository;

    public RoomsController(ViewRoomListQuery viewRoomListQuery, CheckOutFacade checkOutFacade, HotelManagement.Infrastructure.Persistence.AppDbContext context, HotelManagement.Domain.Interfaces.IRoomRepository roomRepository)
    {
        _viewRoomListQuery = viewRoomListQuery;
        _checkOutFacade = checkOutFacade;
        _context = context;
        _roomRepository = roomRepository;
    }


    [HttpGet("search")]
    public async Task<IActionResult> SearchRooms([FromQuery] string? type = null, [FromQuery] decimal? maxPrice = null, [FromQuery] string? status = null)
    {
        var rooms = await _viewRoomListQuery.ExecuteAsync();
        
        var collection = new RoomCollection();
        foreach (var r in rooms)
        {
            collection.Add(r);
        }

        if (status == "Available" && string.IsNullOrEmpty(type) && !maxPrice.HasValue)
        {
            var iterator = collection.CreateAvailableIterator();
            var resultList = new List<Room>();
            while (iterator.HasNext())
            {
                resultList.Add(iterator.Next());
            }
            return Ok(resultList);
        }
        else if (!string.IsNullOrEmpty(type) || maxPrice.HasValue)
        {
            var iterator = collection.CreateFilteredIterator(type, maxPrice ?? decimal.MaxValue);
            var resultList = new List<Room>();
            while (iterator.HasNext())
            {
                resultList.Add(iterator.Next());
            }
            return Ok(resultList);
        }

        return Ok(collection.ToList());
    }

    // ── Iterator Pattern endpoint ──────────────────────────────────
    /// <summary>
    /// [ITERATOR PATTERN] Tìm kiếm phòng trống theo loại và giá tối đa.
    /// Sử dụng FilteredRoomIterator để duyệt qua RoomCollection.
    /// </summary>
    [HttpGet("search/filter")]
    public async Task<IActionResult> SearchRoomsFiltered(
        [FromQuery] string? roomType = null,
        [FromQuery] decimal maxPrice = decimal.MaxValue)
    {
        var allRooms = await _viewRoomListQuery.ExecuteAsync();

        // Tạo RoomCollection (Aggregate) và nạp dữ liệu
        var collection = new RoomCollection();
        foreach (var r in allRooms) collection.Add(r);

        // Tạo FilteredRoomIterator theo điều kiện lọc
        var iterator = collection.CreateFilteredIterator(roomType, maxPrice);

        var result = new List<object>();
        while (iterator.HasNext())
        {
            var room = iterator.Next();
            result.Add(new { room.RoomNumber, room.Type, Price = $"{room.Price:N0} VND" });
        }

        return Ok(new
        {
            Pattern = "Iterator Pattern",
            Filter = new { roomType, maxPrice },
            TotalFound = result.Count,
            Rooms = result
        });
    }

    // ── Builder Pattern endpoint ───────────────────────────────────
    /// <summary>
    /// [BUILDER PATTERN] Checkout và tạo hóa đơn với ReceiptBuilder + ReceiptDirector.
    /// mode=simple: phòng + VAT | mode=full: phòng + dịch vụ + giảm giá + VAT
    /// </summary>
    [HttpPost("{id}/checkout/build-receipt")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> CheckOutWithBuilder(int id, [FromQuery] string mode = "simple")
    {
        try
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null) return NotFound("Không tìm thấy phòng.");

            // Builder Pattern: tạo Receipt từng bước qua Director
            var builder = new ReceiptBuilder();
            var director = new ReceiptDirector(builder);

            Receipt receipt = mode == "full"
                ? director.BuildFullReceipt(room.Price, nights: 1, customerName: "Khách VIP")
                : director.BuildSimpleReceipt(room.Price, nights: 1);

            await _context.Receipts.AddAsync(receipt);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Pattern = "Builder Pattern",
                Mode = mode,
                Receipt = new { receipt.Id, receipt.TotalAmount, receipt.Status, receipt.CreatedDate }
            });
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // ── Bridge Pattern endpoint ────────────────────────────────────
    /// <summary>
    /// [BRIDGE PATTERN] In hóa đơn theo renderer và loại khác nhau.
    /// renderer: console | html | pdf
    /// type: simple | detailed
    /// </summary>
    [HttpGet("receipt/{receiptId}/print")]
    [Authorize(Roles = "Admin,Receptionist")]
    public IActionResult PrintInvoice(
        int receiptId,
        [FromQuery] string renderer = "console",
        [FromQuery] string type = "simple")
    {
        // Bridge: chọn Implementor (Renderer) theo tham số
        IInvoiceRenderer invoiceRenderer = renderer switch
        {
            "html" => new HtmlInvoiceRenderer(),
            "pdf"  => new PdfInvoiceRenderer(),
            _      => new ConsoleInvoiceRenderer()
        };

        // Bridge: chọn Abstraction (Invoice type) theo tham số
        Invoice invoice = type == "detailed"
            ? new DetailedInvoice(invoiceRenderer,
                roomType: "Deluxe", nights: 2,
                roomCharge: 2_000_000, serviceCharge: 500_000, vatAmount: 250_000)
            : new SimpleInvoice(invoiceRenderer);

        // Abstraction gọi Implementor qua Bridge
        invoice.Print(receiptId, totalAmount: 2_750_000, createdDate: System.DateTime.Now);

        return Ok(new
        {
            Pattern = "Bridge Pattern",
            InvoiceType = type,
            Renderer = renderer,
            Message = $"Hóa đơn #{receiptId} đã được in bằng {renderer.ToUpper()} renderer."
        });
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost("{id}/checkout")]
    public async Task<IActionResult> CheckOut(int id)
    {
        try
        {
            var receipt = await _checkOutFacade.ProcessCheckOut(id);
            return Ok(receipt);
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin,Receptionist")]
    [HttpPost("{id}/clean")]
    public async Task<IActionResult> FinishCleaning(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null) return NotFound("Không tìm thấy phòng.");

        if (room.Status == "Cleaning")
        {
            room.InitializeState();
            var cleaningState = new HotelManagement.Domain.Entities.States.CleaningState();
            cleaningState.FinishCleaning(room);
            await _roomRepository.UpdateAsync(room);
            return Ok(new { message = $"Đã dọn dẹp xong phòng {room.RoomNumber}", room });
        }
        return BadRequest(new { message = "Phòng không ở trạng thái đang dọn dẹp." });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoomById(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null) return NotFound("Không tìm thấy phòng.");
        return Ok(room);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateRoom([FromBody] Room room)
    {
        if (room.Price <= 0)
        {
            try
            {
                room = RoomFactory.CreateRoom(room.RoomNumber, room.Type);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        await _roomRepository.AddAsync(room);
        return CreatedAtAction(nameof(GetRoomById), new { id = room.Id }, room);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoom(int id, [FromBody] Room updatedRoom)
    {
        var existingRoom = await _roomRepository.GetByIdAsync(id);
        if (existingRoom == null) return NotFound("Không tìm thấy phòng để cập nhật.");
        
        existingRoom.RoomNumber = updatedRoom.RoomNumber;
        existingRoom.Type = updatedRoom.Type;
        existingRoom.Price = updatedRoom.Price;
        existingRoom.Status = updatedRoom.Status;
        
        await _roomRepository.UpdateAsync(existingRoom);
        return Ok("Cập nhật thành công.");
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        await _roomRepository.DeleteAsync(id);
        return Ok("Xóa phòng thành công.");
    }
}
