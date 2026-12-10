using NUnit.Framework;

[TestFixture(typeof(Playlist1))]
[TestFixture(typeof(Playlist2))]
public class FunctionalTests<TPlaylist> where TPlaylist : IPlaylist, new()
{
    private IPlaylist playlist = null!;

    private static Song CreateSong(string title, string artist)
    {
        return new Song { Title = title, Artist = artist, Length = 180 };
    }

    [SetUp]
    public void Setup()
    {
        playlist = new TPlaylist();
    }

    [Test]
    public void AddSong_IncreasesLength()
    {
        playlist.AddSong(CreateSong("Song A", "Artist A"));
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    [Test]
    public void RemoveSong_RemovesFirstMatchingSong()
    {
        Song first = CreateSong("Song A", "Artist A");
        playlist.AddSong(first);
        playlist.AddSong(CreateSong("Song A", "Artist A"));

        Assert.That(playlist.RemoveSong(CreateSong("Song A", "Artist A")), Is.True);
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    [Test]
    public void RemoveSong_ReturnsFalseWhenMissing()
    {
        Assert.That(playlist.RemoveSong(CreateSong("Missing", "Artist")), Is.False);
    }

    [Test]
    public void PlayNext_ReturnsSongsInOrderThenNull()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");
        playlist.AddSong(first);
        playlist.AddSong(second);

        Assert.That(playlist.PlayNext(), Is.SameAs(first));
        Assert.That(playlist.PlayNext(), Is.SameAs(second));
        Assert.That(playlist.PlayNext(), Is.Null);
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
    public void Reset_RestartsPlayback()
    {
        Song first = CreateSong("A", "Artist");
        playlist.AddSong(first);
        playlist.PlayNext();
        playlist.Reset();
        Assert.That(playlist.PlayNext(), Is.SameAs(first));
    }

    [Test]
    public void MoveSongUp_ChangesOrder()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");
        playlist.AddSong(first);
        playlist.AddSong(second);

        Assert.That(playlist.MoveSongUp(second), Is.True);
        Assert.That(playlist.PlayNext(), Is.SameAs(second));
    }

    [Test]
    public void MoveSongDown_ChangesOrder()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");
        playlist.AddSong(first);
        playlist.AddSong(second);

        Assert.That(playlist.MoveSongDown(first), Is.True);
        Assert.That(playlist.PlayNext(), Is.SameAs(second));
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
    public void MoveSong_ReturnsFalseWhenSongIsMissing()
    {
        playlist.AddSong(CreateSong("A", "Artist"));
        Song missing = CreateSong("Missing", "Artist");
        Assert.That(playlist.MoveSongUp(missing), Is.False);
        Assert.That(playlist.MoveSongDown(missing), Is.False);
    }

    [Test]
    public void AddSong_AfterPlaybackIsExhaustedCanBePlayed()
    {
        playlist.AddSong(CreateSong("A", "Artist"));
        Assert.That(playlist.PlayNext(), Is.Not.Null);
        Assert.That(playlist.PlayNext(), Is.Null);

        Song added = CreateSong("B", "Artist");
        playlist.AddSong(added);
        Assert.That(playlist.PlayNext(), Is.SameAs(added));
    }

    [Test]
    public void RemoveSong_WithDuplicatesRemovesOnlyFirstMatch()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("A", "Artist");
        second.Length = 240;
        playlist.AddSong(first);
        playlist.AddSong(second);

        Assert.That(playlist.RemoveSong(CreateSong("A", "Artist")), Is.True);
        playlist.Reset();
        Assert.That(playlist.PlayNext(), Is.SameAs(second));
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    [Test]
    public void DuplicateSongsAreAllowed()
    {
        Song song = CreateSong("A", "Artist");
        playlist.AddSong(song);
        playlist.AddSong(song);
        Assert.That(playlist.Length(), Is.EqualTo(2));
    }

    [Test]
    public void MovingNextSongDownMakesTheFollowingSongPlayFirst()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");
        Song third = CreateSong("C", "Artist");
        playlist.AddSong(first);
        playlist.AddSong(second);
        playlist.AddSong(third);
        playlist.PlayNext(); // A has played; B is next.

        Assert.That(playlist.MoveSongDown(second), Is.True);
        Assert.That(playlist.PlayNext(), Is.SameAs(third));
    }
}
