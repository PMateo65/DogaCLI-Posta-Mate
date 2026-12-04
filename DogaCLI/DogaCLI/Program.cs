using DogaCLI;
using System.Globalization;
List<Jatek> games = [];

#region read file
#nullable disable

const string FilePath = "..\\..\\..\\data\\videogames.csv";
using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var t = sr.ReadLine().Split(',');
    games.Add(new()
    {
        Cim = t[0],
        Mufaj = t[1],
        KiadasDatum = DateTime.Parse(t[2]),
        AktivJatekosok = int.Parse(t[3]),
        Ertekeles = float.Parse(t[4].Replace('.', ','))
    });
}
#endregion

//1.
var f1 = games.Count(g => g.Ertekeles > 4.5f);
Console.WriteLine($"1: 4.5-nél jobb ertekelesu játékok száma: {f1} db");

//2.
var f2 = games.MaxBy(g =>  g.AktivJatekosok);
Console.WriteLine($"2: legtobbet játszott játek: \n{f2}");

//3.
var f3 = games.Any(g => g.KiadasDatum < new DateTime(2020, 1, 1));
Console.WriteLine($"3: van 2020 előtti játék: {f3}");

//4.
var f4 = games.Average(g => g.Ertekeles);
Console.WriteLine($"4: átlagos értékelés: {f4: 0.0}");

//5.
var f5 = games.Single(g => g.Cim == "Cyber City 2077");
Console.WriteLine($"005: Cyber City 2077:\n{f5}");

//6.
var f6 = games.Where(g => g.Mufaj == "RPG").OrderByDescending(g => g.KiadasDatum);
Console.WriteLine("6: RPG játékok kiadás szerint csökkenő:");
foreach (var g in f6)
    Console.WriteLine($"{g}\n");

//7.
var f7 = games.OrderByDescending(g => g.Ertekeles).Take(3);
Console.WriteLine("7: top 3 játék:");
foreach (var g in f7)
    Console.WriteLine($"{g}\n");

//8.
var f8 = games.Where(g => g.KiadasDatum.Year >= 2022).Average(g => g.AktivJatekosok);
Console.WriteLine($"8: átlagos játekoszám (2022-től): {f8:0.0}");

//10.
var f10 = games.GroupBy(g => g.Mufaj).Select(gr => gr.MaxBy(g => g.Ertekeles));
Console.WriteLine("10: műfajonkénti legjobb játék:");
foreach (var g in f10)
    Console.WriteLine($"{g}\n");
