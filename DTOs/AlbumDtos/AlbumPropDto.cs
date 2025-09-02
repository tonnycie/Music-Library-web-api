namespace MusicLibrary.Core.DTOs.AlbumDtos;

/// <summary>
/// Album properties for creation and updates (no ID)
/// </summary>
public class AlbumPropDto
{
    /// <summary>
    /// Album title
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Album genre
    /// </summary>
    public string Genre { get; set; } = string.Empty;
    
    /// <summary>
    /// Album release date
    /// </summary>
    public DateTime ReleaseDate { get; set; }
    
    /// <summary>
    /// Artist ID
    /// </summary>
    public int ArtistId { get; set; }
}