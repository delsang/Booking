using RoomBooking;
using RoomBooking.Models;

namespace BookingTests;

public class BookRoom_Tests
{
    /// <summary>
    /// Ensures <see cref="RoomsAvailable"/> returns an empty hotel inventory if no rooms have been booked.
    /// </summary>
    [Fact]
    public void RoomsAvailable_ReturnsSevenSingleThreeDouble_WhenNoRoomsBooked()
    {
        var booking = new Booking();

        // Arrange
        var bookingDate = DateOnly.FromDateTime(DateTime.Now);
        
        // Act
        var result = booking.RoomsAvailable(bookingDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(7, result.Single);
        Assert.Equal(3, result.Double);
    }

    /// <summary>
    /// Happy path.
    /// Ensures <see cref="RoomsAvailable"/> returns the expected inventory if a room has been booked for a period of time.
    /// </summary>
    [Fact]
    public void RoomsAvailable_ReturnsExpectedInventory_IfNightsCanBeBooked()
    {
        var booking = new Booking();

        // Arrange
        var intendedCheckinDate = DateOnly.FromDateTime(DateTime.Now);
        var intendedCheckoutDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3));

        // Act
        booking.BookRoom(intendedCheckinDate, intendedCheckoutDate, RoomType.Double);

        // Assert
        Assert.Equal(2, booking.RoomsAvailable(intendedCheckinDate).Double);
        Assert.Equal(2, booking.RoomsAvailable(intendedCheckinDate.AddDays(1)).Double);
        Assert.Equal(2, booking.RoomsAvailable(intendedCheckinDate.AddDays(2)).Double);
    }

    /// <summary>
    /// Happy path.
    /// Ensures <see cref="RoomsAvailable"/> returns the expected inventory if multiple rooms 
    /// have been booked for a period of time.
    /// </summary>
    [Fact]
    public void RoomsAvailable_ReturnsExpectedInventory_AfterMultipleBookingsAreMade()
    {
        var booking = new Booking();

        // Arrange
        var intendedCheckinDate = DateOnly.FromDateTime(DateTime.Now);
        var intendedCheckoutDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3));

        // Act
        booking.BookRoom(intendedCheckinDate, intendedCheckoutDate, RoomType.Double);
        booking.BookRoom(intendedCheckinDate, intendedCheckoutDate, RoomType.Single);

        // Assert
        Assert.Equal(6, booking.RoomsAvailable(intendedCheckinDate).Single);
        Assert.Equal(6, booking.RoomsAvailable(intendedCheckinDate.AddDays(1)).Single);
        Assert.Equal(6, booking.RoomsAvailable(intendedCheckinDate.AddDays(2)).Single);

        Assert.Equal(2, booking.RoomsAvailable(intendedCheckinDate).Double);
        Assert.Equal(2, booking.RoomsAvailable(intendedCheckinDate.AddDays(1)).Double);
        Assert.Equal(2, booking.RoomsAvailable(intendedCheckinDate.AddDays(2)).Double);
    }

    /// <summary>
    /// Ensures <see cref="BookRoom"/> throws an exception if a night is fully booked, 
    /// and no rooms have been booked for the full period of time.
    /// </summary>
    [Fact]
    public void BookRoom_ThrowsExceptionAndDoesnotBookAnyDate_IfANightIsFullyBookedOut()
    {
        var booking = new Booking();

        // Arrange
        var fullBookedDate = DateOnly.FromDateTime(DateTime.Now.AddDays(2));
        booking.RoomInventoryByDate[fullBookedDate] = new RoomsInventory { Double = 0, Single = 0 };
        var intendedCheckinDate = DateOnly.FromDateTime(DateTime.Now);
        var intendedCheckoutDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3));

        // Act & Assert
        Assert.Throws<Exception>(() => booking.BookRoom(intendedCheckinDate, intendedCheckoutDate, RoomType.Double));
        Assert.Equal(7, booking.RoomsAvailable(intendedCheckinDate).Single);
        Assert.Equal(7, booking.RoomsAvailable(intendedCheckinDate.AddDays(1)).Single);
        Assert.Equal(0, booking.RoomsAvailable(intendedCheckinDate.AddDays(2)).Single);

        Assert.Equal(3, booking.RoomsAvailable(intendedCheckinDate).Double);
        Assert.Equal(3, booking.RoomsAvailable(intendedCheckinDate.AddDays(1)).Double);
        Assert.Equal(0, booking.RoomsAvailable(intendedCheckinDate.AddDays(2)).Double);
    }

    /// <summary>
    /// Ensures <see cref="BookRoom"/> throws an exception if the checking date is in the past. 
    /// </summary>
    [Fact]
    public void BookRoom_ThrowsException_IfCheckindateInThePast()
    {
        var booking = new Booking();

        // Arrange
        var intendedCheckinDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-3));
        var intendedCheckoutDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3));

        // Act & Assert
        Assert.Throws<Exception>(() => booking.BookRoom(intendedCheckinDate, intendedCheckoutDate, RoomType.Double));
    }

    /// <summary>
    /// Ensures <see cref="BookRoom"/> throws an exception if the checkin date is the same as the checkout date.
    /// </summary>
    [Fact]
    public void BookRoom_ThrowsException_IfCheckinAndCheckoutDatesAreTheSame()
    {
        var booking = new Booking();

        // Arrange
        var intendedCheckinDate = DateOnly.FromDateTime(DateTime.Now);
        var intendedCheckoutDate = DateOnly.FromDateTime(DateTime.Now);

        // Act & Assert
        Assert.Throws<Exception>(() => booking.BookRoom(intendedCheckinDate, intendedCheckoutDate, RoomType.Double));
    }

    /// <summary>
    /// Ensures <see cref="BookRoom"/> throws an exception if the checkout date is before the checkin date.
    /// </summary>
    [Fact]
    public void BookRoom_ThrowsException_IfCheckinAndCheckoutDatesAreReversed()
    {
        var booking = new Booking();

        // Arrange
        var intendedCheckinDate = DateOnly.FromDateTime(DateTime.Now);
        var intendedCheckoutDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3));

        // Act & Assert
        Assert.Throws<Exception>(() => booking.BookRoom(intendedCheckoutDate, intendedCheckinDate, RoomType.Double));
    }}
