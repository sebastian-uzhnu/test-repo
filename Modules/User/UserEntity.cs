namespace FarmStore.Modules.User.Entities;

public struct UserEntity(
    int id,
    string firstName,
    string lastName,
    string email,
    string password,
    string role = "user"
)
{
    public int Id { get; } = id;

    public string FirstName { get; } = firstName;

    public string LastName { get; } = lastName;

    public string Email { get; } = email;

    public string Password { get; } = password;

    // TODO: change to user UserRole Enum
    // admin, user, farmer, guest
    public string Role { get; } = role;

    // TODO: change to DateTime
    public string DateCreated { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

    // TODO: change to DateTime
    public string LastLogin { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

    public string ToCsv()
    {
        return $"{Id},{FirstName},{LastName},{Email},{Password},{Role},{DateCreated},";
    }

    public bool IsValid()
    {
        return !String.IsNullOrEmpty(Id.ToString()) && !String.IsNullOrEmpty(Email);
    }
}