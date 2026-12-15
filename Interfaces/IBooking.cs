using System.ComponentModel;

namespace finalboss;

public interface IBooking
{
    public int CreateBooking(Booking booking, RoomReservation reservation);

    public int CancelBooking(Booking booking);

    public int AddReservationToBooking(Booking booking, RoomReservation reservation);

    public int RemoveReservationFromBooking(Booking booking, RoomReservation reservation);

    public int AddGuestToReservation(Guest guest, RoomReservation reservation);

    public int RemoveGuestFromReservation(Guest guest, RoomReservation reservation);

    public int AddServiceToBooking(int bookingId, int serviceId);

    public int RemoveServiceFromBooking(int bookingId, int serviceId);

    public List<Booking> GetBookings(string email);
}