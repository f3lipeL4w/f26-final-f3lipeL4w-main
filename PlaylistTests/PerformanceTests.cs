using NUnit.Framework;
using System.Diagnostics;

[TestFixture]
public class PerformanceTests
{
    private const int Repetitions = 20;
    private static readonly int[] PlaylistSizes = { 1000, 10000, 50000 };

    private static Song CreateSong(int number)
    {
        return new Song
        {
            Title = $"Song {number}",
            Artist = "Test Artist",
            Length = 180
        };
    }

    private static IPlaylist CreatePlaylist<TPlaylist>(int size)
        where TPlaylist : IPlaylist, new()
    {
        IPlaylist playlist = new TPlaylist();
        for (int i = 0; i < size; i++)
            playlist.AddSong(CreateSong(i));
        return playlist;
    }

    private static double AverageMicroseconds(
        Func<IPlaylist> createPlaylist,
        Action<IPlaylist> operation)
    {
        // Build the playlist before starting the timer so setup time is excluded.
        operation(createPlaylist()); // Warm-up.

        long totalTicks = 0;
        for (int i = 0; i < Repetitions; i++)
        {
            IPlaylist playlist = createPlaylist();
            var stopwatch = Stopwatch.StartNew();
            operation(playlist);
            stopwatch.Stop();
            totalTicks += stopwatch.ElapsedTicks;
        }

        return totalTicks * 1_000_000.0 / Stopwatch.Frequency / Repetitions;
    }

    [Test]
    public void ComparePlaylist1AndPlaylist2Performance()
    {
        Console.WriteLine("Average operation time in microseconds (lower is faster)");
        Console.WriteLine("Size | Operation | Playlist1 List | Playlist2 LinkedList");

        foreach (int size in PlaylistSizes)
        {
            double listAdd = AverageMicroseconds(
                () => CreatePlaylist<Playlist1>(size),
                playlist => playlist.AddSong(CreateSong(size)));
            double linkedAdd = AverageMicroseconds(
                () => CreatePlaylist<Playlist2>(size),
                playlist => playlist.AddSong(CreateSong(size)));

            double listRemove = AverageMicroseconds(
                () => CreatePlaylist<Playlist1>(size),
                playlist => playlist.RemoveSong(CreateSong(size - 1)));
            double linkedRemove = AverageMicroseconds(
                () => CreatePlaylist<Playlist2>(size),
                playlist => playlist.RemoveSong(CreateSong(size - 1)));

            double listMoveUp = AverageMicroseconds(
                () => CreatePlaylist<Playlist1>(size),
                playlist => playlist.MoveSongUp(CreateSong(size - 1)));
            double linkedMoveUp = AverageMicroseconds(
                () => CreatePlaylist<Playlist2>(size),
                playlist => playlist.MoveSongUp(CreateSong(size - 1)));

            Console.WriteLine($"{size} | AddSong | {listAdd:F2} | {linkedAdd:F2}");
            Console.WriteLine($"{size} | RemoveSong (last song) | {listRemove:F2} | {linkedRemove:F2}");
            Console.WriteLine($"{size} | MoveSongUp (last song) | {listMoveUp:F2} | {linkedMoveUp:F2}");
        }
    }
}
