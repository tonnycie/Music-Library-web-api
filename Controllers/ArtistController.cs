using MediatR;
using Microsoft.AspNetCore.Mvc;
using MusicLibrary.Core.DTOs.ArtistDtos;
using MusicLibrary.Services.Application.Artists.Commands.CreateArtist;
using MusicLibrary.Services.Application.Artists.Commands.DeleteArtist;
using MusicLibrary.Services.Application.Artists.Commands.UpdateArtist;
using MusicLibrary.Services.Application.Artists.Queries.GetArtistById;
using MusicLibrary.Services.Application.Artists.Queries.GetArtists;
using MusicLibrary.Services.Application.Artists.Queries.GetArtistsByTrack;
using MusicLibrary.Services.Application.Artists.Commands.LinkTrackToArtist;

namespace MusicLibrary.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtistController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public ArtistController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all artists
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ArtistGeneralDto>>> GetAll()
    {
        var artists = await _mediator.Send(new GetArtistsQuery());
        return Ok(artists);
    }

    /// <summary>
    /// Get artist by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ArtistGeneralDto>> GetById(int id)
    {
        var artist = await _mediator.Send(new GetArtistByIdQuery(id));
        return Ok(artist);
    }

    /// <summary>
    /// Get artists by track ID
    /// </summary>
    [HttpGet("by-track/{trackId}")]
    public async Task<ActionResult<IEnumerable<ArtistGeneralDto>>> GetArtistsByTrack(int trackId)
    {
        var artists = await _mediator.Send(new GetArtistsByTrackQuery(trackId));
        return Ok(artists);
    }

    /// <summary>
    /// Create a TrackArtist relationship (for testing/setup)
    /// </summary>
    [HttpPost("link-track-to-artist")]
    public async Task<ActionResult<object>> LinkTrackToArtist([FromQuery] int trackId, [FromQuery] int artistId)
    {
        try
        {
            var result = await _mediator.Send(new LinkTrackToArtistCommand(trackId, artistId));
            
            if (result)
            {
                return Ok(new { 
                    Message = $"Successfully linked Track {trackId} to Artist {artistId}",
                    Success = true
                });
            }
            else
            {
                return Ok(new { 
                    Message = $"Track {trackId} is already linked to Artist {artistId}",
                    Success = false
                });
            }
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "An error occurred while linking track to artist", Details = ex.Message });
        }
    }

    /// <summary>
    /// Create a new artist
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/Artist
    ///     {
    ///         "firstName": "Anna",
    ///         "lastName": "Ivanova",
    ///         "pseudonym": "AI",
    ///         "country": "Bulgaria"
    ///     }
    /// 
    /// </remarks>
    /// <param name="command">Artist creation data</param>
    /// <returns>Created artist with generated ID</returns>
    /// <response code="201">Artist created successfully</response>
    /// <response code="400">Invalid input data</response>
    [HttpPost]
    public async Task<ActionResult<ArtistGeneralDto>> Create([FromBody] CreateArtistCommand command)
    {
        var artist = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = artist.ArtistId }, artist);
    }

    /// <summary>
    /// Update an existing artist
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ArtistGeneralDto>> Update(int id, [FromBody] UpdateArtistCommand command)
    {
        if (id != command.ArtistId)
        {
            return BadRequest("Artist ID in URL doesn't match request body");
        }

        var artist = await _mediator.Send(command);
        return Ok(artist);
    }

    /// <summary>
    /// Delete an artist
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteArtistCommand(id));
        return NoContent();
    }
}
