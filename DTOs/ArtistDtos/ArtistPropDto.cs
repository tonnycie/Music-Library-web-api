namespace MusicLibrary.Core.DTOs.ArtistDtos;

public class ArtistPropDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Pseudonym { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    
    // Computed property for full name
    public string FullName => $"{FirstName} {LastName}".Trim();
}