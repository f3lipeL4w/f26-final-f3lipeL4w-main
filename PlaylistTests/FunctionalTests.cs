using NUnit.Framework;

[TestFixture(typeof(Playlist1))]
[TestFixture(typeof(Playlist2))]
[TestFixture(typeof(Playlist3))]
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
    public void Length_EmptyPlaylistIsZero()
    {
        Assert.That(playlist.Length(), Is.Zero);
    }

    [Test]
    public void ShowPlaylist_EmptyPlaylistDisplaysEmptyMessage()
    {
        var original = System.Console.Out;
        using var writer = new System.IO.StringWriter();
        try
        {
            System.Console.SetOut(writer);
            playlist.ShowPlaylist();
        }
        finally
        {
            System.Console.SetOut(original);
        }
        Assert.That(writer.ToString(), Does.Contain("Empty Playlist"));
    }

    [Test]
    public void ShowPlaylist_DisplaysSongsInPlaylistOrder()
    {
        playlist.AddSong(CreateSong("First", "Artist"));
        playlist.AddSong(CreateSong("Second", "Artist"));
        var original = System.Console.Out;
        using var writer = new System.IO.StringWriter();
        try
        {
            System.Console.SetOut(writer);
            playlist.ShowPlaylist();
        }
        finally
        {
            System.Console.SetOut(original);
        }
        string output = writer.ToString();
        Assert.That(output.IndexOf("First", System.StringComparison.Ordinal), Is.LessThan(output.IndexOf("Second", System.StringComparison.Ordinal)));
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
    public void RemoveSong_CanMatchByTitleOnly()
    {
        Song stored = CreateSong("Song A", "Artist A");
        playlist.AddSong(stored);
        Assert.That(playlist.RemoveSong(new Song { Title = "Song A" }), Is.True);
        Assert.That(playlist.Length(), Is.Zero);
    }

    [Test]
    public void RemoveSong_CanMatchByArtistOnly()
    {
        Song stored = CreateSong("Song A", "Artist A");
        playlist.AddSong(stored);
        Assert.That(playlist.RemoveSong(new Song { Artist = "Artist A" }), Is.True);
        Assert.That(playlist.Length(), Is.Zero);
    }

    [Test]
    public void RemoveSong_WithNoSearchFieldsReturnsFalse()
    {
        playlist.AddSong(CreateSong("Song A", "Artist A"));
        Assert.That(playlist.RemoveSong(new Song()), Is.False);
        Assert.That(playlist.Length(), Is.EqualTo(1));
    }

    [Test]
    public void RemoveSong_BeforeNextSongPreservesNextSong()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");
        Song third = CreateSong("C", "Artist");
        playlist.AddSong(first);
        playlist.AddSong(second);
        playlist.AddSong(third);
        Assert.That(playlist.PlayNext(), Is.SameAs(first));
        Assert.That(playlist.RemoveSong(second), Is.True);
        Assert.That(playlist.PlayNext(), Is.SameAs(third));
    }

    [Test]
    public void MoveSongUp_UsesFirstMatchingDuplicate()
    {
        Song first = CreateSong("Duplicate", "Artist");
        Song middle = CreateSong("Middle", "Artist");
        Song duplicate = CreateSong("Duplicate", "Artist");
        playlist.AddSong(first);
        playlist.AddSong(middle);
        playlist.AddSong(duplicate);
        Assert.That(playlist.MoveSongUp(new Song { Title = "Duplicate", Artist = "Artist" }), Is.False);
        // The first duplicate is already at the beginning, so the second is not moved.
        Assert.That(playlist.Length(), Is.EqualTo(3));
    }

    [Test]
    public void AddSong_NullThrowsArgumentNullException()
    {
        Assert.Throws<System.ArgumentNullException>(() => playlist.AddSong(null!));
    }

    [Test]
    public void MovingNextSongUpKeepsCursorAfterPreviouslyPlayedSong()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");
        Song third = CreateSong("C", "Artist");
        playlist.AddSong(first);
        playlist.AddSong(second);
        playlist.AddSong(third);
        Assert.That(playlist.PlayNext(), Is.SameAs(first));

        Assert.That(playlist.MoveSongUp(second), Is.True);
        // The cursor stays immediately after A; B was moved before that cursor.
        Assert.That(playlist.PlayNext(), Is.SameAs(third));
    }

    [Test]
    public void MovingMostRecentlyPlayedSongDownMovesCursorWithIt()
    {
        Song first = CreateSong("A", "Artist");
        Song second = CreateSong("B", "Artist");
        Song third = CreateSong("C", "Artist");
        playlist.AddSong(first);
        playlist.AddSong(second);
        playlist.AddSong(third);
        Assert.That(playlist.PlayNext(), Is.SameAs(first));

        Assert.That(playlist.MoveSongDown(first), Is.True);
        Assert.That(playlist.PlayNext(), Is.SameAs(third));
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
