namespace Radical.Models;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string? Email { get; set; }
    public string HashedPassword { get; set; }
    public bool IsVerified { get; set; } = false;
    public DateTime? VerifyCodeStart { get; set; }
    public string? HashedVerifyCode { get; set; }
    public string Role { get; set; }
    public List<Playlist> Playlists { get; set; } = new List<Playlist>();
}