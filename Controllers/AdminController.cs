using Isopoh.Cryptography.Argon2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Radical.Models;

namespace Radical.Controllers;

public class AdminController : ControllerBase
{
    private readonly AppDBContext _context;

    public AdminController(AppDBContext context)
    {
        _context = context;
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("/adduser")]
    public async Task<ActionResult> AddUser(string username, string password)
    {
        var user = new User
        {
            UserName = username,
            HashedPassword = Argon2.Hash(password),
            Role = Roles.User
        };
        
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        return Ok($"User {username} added!");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("/addsong")]
    public async Task<ActionResult> AddSong(string title, string artist, string album, IFormFile file)
    {
        var song = new Song
        {
            SongName = title,
            Artist = artist,
            Album = album,
        };
        
        _context.Songs.Add(song);
        await _context.SaveChangesAsync();
        
        return Ok($"Song {title} added!");
    }
}