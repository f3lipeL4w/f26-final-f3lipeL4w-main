
using System;
using System.Collections.Generic;

public class Playlist1 : IPlaylist
{
    private readonly List<Song> songs = new List<Song>();
    private int nextSongIndex = 0;

   
private bool Matches(Song first, Song second)
    {
    bool hasTitle = !string.IsNullOrWhiteSpace(second.Title);
    bool hasArtist = !string.IsNullOrWhiteSpace(second.Artist);

        if (!hasTitle && !hasArtist)
        return false;

    return (!hasTitle || first.Title == second.Title) &&
           (!hasArtist || first.Artist == second.Artist);
}

    private int FindSong(Song song)
    {
        if (song == null)
            return -1;

        for (int i = 0; i < songs.Count; i++)
        {
            if (Matches(songs[i], song))
                return i;
        }

        return -1;
    }


    public void AddSong(Song song)
    {
        if (song == null)
            throw new ArgumentNullException(nameof(song));

        songs.Add(song);
    }

    public bool RemoveSong(Song song)
    {
        int index = FindSong(song);

        if (index == -1)
            return false;

        songs.RemoveAt(index);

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

    public void Reset()
    {
        nextSongIndex = 0;
    }

    public bool MoveSongUp(Song song)
    {
        int index = FindSong(song);

        if (index <= 0)
            return false;

        Song moving = songs[index];
        songs.RemoveAt(index);
        songs.Insert(index - 1, moving);

        if (index == nextSongIndex - 1)
            nextSongIndex--; // The most recently played song moved with the cursor.
        else if (index == nextSongIndex)
            nextSongIndex++; // The next song crossed to the played side of the cursor.

        return true;
    }

    public bool MoveSongDown(Song song)
    {
        int index = FindSong(song);

        if (index == -1 || index >= songs.Count - 1)
            return false;

        Song moving = songs[index];
        songs.RemoveAt(index);
        songs.Insert(index + 1, moving);

        if (index == nextSongIndex - 1)
            nextSongIndex++;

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
        {
            Console.WriteLine(
                $"{song.Title} - {song.Artist} ({song.Length})");
        }
    }

    public int Length()
    {
        return songs.Count;
    }
}
