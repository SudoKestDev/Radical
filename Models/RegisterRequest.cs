namespace Radical.Models;

//Register Request Model - Model representing a request to register a new user/account.
public class RegisterRequest
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}