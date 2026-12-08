namespace EventEase.Models;

public class UserSession
{
    public string UserName { get; set; } = "Guest";

    public string Email { get; set; } = "";

    public bool IsLoggedIn { get; set; }

    public DateTime SessionStarted { get; set; } =
        DateTime.Now;

    public string CurrentPage { get; set; } = "/";

    public int RegisteredEvents { get; set; }

    public int AttendedEvents { get; set; }
}