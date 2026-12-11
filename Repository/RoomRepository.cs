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

    public int CreateRoom(int roomNumber, string roomType, int capacity, decimal ratePerNight)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            INSERT INTO Room (RoomNumber, RoomType, Capacity, RatePerNight)
            VALUES (@roomNumber, @roomType, @capacity, @ratePerNight)
        """;
        return db.Execute(sql, new { roomNumber, roomType, capacity, ratePerNight });
    }

    public int ChangeRoomNumber(int roomNumber, int newRoomNumber)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            UPDATE Room
            RoomNumber = @newRoomNumber
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber, newRoomNumber });
    }

    public int ChangeRatePerNight(int roomNumber, decimal newRatePerNight)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            UPDATE Room
            RatePerNight = @newRatePerNight
            WHERE RoomNumber = @roomNumber
        """;
        return db.Execute(sql, new { roomNumber, newRatePerNight });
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

    public List<Room> ListAllRooms()
    {
        return new List<Room>();
    }
}