public class UserSession
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public bool IsRegistered => !string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(Email);
}
