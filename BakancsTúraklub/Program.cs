using BakancsTúraklub;
using System.Text;
using System.Text.RegularExpressions;

const string FilePath = "..\\..\\..\\data\\tours.csv";

List<Tour> tours = [];
using StreamReader reader = new StreamReader(FilePath);
_ = reader.ReadLine();

while (!reader.EndOfStream) tours.Add(new(reader.ReadLine()!));

Console.WriteLine($"Ennyi tura volt osszesen: {tours.Count}");

int f2 = tours.Sum(t => t.Number);
Console.WriteLine($"Ennyi resztvevo volt osszesen: {f2}");

var f3 = tours.MaxBy(t => t.Distance);
Console.WriteLine($"Ez volt a leghosszabb tura: {f3}");

double f4 = tours.Average(t => ((float)t.Distance));
Console.WriteLine($"Ennyi votl a turak tatlagos hossza: {f4}");

int f5 = tours.Count(t => t.Number >30);
Console.WriteLine($"Ennyi tura volt ahol 30 nal tobben voltak: {f5}");

int f6 = tours.GroupBy(t => t.Distance < 10).Count();
Console.WriteLine($"Ennyi tura volt 10km alatt: {f6}");

//Idaig sajat munka//

var f7 = tours.GroupBy(t => t.Mountain)
    .OrderByDescending(g => g.Count())
    .ThenBy(g => g.Key);
Console.WriteLine($"Ennyi tura volt hegysegenkent: ");
foreach (var group in f7)
{
    Console.WriteLine($"\t{group.Key}: {group.Count()} db");
}

var f8 = tours
.GroupBy(t => t.Mountain)
.OrderByDescending(g => g.Sum(t => t.Number));
Console.WriteLine("hegysegenkent a resztvevok szam: ");
foreach (var group in f8)
{
    Console.WriteLine($"\t{group.Key}: {group.Sum(t => t.Number)} fő");
}


var f9 = tours
.GroupBy(t => t.Leader)
.OrderBy(g => g.Key);
Console.WriteLine($"turavezetokent  aleghosszabb turak: ");
foreach (var group in f9)
{
    var top = group.MaxBy(t => t.Distance)!;
    Console.WriteLine($"\t{group.Key}: {top.Name} ({top.Distance:0.0} km)");
}



