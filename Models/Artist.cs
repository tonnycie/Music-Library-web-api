namespace MusicLibrary.Core.Models;

public class Artist
{
    public int ArtistId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Pseudonym { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    
    // Navigation properties
    public ICollection<AlbumArtist> AlbumArtistList { get; set; } = new List<AlbumArtist>();
    public ICollection<TrackArtist> TrackArtistList { get; set; } = new List<TrackArtist>();
    
    // Computed property for full name
    public string FullName => $"{FirstName} {LastName}".Trim();
}