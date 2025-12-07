using Microsoft.AspNetCore.Mvc;
using Radical.Models;

namespace Radical.Controllers;

public class UserController : ControllerBase
{
    private readonly AppDBContext _context;

    public UserController(AppDBContext context)
    {
        _context = context;
    }
    
    [HttpPost("/createplaylist")]
    public async Task<ActionResult> CreatePlaylist(string name, List<Song> songs)
    {
        var playlist = new Playlist {Name = name, Songs = songs};
        
        _context.Playlists.Add(playlist);
        await _context.SaveChangesAsync();
        
        return Ok($"Playlist {name} Created");
    }
}