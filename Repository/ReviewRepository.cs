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

    public int AddReview(int booking, int rating, string message)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            INSERT INTO Review (BookingId, Rating, Message, ReviewDate)
            VALUES (@bookingId, @rating, @message, @reviewDate)
        """;
        return db.Execute(sql, new { bookingId = booking, rating, message, reviewDate = DateTime.Today });
    }

    public List<Review> GetReviews()
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            SELECT * FROM Review
        """;
        return db.Query<Review>(sql).ToList();
    }

    public string? ReadReview(int bookingId)
    {
        using IDbConnection db = new MySqlConnection(connectionString);
        string sql = """
            SELECT Message FROM Review
            WHERE BookingId = @bookingId
        """;
        return db.QuerySingleOrDefault<string>(sql, new { bookingId });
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