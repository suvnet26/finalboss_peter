namespace finalboss;

abstract class MenuUI
{
    public static void DisplayMenu()
    {
        System.Console.WriteLine("*****************************************");
        System.Console.WriteLine("* 1. Check in                           *");
        System.Console.WriteLine("* 2. Check out                          *");
        System.Console.WriteLine("* 3. Add guest                          *");
        System.Console.WriteLine("* 4. Remove guest                       *");
        System.Console.WriteLine("* 5. Search Guest by email              *");
        System.Console.WriteLine("* 6. List all room types                *");
        System.Console.WriteLine("* 7. List all currently available rooms *");
        System.Console.WriteLine("* 8. Change Rooms                       *");
        System.Console.WriteLine("* 9. Change Booking                     *");
        System.Console.WriteLine("* 10. Show Services Available           *");
        System.Console.WriteLine("* 11. Add Review                        *");
        System.Console.WriteLine("* 12. List all Reviews                  *");
        System.Console.WriteLine("* 13. List specific Review              *");
        System.Console.WriteLine("* 14. Remove Review                     *");
        System.Console.WriteLine("* 15. Exit Program                      *");
        System.Console.WriteLine("*****************************************");
    }

    public static void DisplayChangeBookingMenu()
    {
        System.Console.WriteLine("*****************************************");
        System.Console.WriteLine("* 1. List Bookings by Guest email       *");
        System.Console.WriteLine("* 2. List Reservation for Booking       *");
        System.Console.WriteLine("* 3. Add Reservation to Booking         *");
        System.Console.WriteLine("* 4. Add Guest to Reservation           *");
        System.Console.WriteLine("* 5. Remove Guest from Reservation      *");
        System.Console.WriteLine("* 6. Remove Reservation from Booking    *");
        System.Console.WriteLine("* 7. Add Service to Booking             *");
        System.Console.WriteLine("* 8. Remove Service from Booking        *");
        System.Console.WriteLine("* 9. Cancel Booking                     *");
        System.Console.WriteLine("* 10. Exit Booking Menu                  *");
        System.Console.WriteLine("*****************************************");
    }

    public static void DisplayChangeRoomsMenu()
    {
        System.Console.WriteLine("*****************************************");
        System.Console.WriteLine("* 1. Change Room Number                 *");
        System.Console.WriteLine("* 2. Change Room Type                   *");
        System.Console.WriteLine("* 3. Change Room Capacity               *");
        System.Console.WriteLine("* 4. Change Room Rate per night         *");
        System.Console.WriteLine("* 5. Exit Room Change Menu              *");
        System.Console.WriteLine("*****************************************");
    }

    public static void PressKeyDelay()
    {
        Console.Write("Press a key to continue.");
        Console.ReadKey();
    }
}