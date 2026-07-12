# MovieListApp

A cross-platform mobile application for managing personal movie watchlists. Built with **.NET MAUI** (frontend) and **ASP.NET Core** (backend).

---

## Project Overview

MovieListApp lets users browse curated movies by genre, search the OMDB movie database, and organise movies into custom lists with personal ratings and notes.

### Solution Structure

| Project | Description |
|---|---|
| `MovieListApp/` | .NET MAUI app targeting Android, iOS, and macOS |
| `MovieListApp.Api/` | ASP.NET Core minimal API backend with SQLite |
| `MovieListApp.Tests/` | xUnit integration and unit tests for the API |

---

## Architecture

### Frontend — .NET MAUI

The app follows the **MVVM** (Model–View–ViewModel) pattern using [CommunityToolkit.Mvvm](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/) for source-generated commands and observable properties.

Navigation is handled via **.NET MAUI Shell** with three tabs:

- **Home** — Curated movie posters grouped by genre (Action, Comedy, Drama, Sci-Fi, Horror, Animation, Thriller), fetched from OMDB on first load.
- **Search** — Live title search against the OMDB API.
- **My Lists** — User-created watchlists with the ability to add, rate, and annotate movies.

Dependency injection is configured in `MauiProgram.cs`. Singleton ViewModels (`HomeViewModel`, `ListsViewModel`) retain state across tab switches; transient ViewModels are created fresh on each navigation.

### Backend — ASP.NET Core Minimal API

A lightweight REST API that persists watchlists to a local **SQLite** database via **Entity Framework Core**.

#### Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/lists` | Return all lists with their movies |
| `GET` | `/api/lists/{id}` | Return a single list |
| `POST` | `/api/lists` | Create a new list |
| `DELETE` | `/api/lists/{id}` | Delete a list and its movies |
| `POST` | `/api/lists/{id}/movies` | Add a movie to a list |
| `DELETE` | `/api/lists/{id}/movies/{imdbId}` | Remove a movie from a list |

The database schema is created automatically on startup via `EnsureCreated()`. Movies are cascade-deleted when their parent list is removed.

### External API — OMDB

Movie metadata (titles, posters, ratings, plot) is fetched from the [Open Movie Database API](https://www.omdbapi.com/). The API key is embedded in `OmdbService.cs`.

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [.NET MAUI workload](https://learn.microsoft.com/en-us/dotnet/maui/get-started/installation): `dotnet workload install maui`
- A connected Android/iOS device or simulator

---

## Running the App

> **Important:** The backend API must be running before launching the MAUI app. Without it, list operations (load, create, delete, add movie) will fail.

### 1. Start the Backend

```bash
dotnet run --project MovieListApp.Api/MovieListApp.Api.csproj
```

The API listens on `http://localhost:5293`. The SQLite database file (`movielists.db`) is created automatically in the API project directory.

### 2. Launch the MAUI App

```bash
# Android emulator
dotnet build MovieListApp/MovieListApp.csproj -t:Run -f net9.0-android

# iOS simulator (macOS only)
dotnet build MovieListApp/MovieListApp.csproj -t:Run -f net9.0-ios

# macOS
dotnet build MovieListApp/MovieListApp.csproj -t:Run -f net9.0-maccatalyst
```

---

## Running the Tests

```bash
dotnet test MovieListApp.Tests/MovieListApp.Tests.csproj
```

The test suite spins up the full API in-process using `WebApplicationFactory` and an isolated per-test SQLite database, so no running backend is required.

---

## Technology Stack

| Layer | Technology |
|---|---|
| Mobile frontend | .NET MAUI 9 |
| MVVM framework | CommunityToolkit.Mvvm 8 |
| Backend | ASP.NET Core 9 Minimal API |
| ORM | Entity Framework Core 9 |
| Database | SQLite |
| Movie data | OMDB API |
| Testing | xUnit, `WebApplicationFactory` |
