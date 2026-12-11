
public class Booking
{
    public int Id { get; set; }

    public string? Status { get; set; }

    public decimal Cost { get; set; }

    public DateTime BookingDate { get; set; }

    public Booking(int id, string status, decimal cost, DateTime bookingDate)
    {
        Id = id;
        Status = status;
        Cost = cost;
        BookingDate = bookingDate;
    }
}