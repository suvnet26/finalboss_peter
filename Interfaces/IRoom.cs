public interface IRoom
{
    public int CreateRoom(int roomNumber, string roomType, int capacity, decimal ratePerNight);

    public int ChangeRoomNumber(int roomNumber, int newRoomNumber);

    public int ChangeRatePerNight(int roomNumber, decimal ratePerNight);

    public int RemoveRoom(int roomNumber);

    public List<Room> ListAllRooms();
}