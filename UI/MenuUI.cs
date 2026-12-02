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
        System.Console.WriteLine("* 6. Add Extras to Booking              *");
        System.Console.WriteLine("* 7. Remove Booking                     *");
        System.Console.WriteLine("* 8. Add Reservation                    *");
        System.Console.WriteLine("* 9. Change Reservation                 *");
        System.Console.WriteLine("* 10. Remove Reservation                *");
        System.Console.WriteLine("*****************************************");
    }
}