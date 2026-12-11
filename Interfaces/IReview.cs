namespace finalboss;

public interface IReview
{
    public int AddReview(int booking, int rating, string message);

    public List<Review> GetReviews();

    public string? ReadReview(int bookingId);

    public int RemoveReview(int bookingId);
}