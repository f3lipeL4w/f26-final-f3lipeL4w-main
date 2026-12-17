using System;
using System.Collections.Generic;

/// <summary>
/// Dictionary-indexed playlist. A List preserves playback/display order while
/// dictionaries provide fast candidate lookup by title, artist, or both.
/// </summary>
public class Playlist3 : IPlaylist
{
    private readonly List<Song> songs = new();
    private readonly Dictionary<string, List<Song>> byTitle = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<Song>> byArtist = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Title, string Artist), List<Song>> byTitleAndArtist = new();
    private int nextSongIndex;

    private static string Key(string? value) => value ?? string.Empty;

    private static bool HasValue(string? value) => !string.IsNullOrWhiteSpace(value);

    private static void AddToIndex<TKey>(Dictionary<TKey, List<Song>> index, TKey key, Song song)
        where TKey : notnull
    {
        if (!index.TryGetValue(key, out List<Song>? bucket))
        {
            bucket = new List<Song>();
            index.Add(key, bucket);
        }
        bucket.Add(song);
    }

    private static void RemoveFromIndex<TKey>(Dictionary<TKey, List<Song>> index, TKey key, Song song)
        where TKey : notnull
    {
        if (!index.TryGetValue(key, out List<Song>? bucket))
            return;
        bucket.Remove(song);
        if (bucket.Count == 0)
            index.Remove(key);
    }

    private void IndexSong(Song song)
    {
        AddToIndex(byTitle, Key(song.Title), song);
        AddToIndex(byArtist, Key(song.Artist), song);
        AddToIndex(byTitleAndArtist, (Key(song.Title), Key(song.Artist)), song);
    }

    private void RebuildIndexes()
    {
        byTitle.Clear();
        byArtist.Clear();
        byTitleAndArtist.Clear();
        foreach (Song song in songs)
            IndexSong(song);
    }

    // The selected bucket is maintained in playlist order, so its first item
    // is the first matching song, including when duplicate songs exist.
    private int FindSongIndex(Song? search)
    {
        if (search == null)
            return -1;

        bool hasTitle = HasValue(search.Title);
        bool hasArtist = HasValue(search.Artist);
        if (!hasTitle && !hasArtist)
            return -1;

        List<Song>? candidates;
        if (hasTitle && hasArtist)
            byTitleAndArtist.TryGetValue((Key(search.Title), Key(search.Artist)), out candidates);
        else if (hasTitle)
            byTitle.TryGetValue(Key(search.Title), out candidates);
        else
            byArtist.TryGetValue(Key(search.Artist), out candidates);

        return candidates == null || candidates.Count == 0 ? -1 : songs.IndexOf(candidates[0]);
    }

    public void AddSong(Song song)
    {
        if (song == null)
            throw new ArgumentNullException(nameof(song));
        songs.Add(song);
        IndexSong(song);
    }

    public bool RemoveSong(Song song)
    {
        int index = FindSongIndex(song);
        if (index < 0)
            return false;

        Song removed = songs[index];
        songs.RemoveAt(index);
        RemoveFromIndex(byTitle, Key(removed.Title), removed);
        RemoveFromIndex(byArtist, Key(removed.Artist), removed);
        RemoveFromIndex(byTitleAndArtist, (Key(removed.Title), Key(removed.Artist)), removed);
        if (index < nextSongIndex)
            nextSongIndex--;
        return true;
    }

    public Song? PlayNext()
    {
        if (nextSongIndex >= songs.Count)
            return null;
        return songs[nextSongIndex++];
    }

    public void Reset() => nextSongIndex = 0;

    public bool MoveSongUp(Song song)
    {
        int index = FindSongIndex(song);
        if (index <= 0)
            return false;

        Song moving = songs[index];
        songs.RemoveAt(index);
        songs.Insert(index - 1, moving);
        if (index == nextSongIndex - 1)
            nextSongIndex--; // Keep the cursor after the moved, most-recently-played song.
        else if (index == nextSongIndex)
            nextSongIndex++; // The moved next song is now before the cursor.
        RebuildIndexes();
        return true;
    }

    public bool MoveSongDown(Song song)
    {
        int index = FindSongIndex(song);
        if (index < 0 || index >= songs.Count - 1)
            return false;

        Song moving = songs[index];
        songs.RemoveAt(index);
        songs.Insert(index + 1, moving);
        if (index == nextSongIndex - 1)
            nextSongIndex++;
        RebuildIndexes();
        return true;
    }

    public void ShowPlaylist()
    {
        if (songs.Count == 0)
        {
            Console.WriteLine("Empty Playlist");
            return;
        }

        foreach (Song song in songs)
            Console.WriteLine($"{song.Title} - {song.Artist} ({song.Length})");
    }

    public int Length() => songs.Count;
}
