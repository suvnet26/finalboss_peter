public interface IRoom
{

    public int ChangeRatePerNight(int roomNumber, decimal ratePerNight);

    public List<Room> ListAllRooms();

    public List<Room> ListAllAvailableRooms();
}