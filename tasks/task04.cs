string[] input = File.ReadAllLines("data/04.txt");

Console.WriteLine("===================== Task 01 =====================");
Console.WriteLine("------------------- part 1 -------------------");


    Console.WriteLine(string.Join("\n", input
        // pro každý řádek
        .Select(a => a 
            // vytvoříme každý možný substring z řádku
            .Index()
            .Select(i => i.Index)
            .Join(
                a.Index().Select(i => i.Index),
                outer => 1,
                inner => 1,
                (p, inner) => (start: p, len: inner+1)
            )
            .Where(i => i.start + i.len <= a.Length)
            .Where(i => i.start == 0)
            .Select(i => a.Substring(i.start, i.len))

            .Where(s => 
                string.Join("",Enumerable.Repeat(s, a.Length))
                .Substring(0, a.Length)
                .Index()
                .All(c => a[c.Index] == '?' || c.Item == a[c.Index])
            )

            // potom vytvoříme pro znaky kde je ? každou možnou kombinaci znaků
            .Select(b => b
                .Index()
                .Join(
                    Enumerable.Repeat(true, (int)Math.Pow(a.Distinct().Count(), b.Where(h => h == '?').Count())).Index(),
                    outer => 1,
                    inner => 1,
                    (p, inner) => (i: inner.Index, l: p.Index, c: p.Item)
                )
                .Select(c => (i: c.i, s: (c.i / (int)Math.Pow(a.Distinct().Count(), b.Index().Where(d => d.Item == '?' && d.Index < c.l).Count()) % a.Distinct().Count()), c: c.c))
                .Select(c => (i: c.i, c: c.c == '?' ? (a.Distinct().ToArray().All(d => d == '?') ? ['r'] : a.Distinct().ToArray())[c.s] : c.c))
                .GroupBy(c => c.i)
                .Select(c => string.Join("", c.Select(d => d.c)))
                .Where(c => !c.Contains('?'))
                
            )

            // rozbalíme množinu v množině
            .SelectMany(b => b)

            // vyfiltrujeme jen ty kombinace znaků co se shodují na pozicích kde v originále není ? s originálem, seřadíme podle délky a vezmem první
            .Where(s => 
                string.Join("",Enumerable.Repeat(s, a.Length))
                .Substring(0, a.Length)
                .Index()
                .All(c => a[c.Index] == '?' || c.Item == a[c.Index])
            )
            .Take(1)
            .Select(b => (a, b, b.Length))
        )

        // rozbalíme množinu v množině
        .SelectMany(b => b)

        // zjistíme délku výstupu z každého řádku
        .Select(a => a.Length)

        // spočítáme součet
        .Aggregate((x, y) => x + y)
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("------------------- part 2 -------------------");


        Console.WriteLine(string.Join("\n", new List<string>() { input.Aggregate((a, b) => a + b) }
        // pro každý řádek
        .Select(a => 
            Enumerable.Range(1,a.Length) // vytvoříme array čísel od 1 do délky vstupu
            .Where(b => 
                a.Index() // očíslujeme každý znak ve vstupu
                .GroupBy(a => a.Index % b) // seskupíme znaky podle % číslem
                .All(c => c // vrátíme true pokud každá skupinka obsahuje max 1 jedinečný znak
                    .DistinctBy(d => d.Item)
                    .Where(d => d.Item != '?')
                    .Count() <= 1
                )
            )
            .Take(1)
        )
        .Select(a => string.Join("\n", a)) // profit
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("===================================================\n\n");
