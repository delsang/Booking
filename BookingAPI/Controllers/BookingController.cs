using Microsoft.AspNetCore.Mvc;
using static Booking;

namespace BookingAPI.Controllers;

[ApiController]
[Route("v1/booking")]
public class BookingController : Controller
{
    private readonly Booking _booking = new();
    public class BookingDetails
    {        
        public required DateOnly Checkin { get; set; }
        public required DateOnly Checkout { get; set; }
        public required RoomType RoomType {  get; set; }

    }

    [HttpPost]
    public IActionResult BookANight([FromBody] BookingDetails bookingDetails)
    {
        _booking.BookRoom(bookingDetails.Checkin, bookingDetails.Checkout, bookingDetails.RoomType);

        return Ok(new { message = "Booking successful." });
    }

    [HttpGet(Name = "{date}")]
    public RoomsInventory GetAvailability(DateOnly date)
    {
        var result = _booking.RoomsAvailable(date);
        return result;
    }
}
