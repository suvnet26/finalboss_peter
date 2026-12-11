namespace finalboss;

abstract class MenuUI
{
    public static void DisplayMenu()
    {
        System.Console.WriteLine("*****************************************");
        System.Console.WriteLine("* 1. Add guest                          *");
        System.Console.WriteLine("* 2. Remove guest                       *");
        System.Console.WriteLine("* 3. List all room types                *");
        System.Console.WriteLine("* 4. List all currently available rooms *");
        System.Console.WriteLine("* 5. Add Booking                        *");
        System.Console.WriteLine("* 6. Show Services Available            *");
        System.Console.WriteLine("* 7. Add Service to Booking             *");
        System.Console.WriteLine("* 8. Remove Service from Booking        *");
        System.Console.WriteLine("* 9. Remove Booking                     *");
        System.Console.WriteLine("* 10. Add Reservation                   *");
        System.Console.WriteLine("* 11. Change Reservation                *");
        System.Console.WriteLine("* 12. Remove Reservation                *");
        System.Console.WriteLine("* 13. List all Reviews                  *");
        System.Console.WriteLine("* 14. List specific Review              *");
        System.Console.WriteLine("* 15. Remove Review                     *");
        System.Console.WriteLine("*****************************************");
    }
}