namespace finalboss;

class Program
{
    public static void Main()
    {
        while (true)
        {
            MenuUI.DisplayMenu();
            System.Console.WriteLine("Val: ");
            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    GuestRepository guestrep = new GuestRepository();
                    Guest? guest = guestrep.GetGuest("john.smith@email.com");
                    if (guest is null)
                    {
                        Console.WriteLine("Guest not found.");
                    }
                    else
                    {
                        Console.WriteLine($"Name: {guest.FName} {guest.LName}");
                        Console.WriteLine($"Mobile: {guest.MobileNumber}");
                        Console.WriteLine($"Email: {guest.Email}");
                    }
                    break;
                case "2":
                    break;
                case "3":
                    break;
                case "4":
                    break;
                case "5":
                    break;
                case "6":
                    break;
                case "7":
                    break;
                case "8":
                    break;
                case "9":
                    break;
                case "10":
                    break;
            }
        }
    }
}