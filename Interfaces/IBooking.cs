namespace finalboss;

public interface IBooking 
{
    public int CreateBooking(Booking booking, RoomReservation reservation);

    public List<Booking> GetBookings(string email);
}