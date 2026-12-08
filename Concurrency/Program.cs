// See https://aka.ms/new-console-template for more information

using Concurrency;
using Concurrency.Checkers;

Console.WriteLine("Hello, World!");
// await foreach (var i in Test())
// {
//     Console.WriteLine(i);
// }
//
// async IAsyncEnumerable<int> Test()
// {
//     for (int i = 0; i < 10; i++)
//     {
//         await Task.Delay(100);
//         yield return i;
//     }
// }

var generator = new ParallelWithLockGenerator();
var checker = new ParallelWithLockChecker();
var spellChecker = new SpellChecker(generator, checker);
var result = spellChecker.Check(10_000_000, 2);
Console.WriteLine($"Generated words count: {result.Length}");
