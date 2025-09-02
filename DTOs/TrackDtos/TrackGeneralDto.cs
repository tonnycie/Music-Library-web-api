namespace MusicLibrary.Core.DTOs.TrackDtos;

/// <summary>
/// Track data transfer object with generated ID
/// </summary>
public class TrackGeneralDto
{
    /// <summary>
    /// Track unique identifier (auto-generated)
    /// </summary>
    public int TrackId { get; set; }
    
    /// <summary>
    /// Track title
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Track duration as TimeSpan
    /// </summary>
    public TimeSpan Duration { get; set; }
    
    /// <summary>
    /// Track duration in seconds
    /// </summary>
    public int DurationInSeconds { get; set; }
    
    /// <summary>
    /// Track genre
    /// </summary>
    public string Genre { get; set; } = string.Empty;
    
    /// <summary>
    /// Album ID this track belongs to
    /// </summary>
    public int AlbumId { get; set; }
}