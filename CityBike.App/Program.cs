using CityBike.Lib.Ingestion;
using CityBike.Lib.Analytics;

string path = "C:\\Users\\paluc\\RiderProjects\\CityBike\\data\\2026-08";
var mostPopularStations = Queries.MostPopularStations(BikeData.Read(path));
Console.WriteLine("Najpopularniejsze stacje:");
foreach (var w in mostPopularStations.Index())
{
    Console.WriteLine($"{w.Index + 1}. {w.Item.Key} - {w.Item.Value} razy");
}
var mostPopularRoutes = Queries.MostPopularRoutes(BikeData.Read(path));
Console.WriteLine("Najpopularniejsze drogi:");
foreach (var w in mostPopularRoutes.Index())
{
    Console.WriteLine($"{w.Index + 1}. {w.Item.Key.Item1} -> {w.Item.Key.Item2} - {w.Item.Value} razy");
}
var peakHoursWeekend = Queries.PeakHours(BikeData.Read(path))[true];
var peakHoursWeekdays = Queries.PeakHours(BikeData.Read(path))[false];
Console.WriteLine("Godziny szczytu weekend:");
foreach (var w in peakHoursWeekend.Index())
{
    Console.WriteLine($"{w.Index + 1}. {w.Item}");
}
Console.WriteLine("Godziny w środku tygonia:");
foreach (var w in peakHoursWeekdays.Index())
{
    Console.WriteLine($"{w.Index + 1}. {w.Item}");
}