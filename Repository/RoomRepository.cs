using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

namespace finalboss;


public class RoomRepository : IRoom
{
    public string ConnectionString { get; set; }
    public RoomRepository(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public int AddRoom(int roomNumber, string type, int capacity, decimal ratePerNight)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);

        const string existsSql = """
        SELECT EXISTS (
            SELECT 1
            FROM Room
            WHERE RoomNumber = @roomNumber
        )
        """;

        if (db.ExecuteScalar<bool>(existsSql, new { roomNumber }))
            return 0;

        const string sql = """
            INSERT INTO Room (RoomNumber, Type, Capacity, RatePerNight)
            VALUES (@roomNumber, @type, @capacity, @ratePerNight)
        """;
        return db.Execute(sql, new { roomNumber, type, capacity, ratePerNight });
    }

    public int RemoveRoom(int roomNumber)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            DELETE FROM Room
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber });
    }

    public int ChangeRoomType(int roomNumber, string newRoomType)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            UPDATE Room
            SET Type = @newRoomType
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber, newRoomType });
    }

    public int ChangeRoomNumber(int roomNumber, int newRoomNumber)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            UPDATE Room
            SET RoomNumber = @newRoomNumber
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber, newRoomNumber });
    }

    public int ChangeRoomCapacity(string type, int newCapacity)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            UPDATE Room
            SET Capacity = @newCapacity
            WHERE Type = @type
        """;
        return db.Execute(sql, new { type, newCapacity });
    }

    public int ChangeRoomRatePerNight(string type, decimal newRatePerNight)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            UPDATE Room
            SET RatePerNight = @newRatePerNight
            WHERE Type = @type
        """;
        return db.Execute(sql, new { type, newRatePerNight });
    }

    public Room? GetRoom(int roomNumber)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT Id, RoomNumber, Type, Capacity, RatePerNight FROM Room
            WHERE RoomNumber = @roomNumber
        """;
        return db.QuerySingleOrDefault<Room>(sql, new { roomNumber });
    }

    public List<Room> ListAllRooms()
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT * FROM Room
        """;
        return db.Query<Room>(sql).ToList();
    }

    public List<Room> ListAllAvailableRooms()
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT r.Id, r.RoomNumber, r.Type, r.Capacity, r.RatePerNight FROM Room r
            WHERE NOT EXISTS (
            SELECT 1
            FROM RoomReservation rr
            WHERE rr.RoomId = r.Id
                AND rr.ActualCheckIn IS NOT NULL
                AND rr.ActualCheckOut IS NULL
            );
        """;
        return db.Query<Room>(sql).ToList();
    }
}