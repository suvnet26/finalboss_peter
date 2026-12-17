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

    public int CheckInReservation(string email)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);

        const string sql = """
        UPDATE RoomReservation rr
        JOIN Guest g ON g.Id = rr.GuestId
        JOIN Booking b ON b.Id = rr.BookingId
        SET rr.ActualCheckIn = CURRENT_DATE
        WHERE g.Email = @email
          AND b.Status <> 'Cancelled'
          AND rr.ActualCheckIn IS NULL
          AND rr.ActualCheckOut IS NULL
        """;

        return db.Execute(sql, new { email });
    }

    public int CheckOutReservation(string email)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);

        db.Open();
        using var transaction = db.BeginTransaction();

        const string checkOutSql = """
            UPDATE RoomReservation rr
            JOIN Guest g ON g.Id = rr.GuestId
            SET rr.ActualCheckOut = CURRENT_DATE
            WHERE g.Email = @email
              AND rr.ActualCheckIn IS NOT NULL
              AND rr.ActualCheckOut IS NULL
            """;

        int reservationsCheckedOut = db.Execute(checkOutSql, new { email }, transaction);

        if (reservationsCheckedOut == 0)
        {
            transaction.Commit();
            return 0;
        }

        const string completeBookingsSql = """
            UPDATE Booking b
            SET Status = 'Completed'
            WHERE b.Status <> 'Cancelled'
              AND EXISTS (
                  SELECT 1
                  FROM RoomReservation rr
                  JOIN Guest g ON g.Id = rr.GuestId
                  WHERE rr.BookingId = b.Id
                    AND g.Email = @email
              )
              AND NOT EXISTS (
                  SELECT 1
                  FROM RoomReservation remaining
                  WHERE remaining.BookingId = b.Id
                    AND remaining.ActualCheckOut IS NULL
              )
            """;

        db.Execute(completeBookingsSql, new { email }, transaction);
        transaction.Commit();
        return reservationsCheckedOut;
    }

    public int CreateBooking(Booking booking, RoomReservation roomReservation)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        db.Open();

        using var transaction = db.BeginTransaction();

        const string insertBookingSql = """
            INSERT INTO Booking (Status, Cost, BookingDate)
            VALUES (@Status, @Cost, @BookingDate)
        """;

        db.Execute(insertBookingSql, booking, transaction);

        int bookingId = db.ExecuteScalar<int>("SELECT LAST_INSERT_ID();", transaction: transaction);

        roomReservation.BookingId = bookingId;

        const string insertReservationSql = """
            INSERT INTO RoomReservation (GuestId, RoomId, BookingId, CheckInDate, CheckOutDate)
            VALUES (@GuestId, @RoomId, @BookingId, @CheckInDate, @CheckOutDate)
        """;

        db.Execute(insertReservationSql, new
        {
            roomReservation.GuestId,
            roomReservation.RoomId,
            roomReservation.BookingId,
            CheckInDate = roomReservation.CheckinDate,
            roomReservation.CheckOutDate
        }, transaction);

        transaction.Commit();
        return bookingId;
    }

    public int CancelBooking(int bookingId)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);

        const string sql = """
            UPDATE Booking
            SET Status = 'Cancelled'
            WHERE Id = @bookingId
                AND Status <> 'Cancelled'
        """;

        return db.Execute(sql, new { bookingId });
    }

    public int AddReservationToBooking(Booking booking, RoomReservation reservation)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);

        db.Open();
        using var transaction = db.BeginTransaction();

        string? bookingStatus = db.QuerySingleOrDefault<string>(
            "SELECT Status FROM Booking WHERE Id = @bookingId FOR UPDATE",
            new { bookingId = booking.Id },
            transaction);

        if (bookingStatus is null || bookingStatus.Equals("Cancelled", StringComparison.CurrentCultureIgnoreCase))
        {
            Console.WriteLine("Booking not found or cancelled.");
            return 0;
        }

        const string roomCostSql = """
            SELECT RatePerNight * DATEDIFF(@CheckOutDate, @CheckInDate) FROM Room
            WHERE Id = @RoomId
        """;

        decimal? reservationCost = db.QuerySingleOrDefault<decimal?>(
            roomCostSql,
            new
            {
                reservation.RoomId,
                CheckInDate = reservation.CheckinDate,
                reservation.CheckOutDate
            },
            transaction);


        reservation.BookingId = booking.Id;

        const string insertReservationSql = """
            INSERT INTO RoomReservation (GuestId, RoomId, BookingId, CheckInDate, CheckOutDate)
            VALUES (@GuestId, @RoomId, @BookingId, @CheckInDate, @CheckOutDate)
        """;

        int rowsInserted = db.Execute(
            insertReservationSql, new
            {
                reservation.GuestId,
                reservation.RoomId,
                reservation.BookingId,
                CheckInDate = reservation.CheckinDate,
                reservation.CheckOutDate
            },
            transaction);

        const string updateBookingCostSql = """
            UPDATE Booking
            SET Cost = Cost + @reservationCost
            WHERE Id = @bookingId
        """;

        db.Execute(
            updateBookingCostSql,
            new { reservationCost, bookingId = booking.Id },
            transaction);

        transaction.Commit();
        return rowsInserted;
    }

    public int RemoveReservationFromBooking(Booking booking, RoomReservation reservation)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        db.Open();

        using var transaction = db.BeginTransaction();

        const string reservationCostSql = """
            SELECT r.RatePerNight * DATEDIFF(rr.CheckOutDate, rr.CheckInDate) FROM RoomReservation rr
            JOIN Room r ON r.Id = rr.RoomId
            WHERE rr.Id = @reservationId
              AND rr.BookingId = @bookingId
            FOR UPDATE
        """;

        decimal? reservationCost = db.QuerySingleOrDefault<decimal?>(
            reservationCostSql,
            new { reservationId = reservation.Id, bookingId = booking.Id },
            transaction);

        if (reservationCost is null)
            return 0;

        const string deleteReservationSql = """
            DELETE FROM RoomReservation
            WHERE Id = @reservationId
              AND BookingId = @bookingId
        """;

        int rowsDeleted = db.Execute(
            deleteReservationSql,
            new { reservationId = reservation.Id, bookingId = booking.Id },
            transaction);

        if (rowsDeleted == 0)
            return 0;

        const string updateBookingCostSql = """
            UPDATE Booking
            SET Cost = Cost - @reservationCost
            WHERE Id = @bookingId
        """;

        db.Execute(updateBookingCostSql, new { reservationCost, bookingId = booking.Id }, transaction);

        transaction.Commit();
        return rowsDeleted;
    }

    public int AddServiceToBooking(int bookingId, int serviceId)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        db.Open();

        using var transaction = db.BeginTransaction();

        const string insertSql = """
            INSERT INTO BookingService (BookingId, ServiceId)
            VALUES (@bookingId, @serviceId)
        """;

        int rowsInserted = db.Execute(insertSql, new { bookingId, serviceId }, transaction);

        const string updateCostSql = """
            UPDATE Booking
            SET Cost = Cost + (SELECT Price FROM Service WHERE Id = @serviceId)
            WHERE Id = @bookingId
        """;

        db.Execute(updateCostSql, new { bookingId, serviceId }, transaction);

        transaction.Commit();
        return rowsInserted;
    }

    public int RemoveServiceFromBooking(int bookingId, int serviceId)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        db.Open();

        using var transaction = db.BeginTransaction();

        const string removeSql = """
            DELETE FROM BookingService
            WHERE BookingId = @bookingId
                AND ServiceId = @serviceId
            LIMIT 1
        """;

        int rowsRemoved = db.Execute(removeSql, new { bookingId, serviceId }, transaction);

        if (rowsRemoved == 0)
        {
            transaction.Commit();
            return 0;
        }

        const string updateCostSql = """
            UPDATE Booking
            SET Cost = Cost - (SELECT Price FROM Service WHERE Id = @serviceId)
            WHERE Id = @bookingId
        """;

        db.Execute(updateCostSql, new { bookingId, serviceId }, transaction);

        transaction.Commit();
        return rowsRemoved;
    }

    public List<Booking> GetBookings(string email)
    {

        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT DISTINCT b.Id, b.Status, b.Cost, b.BookingDate FROM Booking b
            JOIN RoomReservation rr ON rr.BookingId = b.Id
            JOIN Guest g ON g.Id = rr.GuestId
            WHERE g.email = @email
        """;
        return db.Query<Booking>(sql, new { email }).ToList();
    }

    public List<Service> GetServicesFromBooking(int bookingId)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT s.Id, s.Name, s.Price FROM BookingService bs
            JOIN Service s ON s.Id = bs.ServiceId
            WHERE bs.BookingId = @bookingId
        """;
        return db.Query<Service>(sql, new { bookingId }).ToList();
    }

    public List<RoomReservation> GetRoomReservations(string email)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT
                rr.Id,
                rr.GuestId,
                rr.RoomId,
                rr.BookingId,
                rr.CheckInDate AS CheckinDate,
                rr.CheckOutDate,
                rr.ActualCheckIn,
                rr.ActualCheckOut,
                CONCAT(g.FName, ' ', g.LName) AS GuestName,
                r.RoomNumber
            FROM RoomReservation rr
            JOIN Guest g ON g.Id = rr.GuestId
            JOIN Room r ON r.Id = rr.RoomId
            WHERE g.Email = @email
            """;

        return db.Query<RoomReservation>(sql, new { email }).ToList();
    }

    public List<Booking> GetAllBookings()
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT Id, Status, Cost, BookingDate
            FROM Booking
            ORDER BY Id
        """;
        return db.Query<Booking>(sql).ToList();
    }
}