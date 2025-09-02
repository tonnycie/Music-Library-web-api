using MediatR;
using Microsoft.AspNetCore.Mvc;
using MusicLibrary.Core.DTOs.AlbumDtos;
using MusicLibrary.Services.Application.Albums.Commands.CreateAlbum;
using MusicLibrary.Services.Application.Albums.Commands.UpdateAlbum;
using MusicLibrary.Services.Application.Albums.Commands.DeleteAlbum;
using MusicLibrary.Services.Application.Albums.Queries.GetAlbums;
using MusicLibrary.Services.Application.Albums.Queries.GetAlbumById;
using MusicLibrary.Services.Application.Albums.Queries.GetAlbumsByArtistFullName;

namespace MusicLibrary.Api.Controllers;

/// <summary>
/// Album management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AlbumController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public AlbumController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all albums
    /// </summary>
    /// <returns>List of all albums</returns>
    /// <response code="200">Returns the list of albums</response>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlbumGeneralDto>>> GetAll()
    {
        var albums = await _mediator.Send(new GetAlbumsQuery());
        return Ok(albums);
    }

    /// <summary>
    /// Get album by ID
    /// </summary>
    /// <param name="id">Album ID</param>
    /// <returns>Album details</returns>
    /// <response code="200">Returns the album</response>
    /// <response code="404">Album not found</response>
    [HttpGet("{id}")]
    public async Task<ActionResult<AlbumGeneralDto>> GetById(int id)
    {
        var album = await _mediator.Send(new GetAlbumByIdQuery { AlbumId = id });
        return Ok(album);
    }

    /// <summary>
    /// Create a new album
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/Album
    ///     {
    ///         "title": "The Dark Side of the Moon",
    ///         "genre": "Progressive Rock",
    ///         "releaseDate": "1973-03-01",
    ///         "artistId": 1
    ///     }
    /// 
    /// </remarks>
    /// <param name="command">Album creation data</param>
    /// <returns>Created album with generated ID</returns>
    /// <response code="201">Album created successfully</response>
    /// <response code="400">Invalid input data</response>
    [HttpPost]
    public async Task<ActionResult<AlbumGeneralDto>> Create([FromBody] CreateAlbumCommand command)
    {
        var album = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = album.AlbumId }, album);
    }

    /// <summary>
    /// Update an existing album
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     PUT /api/Album/1
    ///     {
    ///         "title": "The Dark Side of the Moon - Remastered",
    ///         "genre": "Progressive Rock",
    ///         "releaseDate": "1973-03-01",
    ///         "artistId": 1
    ///     }
    /// 
    /// </remarks>
    /// <param name="id">Album ID to update</param>
    /// <param name="command">Album update data</param>
    /// <returns>Updated album</returns>
    /// <response code="200">Album updated successfully</response>
    /// <response code="400">Invalid input data</response>
    /// <response code="404">Album not found</response>
    [HttpPut("{id}")]
    public async Task<ActionResult<AlbumGeneralDto>> Update(int id, [FromBody] UpdateAlbumCommand command)
    {
        if (id != command.AlbumId)
        {
            return BadRequest("ID mismatch between route and body");
        }

        var album = await _mediator.Send(command);
        return Ok(album);
    }

    /// <summary>
    /// Delete an album
    /// </summary>
    /// <param name="id">Album ID to delete</param>
    /// <response code="204">Album deleted successfully</response>
    /// <response code="404">Album not found</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteAlbumCommand { AlbumId = id });
        return NoContent();
    }

    /// <summary>
    /// Search albums by artist's full name
    /// </summary>
    /// <param name="artistName">Artist's full name to search for</param>
    /// <returns>List of albums by the specified artist</returns>
    /// <response code="200">Returns the list of albums by the artist</response>
    /// <response code="400">Invalid artist name</response>
    [HttpGet("by-artist-name/{artistName}")]
    public async Task<ActionResult<IEnumerable<AlbumGeneralDto>>> GetByArtistFullName(string artistName)
    {
        if (string.IsNullOrWhiteSpace(artistName))
        {
            return BadRequest("Artist name cannot be empty");
        }

        var albums = await _mediator.Send(new GetAlbumsByArtistFullNameQuery { ArtistFullName = artistName });
        return Ok(albums);
    }
}