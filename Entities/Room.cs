public class Room
{
    public int Id { get; set; }

    public int RoomNumber { get; set; }

    public string Type { get; set; }

    public int Capacity { get; set; }

    public decimal RatePerNight { get; set; }

    public Room(int id, int roomNumber, string type, int capacity, decimal ratePerNight)
    {
        Id = id;
        RoomNumber = roomNumber;
        Type = type;
        Capacity = capacity;
        RatePerNight = ratePerNight;
    }
}