using NUnit.Framework;
using System.Diagnostics;

public class PerformanceTests
{
    [Test]
    public void TestAddSongPerformance()
    {
        // Setup
        var playlist = new NoDataStructurePlaylist();
        var stopwatch = new Stopwatch();
        // TODO I used this size as an example, but other functions may require a different sizes
        int size = 10000;
        for (int i = 0; i < size; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        
        // Test
        stopwatch.Start();
        playlist.AddSong(new Song() { Title = $"Additional Song", Artist = "Test", Length = 3.0 });
        stopwatch.Stop();
        Console.WriteLine($"AddSong: {stopwatch.ElapsedMilliseconds} ms for playlist of {size} size");
    }
    
    // TODO Add more tests for all the playlists (or one at a time)...

}