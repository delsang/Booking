Console.WriteLine("Welcome!");

/// <summary>
/// The booking system.
/// </summary>
public static class Booking
{
    /// <summary>
    /// The type of rooms available for booking.
    /// </summary>
    public enum RoomType { Single, Double }

    /// <summary>
    /// The rooms inventory.
    /// </summary>
    public class RoomsInventory
    {
        public required int Single { get; set; } = 7;
        public required int Double { get; set; } = 3;
    }

    /// <summary>.
    /// The rooms availability per date
    /// </summary>
    public static Dictionary<DateOnly, RoomsInventory> RoomInventoryByDate = new Dictionary<DateOnly, RoomsInventory>();

    /// <summary>
    /// Proceeds to date validation, checks the room availability and books a room for a given date range.
    /// </summary>
    public static void BookRoom(DateOnly checkinDate, DateOnly checkoutDate, RoomType roomType)
    {     
        if (!HasValidBookingPeriod(checkinDate, checkoutDate))
        {
            throw new Exception($"Cannot book at given dates");
        }

        for (var date = checkinDate; date < checkoutDate; date = date.AddDays(1))
        {
            if (!HasRoomsAvailableForBooking(date, roomType))
            {
                throw new Exception($"The date :{date} is fully booked out! We cannot book any further.");
            }
        }

        for (var date = checkinDate; date < checkoutDate; date = date.AddDays(1))
        {
            BookRoomForOneNight(checkinDate, roomType);
            checkinDate = checkinDate.AddDays(1);
        }
    }

    /// <summary>
    /// Returns the inventory of rooms available for a given date.
    /// </summary>
    public static RoomsInventory RoomsAvailable(DateOnly bookingDate)
    {
        if (RoomInventoryByDate.ContainsKey(bookingDate))
        {
            return RoomInventoryByDate[bookingDate];
        }
        else
        {
            return new RoomsInventory() { Double = 3, Single = 7 };        
        }
    }

    private static void BookRoomForOneNight(DateOnly bookingDate, RoomType roomType)
    {
        if (!RoomInventoryByDate.ContainsKey(bookingDate))
        {
            RoomInventoryByDate.Add(bookingDate, new RoomsInventory
            {
                Single = 7,
                Double = 3
            });
            UpdateRoomAvailability(bookingDate, roomType);
        }
        else
        {
            UpdateRoomAvailability(bookingDate, roomType);
        }
    }

    private static void UpdateRoomAvailability(DateOnly bookingDate, RoomType roomType)
    {
        switch (roomType)
        {
            case RoomType.Single:
                RoomInventoryByDate[bookingDate].Single -= 1;
                break;
            case RoomType.Double:
                RoomInventoryByDate[bookingDate].Double -= 1;
                break;
        }
    }
  
    private static bool HasValidBookingPeriod(DateOnly checkinDate, DateOnly checkoutDate)
    {
        if (checkinDate < DateOnly.FromDateTime(DateTime.Today)
            || checkinDate > checkoutDate
            || checkinDate == checkoutDate)
        { 
            return false; 
        }
         
        return true;
    }

    private static bool HasRoomsAvailableForBooking(DateOnly bookingDate, RoomType roomType)
    {
        if (!RoomInventoryByDate.ContainsKey(bookingDate))
        {
            return true;
        }
        
        var remaining = roomType switch
        {
            RoomType.Single => RoomInventoryByDate[bookingDate].Single,
            RoomType.Double => RoomInventoryByDate[bookingDate].Double,
            _ => 0
        };

        return remaining > 0;        
    }
}
