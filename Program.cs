using System.Runtime.InteropServices;
using MailKit.Net.Imap;

namespace finalboss;

class Program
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

    GuestRepository guestRepository = new GuestRepository(connectionString);
    public static void Main()
    {
        while (true)
        {
            Console.Clear();
            MenuUI.DisplayMenu();
            System.Console.Write("Val: ");
            string? input = Console.ReadLine();

            switch (input)
            {

                case "1":

                    break;

                case "2":
                    break;

                case "3": // Add new guest
                    GuestRepository addingAGuest = new GuestRepository(connectionString);
                    Console.Write("Email: ");
                    string? addEmail = Console.ReadLine();
                    if (addingAGuest.CheckIfEmailExists(addEmail))
                    {
                        Console.WriteLine("A Guest with this email already exists!");
                        MenuUI.PressKeyDelay();
                        break;
                    }
                    Console.Write("First name: ");
                    string? addFirstName = Console.ReadLine();
                    Console.Write("Last name: ");
                    string? addLastName = Console.ReadLine();
                    Console.Write("Mobile number: ");
                    string? addMobileNumber = Console.ReadLine();
                    addingAGuest.AddGuest(addFirstName, addLastName, addMobileNumber, addEmail);
                    Console.WriteLine("Guest added!");
                    MenuUI.PressKeyDelay();
                    break;

                case "4": // Remove guest
                    Console.Write("Search by email: ");
                    string? guestToRemoveEmail = Console.ReadLine();
                    GuestRepository guestToRemoveRep = new GuestRepository(connectionString);
                    Guest? guestToRemove = guestToRemoveRep.GetGuest(guestToRemoveEmail);
                    if (guestToRemove is null)
                    {
                        Console.WriteLine("Guest not found.");
                        MenuUI.PressKeyDelay();
                    }
                    else
                    {
                        guestToRemoveRep.RemoveGuest(guestToRemoveEmail);
                        Console.WriteLine($"{guestToRemoveEmail} has been deleted.");
                    }
                    MenuUI.PressKeyDelay();
                    break;

                case "5": // Search guest by email
                    Console.Write("Search by email: ");
                    string? guestEmail = Console.ReadLine();
                    GuestRepository guestrep = new GuestRepository(connectionString);
                    Guest? guest = guestrep.GetGuest(guestEmail);
                    if (guest is null)
                    {
                        Console.WriteLine("Guest not found.");
                        MenuUI.PressKeyDelay();
                    }
                    else
                    {
                        Console.WriteLine($"Name: {guest.FName} {guest.LName}");
                        Console.WriteLine($"Mobile: {guest.MobileNumber}");
                        Console.WriteLine($"Email: {guest.Email}");
                    }
                    MenuUI.PressKeyDelay();
                    break;

                case "6": // Show all rooms
                    RoomRepository showRooms = new RoomRepository(connectionString);
                    List<Room> rooms = showRooms.ListAllRooms();
                    if (rooms.Count == 0)
                    {
                        Console.WriteLine("No rooms found.");
                    }
                    else
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine($"Room {room.RoomNumber}: {room.Type}, capacity {room.Capacity}, rate {room.RatePerNight}");
                        }
                    }
                    MenuUI.PressKeyDelay();
                    break;

                case "7": // Show all available rooms
                    RoomRepository showAvailableRooms = new RoomRepository(connectionString);
                    List<Room> availableRooms = showAvailableRooms.ListAllAvailableRooms();
                    if (availableRooms.Count == 0)
                    {
                        Console.WriteLine("No rooms found.");
                        MenuUI.PressKeyDelay();
                    }
                    else
                    {
                        foreach (Room room in availableRooms)
                        {
                            Console.WriteLine($"Room {room.RoomNumber}: {room.Type}, capacity {room.Capacity}, rate {room.RatePerNight}");
                        }
                    }
                    MenuUI.PressKeyDelay();
                    break;

                case "8": // Enter room change sub menu
                    bool exitRoomMenu = false;
                    while (!exitRoomMenu)
                    {
                        Console.Clear();
                        MenuUI.DisplayChangeRoomsMenu();
                        System.Console.Write("Val: ");
                        string? roomMenuInput = Console.ReadLine();
                        switch (roomMenuInput)
                        {

                            case "1": // Change room number
                                RoomRepository getRoomRepo = new RoomRepository(connectionString);
                                Console.Write("Which room would you like to change the number for?: ");
                                int oldRoomNumberInput = int.Parse(Console.ReadLine());
                                Room? roomToCheck = getRoomRepo.GetRoom(oldRoomNumberInput);
                                if (roomToCheck is null)
                                {
                                    Console.WriteLine("No such room exists.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }
                                else
                                {
                                    Console.Write("Enter new room number: ");
                                    int newRoomNumber = int.Parse(Console.ReadLine());
                                    getRoomRepo.ChangeRoomNumber(oldRoomNumberInput, newRoomNumber);
                                    Console.WriteLine("Room number changed!");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                            case "2": // Change room type
                                RoomRepository getRoomRepo2 = new RoomRepository(connectionString);
                                Console.Write("Which room would you like to change the type for?: ");
                                int oldTypeRoomInput = int.Parse(Console.ReadLine());
                                Room? roomTypeToCheck = getRoomRepo2.GetRoom(oldTypeRoomInput);
                                if (roomTypeToCheck is null)
                                {
                                    Console.WriteLine("No such room exists.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }
                                else
                                {
                                    Console.Write("Enter new room type: ");
                                    string? newRoomType = Console.ReadLine();
                                    getRoomRepo2.ChangeRoomType(oldTypeRoomInput, newRoomType);
                                    Console.WriteLine("Room type changed!");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                            case "3": // Change room capacity
                                RoomRepository getRoomCapRepo = new RoomRepository(connectionString);
                                Console.Write("Which room type would you like to change the capacity for?");
                                string? roomType = Console.ReadLine();
                                Console.Write("Enter new capacity: ");
                                int newCap = int.Parse(Console.ReadLine());
                                getRoomCapRepo.ChangeRoomCapacity(roomType, newCap);
                                Console.WriteLine("Capacity updated!");
                                MenuUI.PressKeyDelay();
                                break;

                            case "4": // Change room rate
                                RoomRepository changeRoomRateRepo = new RoomRepository(connectionString);
                                Console.Write("Which room type would you like to change the nightly rate for?: ");
                                string? newRateTypeInput = Console.ReadLine();
                                Console.Write("Enter new rate: ");
                                decimal newRate = decimal.Parse(Console.ReadLine());
                                changeRoomRateRepo.ChangeRoomRatePerNight(newRateTypeInput, newRate);
                                Console.WriteLine("Rate updated!");
                                MenuUI.PressKeyDelay();
                                break;

                            case "5":
                                exitRoomMenu = true;
                                break;
                        }
                    }
                    break;

                case "9":
                    bool exitBookingMenu = false;
                    while (!exitBookingMenu)
                    {
                        Console.Clear();
                        MenuUI.DisplayChangeBookingMenu();
                        System.Console.Write("Val: ");
                        string? bookingMenuInput = Console.ReadLine();
                        switch (bookingMenuInput)
                        {
                            case "1": // Add Reservation to Booking
                                break;
                            case "2": // Add Guest to Reservation
                                break;
                            case "3": // Remove Guest from Reservation
                                break;
                            case "4": // Remove Reservation from Booking
                                break;
                            case "5": // Add Service to Booking
                                break;
                            case "6": // Remove Service from Booking
                                break;
                            case "7": // Remove Booking
                                break;
                            case "8": // Exit Booking Menu
                                exitBookingMenu = true;
                                break;
                        }
                    }
                    break;

                case "10": // List all available services
                    ServiceRepository listingServices = new ServiceRepository(connectionString);
                    List<Service> availableServices = listingServices.ListServices();
                    if (availableServices.Count == 0)
                    {
                        Console.WriteLine("No services found.");
                        MenuUI.PressKeyDelay();
                    }
                    else
                    {
                        foreach (Service service in availableServices)
                        {
                            Console.WriteLine($"{service.Name}: {service.Price}");
                        }
                    }
                    MenuUI.PressKeyDelay();
                    break;

                case "11": // Create new review
                    Console.Write("Enter booking ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int bookingIdToCheck))
                    {
                        Console.WriteLine("Invalid booking ID.");
                        MenuUI.PressKeyDelay();
                        break;
                    }

                    ReviewRepository reviewRepository = new ReviewRepository(connectionString);
                    string? review = reviewRepository.ReadReview(bookingIdToCheck);
                    if (review == null)
                    {
                        Console.WriteLine("Rate the booking from 1-5: ");
                        int rating = int.Parse(Console.ReadLine());
                        Console.WriteLine("Review Message:");
                        string? reviewMessage = Console.ReadLine();
                        reviewRepository.AddReview(bookingIdToCheck, rating, reviewMessage);
                        Console.WriteLine("Review added!");
                        MenuUI.PressKeyDelay();
                    }
                    else
                    {
                        Console.WriteLine("A review already exists for this booking!");
                        MenuUI.PressKeyDelay();
                        break;
                    }
                    break;

                case "12": // List all reviews
                    ReviewRepository listReviews = new ReviewRepository(connectionString);
                    List<Review> reviews = listReviews.GetReviews();
                    foreach (Review rev in reviews)
                    {
                        Console.WriteLine($"Booking: {rev.BookingId} - Rating: {rev.Rating}");
                    }
                    MenuUI.PressKeyDelay();
                    break;

                case "13": // Read specific review from booking id
                    Console.Write("Type in the Booking Id of the review you want to read: ");
                    string inputBooking = Console.ReadLine();
                    ReviewRepository readReview = new ReviewRepository(connectionString);
                    Console.WriteLine(readReview.ReadReview(int.Parse(inputBooking)));
                    MenuUI.PressKeyDelay();
                    break;

                case "14": // Remove review
                    Console.Write("Remove review by Booking Id: ");
                    string reviewToRemove = Console.ReadLine();
                    ReviewRepository removeReview = new ReviewRepository(connectionString);
                    removeReview.RemoveReview(int.Parse(reviewToRemove));
                    Console.WriteLine("Review removed!");
                    MenuUI.PressKeyDelay();
                    break;
            }
        }
    }
}