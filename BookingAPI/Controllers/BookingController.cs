using BookingAPI.Models;
using Microsoft.AspNetCore.Mvc;
using RoomBooking;
using RoomBooking.Models;

namespace BookingAPI.Controllers;

[ApiController]
[Route("v1/booking")]
public class BookingController : Controller
{
    private readonly IRoomBooking _roomBooking;

    public BookingController(IRoomBooking roomBooking)
    {
        _roomBooking = roomBooking;
    }    

    [HttpPost]
    public IActionResult BookANight([FromBody] BookingDetails bookingDetails)
    {
        try
        {
            _roomBooking.BookRoom(bookingDetails.Checkin, bookingDetails.Checkout, bookingDetails.RoomType);

            return Ok(new { message = "Booking successful." });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet(Name = "{date}")]
    public RoomsInventory GetAvailability(DateOnly date)
    {
        var result = _roomBooking.RoomsAvailable(date);
        return result;
    }
}
