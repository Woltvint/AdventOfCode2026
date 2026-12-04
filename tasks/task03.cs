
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
    .Select(a => a.ToArray().Index())
    .Index()
    .Select(a => a.Item
        .Select(b => b.Item == '#' ? (x: a.Index, y: b.Index) : (x: -1, y: -1))
        .Where(a => !(a.x == -1 && a.y == -1))
    )
    .SelectMany(a => a)
    .GroupBy(a => 1)
    .Select(a => a
        .Join(a, inner => 1, outer => 1, (p, inner) =>  new List<(int x, int y)>(){p, inner})
    )
    .SelectMany(a => a)
    .Select(a => a
        .OrderBy(b => b.x)
        .ThenBy(b => b.y)
    )
    .Select(a => (A: a.First(), B: a.Last()))
    .Distinct()
    .Where(a => !(a.A.x == a.B.x && a.A.y == a.B.y))
    .Select(p => (P: p.A, V: (x: p.B.x - p.A.x, y: p.B.y - p.A.y)))
    .GroupBy(a => a.V)
    .Select(a => a
        .Join(a, inner => 1, outer => 1, (p, inner) => new List<((int x, int y), (int x, int y))>(){p, inner})
        .Select(a => a
            .OrderBy(b => b.Item1.x)
            .ThenBy(b => b.Item1.y)
        )
        .Where(a => a.First() != a.Last())
        .Select(a => 
            (
                v1: (P: (x: a.First().Item1.x, y: a.First().Item1.y), V: (x: a.First().Item2.x, y: a.First().Item2.y)), 
                v2: (P: (x: a.Last().Item1.x, y: a.Last().Item1.y), V: (x: a.Last().Item2.x, y: a.Last().Item2.y))
            )
        )
        .Distinct()
        .Where(a => 
            Math.Abs(a.v2.P.x - a.v1.P.x) == Math.Abs(a.v1.V.y) &&
            Math.Abs(a.v2.P.y - a.v1.P.y) == Math.Abs(a.v1.V.x)
        )
        .Where(a => 
            !((a.v1.P.x + a.v1.V.x == a.v2.P.x) && (a.v1.P.y + a.v1.V.y == a.v2.P.y))
        )
        .Where(a =>
            (a.v2.P.x + a.v2.V.x - a.v1.P.x) == (a.v1.P.y + a.v1.V.y - a.v2.P.y) ||
            (a.v2.P.y + a.v2.V.y - a.v1.P.y) == (a.v1.P.x + a.v1.V.x - a.v2.P.x)
        )
    )
    .Where(a => a.Count() > 0)
    .SelectMany(a => a)
    .Select(a => new List<(int x, int y)>()
        {
            (a.v1.P.x, a.v1.P.y),
            (a.v2.P.x, a.v2.P.y),
            (a.v1.P.x + a.v1.V.x, a.v1.P.y + a.v1.V.y),
            (a.v2.P.x + a.v2.V.x, a.v2.P.y + a.v2.V.y)
        }
        .OrderBy(b => b.x).ThenBy(b => b.y)
    )
    .Where(a => a.Distinct().Count() == 4)
    .Select(a => (
        A: a.ToArray()[0],
        B: a.ToArray()[1],
        C: a.ToArray()[2],
        D: a.ToArray()[3]
    ))
    .Distinct()
    .Count()
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("===================================================\n\n");
