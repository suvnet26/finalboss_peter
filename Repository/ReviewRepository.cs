using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

namespace finalboss;

public class ReviewRepository : IReview
{
    public string ConnectionString { get; set; }
    public ReviewRepository(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public int AddReview(int booking, int rating, string message)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            INSERT INTO Review (BookingId, Rating, Message, ReviewDate)
            VALUES (@bookingId, @rating, @message, @reviewDate)
        """;
        return db.Execute(sql, new { bookingId = booking, rating, message, reviewDate = DateTime.Today });
    }

    public List<Review> GetReviews()
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT * FROM Review
        """;
        return db.Query<Review>(sql).ToList();
    }

    public string? ReadReview(int bookingId)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT Message FROM Review
            WHERE BookingId = @bookingId
        """;
        return db.QuerySingleOrDefault<string>(sql, new { bookingId });
    }

    public int RemoveReview(int bookingId)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            DELETE FROM Review
            WHERE BookingId = @bookingId
        """;
        return db.Execute(sql, new { bookingId });
    }
}