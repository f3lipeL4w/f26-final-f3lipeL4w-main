# Playlist Final Project

This repository compares three implementations of the same playlist feature using the shared `IPlaylist` interface.

## Implementations

- `Playlist1/Playlist1.cs` — ordered `List<Song>` implementation.
- `Playlist2/Playlist2.cs` — `LinkedList<Song>` implementation.
- `Playlist3/Playlist3.cs` — ordered list with dictionary indexes by title, artist, and title/artist.
- `Common/` — shared `Song`, `IPlaylist`, and console `Menu` types.
- `PlaylistTests/` — parameterized functional tests and a performance comparison for all three implementations.
- `report.md` — implementation descriptions, complexity discussion, benchmark table, trade-offs, and recommendation.

## Run the application

Run any implementation from the repository root:

```bash
dotnet run --project Playlist1
dotnet run --project Playlist2
dotnet run --project Playlist3
```

## Run tests and benchmarks

```bash
dotnet test final-project-performance.sln
```

The NUnit performance test prints timing results for playlist sizes 1,000, 10,000, and 50,000. It compares the same operations using the same setup and repetitions. Copy the results from your own machine into `report.md`; execution times vary by computer and .NET runtime.
