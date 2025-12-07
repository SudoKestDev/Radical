namespace Radical.Models;

//Login Request Model - Model representing a request to log into a existing user/account.
public class LoginRequest
{
    public string Name { get; set; }
    public string Password { get; set; }
}