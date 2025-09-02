namespace MusicLibrary.Core.Models;

public class Track
{
    public int TrackId { get; set; }
    public string Title { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public int DurationInSeconds { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int AlbumId { get; set; }
    
    // Navigation properties
    public Album? Album { get; set; }
    public ICollection<TrackArtist> TrackArtistList { get; set; } = new List<TrackArtist>();
}