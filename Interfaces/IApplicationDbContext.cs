using Microsoft.EntityFrameworkCore;
using MusicLibrary.Core.Models;

namespace MusicLibrary.Core.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Artist> Artists { get; }
    DbSet<Album> Albums { get; }
    DbSet<Track> Tracks { get; }
    DbSet<AlbumArtist> AlbumArtists { get; }
    DbSet<TrackArtist> TrackArtists { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
