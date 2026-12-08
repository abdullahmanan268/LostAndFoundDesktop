namespace LostAndFoundDesktop.Models;


public class User
{
    private int userId;
    private string fullName = "";
    private string username = "";
    private string password = "";

    public int UserId
    {
        get {
            return userId; }
        set { 
            userId = value; }
    }

    public string FullName
    {
        get { 
            return fullName; }
        set { 
            fullName = value; }
    }

    public string Username
    {
        get { 
            return username; }
        set { 
            username = value; }
    }

    public string Password
    {
        get { 
            return password; }
        set { 
            password = value; }
    }

    public virtual string RoleName
    {
        get { 
            return "User"; }
    }

    public virtual bool CanDeleteItems
    {
        get {
            return false; }
    }
}

// Admin inherits from User .
public class Admin : User
{
    public override string RoleName
    {
        get { 
            return "Admin"; }
    }

    public override bool CanDeleteItems
    {
        get { 
            return true; }
    }
}
