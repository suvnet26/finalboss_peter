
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
        BookingRepository bookingRepository = new BookingRepository(connectionString);
        GuestRepository guestRepository = new GuestRepository(connectionString);
        ReviewRepository reviewRepository = new ReviewRepository(connectionString);
        RoomRepository roomRepository = new RoomRepository(connectionString);
        ServiceRepository serviceRepository = new ServiceRepository(connectionString);

        while (true)
        {
            Console.Clear();
            MenuUI.DisplayMenu();
            System.Console.Write("Val: ");
            string? input = Console.ReadLine();

            switch (input)
            {

                case "1": // Checkin
                    {
                        Console.Write("Guest email: ");
                        string? checkInEmail = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(checkInEmail))
                        {
                            Console.WriteLine("Email is required.");
                            break;
                        }

                        Guest? checkInGuest = guestRepository.GetGuest(checkInEmail);
                        if (checkInGuest is null)
                        {
                            Console.WriteLine("Guest not found.");
                            break;
                        }

                        Console.Write("Room number: ");
                        if (!int.TryParse(Console.ReadLine(), out int roomNumber))
                        {
                            Console.WriteLine("Invalid room number.");
                            break;
                        }

                        Room? room = roomRepository.GetRoom(roomNumber);
                        if (room is null)
                        {
                            Console.WriteLine("Room not found.");
                            break;
                        }

                        Console.Write("Check-in date (yyyy-MM-dd): ");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime checkIn))
                        {
                            Console.WriteLine("Invalid check-in date.");
                            break;
                        }

                        Console.Write("Check-out date (yyyy-MM-dd): ");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime checkOut) ||
                            checkOut.Date <= checkIn.Date)
                        {
                            Console.WriteLine("Invalid check-out date.");
                            break;
                        }

                        int nights = (checkOut.Date - checkIn.Date).Days;
                        var booking = new Booking(0, "Confirmed", room.RatePerNight * nights, DateTime.Today);
                        var reservation = new RoomReservation(0, checkInGuest.Id, room.Id, 0, checkIn, checkOut);

                        int bookingId = bookingRepository.CreateBooking(booking, reservation);
                        Console.WriteLine($"Booking created with ID {bookingId}.");
                        MenuUI.PressKeyDelay();
                        break;
                    }

                case "2": // Checkout
                    Console.Write("Guest email: ");
                    string? email = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        Console.WriteLine("Email is required.");
                        MenuUI.PressKeyDelay();
                        break;
                    }

                    Guest? bookingGuest = guestRepository.GetGuest(email);
                    if (bookingGuest is null)
                    {
                        Console.WriteLine("Guest not found.");
                        MenuUI.PressKeyDelay();
                        break;
                    }
                    bookingRepository.CheckOutReservation(email);
                    MenuUI.PressKeyDelay();
                    break;

                case "3": // Add new guest
                    Console.Write("Email: ");
                    string? addEmail = Console.ReadLine();
                    if (guestRepository.CheckIfEmailExists(addEmail))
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
                    guestRepository.AddGuest(addFirstName, addLastName, addMobileNumber, addEmail);
                    Console.WriteLine("Guest added!");
                    MenuUI.PressKeyDelay();
                    break;

                case "4": // Remove guest
                    Console.Write("Search by email: ");
                    string? guestToRemoveEmail = Console.ReadLine();
                    Guest? guestToRemove = guestRepository.GetGuest(guestToRemoveEmail);
                    if (guestToRemove is null)
                    {
                        Console.WriteLine("Guest not found.");
                        MenuUI.PressKeyDelay();
                        break;
                    }
                    else
                    {
                        guestRepository.RemoveGuest(guestToRemoveEmail);
                        Console.WriteLine($"{guestToRemoveEmail} has been deleted.");
                        MenuUI.PressKeyDelay();
                        break;
                    }

                case "5": // Search guest by email
                    Console.Write("Search by email: ");
                    string? guestEmail = Console.ReadLine();
                    Guest? guest = guestRepository.GetGuest(guestEmail);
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
                    List<Room> rooms = roomRepository.ListAllRooms();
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
                    List<Room> availableRooms = roomRepository.ListAllAvailableRooms();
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
                                Console.Write("Which room would you like to change the number for?: ");
                                int oldRoomNumberInput = int.Parse(Console.ReadLine());
                                Room? roomToCheck = roomRepository.GetRoom(oldRoomNumberInput);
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
                                    roomRepository.ChangeRoomNumber(oldRoomNumberInput, newRoomNumber);
                                    Console.WriteLine("Room number changed!");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                            case "2": // Change room type
                                Console.Write("Which room would you like to change the type for?: ");
                                int oldTypeRoomInput = int.Parse(Console.ReadLine());
                                Room? roomTypeToCheck = roomRepository.GetRoom(oldTypeRoomInput);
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
                                    roomRepository.ChangeRoomType(oldTypeRoomInput, newRoomType);
                                    Console.WriteLine("Room type changed!");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                            case "3": // Change room capacity
                                Console.Write("Which room type would you like to change the capacity for?");
                                string? roomType = Console.ReadLine();
                                Console.Write("Enter new capacity: ");
                                int newCap = int.Parse(Console.ReadLine());
                                roomRepository.ChangeRoomCapacity(roomType, newCap);
                                Console.WriteLine("Capacity updated!");
                                MenuUI.PressKeyDelay();
                                break;

                            case "4": // Change room rate
                                Console.Write("Which room type would you like to change the nightly rate for?: ");
                                string? newRateTypeInput = Console.ReadLine();
                                Console.Write("Enter new rate: ");
                                decimal newRate = decimal.Parse(Console.ReadLine());
                                roomRepository.ChangeRoomRatePerNight(newRateTypeInput, newRate);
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
                            case "4": // Remove Reservation from Booking
                                break;
                            case "5": // Add Service to Booking

                                string? emailToAddService = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(emailToAddService))
                                {
                                    Console.WriteLine("Email is required.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                var bookings = bookingRepository.GetBookings(emailToAddService)
                                    .Where(b => !string.Equals(
                                        b.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                                    .ToList();

                                if (bookings.Count == 0)
                                {
                                    Console.WriteLine("No active bookings found for that guest.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                foreach (var booking in bookings)
                                    Console.WriteLine($"Booking {booking.Id}: {booking.Status}, cost {booking.Cost}");

                                Console.Write("Booking ID: ");
                                if (!int.TryParse(Console.ReadLine(), out int selectedBookingId) ||
                                    !bookings.Any(b => b.Id == selectedBookingId))
                                {
                                    Console.WriteLine("Invalid booking ID.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                var availableServicesToAdd = serviceRepository.ListServices();
                                if (availableServicesToAdd.Count == 0)
                                {
                                    Console.WriteLine("No services are available.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                foreach (var service in availableServicesToAdd)
                                    Console.WriteLine($"Service {service.Id}: {service.Name} — {service.Price}");

                                Console.Write("Service ID to add: ");
                                if (!int.TryParse(Console.ReadLine(), out int selectedServiceId) ||
                                    !availableServicesToAdd.Any(s => s.Id == selectedServiceId))
                                {
                                    Console.WriteLine("Invalid service ID.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                int added = bookingRepository.AddServiceToBooking(
                                    selectedBookingId, selectedServiceId);

                                Console.WriteLine(added == 1
                                    ? "Service added to the booking."
                                    : "Service could not be added.");

                                MenuUI.PressKeyDelay();
                                break;
                            case "6": // Remove Service from Booking
                                Console.Write("Guest email: ");
                                string? guestToRemoveServiceEmail = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(guestToRemoveServiceEmail))
                                {
                                    Console.WriteLine("Email is required.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                var bookingsToRemoveService = bookingRepository.GetBookings(guestToRemoveServiceEmail)
                                    .Where(b => !string.Equals(
                                        b.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                                    .ToList();

                                if (bookingsToRemoveService.Count == 0)
                                {
                                    Console.WriteLine("No active bookings found for that guest.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                foreach (var booking in bookingsToRemoveService)
                                    Console.WriteLine($"Booking {booking.Id}: {booking.Status}, cost {booking.Cost}");

                                Console.Write("Booking ID: ");
                                if (!int.TryParse(Console.ReadLine(), out int bookingId) ||
                                    !bookingsToRemoveService.Any(b => b.Id == bookingId))
                                {
                                    Console.WriteLine("Invalid booking ID.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                var services = bookingRepository.GetServicesFromBooking(bookingId);
                                if (services.Count == 0)
                                {
                                    Console.WriteLine("This booking has no services.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                foreach (var service in services)
                                    Console.WriteLine($"Service ID {service.Id}: {service.Name} — {service.Price}");

                                Console.Write("Service ID to remove: ");
                                if (!int.TryParse(Console.ReadLine(), out int serviceId) ||
                                    !services.Any(s => s.Id == serviceId))
                                {
                                    Console.WriteLine("Invalid service ID.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                int removed = bookingRepository.RemoveServiceFromBooking(bookingId, serviceId);
                                Console.WriteLine(removed == 1
                                    ? "Service removed from the booking."
                                    : "That service could not be removed.");

                                MenuUI.PressKeyDelay();
                                break;
                            case "7": // Remove Booking
                                Console.Write("Guest email: ");
                                string? removeGuestEmail = Console.ReadLine();

                                if (string.IsNullOrWhiteSpace(removeGuestEmail))
                                {
                                    Console.WriteLine("Email is required.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                var bookingsToRemove = bookingRepository.GetBookings(removeGuestEmail);
                                if (bookingsToRemove.Count == 0)
                                {
                                    Console.WriteLine("No bookings found for that guest.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                foreach (var booking in bookingsToRemove)
                                    Console.WriteLine($"Booking {booking.Id}: {booking.Status}, cost {booking.Cost}");

                                Console.Write("Booking ID to cancel: ");
                                if (!int.TryParse(Console.ReadLine(), out int bookingToRemoveId) ||
                                    !bookingsToRemove.Any(b => b.Id == bookingToRemoveId))
                                {
                                    Console.WriteLine("Invalid booking ID.");
                                    MenuUI.PressKeyDelay();
                                    break;
                                }

                                int updated = bookingRepository.CancelBooking(bookingToRemoveId);
                                Console.WriteLine(updated == 1
                                    ? "Booking cancelled."
                                    : "Booking was already cancelled or could not be found.");

                                MenuUI.PressKeyDelay();
                                break;
                            case "8": // Exit Booking Menu
                                exitBookingMenu = true;
                                break;
                        }
                    }
                    break;

                case "10": // List all available services
                    List<Service> availableServices = serviceRepository.ListServices();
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
                    List<Review> reviews = reviewRepository.GetReviews();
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
                    reviewRepository.RemoveReview(int.Parse(reviewToRemove));
                    Console.WriteLine("Review removed!");
                    MenuUI.PressKeyDelay();
                    break;

                case "15": // Exit Program
                    Environment.Exit(0);
                    break;
            }
        }
    }
}