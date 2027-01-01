namespace CityBike.Lib.Analytics;

internal struct HourInfo
{
    public int hour;
    public TimeSpan time;
    public bool isWeekend;

    public HourInfo(int Hour, TimeSpan Time, bool IsWeekend)
    {
        hour = Hour;
        time = Time;
        isWeekend = IsWeekend;
    }
}

public static class Queries
{
    public static List<KeyValuePair<string,int>> MostPopularStations(IEnumerable<Ride> wiersze,int top = 10)
    {
        var answer = wiersze.SelectMany(w => new[] { w.EndStationName, w.StartStationName }).Where(s => s is not null).
            OfType<string>().CountBy(i => i)
            .OrderByDescending(i => i.Value).Take(top).ToList();
        return answer;
    }

    public static List<KeyValuePair<(string Start, string End), int>> MostPopularRoutes(IEnumerable<Ride> wiersze, int top = 10)
    {
        var answer = wiersze.Select(w => ( Start : w.StartStationName , End : w.EndStationName
    )).Where(i => i.Start is not null && i.End is not null).OfType<(string Start, string End)>().Where(i=>i.Start!=i.End).CountBy(i => i)
            .OrderByDescending(i => i.Value).Take(top).ToList();
        return answer;
    }
    
    private static IEnumerable<HourInfo> ToHourInfo(DateTime start, DateTime end)
    {
        if (end <= start || (end - start).TotalHours > 24)
            yield break;
        DateTime currTime = start;
        while (currTime < end)
        {
            bool isWeekend = currTime.DayOfWeek == DayOfWeek.Sunday ||  currTime.DayOfWeek == DayOfWeek.Saturday;
            DateTime nextHour = new DateTime(currTime.Year,currTime.Month,currTime.Day,currTime.Hour, 0, 0).AddHours(1);
            DateTime nextTime = nextHour < end ? nextHour : end;
            yield return new HourInfo(currTime.Hour, nextTime - currTime, isWeekend);

            currTime = nextTime;
        }
    }

    public static Dictionary<bool ,List<int>> PeakHours(IEnumerable<Ride> wiersze, int top = 3)
    {
        var answer = wiersze.SelectMany(i => ToHourInfo(i.StartTime, i.EndTime))
            .AggregateBy(i => (i.isWeekend, i.hour), TimeSpan.Zero, (suma, h) => suma + h.time)
            .GroupBy(i => i.Key.isWeekend)
            .Select(i => (isWeekend: i.Key, godziny: i.OrderByDescending(g=>g.Value).Take(top)
                .Select(g=>g.Key.hour).ToList())).ToDictionary(i=>i.isWeekend,i=>i.godziny);
        return answer;
    }
    
}

