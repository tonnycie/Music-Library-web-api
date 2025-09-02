using MusicLibrary.Core.Models;
using MusicLibrary.Core.Repositories;

namespace MusicLibrary.Core.Repositories;

public interface IAlbumRepository : IGeneralRepository<Album>
{
    IEnumerable<Album> GetAlbumsByArtist(int artistId);
    IEnumerable<Album> GetAlbumsByTrack(int trackId);
    IEnumerable<Track> GetTracksByAlbum(int albumId);
    
    // Complex queries
    IEnumerable<Album> GetAlbumsByArtistWithTrackDetails(int artistId);
    IEnumerable<Track> GetTracksByGenreWithAlbumAndArtistDetails(string genre);
}