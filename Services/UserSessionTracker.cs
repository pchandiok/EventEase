using EventEase.Models;

namespace EventEase.Services;

public class UserSessionTracker
{
    public UserSession Session { get; } = new();

    public void Login(string name, string email)
    {
        Session.UserName = name;
        Session.Email = email;
        Session.IsLoggedIn = true;
    }

    public void Logout()
    {
        Session.UserName = "Guest";
        Session.Email = "";
        Session.IsLoggedIn = false;
    }

    public void SetCurrentPage(string page)
    {
        Session.CurrentPage = page;
    }

    public void IncrementRegisteredEvents()
    {
        Session.RegisteredEvents++;
    }

    public void IncrementAttendance()
    {
        Session.AttendedEvents++;
    }

    public void IncrementEventCount()
    {
        Session.RegisteredEvents++;
    }
}
