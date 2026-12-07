public class BookingService
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int ServiceId { get; set; }

    public BookingService(int id, int bookingId, int serviceId)
    {
        Id = id;
        BookingId = bookingId;
        ServiceId = serviceId;
    }
}