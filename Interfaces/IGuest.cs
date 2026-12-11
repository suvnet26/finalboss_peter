using finalboss;

public interface IGuest
{
    public int AddGuest(string fName, string lName, string mobileNumber, string email);

    public int ChangeName(string email, string fName, string lName);

    public int ChangeMobileNumber(string email, string mobileNumber);

    public int ChangeEmail(string email, string newEmail);

    public int RemoveGuest(string email);

    public Guest? GetGuest(string email);

    public bool CheckIfEmailExists(string email);
}