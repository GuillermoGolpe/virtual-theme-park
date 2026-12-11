namespace Domain;

public class User(string firstName, string lastName, string email, string password) : IBaseEntity
{
    public Guid Id { get; set; } = Guid.Empty;
    public Guid Nfc { get; set; } = Guid.Empty;
    public string Email { get; } = email;
    public string Password { get; set; } = password;
    public string FirstName { get; set; } = firstName;
    public string LastName { get; set; } = lastName;
    public bool IsAdmin { get; set; } = false;
    public bool IsOperator { get; set; } = false;
    public bool IsVisitor { get; set; } = false;
    public VisitorProfile? VisitorProfile
    {
        get
        {
            if(!IsVisitor)
            {
                return null;
            }

            return _visitorProfile;
        }
    }

    private readonly VisitorProfile _visitorProfile = new();

    public bool CheckPassword(string password)
    {
        return password == Password;
    }
}
