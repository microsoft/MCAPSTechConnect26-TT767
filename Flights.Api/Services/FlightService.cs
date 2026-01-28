using System.Text.Json;
using Flights.Api.Models;
using Microsoft.Extensions.Logging;

namespace Flights.Api.Services;

public class FlightService
{
    private readonly List<Flight> _flights;
    private readonly ILogger<FlightService> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public FlightService(ILogger<FlightService> logger)
    {
        _logger = logger;
        _flights = LoadFlightsFromJson();
        _logger.LogInformation("FlightService initialized with {FlightCount} flights", _flights.Count);
    }

    private List<Flight> LoadFlightsFromJson()
    {
        var baseDate = DateTime.Today;
        var flights = new List<Flight>();

        try
        {
            var jsonPath = Path.Combine(AppContext.BaseDirectory, "MockData", "flights.json");
            _logger.LogInformation("Loading flight data from {JsonPath}", jsonPath);

            if (!File.Exists(jsonPath))
            {
                _logger.LogWarning("Flight data file not found at {JsonPath}, using empty list", jsonPath);
                return flights;
            }

            var json = File.ReadAllText(jsonPath);
            var flightDataItems = JsonSerializer.Deserialize<List<FlightDataItem>>(json, JsonOptions);

            if (flightDataItems is null)
            {
                _logger.LogWarning("Failed to deserialize flight data, using empty list");
                return flights;
            }

            foreach (var item in flightDataItems)
            {
                var departureTime = baseDate
                    .AddDays(item.DepartureTimeOffset.Days)
                    .AddHours(item.DepartureTimeOffset.Hours);
                
                var arrivalTime = departureTime.AddHours(item.DurationHours);
                
                var status = Enum.TryParse<FlightStatus>(item.Status, ignoreCase: true, out var parsedStatus)
                    ? parsedStatus
                    : FlightStatus.OnTime;

                flights.Add(new Flight(
                    item.FlightNumber,
                    item.Airline,
                    item.Origin,
                    item.Destination,
                    departureTime,
                    arrivalTime,
                    item.Price,
                    item.AircraftType,
                    item.AvailableSeats,
                    status
                ));
            }

            _logger.LogInformation("Successfully loaded {Count} flights from JSON", flights.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading flight data from JSON");
        }

        return flights;
    }

    public IEnumerable<Flight> SearchFlights(FlightSearchRequest request)
    {
        _logger.LogInformation(
            "SearchFlights called - Origin: {Origin}, Destination: {Destination}, DepartureDate: {DepartureDate}, MaxResults: {MaxResults}",
            request.Origin ?? "(not specified)",
            request.Destination ?? "(not specified)",
            request.DepartureDate?.ToString() ?? "(not specified)",
            request.MaxResults);

        var query = _flights.AsEnumerable();

        if (!string.IsNullOrEmpty(request.Origin))
        {
            query = query.Where(f => f.Origin.Contains(request.Origin, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(request.Destination))
        {
            query = query.Where(f => f.Destination.Contains(request.Destination, StringComparison.OrdinalIgnoreCase));
        }

        if (request.DepartureDate.HasValue)
        {
            query = query.Where(f => DateOnly.FromDateTime(f.DepartureTime) == request.DepartureDate.Value);
        }

        var results = query.Take(request.MaxResults).ToList();
        
        _logger.LogInformation("SearchFlights returning {ResultCount} flights", results.Count);
        
        return results;
    }

    public Flight? GetFlightByNumber(string flightNumber)
    {
        _logger.LogInformation("GetFlightByNumber called - FlightNumber: {FlightNumber}", flightNumber);
        
        var flight = _flights.FirstOrDefault(f => f.FlightNumber.Equals(flightNumber, StringComparison.OrdinalIgnoreCase));
        
        if (flight != null)
        {
            _logger.LogInformation("GetFlightByNumber found flight: {FlightNumber} - {Airline} from {Origin} to {Destination}", 
                flight.FlightNumber, flight.Airline, flight.Origin, flight.Destination);
        }
        else
        {
            _logger.LogWarning("GetFlightByNumber - Flight not found: {FlightNumber}", flightNumber);
        }
        
        return flight;
    }

    public IEnumerable<string> GetAvailableOrigins()
    {
        _logger.LogInformation("GetAvailableOrigins called");
        
        var origins = _flights.Select(f => f.Origin).Distinct().OrderBy(o => o).ToList();
        
        _logger.LogInformation("GetAvailableOrigins returning {OriginCount} origins", origins.Count);
        
        return origins;
    }

    public IEnumerable<string> GetAvailableDestinations()
    {
        _logger.LogInformation("GetAvailableDestinations called");
        
        var destinations = _flights.Select(f => f.Destination).Distinct().OrderBy(d => d).ToList();
        
        _logger.LogInformation("GetAvailableDestinations returning {DestinationCount} destinations", destinations.Count);
        
        return destinations;
    }
}
