namespace finalboss;

public interface IReview
{
    public string ReadReview(int bookingId);

    public int RemoveReview(int bookingId); 
}