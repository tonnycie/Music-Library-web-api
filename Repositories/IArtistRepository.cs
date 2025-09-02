using MusicLibrary.Core.Models;
using MusicLibrary.Core.Repositories;

namespace MusicLibrary.Core.Repositories;

public interface IArtistRepository : IGeneralRepository<Artist>
{
    IEnumerable<Artist> GetArtistsByAlbum(int albumId);
    IEnumerable<Artist> GetArtistsByTrack(int trackId);
    Artist Update(Artist artistUpdate);
}