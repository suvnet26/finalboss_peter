namespace finalboss;

abstract class MenuUI
{
    public static void DisplayMenu()
    {
        System.Console.WriteLine("*****************************************");
        System.Console.WriteLine("* 1. Add guest                          *");
        System.Console.WriteLine("* 2. Remove guest                       *");
        System.Console.WriteLine("* 3. Search Guest by email              *");
        System.Console.WriteLine("* 4. List all room types                *");
        System.Console.WriteLine("* 5. List all currently available rooms *");
        System.Console.WriteLine("* 6. Add Booking                        *");
        System.Console.WriteLine("* 7. Change Booking                     *");
        System.Console.WriteLine("* 8. Show Bookings by guest email       *");
        System.Console.WriteLine("* 9. Show Services Available            *");
        System.Console.WriteLine("* 10. Add Review                        *");
        System.Console.WriteLine("* 11. List all Reviews                  *");
        System.Console.WriteLine("* 12. List specific Review              *");
        System.Console.WriteLine("* 13. Remove Review                     *");
        System.Console.WriteLine("*****************************************");
    }

    public static void DisplayChangeBookingMenu()
    {
        System.Console.WriteLine("*****************************************");
        System.Console.WriteLine("* 1. Add Reservation to Booking         *");
        System.Console.WriteLine("* 2. Add Guest to Reservation           *");
        System.Console.WriteLine("* 3. Remove Guest from Reservation      *");
        System.Console.WriteLine("* 4. Remove Reservation from Booking    *");
        System.Console.WriteLine("* 5. Add Service to Booking             *");
        System.Console.WriteLine("* 6. Remove Service from Booking        *");
        System.Console.WriteLine("* 7. Remove Booking                     *");
        System.Console.WriteLine("* 8. Exit Booking Menu                  *");
        System.Console.WriteLine("*****************************************");
    }

    public static void PressKeyDelay()
    {
        Console.Write("Press a key to continue.");
        Console.ReadKey();
    }
}