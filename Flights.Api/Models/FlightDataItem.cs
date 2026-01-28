namespace Flights.Api.Models;

/// <summary>
/// Data transfer object for loading flight data from JSON files.
/// Uses offset-based time to allow for dynamic date calculation relative to current date.
/// </summary>
public record FlightDataItem
{
    public required string FlightNumber { get; init; }
    public required string Airline { get; init; }
    public required string Origin { get; init; }
    public required string Destination { get; init; }
    public required DepartureTimeOffset DepartureTimeOffset { get; init; }
    public required double DurationHours { get; init; }
    public required decimal Price { get; init; }
    public required string AircraftType { get; init; }
    public required int AvailableSeats { get; init; }
    public required string Status { get; init; }
}

public record DepartureTimeOffset
{
    public int Days { get; init; }
    public int Hours { get; init; }
}
