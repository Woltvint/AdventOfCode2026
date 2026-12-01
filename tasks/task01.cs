string[] input = File.ReadAllLines("data/01.txt");

Console.WriteLine("===================== Task 01 =====================");
Console.WriteLine("------------------- part 1 -------------------");


    Console.WriteLine(string.Join("\n", input
    .CountBy(i => i)
    .OrderBy((a) => a.Value)
    .Reverse()
    .Take(3)
    .Select(a => Convert.ToInt32(a.Key))
    .Aggregate((a, b) => a * b)
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("------------------- part 2 -------------------");


    Console.WriteLine(string.Join("\n", input
    .CountBy(i => i)
    .OrderBy((a) => a.Value)
    .Take(3)
    .Select(a => Convert.ToInt32(a.Key))
    .Aggregate((a, b) => a * b)
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("===================================================\n\n");
