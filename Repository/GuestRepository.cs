using MySql.Data.MySqlClient;
using Dapper;
using System.Data;
using System.Configuration;

namespace finalboss;


public class GuestRepository : IGuest
{
    public string ConnectionString { get; set; }
    public GuestRepository(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public int AddGuest(string fName, string lName, string mobileNumber, string email)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);

        const string existsSql = """
        SELECT EXISTS (
            SELECT 1
            FROM Guest
            WHERE Email = @email
        )
        """;

        if (db.ExecuteScalar<bool>(existsSql, new { email }))
            return 0;

        const string insertSql = """
            INSERT INTO Guest (FName, LName, MobileNumber, Email)
            VALUES (@fName, @lName, @mobileNumber, @email)
        """;
        return db.Execute(insertSql, new { fName, lName, mobileNumber, email });
    }

    public int ChangeName(string email, string fName, string lName)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            UPDATE Guest
            SET FName = @fName, LName = @lName
            WHERE Email = @email
        """;
        return db.Execute(sql, new { email, fName, lName });
    }

    public int ChangeMobileNumber(string email, string mobileNumber)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            UPDATE Guest
            SET MobileNumber = @mobileNumber
            WHERE Email = @email
        """;
        return db.Execute(sql, new { email, mobileNumber });
    }

    public int ChangeEmail(string email, string newEmail)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            UPDATE Guest
            SET Email = @newEmail
            WHERE Email = @email
        """;
        return db.Execute(sql, new { email, newEmail });
    }

    public int RemoveGuest(string email)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            DELETE FROM Guest
            WHERE Email = @email
        """;
        return db.Execute(sql, new { email });
    }

    public Guest? GetGuest(string email)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT Id, FName, LName, MobileNumber, Email
            FROM Guest
            WHERE Email = @email
        """;
        return db.QuerySingleOrDefault<Guest>(sql, new { email });
    }

    public bool CheckIfEmailExists(string email)
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM Guest
                WHERE Email = @email
            )
        """;
        return db.ExecuteScalar<bool>(sql, new { email });
    }
}