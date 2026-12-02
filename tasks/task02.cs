string[] input = File.ReadAllLines("data/02.txt");

Console.WriteLine("===================== Task 01 =====================");
Console.WriteLine("------------------- part 1 -------------------");


    Console.WriteLine(string.Join("\n", input
    .First()
    .Replace('r', '6')
    .Replace('o', '1')
    .Replace('y', '2')
    .Replace('g', '3')
    .Replace('b', '4')
    .Replace('v', '5')
    .Select(a => Convert.ToInt32(a.ToString()))
    .Aggregate((a,b) => a + Math.Abs((a % 6) - b - ((a % 6) >= b ? 6 : 0)))
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("------------------- part 2 -------------------");


    Console.WriteLine(string.Join("\n", input
    .First()
    .Replace('r', '6')
    .Replace('o', '1')
    .Replace('y', '2')
    .Replace('g', '3')
    .Replace('b', '4')
    .Replace('v', '5')
    .Select(a => Convert.ToInt32(a.ToString()))
    .Order()
    .Reverse()
    .Aggregate((a,b) => a + Math.Abs((a % 6) - b - ((a % 6) >= b ? 6 : 0)))
    ));


Console.WriteLine("----------------------------------------------");
Console.WriteLine("===================================================\n\n");
