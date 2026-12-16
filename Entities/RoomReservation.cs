public class RoomReservation
{
    public int Id { get; set; }

    public int GuestId { get; set; }

    public int RoomId { get; set; }

    public int BookingId { get; set; }

    public DateTime CheckinDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    public DateTime? ActualCheckIn { get; set; }

    public DateTime? ActualCheckOut { get; set; }

    public string GuestName { get; set; } = string.Empty;

    public int RoomNumber { get; set; }

    public RoomReservation(int id, int guestId, int roomId, int bookingId, DateTime checkInDate, DateTime checkOutDate)
    {
        Id = id;
        GuestId = guestId;
        RoomId = roomId;
        BookingId = bookingId;
        CheckinDate = checkInDate;
        CheckOutDate = checkOutDate;
    }
}