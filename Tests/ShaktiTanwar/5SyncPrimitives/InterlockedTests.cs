using System.Diagnostics;

namespace Tests.ShaktiTanwar._5SyncPrimitives;

[TestClass]
public class InterlockedTests
{
    [TestMethod]
    public async Task sync_for()
    {
        var counter = 0;
        var watch = new Stopwatch();
        watch.Start();
        for (int i = 0; i < 1000; i++)
        {
            counter++;
            Thread.Sleep(10);
        }
        Console.WriteLine($"Value for counter should be 1000 and is {counter}, time {watch.ElapsedMilliseconds}");
    }
    
    [TestMethod]
    public async Task race_condition()
    {
        var counter = 0;
        var watch = new Stopwatch();
        watch.Start();
        Parallel.For(0, 1000, i =>
        {
            Thread.Sleep(10);
            counter++;
        });
        Console.WriteLine($"Value for counter should be 1000 and is {counter}, time {watch.ElapsedMilliseconds}");
    }
    
    [TestMethod]
    public async Task interlocked_increment()
    {
        var counter = 0;
        var watch = new Stopwatch();
        watch.Start();
        Parallel.For(0, 1000, i =>
        {
            Thread.Sleep(10);
            Interlocked.Increment(ref counter);
        });
        Console.WriteLine($"Value for counter should be 1000 and is {counter}, time {watch.ElapsedMilliseconds}" );
    }
}