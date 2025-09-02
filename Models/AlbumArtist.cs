using MusicLibrary.Core.Models;

namespace MusicLibrary.Core.Models;

public class AlbumArtist
{
    public int AlbumId { get; set; }
    public Album? Album { get; set; }
    public int ArtistId { get; set; }
    public Artist? Artist { get; set; }
    
    public AlbumArtist() { }
    
    public AlbumArtist(int albumId, int artistId)
    {
        AlbumId = albumId;
        ArtistId = artistId;
    }
}