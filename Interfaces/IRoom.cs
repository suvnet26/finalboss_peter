public interface IRoom
{


    public int AddRoom(int roomNumber, string type, int capacity, decimal ratePerNight);

    public int RemoveRoom(int roomNumber);

    public int ChangeRoomType(int roomNumber, string newRoomType);

    public int ChangeRoomNumber(int oldRoomNumber, int newRoomNumber);

    public int ChangeRoomCapacity(string type, int newCapacity);

    public int ChangeRoomRatePerNight(string type, decimal ratePerNight);

    public Room? GetRoom(int roomNumber);

    public List<Room> ListAllRooms();

    public List<Room> ListAllAvailableRooms();
}