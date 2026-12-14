public interface IRoom
{


    public int AddRoom(int roomNumber, string type, int capacity, decimal ratePerNight);

    public int RemoveRoom(int roomNumber);

    public int ChangeRoomType(int roomNumber, string newRoomType);

    public int ChangeRoomNumber(int oldRoomNumber, int newRoomNumber);

    public int ChangeRoomCapacity(int roomNumber, int newCapacity);

    public int ChangeRoomRatePerNight(int roomNumber, decimal ratePerNight);

    public Room? GetRoom(int roomNumber);

    public List<Room> ListAllRooms();

    public List<Room> ListAllAvailableRooms();
}