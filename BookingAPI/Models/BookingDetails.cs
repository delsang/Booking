using RoomBooking.Models;

namespace BookingAPI.Models;

public class BookingDetails
{
    public required DateOnly Checkin { get; set; }
    public required DateOnly Checkout { get; set; }
    public required RoomType RoomType { get; set; }

}