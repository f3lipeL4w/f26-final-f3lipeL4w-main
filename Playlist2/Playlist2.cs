using System;
using System.Collections.Generic;

/// <summary>
/// Playlist implementation backed by a doubly linked list.
/// </summary>
public class Playlist2 : IPlaylist
{
    private readonly LinkedList<Song> songs = new LinkedList<Song>();
    // Points to the next song to play. A null value means playback is exhausted.
    private LinkedListNode<Song>? nextSong;

    private static bool Matches(Song storedSong, Song searchSong)
    {
        bool hasTitle = !string.IsNullOrWhiteSpace(searchSong.Title);
        bool hasArtist = !string.IsNullOrWhiteSpace(searchSong.Artist);

        if (!hasTitle && !hasArtist)
            return false;

        return (!hasTitle || storedSong.Title == searchSong.Title) &&
               (!hasArtist || storedSong.Artist == searchSong.Artist);
    }

    private LinkedListNode<Song>? FindSong(Song song)
    {
        if (song == null)
            return null;

        LinkedListNode<Song>? current = songs.First;
        while (current != null)
        {
            if (Matches(current.Value, song))
                return current;
            current = current.Next;
        }

        return null;
    }

    public void AddSong(Song song)
    {
        if (song == null)
            throw new ArgumentNullException(nameof(song));

        LinkedListNode<Song> added = songs.AddLast(song);
        // Adding after playback was exhausted makes the new song playable.
        if (nextSong == null)
            nextSong = added;
    }

    public bool RemoveSong(Song song)
    {
        LinkedListNode<Song>? found = FindSong(song);
        if (found == null)
            return false;

        if (found == nextSong)
            nextSong = found.Next;

        songs.Remove(found);
        return true;
    }

    public Song? PlayNext()
    {
        if (nextSong == null)
            return null;

        Song song = nextSong.Value;
        nextSong = nextSong.Next;
        return song;
    }

    public void Reset()
    {
        nextSong = songs.First;
    }

    private int GetNextSongIndex()
    {
        if (nextSong == null)
            return songs.Count;

        int index = 0;
        LinkedListNode<Song>? current = songs.First;
        while (current != null && current != nextSong)
        {
            index++;
            current = current.Next;
        }
        return index;
    }

    private LinkedListNode<Song>? GetNodeAt(int index)
    {
        LinkedListNode<Song>? current = songs.First;
        for (int i = 0; i < index && current != null; i++)
            current = current.Next;
        return current;
    }

    public bool MoveSongUp(Song song)
    {
        LinkedListNode<Song>? found = FindSong(song);
        if (found == null || found.Previous == null)
            return false;

        int index = 0;
        LinkedListNode<Song>? current = songs.First;
        while (current != found)
        {
            index++;
            current = current!.Next;
        }

        int nextIndex = GetNextSongIndex();
        LinkedListNode<Song> previous = found.Previous;
        songs.Remove(found);
        songs.AddBefore(previous, found);

        if (index == nextIndex - 1)
            nextIndex--; // Keep the cursor immediately after the moved, most-recently-played song.
        else if (index == nextIndex)
            nextIndex++; // The moved next song is now before the cursor.
        nextSong = GetNodeAt(nextIndex);
        return true;
    }

    public bool MoveSongDown(Song song)
    {
        LinkedListNode<Song>? found = FindSong(song);
        if (found == null || found.Next == null)
            return false;

        int index = 0;
        LinkedListNode<Song>? current = songs.First;
        while (current != found)
        {
            index++;
            current = current!.Next;
        }

        int nextIndex = GetNextSongIndex();
        LinkedListNode<Song> next = found.Next;
        songs.Remove(found);
        songs.AddAfter(next, found);

        if (index == nextIndex - 1)
            nextIndex++;
        nextSong = GetNodeAt(nextIndex);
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

    public int Length()
    {
        return songs.Count;
    }
}
