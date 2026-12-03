using System.Numerics;
using System.Security.Cryptography.X509Certificates;

string[] input = File.ReadAllLines("data/03.txt");

Console.WriteLine("===================== Task 01 =====================");
Console.WriteLine("------------------- part 1 -------------------");


    Console.WriteLine(string.Join("\n", input
    .Select(a => a.ToArray().Index())
    .Index()
    .Select(a => a.Item
        .Select(b => b.Item == '#' ? (x: a.Index, y: b.Index) : (x: -1, y: -1))
    )
    .SelectMany(a => a)
    .Where(a => !(a.x == -1 && a.y == -1))
    .GroupBy(a => a.x)
    .Select(a => a
        .Join(a, outer => outer.x, inner => inner.x, (p, inner) => new List<(int x, int y)>() {p, inner})
    )
    .SelectMany(a => a)
    .Select(a => a.OrderBy(a => a.x).ThenBy(a => a.y))
    .Select(a => (x1: a.First().x, y1: a.First().y, x2: a.Last().x, y2: a.Last().y))
    .Where(a => !(a.x1 == a.x2 && a.y1 == a.y2))
    .Distinct()
    .GroupBy(a => (a.y1, a.y2), (k, set) => set
        .Join(set, outer => (outer.y1, outer.y2), inner => (inner.y1, inner.y2), (p, inner) => 
            new List<(
                int x1, int y1,
                int x2, int y2
            )>() {p, inner}
        )
        .Select(a => a.OrderBy(a => a.x1).ThenBy(a => a.y1).ThenBy(a => a.x2).ThenBy(a => a.y2))
    )
    .SelectMany(a => a)
    .Where(a => !(a.First() == a.Last()))
    .Select(a => (a.First(), a.Last()))
    .Distinct()
    .Where(a => Math.Abs(a.Item1.x1 - a.Item2.x2) == Math.Abs(a.Item1.y1 - a.Item2.y2))
    .Count()
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("------------------- part 2 -------------------");


    Console.WriteLine(string.Join("\n", input
    
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("===================================================\n\n");
