namespace MusicLibrary.Core.DTOs.TrackDtos;

/// <summary>
/// Track properties for creation and updates (no ID)
/// </summary>
public class TrackPropDto
{
    /// <summary>
    /// Track title
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Track duration as TimeSpan (e.g., "00:03:45")
    /// </summary>
    public TimeSpan Duration { get; set; }
    
    /// <summary>
    /// Track duration in seconds (e.g., 225)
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