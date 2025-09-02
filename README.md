# 🎵 Music Library API - Clean Architecture

A modern, well-structured Music Library API built with .NET 8 and Clean Architecture principles.

## 🏗️ Architecture Overview

This project follows Clean Architecture principles with clear separation of concerns:

```
MusicLibrary/
├── src/
│   ├── MusicLibrary.Domain/          # Entities, Value Objects, Domain Services
│   ├── MusicLibrary.Application/      # Use Cases, DTOs, Interfaces
│   ├── MusicLibrary.Infrastructure/   # Data Access, External Services
│   └── MusicLibrary.API/             # Controllers, Middleware
├── tests/
│   ├── MusicLibrary.Domain.Tests/
│   ├── MusicLibrary.Application.Tests/
│   └── MusicLibrary.API.Tests/
└── MusicLibrary.sln
```

## 🎯 Features

- **Clean Architecture**: Separation of concerns with dependency inversion
- **Entity Framework Core**: SQLite database with code-first approach
- **Domain-Driven Design**: Rich domain models with business logic
- **RESTful API**: Standard HTTP endpoints for CRUD operations
- **Swagger Documentation**: Interactive API documentation
- **Validation**: Domain-level validation with proper error handling
- **Async/Await**: Full asynchronous operations throughout the stack

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- SQLite (included with EF Core)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MusicLibrary
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the API**
   ```bash
   cd src/MusicLibrary.API
   dotnet run
   ```

5. **Access the API**
   - **API Base URL**: `http://localhost:5000`
   - **Swagger UI**: `http://localhost:5000/swagger`

## 📚 API Endpoints

### Artists

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/artists` | Get all artists |
| GET | `/api/artists/{id}` | Get artist by ID |
| POST | `/api/artists` | Create new artist |
| PUT | `/api/artists/{id}` | Update artist |
| DELETE | `/api/artists/{id}` | Delete artist |
| GET | `/api/artists/by-country/{country}` | Get artists by country |
| GET | `/api/artists/by-pseudonym/{pseudonym}` | Get artist by pseudonym |
| GET | `/api/artists/search?q={term}` | Search artists by name |

### Albums

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/albums` | Get all albums |
| GET | `/api/albums/{id}` | Get album by ID |
| POST | `/api/albums` | Create new album |
| PUT | `/api/albums/{id}` | Update album |
| DELETE | `/api/albums/{id}` | Delete album |
| GET | `/api/albums/by-artist/{artistId}` | Get albums by artist |
| GET | `/api/albums/by-genre/{genre}` | Get albums by genre |
| GET | `/api/albums/by-year/{year}` | Get albums by release year |

### Tracks

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tracks` | Get all tracks |
| GET | `/api/tracks/{id}` | Get track by ID |
| POST | `/api/tracks` | Create new track |
| PUT | `/api/tracks/{id}` | Update track |
| DELETE | `/api/tracks/{id}` | Delete track |
| GET | `/api/tracks/by-album/{albumId}` | Get tracks by album |
| GET | `/api/tracks/by-genre/{genre}` | Get tracks by genre |
| GET | `/api/tracks/search?q={term}` | Search tracks by title |

## 📝 Data Models

### Artist
```json
{
  "artistId": 1,
  "firstName": "Anna",
  "lastName": "Ivanova",
  "pseudonym": "AniV",
  "country": "Bulgaria"
}
```

### Album
```json
{
  "albumId": 1,
  "title": "Neon Nights",
  "genre": "Electronic",
  "releaseDate": "2022-05-10T00:00:00Z",
  "artistId": 1
}
```

### Track
```json
{
  "trackId": 1,
  "title": "Afterglow",
  "durationInSeconds": 204,
  "genre": "Electronic",
  "albumId": 1
}
```

## 🔧 Complex Queries

### 1. Albums by Artist with Track Details
```
GET /api/albums/by-artist/{artistId}/with-tracks
```
Returns all albums for a specific artist, including detailed track information.

### 2. Tracks by Genre with Album and Artist Details
```
GET /api/tracks/by-genre/{genre}/with-details
```
Returns all tracks of a specific genre, including album and artist information.

## ✅ Validation Rules

### Track Duration
- Must be greater than zero (positive number)

### Album Release Date
- Cannot be set to a future date

### Required Fields
- All entity properties are required and validated at the domain level

## 🧪 Testing

Run the test suite:
```bash
dotnet test
```

## 🏗️ Project Structure Details

### Domain Layer
- **Entities**: Core business objects (Artist, Album, Track, TrackArtist)
- **Interfaces**: Repository contracts
- **Domain Logic**: Business rules and validation

### Application Layer
- **DTOs**: Data Transfer Objects for API communication
- **Interfaces**: Service contracts
- **Services**: Application business logic and orchestration

### Infrastructure Layer
- **Data**: Entity Framework DbContext and configurations
- **Repositories**: Data access implementations
- **External Services**: Third-party integrations (if any)

### API Layer
- **Controllers**: HTTP endpoint handlers
- **Middleware**: CORS, authentication, etc.
- **Configuration**: Dependency injection setup

## 🚀 Deployment

The API is configured to run on:
- **HTTP**: `http://localhost:5000`
- **Database**: SQLite (file-based, no external dependencies)

For production deployment:
1. Update connection strings in `appsettings.json`
2. Configure proper CORS policies
3. Add authentication/authorization
4. Use a production database (SQL Server, PostgreSQL)

## 🤝 Contributing

1. Follow Clean Architecture principles
2. Add tests for new functionality
3. Maintain separation of concerns
4. Use meaningful names for classes and methods
5. Document complex business logic

## 📄 License

This project is licensed under the MIT License.

## 🆘 Support

For questions or issues:
1. Check the Swagger documentation
2. Review the test cases
3. Examine the domain models and validation rules
4. Check the API response for validation errors

---

**Happy coding! 🎵✨**
