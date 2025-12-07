using System.Security.Claims;
using System.Text.RegularExpressions;
using Isopoh.Cryptography.Argon2;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Radical.Misc;
using Radical.Models;

namespace Radical.Controllers;

//Login Controller - Controller responsible for handling login requests, registering new users, and verifying accounts.
public class LoginController : ControllerBase
{
    private readonly AppDBContext _context;
    private readonly AuthenticationConfiguration _authConf;

    public LoginController(AppDBContext context, AuthenticationConfiguration authConf)
    {
        _context = context;
        _authConf = authConf;
    }
    
    //POST /signin - Signs in a user with the given credentials, verifying conditions to ensure no faulty login attempts.
    [HttpPost("/signin")]
    public async Task<ActionResult> SignIn([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Name) || string.IsNullOrEmpty(request.Password)) 
            return BadRequest();
        
        var user = await UserManager.GetActiveUser(HttpContext, _context);
        if (user != null) 
            return BadRequest("Already logged in");
     
        //Find the user requested by the email or username given.
        Task<User?> account;
        
        if (_authConf.GetOptions().UsernameOnlyLogin)
            account = _context.Users.FirstOrDefaultAsync(x => x.UserName == request.Name);
        else
            account = _context.Users.FirstOrDefaultAsync(x => x.UserName == request.Name || x.Email == request.Name);

        if (account.Result == null)
            return NotFound("No account found with that username or email");
        
        if (!Argon2.Verify(account.Result.HashedPassword, request.Password)) 
            return Unauthorized("Invalid credentials");

        //Create claims to provide correct permissions to the user.
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, account.Result.Id.ToString()),
            new Claim(ClaimTypes.Name, account.Result.UserName),
            new Claim("Role", account.Result.Role)
        };
        
        if (account.Result.IsVerified) 
            claims.Add(new Claim("Verified", "true"));
        
        var claimsIdentity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));
        
        //Provide the account with it's cookies, but require verification before allowing access to privileged areas.
        if (!account.Result.IsVerified)
            return BadRequest("Account not verified, please verify your account first.");
        
        return Ok();
    }

    //POST /verify - Verifies a user's account with the given verification code.
    [HttpPost("/verify")]
    public async Task<ActionResult> Verify(string verificationCode)
    {
        if (!_authConf.GetOptions().VerificationEnabled)
            return BadRequest("Verification is not enabled.");
        
        var user = await UserManager.GetActiveUser(HttpContext, _context);
        if (user == null) 
            return Unauthorized("Not an authorized user");
        
        //Compare the verification code to the hashed version of the code stored in the database.
        //Note: For an uncertain reason, the verification code is reversed in the database, resulting in needing
        //to reverse it here as well.
        if (Argon2.Verify(user.HashedVerifyCode, verificationCode.Reverse().ToString())) 
            return BadRequest("Invalid verification code");
        
        if (user.IsVerified) 
            return BadRequest("Account already verified");

        //Update the user's account to be verified and save the changes.
        user.IsVerified = true;
        await _context.SaveChangesAsync();
        
        return Ok();
    }

    //POST /signup - Registers a new user with the given credentials.
    [HttpPost("/signup")]
    public async Task<ActionResult> SignUp([FromBody] RegisterRequest request)
    {
        if (!_authConf.GetOptions().RegistrationEnabled)
            return BadRequest("Registration is not enabled.");
        
        if (string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.Email))  
            return BadRequest("Cannot register with empty fields");

        //Check if the email is valid.
        var emailValid = Regex.IsMatch(request.Email, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
        
        if (!emailValid)
            return BadRequest("Invalid email");

        var account = _context.Users.FirstOrDefaultAsync(x => x.UserName == request.UserName || x.Email == request.Email);

        if (account.Result != null)
            return BadRequest("Username or Email already exists");
        
        //Create a new user with the given credentials.
        //Note: The verification code is hardcoded to "654321" for demonstration purposes.
        //Replace this with a random code generator if you wish to use this in production.
        string verCode = "654321";
        var newUser = new User
        {
            Email = request.Email,
            UserName = request.UserName,
            HashedPassword = Argon2.Hash(request.Password),
            IsVerified = false,
            HashedVerifyCode = Argon2.Hash(verCode),
            VerifyCodeStart = DateTime.UtcNow,
            Role = Roles.User
        };
        
        if (!_authConf.GetOptions().VerificationEnabled) 
            newUser.IsVerified = true;
        
        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();
        
        //Provide the user with it's cookies, but require verification before allowing access to privileged areas.
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, newUser.Id.ToString()),
            new Claim(ClaimTypes.Name, request.UserName),
            new Claim("Email", request.Email),
            new Claim("Role", newUser.Role)
        };
        
        var claimsIdentity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));
        
        return Ok();
    }

    //POST /signout - Signs out the current user.
    [HttpPost("/signout")]
    public async Task<ActionResult> SignOut()
    {
        //Sign out the user by clearing their cookies.
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }

    [HttpGet("/testuser")]
    public async Task<ActionResult> TestUser()
    {
        var user = await UserManager.GetActiveUser(HttpContext, _context);

        if (user == null)
            return Unauthorized("Not valid user");
        
        string retStr = "Hello, " + user.UserName + ". You are logged in as a " + user.Role + "!";
        return Ok(retStr);
    }
}