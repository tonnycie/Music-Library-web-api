using MusicLibrary.Core.Models;

namespace MusicLibrary.Core.Repositories;

public interface ITrackRepository : IGeneralRepository<Track>
{
    Track Add(Track trackCreate);
    Track Update(Track trackUpdate);
    
    // Complex queries
    IEnumerable<Track> GetTracksByGenreWithAlbumAndArtistDetails(string genre);
}