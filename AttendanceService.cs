public class AttendanceService
{
    private readonly List<string> attendees = new();

    public void Register(string name) => attendees.Add(name);
    public IReadOnlyList<string> GetAttendees() => attendees;
}
