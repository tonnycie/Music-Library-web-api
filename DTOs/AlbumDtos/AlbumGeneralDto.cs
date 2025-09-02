namespace MusicLibrary.Core.DTOs.AlbumDtos;

/// <summary>
/// Album data transfer object with generated ID
/// </summary>
public class AlbumGeneralDto
{
    /// <summary>
    /// Album unique identifier (auto-generated)
    /// </summary>
    public int AlbumId { get; set; }
    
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