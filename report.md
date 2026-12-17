# Playlist Final Project Report

## Project Goal

This project implements the same playlist behavior with three different internal approaches. Each class implements the shared `IPlaylist` interface so the calling code can use the implementations without changing its behavior.

## Playlist1: Array/List Implementation

`Playlist1` stores songs in a C# `List<Song>`. The list maintains the order in which songs appear and an integer index identifies the next song to play. Adding to the end is amortized O(1). Finding a song by title or artist is O(n). Removing or moving a song also requires a search and may shift list elements, so those operations are O(n). The list is straightforward to read and maintain and has good memory locality. Its main weakness is that insertions/removals near the beginning or middle require shifting later elements.

## Playlist2: Linked-List Implementation

`Playlist2` stores songs in a C# `LinkedList<Song>` and keeps a node reference to the next song to play. Once a node is found, removing or moving it and adding it before/after another known node are O(1). However, this interface searches by title and/or artist rather than providing a node, so finding the matching song is O(n). Appending is O(1). The linked list avoids shifting elements, but each node uses additional memory and traversal has poorer cache locality than a list. The implementation is more involved because playback is represented by a node rather than an integer index.

## Playlist3: Dictionary-Indexed Implementation

`Playlist3` uses a `List<Song>` to preserve playlist order and dictionaries that index songs by title, artist, and the title/artist pair. The dictionaries narrow the matching candidates and preserve the first-match behavior for duplicates. The ordered list remains necessary for displaying the playlist and implementing move/playback behavior. Adding a song updates the list and three indexes. Removing a song looks up the matching index bucket, removes the first match, and updates the indexes. Moving a song changes its list position and rebuilds the indexes so their candidate order continues to match playlist order.

This is a dictionary-based hybrid rather than a pure dictionary. Dictionary bucket lookup is expected O(1), but this implementation currently uses `List.IndexOf` to translate the selected candidate back to its position in the ordered list. Therefore complete remove/search operations are still O(n) in the worst case. Moving a song is O(n) because list elements shift and the indexes are rebuilt. The extra indexes consume additional memory and add maintenance complexity. This design demonstrates how a dictionary can support lookup while another structure preserves order, but the current interface and order requirements limit the performance gain.

## Shared Behavior and Functional Tests

The three implementations use the same `IPlaylist` contract. A song matches a search when the supplied title and/or artist fields match exactly; an empty search does not match anything. Song length is not part of matching. Duplicate songs are allowed, and operations affect the first matching song in playlist order.

The parameterized NUnit tests run the same cases against `Playlist1`, `Playlist2`, and `Playlist3`. They cover adding, length, playback order, playback exhaustion, reset, removing existing and missing songs, partial title/artist matching, duplicate handling, movement boundaries, moving the next song, removal before the next song, and null input to `AddSong`.

Run the functional and performance tests from the repository root with:

```bash
dotnet test final-project-performance.sln
```

The performance test is included in the test project and prints average elapsed microseconds for the same operations and playlist sizes across all three implementations. Because `IPlaylist` does not expose a standalone search method, the `RemoveSong` benchmark measures lookup plus removal; `MoveSongUp` and `MoveSongDown` also include the lookup needed to find their target.

## Performance Comparison

The benchmark uses playlist sizes of 1,000, 10,000, and 50,000 songs. It performs the same operation on each implementation, excludes playlist construction from the timed interval, performs a warm-up, and averages 20 timed repetitions. Remove targets the last matching song; move-up targets the last song; move-down targets the first song. These positions make the search and movement costs visible. Results depend on the machine and runtime, so timing values must be collected by running the benchmark in the submission environment rather than invented or copied from another computer.

| Playlist size | Operation | Playlist1 List (µs) | Playlist2 LinkedList (µs) | Playlist3 Dictionary-indexed (µs) |
|---:|---|---:|---:|---:|
 1000 | AddSong (end)               |         0.26 |         0.26 |         0.55
       1000 | RemoveSong (last match)    |        43.73 |        32.95 |         9.05
       1000 | MoveSongUp (last song)     |        32.58 |        36.46 |       309.36
       1000 | MoveSongDown (first song)  |         0.93 |         1.22 |       330.09
       1000 | PlayNext                  |         0.36 |         0.34 |         0.89
      10000 | AddSong (end)               |         0.37 |         0.48 |         1.58
      10000 | RemoveSong (last match)    |       209.88 |       187.72 |       111.60
      10000 | MoveSongUp (last song)     |       218.12 |       239.57 |      8118.48
      10000 | MoveSongDown (first song)  |         4.83 |         2.82 |      8611.02
      10000 | PlayNext                  |         0.32 |         0.91 |         1.23
      50000 | AddSong (end)               |         1.12 |         1.25 |         1.54
      50000 | RemoveSong (last match)    |       861.35 |       835.30 |       402.01
      50000 | MoveSongUp (last song)     |       813.86 |       960.02 |     38204.28
      50000 | MoveSongDown (first song)  |        22.48 |         5.53 |     34890.29
      50000 | PlayNext                  |         1.21 |         1.45 |         1.52

### Expected Big-O Summary

| Operation | Playlist1: List | Playlist2: LinkedList | Playlist3: Dictionary-indexed |
|---|---:|---:|---:|
| Add at end | Amortized O(1) | O(1) | O(1) expected index update plus list append |
| Find matching song | O(n) | O(n) | O(1) bucket lookup, but O(n) to find its ordered-list position |
| Remove matching song | O(n) | O(n) search + O(1) unlink | O(n) overall due to ordered-list position lookup/shifting |
| Move matching song | O(n) | O(n) search + O(1) relink (plus traversal for playback position) | O(n) list movement and index rebuild |
| Play next | O(1) | O(1) | O(1) |
| Reset | O(1) | O(1) | O(1) |

### Trade-offs Observed

The list is the simplest implementation and provides efficient sequential access, display, and playback. The linked list makes the physical move/removal of a known node inexpensive, but this application usually has to search for a song first. The dictionary-indexed version makes candidate lookup more targeted, but maintaining a separate ordered playlist means it still has linear work for some operations and uses more memory. A data structure's theoretical advantage only helps when the application's access pattern can use it directly.

## Final Recommendation

For this playlist feature, I would choose `Playlist1` using `List<Song>` unless real performance measurements show that the application has a substantially different workload. A playlist is fundamentally ordered, users frequently view and play songs sequentially, and the list implementation is the easiest to understand and maintain. Its O(n) search and movement costs are acceptable for typical personal playlists, and its contiguous storage is efficient for iteration.

I would reconsider this choice if production profiling showed very large playlists with frequent arbitrary insertions/removals, or if the product required frequent lookup by a stable song ID. In that case, a dictionary keyed by a unique song ID could provide direct lookup while a separate ordered structure preserves playlist order. The current title/artist matching rules permit partial searches and duplicates, so a dictionary cannot eliminate all searching without changing the interface or adding a stable unique identifier.

## Peer Review

I do not recall having a peer review besides in the comment section, i made a few changes based in the feedback i received.