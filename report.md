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