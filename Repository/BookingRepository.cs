using finalboss;

using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

public class BookingRepository : IBooking
{

    public string ConnectionString { get; set; }
    public BookingRepository(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public int CreateBooking(Booking booking, RoomReservation roomReservation)
    {
        return 1;
    }

    public List<Booking> GetBookings(string email)
    {

        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT DISTINCT Booking.Id, Booking.Status, Booking.Cost, Booking.BookingDate FROM Booking
            JOIN RoomReservation ON RoomReservation.BookingId = Booking.Id
            JOIN Guest ON Guest.Id = RoomReservation.GuestId
            WHERE Guest.email = @email
        """;
        return db.Query<Booking>(sql, new { email }).ToList();
    }
}
