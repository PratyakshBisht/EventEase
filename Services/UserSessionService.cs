using EventEase.Models;

namespace EventEase.Services;

public class UserSessionService
{
    public string? CurrentUserName { get; private set; }
    public string? CurrentUserEmail { get; private set; }
    public bool IsLoggedIn => !string.IsNullOrEmpty(CurrentUserEmail);

    private readonly List<RegistrationModel> _registrations = new();
    public IReadOnlyList<RegistrationModel> Registrations => _registrations.AsReadOnly();

    private readonly List<EventModel> _events = new()
    {
        new EventModel { Id = 1, Name = "Tech Summit 2026", Date = new DateTime(2026, 11, 15), Location = "Grand Hall A", Description = "Annual developer and cloud architecture conference.", MaxCapacity = 150, RegisteredCount = 42 },
        new EventModel { Id = 2, Name = "Blazor Workshop", Date = new DateTime(2026, 12, 05), Location = "Innovation Lab 3", Description = "Hands-on front-end development with .NET and Blazor.", MaxCapacity = 50, RegisteredCount = 18 },
        new EventModel { Id = 3, Name = "UI/UX Design Meetup", Date = new DateTime(2026, 12, 20), Location = "Studio Room 2B", Description = "Accessibility, design systems, and prototyping.", MaxCapacity = 40, RegisteredCount = 12 }
    };

    public event Action? OnChange;

    public IReadOnlyList<EventModel> GetEvents() => _events.AsReadOnly();

    public EventModel? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

    public bool RegisterForEvent(RegistrationModel registration)
    {
        var ev = GetEventById(registration.EventId);
        if (ev is null || ev.RegisteredCount >= ev.MaxCapacity)
            return false;

        // Prevent duplicate registration for the same event & email
        if (_registrations.Any(r => r.EventId == registration.EventId &&
            r.Email.Equals(registration.Email, StringComparison.OrdinalIgnoreCase)))
            return false;

        CurrentUserName = registration.FullName;
        CurrentUserEmail = registration.Email;

        _registrations.Add(registration);
        ev.RegisteredCount++;

        NotifyStateChanged();
        return true;
    }

    public IEnumerable<RegistrationModel> GetAttendeesByEvent(int eventId) =>
        _registrations.Where(r => r.EventId == eventId);

    private void NotifyStateChanged() => OnChange?.Invoke();
}
