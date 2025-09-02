using MediatR;
using Microsoft.AspNetCore.Mvc;
using MusicLibrary.Core.DTOs.TrackDtos;
using MusicLibrary.Services.Application.Tracks.Commands.CreateTrack;
using MusicLibrary.Services.Application.Tracks.Commands.UpdateTrack;
using MusicLibrary.Services.Application.Tracks.Commands.DeleteTrack;
using MusicLibrary.Services.Application.Tracks.Queries.GetTracks;
using MusicLibrary.Services.Application.Tracks.Queries.GetTrackById;

namespace MusicLibrary.Api.Controllers;

/// <summary>
/// Track management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TrackController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public TrackController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all tracks
    /// </summary>
    /// <returns>List of all tracks</returns>
    /// <response code="200">Returns the list of tracks</response>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrackGeneralDto>>> GetAll()
    {
        var tracks = await _mediator.Send(new GetTracksQuery());
        return Ok(tracks);
    }

    /// <summary>
    /// Get track by ID
    /// </summary>
    /// <param name="id">Track ID</param>
    /// <returns>Track details</returns>
    /// <response code="200">Returns the track</response>
    /// <response code="404">Track not found</response>
    [HttpGet("{id}")]
    public async Task<ActionResult<TrackGeneralDto>> GetById(int id)
    {
        var track = await _mediator.Send(new GetTrackByIdQuery { TrackId = id });
        return Ok(track);
    }

    /// <summary>
    /// Create a new track
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/Track
    ///     {
    ///         "title": "Money",
    ///         "duration": "00:06:23",
    ///         "durationInSeconds": 383,
    ///         "genre": "Progressive Rock",
    ///         "albumId": 1
    ///     }
    /// 
    /// </remarks>
    /// <param name="command">Track creation data</param>
    /// <returns>Created track with generated ID</returns>
    /// <response code="201">Track created successfully</response>
    /// <response code="400">Invalid input data</response>
    [HttpPost]
    public async Task<ActionResult<TrackGeneralDto>> Create([FromBody] CreateTrackCommand command)
    {
        var track = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = track.TrackId }, track);
    }

    /// <summary>
    /// Update an existing track
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     PUT /api/Track/1
    ///     {
    ///         "title": "Money - Remastered",
    ///         "duration": "00:06:23",
    ///         "durationInSeconds": 383,
    ///         "genre": "Progressive Rock",
    ///         "albumId": 1
    ///     }
    /// 
    /// </remarks>
    /// <param name="id">Track ID to update</param>
    /// <param name="command">Track update data</param>
    /// <returns>Updated track</returns>
    /// <response code="200">Track updated successfully</response>
    /// <response code="400">Invalid input data</response>
    /// <response code="404">Track not found</response>
    [HttpPut("{id}")]
    public async Task<ActionResult<TrackGeneralDto>> Update(int id, [FromBody] UpdateTrackCommand command)
    {
        if (id != command.TrackId)
        {
            return BadRequest("ID mismatch between route and body");
        }

        var track = await _mediator.Send(command);
        return Ok(track);
    }

    /// <summary>
    /// Delete a track
    /// </summary>
    /// <param name="id">Track ID to delete</param>
    /// <response code="204">Track deleted successfully</response>
    /// <response code="404">Track not found</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteTrackCommand { TrackId = id });
        return NoContent();
    }
}