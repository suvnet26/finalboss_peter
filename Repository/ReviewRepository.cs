using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

namespace finalboss;

public class ReviewRepository : IReview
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

    public string ReadReview(int bookingId)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            SELECT Review.Message FROM Review
            WHERE BookingId = @bookingId
        """;
        return db.QuerySingle<string>(sql, new { bookingId });
    }

    public int RemoveReview(int bookingId)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            DELETE FROM Review
            WHERE BookingId = @bookingId
        """;
        return db.Execute(sql, new { bookingId });
    }
}