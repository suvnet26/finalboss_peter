using finalboss;

using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

public class BookingRepository : IBooking
{

    static string preConnectionString = File.ReadAllText("tokens.txt");
    static string[] connectionItems = preConnectionString.Split(';');

    static string connectionString = $"""
        Server={connectionItems[0]};
        Port={connectionItems[1]};
        Database={connectionItems[2]};
        User={connectionItems[3]};
        Password={connectionItems[4]};
    """;

    public int CreateBooking(Booking booking, RoomReservation roomReservation)
    {
        return 1;
    }

    public List<Booking> GetBookings(string email)
    {

        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            SELECT DISTINCT Booking.Id, Booking.Status, Booking.Cost, Booking.BookingDate FROM Booking
            JOIN RoomReservation ON RoomReservation.BookingId = Booking.Id
            JOIN Guest ON Guest.Id = RoomReservation.GuestId
            WHERE Guest.email = @email
        """;
        return db.Query<Booking>(sql, new { email }).ToList();
    }
}
