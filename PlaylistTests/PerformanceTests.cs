using System;
using System.Diagnostics;
using NUnit.Framework;

[TestFixture]
public class PerformanceTests
{
    private const int Repetitions = 20;
    private static readonly int[] PlaylistSizes = { 1000, 10000, 50000 };

    private static Song CreateSong(int number) => new()
    {
        Title = $"Song {number}",
        Artist = "Test Artist",
        Length = 180
    };

    private static IPlaylist CreatePlaylist<TPlaylist>(int size)
        where TPlaylist : IPlaylist, new()
    {
        IPlaylist playlist = new TPlaylist();
        for (int i = 0; i < size; i++)
            playlist.AddSong(CreateSong(i));
        return playlist;
    }

    private static double AverageMicroseconds(Func<IPlaylist> createPlaylist, Action<IPlaylist> operation)
    {
        operation(createPlaylist()); // Warm-up; setup is outside the timed region.
        long totalTicks = 0;
        for (int i = 0; i < Repetitions; i++)
        {
            IPlaylist playlist = createPlaylist();
            Stopwatch stopwatch = Stopwatch.StartNew();
            operation(playlist);
            stopwatch.Stop();
            totalTicks += stopwatch.ElapsedTicks;
        }
        return totalTicks * 1_000_000.0 / Stopwatch.Frequency / Repetitions;
    }

    private static void PrintRow<TPlaylist>(int size, Action<IPlaylist> operation)
        where TPlaylist : IPlaylist, new()
    {
        double elapsed = AverageMicroseconds(() => CreatePlaylist<TPlaylist>(size), operation);
        Console.Write($" | {elapsed,12:F2}");
    }

    [Test]
    public void CompareAllPlaylistImplementations()
    {
        Console.WriteLine("Average time per operation in microseconds (lower is faster)");
        Console.WriteLine("Size | Operation                 | Playlist1 List | Playlist2 LinkedList | Playlist3 Dictionary-indexed");

        foreach (int size in PlaylistSizes)
        {
            Console.Write($"{size,5} | AddSong (end)              ");
            PrintRow<Playlist1>(size, p => p.AddSong(CreateSong(size)));
            PrintRow<Playlist2>(size, p => p.AddSong(CreateSong(size)));
            PrintRow<Playlist3>(size, p => p.AddSong(CreateSong(size)));
            Console.WriteLine();

            Console.Write($"{size,5} | RemoveSong (last match)   ");
            PrintRow<Playlist1>(size, p => p.RemoveSong(CreateSong(size - 1)));
            PrintRow<Playlist2>(size, p => p.RemoveSong(CreateSong(size - 1)));
            PrintRow<Playlist3>(size, p => p.RemoveSong(CreateSong(size - 1)));
            Console.WriteLine();

            Console.Write($"{size,5} | MoveSongUp (last song)    ");
            PrintRow<Playlist1>(size, p => p.MoveSongUp(CreateSong(size - 1)));
            PrintRow<Playlist2>(size, p => p.MoveSongUp(CreateSong(size - 1)));
            PrintRow<Playlist3>(size, p => p.MoveSongUp(CreateSong(size - 1)));
            Console.WriteLine();

            Console.Write($"{size,5} | MoveSongDown (first song) ");
            PrintRow<Playlist1>(size, p => p.MoveSongDown(CreateSong(0)));
            PrintRow<Playlist2>(size, p => p.MoveSongDown(CreateSong(0)));
            PrintRow<Playlist3>(size, p => p.MoveSongDown(CreateSong(0)));
            Console.WriteLine();

            Console.Write($"{size,5} | PlayNext                 ");
            PrintRow<Playlist1>(size, p => p.PlayNext());
            PrintRow<Playlist2>(size, p => p.PlayNext());
            PrintRow<Playlist3>(size, p => p.PlayNext());
            Console.WriteLine();
        }
    }
}
