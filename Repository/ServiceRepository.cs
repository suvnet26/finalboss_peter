using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

namespace finalboss;


public class ServiceRepository : IService
{
    public string ConnectionString { get; set; }
    public ServiceRepository(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public List<Service> ListServices()
    {
        using IDbConnection db = new MySqlConnection(ConnectionString);
        const string sql = """
            SELECT * FROM Service
        """;
        return db.Query<Service>(sql).ToList();
    }
}