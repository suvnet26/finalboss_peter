
namespace finalboss;

public interface IBooking
{

    public int CheckInReservation(string email);

    public int CheckOutReservation(string email);

    public int CreateBooking(Booking booking, RoomReservation reservation);

    public int CancelBooking(int bookingId);

    public int AddReservationToBooking(Booking booking, RoomReservation reservation);

    public int RemoveReservationFromBooking(Booking booking, RoomReservation reservation);

    public int AddServiceToBooking(int bookingId, int serviceId);

    public int RemoveServiceFromBooking(int bookingId, int serviceId);

    public List<Booking> GetBookings(string email);

    public List<Booking> GetAllBookings();

    public List<RoomReservation> GetRoomReservations(string email);

    public List<Service> GetServicesFromBooking(int bookingId);
}