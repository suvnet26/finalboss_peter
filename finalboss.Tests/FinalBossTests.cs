namespace finalboss;

using MySql.Data.MySqlClient;

public class FinalBossTests
{

    static string preConnectionString = File.ReadAllText("C:\\Users\\d34th\\SUVNET\\PROJEKT\\finalboss_peter\\tokens_test.txt");
    static string[] connectionItems = preConnectionString.Split(';');

    static string connectionString = $"""
        Server={connectionItems[0]};
        Port={connectionItems[1]};
        Database={connectionItems[2]};
        User={connectionItems[3]};
        Password={connectionItems[4]};
    """;

    [Fact]
    public void AddGuest_WhenEmailExists()
    {
        GuestRepository repository = new GuestRepository(connectionString);
        string email = "rebel.scum@empire.com";

        try
        {
            Assert.Equal(1, repository.AddGuest("Luke", "SkyWalker", "1234", email));
            Assert.Equal(0, repository.AddGuest("Darth", "Vader", "1234", email));

            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            using MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Guest WHERE Email = @email";
            command.Parameters.AddWithValue("@email", email);

            Assert.Equal(1L, Convert.ToInt64(command.ExecuteScalar()));
        }
        finally
        {
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            using MySqlCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Guest WHERE Email = @email";
            command.Parameters.AddWithValue("@email", email);
            command.ExecuteNonQuery();
        }
    }

    [Fact]
    public void AddRoom_WhenNumberExists()
    {
        RoomRepository roomRepository = new RoomRepository(connectionString);
        int roomNumber = 999;

        try
        {
            Assert.Equal(1, roomRepository.AddRoom(roomNumber, "Double", 2, 9001));
            Assert.Equal(0, roomRepository.AddRoom(roomNumber, "Double", 2, 9001));

            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();

            using MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Room WHERE RoomNUmber = @roomNumber";
            command.Parameters.AddWithValue("@roomNumber", roomNumber);

            Assert.Equal(1L, Convert.ToInt64(command.ExecuteScalar()));
        }
        finally
        {
            using MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            using MySqlCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Room WHERE RoomNumber = @roomNumber";
            command.Parameters.AddWithValue("@roomNumber", roomNumber);
            command.ExecuteNonQuery();
        }
    }
}