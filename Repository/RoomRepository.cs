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