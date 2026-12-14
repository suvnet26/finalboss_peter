using System.Runtime.InteropServices;
using MailKit.Net.Imap;

namespace finalboss;

class Program
{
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
                    GuestRepository addingAGuest = new GuestRepository();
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

                case "2":
                    Console.Write("Search by email: ");
                    string? guestToRemoveEmail = Console.ReadLine();
                    GuestRepository guestToRemoveRep = new GuestRepository();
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

                case "3":
                    Console.Write("Search by email: ");
                    string? guestEmail = Console.ReadLine();
                    GuestRepository guestrep = new GuestRepository();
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

                case "4":
                    RoomRepository showRooms = new RoomRepository();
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

                case "5":
                    RoomRepository showAvailableRooms = new RoomRepository();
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

                case "6":
                    bool exitRoomMenu = false;
                    while (!exitRoomMenu)
                    {
                        Console.Clear();
                        MenuUI.DisplayChangeRoomsMenu();
                        System.Console.Write("Val: ");
                        string? roomMenuInput = Console.ReadLine();
                        switch (roomMenuInput)
                        {

                            case "1":
                                RoomRepository getRoomRepo = new RoomRepository();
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

                            case "2":
                                RoomRepository getRoomRepo2 = new RoomRepository();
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

                            case "3":
                                RoomRepository getRoomCapRepo = new RoomRepository();
                                Console.Write("Which room type would you like to change the capacity for?");
                                string? roomType = Console.ReadLine();
                                Console.Write("Enter new capacity: ");
                                int newCap = int.Parse(Console.ReadLine());
                                getRoomCapRepo.ChangeRoomCapacity(roomType, newCap);
                                Console.WriteLine("Capacity updated!");
                                MenuUI.PressKeyDelay();
                                break;

                            case "4":
                                RoomRepository changeRoomRateRepo = new RoomRepository();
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
                    ServiceRepository listingServices = new ServiceRepository();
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

                case "10": // Create new review
                    Console.Write("Enter booking ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int bookingIdToCheck))
                    {
                        Console.WriteLine("Invalid booking ID.");
                        MenuUI.PressKeyDelay();
                        break;
                    }

                    ReviewRepository reviewRepository = new ReviewRepository();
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

                case "11": // List all reviews
                    ReviewRepository listReviews = new ReviewRepository();
                    List<Review> reviews = listReviews.GetReviews();
                    foreach (Review rev in reviews)
                    {
                        Console.WriteLine($"Booking: {rev.BookingId} - Rating: {rev.Rating}");
                    }
                    MenuUI.PressKeyDelay();
                    break;

                case "12": // Read specific review from booking id
                    Console.Write("Type in the Booking Id of the review you want to read: ");
                    string inputBooking = Console.ReadLine();
                    ReviewRepository readReview = new ReviewRepository();
                    Console.WriteLine(readReview.ReadReview(int.Parse(inputBooking)));
                    MenuUI.PressKeyDelay();
                    break;

                case "13": // Remove review
                    Console.Write("Remove review by Booking Id: ");
                    string reviewToRemove = Console.ReadLine();
                    ReviewRepository removeReview = new ReviewRepository();
                    removeReview.RemoveReview(int.Parse(reviewToRemove));
                    Console.WriteLine("Review removed!");
                    MenuUI.PressKeyDelay();
                    break;
            }
        }
    }
}