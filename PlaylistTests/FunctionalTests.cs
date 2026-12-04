
using NUnit.Framework;

[TestFixture]
public class FunctionalTests
{
    private IPlaylist playlist = null!;

    private Song CreateSong(string title, string artist)
    {
        return new Song
        {
            Title = title,
            Artist = artist,
            Length = 180
        };
    }

    [SetUp]
    public void Setup()
    {
        playlist = new Playlist1();
    }

    [Test]
    public void AddSong_IncreasesLength()
    {
        playlist.AddSong(CreateSong("Song A", "Artist A"));
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    [Test]
    public void RemoveSong_RemovesMatchingSong()
    {
        Song song = CreateSong("Song A", "Artist A");
        playlist.AddSong(song);

        Assert.That(playlist.RemoveSong(song), Is.True);
        Assert.That(playlist.Length(), Is.EqualTo(0));
    }

    [Test]
    public void RemoveSong_ReturnsFalseWhenMissing()
    {
        Assert.That(
            playlist.RemoveSong(CreateSong("Missing", "Artist")),
            Is.False);
    }

    [Test]
    public void PlayNext_ReturnsSongsInOrder()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");

        playlist.AddSong(first);
        playlist.AddSong(second);

        Assert.That(playlist.PlayNext(), Is.EqualTo(first));
        Assert.That(playlist.PlayNext(), Is.EqualTo(second));
        Assert.That(playlist.PlayNext(), Is.Null);
    }

    [Test]
    public void Reset_RestartsPlayback()
    {
        Song first = CreateSong("A", "Artist");
        playlist.AddSong(first);

        playlist.PlayNext();
        playlist.Reset();

        Assert.That(playlist.PlayNext(), Is.EqualTo(first));
    }

    [Test]
    public void MoveSongUp_ChangesOrder()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");

        playlist.AddSong(first);
        playlist.AddSong(second);

        Assert.That(playlist.MoveSongUp(second), Is.True);
        Assert.That(playlist.PlayNext(), Is.EqualTo(second));
    }

    [Test]
    public void MoveSongDown_ChangesOrder()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");

        playlist.AddSong(first);
        playlist.AddSong(second);

        Assert.That(playlist.MoveSongDown(first), Is.True);
        Assert.That(playlist.PlayNext(), Is.EqualTo(second));
    }

    [Test]
    public void PlayNext_EmptyPlaylistReturnsNull()
    {
        Assert.That(playlist.PlayNext(), Is.Null);
    }

    [Test]
    public void Reset_EmptyPlaylistDoesNotThrow()
    {
        Assert.DoesNotThrow(() => playlist.Reset());
    }

    [Test]
    public void MoveFirstSongUpReturnsFalse()
    {
        Song song = CreateSong("A", "Artist");
        playlist.AddSong(song);

        Assert.That(playlist.MoveSongUp(song), Is.False);
    }

    [Test]
    public void MoveLastSongDownReturnsFalse()
    {
        Song song = CreateSong("A", "Artist");
        playlist.AddSong(song);

        Assert.That(playlist.MoveSongDown(song), Is.False);
    }

    [Test]
    public void DuplicateSongsAreAllowed()
    {
        Song song = CreateSong("A", "Artist");

        playlist.AddSong(song);
        playlist.AddSong(song);

        Assert.That(playlist.Length(), Is.EqualTo(2));
    }
}
