string[] input = File.ReadAllLines("data/05.txt");

Console.WriteLine("===================== Task 01 =====================");
Console.WriteLine("------------------- part 1 -------------------");

    Console.WriteLine(string.Join("\n", input
    .Select(a =>  // vezmeme si řádek
        Enumerable.Range(0, 1000)
        .Select(b => b
            .ToString()
            .ToArray()
            .Select(c => 
                a.Replace("[", "")
                .Replace("]", "")
                .Split(" ")
                .Select(d =>
                    d.All(char.IsDigit) ? ""+d : (
                        d[0] == '*' ? d : (
                            d[0] == '/' ? d : (
                                d.Contains("->") ? "r"+d[0]+d[3] : (
                                    d == "oct" ? "o" : "b"
                                )
                            )
                        )
                    )
                )
                .ToArray()
                [int.Parse(c+"") % a.Split(" ").Length]
            )
            .ToArray()
        )
        .Where(b => b.Length <= 3)
        .Select(b => b.Prepend("0"))
        .Select(b => (num: b
            .Aggregate((x, y) =>
                "" + int.Parse("" + (
                    y[0] == '*' ? int.Parse(x) * int.Parse(y[1]+"") : (
                        y[0] == '/' ? int.Parse(x) / int.Parse(y[1]+"") : (
                            y[0] == 'r' ? x.Replace(y[1], y[2]) : (
                                y[0] == 'o' ? Convert.ToString(short.Parse(x), 8) : (
                                    y[0] == 'b' ? "0"+x.Substring(0, Math.Max(0, x.Length-1)) : (
                                        x+y[0]
                                    )
                                )
                            )
                        )
                    )

                ))
            ), seq: string.Join(",", b))
        )
        .Select(b => (num: int.Parse(b.num), b.seq))
        .DistinctBy(b => b.num)
        .OrderBy(b => b.num)
        
        .Select(b => b.num)
        .Sum()

    )
    //.Last()
    //.Select(a => string.Join(",", a))
       
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("------------------- part 2 -------------------");


    Console.WriteLine(string.Join("\n", input
    .Select(a =>
        a.Replace("[", "")
        .Replace("]", "")
        .Split(" ")
        .Select<string, Func<int, int>>(d =>
            d.All(char.IsDigit) ? (x) => (x*10) + int.Parse(d) : (
                d[0] == '*' ? (x) => x * int.Parse(""+d[1]) : (
                    d[0] == '/' ? (x) => x / int.Parse(""+d[1]) : (
                        d.Contains("->") ? (x) => int.Parse(x.ToString().Replace(d[0], d[3])) : (
                            d == "oct" ? (x) => int.Parse(Convert.ToString((short)x, 8)) : 
                            (x) => int.Parse("0"+x.ToString().Substring(0, Math.Max(0, x.ToString().Length-1)) )
                        )
                    )
                )
            )
        )
        .ToArray()
        

    )
    .Select(a => 
        Enumerable.Range(0,100)
        .Aggregate(new[]{0},(acc, _) =>
            acc.Concat(acc.SelectMany(c => a.Select(f => f(c))).Where(c => c.ToString().Length <= 4)).Distinct().ToArray()
        )
    )
    .Select(a => a.Sum())
    //.Select(a => string.Join(",", a))
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("===================================================\n\n");
