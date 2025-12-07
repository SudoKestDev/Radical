namespace Radical.Models;

public class Song
{
    public int Id { get; set; }
    public string SongName { get; set; }
    public string Artist { get; set; }
    public string? Album { get; set; }
}