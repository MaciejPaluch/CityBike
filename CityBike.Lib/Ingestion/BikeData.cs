using CsvHelper;
namespace CityBike.Lib.Ingestion;

public static class BikeData
{
    public static IEnumerable<Ride> Read(string dataName)
    {
        List<string> csvNames = new List<string>();
        if (Directory.Exists(dataName))
        {
            foreach (var file in Directory.GetFiles(dataName))
            {
                if (Path.GetExtension(file) == ".csv")
                {
                    csvNames.Add(file);
                }
            }
        }
        else
        {
            if (File.Exists(dataName) && Path.GetExtension(dataName) == ".csv")
            {
                csvNames.Add(dataName);
            }
        }

        if (csvNames.Count == 0)
        {
            throw new InvalidDataException("No csv files found.");
        }
        
        return ReadFiles(csvNames);
    }

    private static IEnumerable<Ride> ReadFiles(List<string> filePaths)
    {
        CsvReaderOptions options = new CsvReaderOptions{NullValues = [""] };
        foreach (var file in filePaths)
        {
            using var reader = CsvReader.FromFile(file,options);
            while (reader.Read())
            {
                string id = reader.GetString("ride_id");
                if (String.IsNullOrEmpty(id))
                {
                    continue;
                }

                BikeType bikeType;
                DateTime startTime;
                DateTime endTime;
                Membership membership;
                try
                {
                    bikeType = reader.Parse<BikeType>("rideable_type");
                    startTime = reader.Parse<DateTime>("started_at");
                    endTime = reader.Parse<DateTime>("ended_at");
                    membership = reader.Parse<Membership>("member_casual");
                }
                catch (Exception e)
                {
                    continue;
                }
                string? startStationName = reader.GetStringOrNull("start_station_name");
                string? startStationId = reader.GetStringOrNull("start_station_id");
                string? endStationName = reader.GetStringOrNull("end_station_name");
                string? endStationId = reader.GetStringOrNull("end_station_id");
                double? startLatitude = reader["start_lat"].ParseOrNull<double>();
                double? startLongitude = reader["start_lng"].ParseOrNull<double>();
                double? endLatitude = reader["end_lat"].ParseOrNull<double>();
                double? endLongitude = reader["end_lng"].ParseOrNull<double>();
                yield return new Ride(id,bikeType,startTime, endTime, startStationName, startStationId, endStationName, endStationId, startLatitude, startLongitude, endLatitude, endLongitude, membership);
            }
            
        }
    }
}