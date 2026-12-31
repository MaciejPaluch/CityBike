using CsvHelper;

public record Ride(
    string Id, 
    BikeType BikeType, 
    DateTime StartTime,
    DateTime EndTime,
    string? StartStationName,
    string? StartStationId,
    string? EndStationName,
    string? EndStationId,
    double? StartLatitude,
    double? StartLongitude,
    double? EndLatitude,
    double? EndLongitude,
    Membership Membership
);


public enum Membership
{
    Casual,
    Member
}

public enum BikeType
{
    [CsvEnumName("classic_bike")] Classic,
    [CsvEnumName("electric_bike")] Electric
}