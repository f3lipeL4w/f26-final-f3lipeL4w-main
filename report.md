### Implementation

I implemented Playlist1 using a built-in C# List<Song>.

The list stores songs in playlist order. I used an integer index to
keep track of the next song that should play.

The implementation supports all eight IPlaylist methods.

### Functional Testing

I created NUnit tests to verify:

- Adding songs
- Removing matching songs
- Playing songs in order
- Resetting playback
- Moving songs up and down
- Displaying playlist length
- Allowing duplicate songs
- Handling empty playlists
- Handling missing songs
- Handling invalid movement operations

### Edge Cases

I tested empty playlists, duplicate songs, missing songs,
movement at the beginning and end of the playlist, and
playback after the final song.

### Assumptions

Songs are matched using their title and artist.
Song length is not used to identify a song.

Duplicate songs are allowed. Playlist operations affect
the first matching song.

### Challenges

One challenge was maintaining the playback position when
songs are removed or moved. I used a playback index to
track the next song and adjusted it when the playlist changes.
---

## Week 12: Linked-List Implementation and Performance Comparison

### Playlist2 Implementation

For Week 12, I added `Playlist2` using C#'s built-in `LinkedList<Song>` instead of a `List<Song>`. The linked list stores songs in playlist order. I use a linked-list node to keep track of the next song to play. The implementation supports all methods in `IPlaylist`, including adding, removing, playing, resetting, moving songs, displaying the playlist, and reporting its length.

Song matching follows the same rules as `Playlist1`: a song is matched by its title and artist, and a search can use either or both fields. When duplicate songs match, remove and move operations affect the first matching song in playlist order. Duplicate songs are allowed.

### Functional Testing

I updated the NUnit functional tests so the same test cases run against both `Playlist1` and `Playlist2`. The tests cover normal operations and the required edge cases, including an empty playlist, resetting an empty playlist, removing and moving songs that are not found, moving the first or last song beyond the playlist boundaries, playback after the final song, adding a song after playback is exhausted, and duplicate songs.

### Performance Testing

I added a comparison that runs the same `AddSong`, `RemoveSong`, and `MoveSongUp` operations against both implementations. The tests use playlist sizes of 1,000, 10,000, and 50,000 songs. Remove and move operations target the last song so both implementations must search through most of the playlist. Each operation is repeated and the average elapsed time is printed in microseconds.

The performance test results need to be collected on the computer running the tests. I have not entered timing values here because measurements vary by computer and execution environment. After running the performance test, I will use its output to describe which implementation was faster for each operation and whether the results matched the expected trade-offs.

### Initial Expectations

Adding to the end of a linked list should be efficient because `LinkedList<T>` maintains its last node. However, finding a song by title and artist still requires searching from the beginning, so remove and move operations include an O(n) search. A `List<Song>` also adds at the end efficiently in typical cases and has better cache locality, while removing or moving an item requires shifting elements. The measured results will help show how these trade-offs affect this playlist.
