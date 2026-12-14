using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

namespace finalboss;


public class RoomRepository : IRoom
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

    public int AddRoom(int roomNumber, string type, int capacity, decimal ratePerNight)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            INSERT INTO Room (RoomNumber, Type, Capacity, RatePerNight)
            VALUES (@roomNumber, @type, @capacity, @ratePerNight)
        """;
        return db.Execute(sql, new { roomNumber, type, capacity, ratePerNight });
    }

    public int RemoveRoom(int roomNumber)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            DELETE FROM Room
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber });
    }

    public int ChangeRoomType(int roomNumber, string newRoomType)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            UPDATE Room
            SET Type = @newRoomType
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber, newRoomType });
    }

    public int ChangeRoomNumber(int roomNumber, int newRoomNumber)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            UPDATE Room
            SET RoomNumber = @newRoomNumber
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber, newRoomNumber });
    }

    public int ChangeRoomCapacity(int roomNumber, int newCapacity)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            UPDATE Room
            SET Capacity = @newCapacity
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber, newCapacity });
    }

    public int ChangeRoomRatePerNight(int roomNumber, decimal newRatePerNight)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            UPDATE Room
            SET RatePerNight = @newRatePerNight
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber, newRatePerNight });
    }

    public Room? GetRoom(int roomNumber)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            SELECT Id, RoomNumber, Type, Capacity, RatePerNight FROM Room
            WHERE RoomNumber = @roomNumber
        """;
        return db.QuerySingleOrDefault<Room>(sql, new { roomNumber });
    }

    public List<Room> ListAllRooms()
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            SELECT * FROM Room
        """;
        return db.Query<Room>(sql).ToList();
    }

    public List<Room> ListAllAvailableRooms()
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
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