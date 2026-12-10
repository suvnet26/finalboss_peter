namespace finalboss;

public class Guest
{
    public int Id { get; set; }

    public string FName { get; set; }

    public string LName { get; set; }

    public string MobileNumber { get; set; }

    public string Email { get; set; }

    public Guest(int id, string fName, string lName, string mobileNumber, string email)
    {
        Id = id;
        FName = fName;
        LName = lName;
        MobileNumber = mobileNumber;
        Email = email;
    }
}