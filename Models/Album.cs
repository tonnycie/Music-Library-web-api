

using MusicLibrary.Core.Models;

namespace MusicLibrary.Core.Models;

public class Album
{
    public int AlbumId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    
    public int ArtistId { get; set; }
    public Artist? Artist { get; set; }
    
    // Navigation properties
    public ICollection<Track> Tracks { get; set; } = new List<Track>();
    public ICollection<AlbumArtist> AlbumArtistList { get; set; } = new List<AlbumArtist>();

    public Album() { }

    public Album(int albumId, string title, string genre, DateTime releaseDate, int artistId)
    {
        AlbumId = albumId;
        Title = title;
        Genre = genre;
        ReleaseDate = releaseDate;
        ArtistId = artistId;
    }
}