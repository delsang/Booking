using RoomBooking.Models;

namespace RoomBooking;

public interface IRoomBooking
{
    public void BookRoom(DateOnly checkinDate, DateOnly checkoutDate, RoomType roomType);

    public RoomsInventory RoomsAvailable(DateOnly bookingDate);

}
