public class Review
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int Rating { get; set; }

    public string? Message { get; set; }

    public DateTime ReviewDate { get; set; }


    public Review() { }

    public Review(int id, int bookingId, int rating, string message)
    {
        Id = id;
        BookingId = bookingId;
        Rating = rating;
        Message = message;
        ReviewDate = DateTime.Now;
    }
}