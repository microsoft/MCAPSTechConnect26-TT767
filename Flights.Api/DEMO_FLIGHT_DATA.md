# Demo Flight Data Reference

## Overview
The flight data in `MockData/flights.json` uses day offsets from the current date when the service starts. This ensures realistic, future-dated flights for demos.

## Data Coverage
- **Total Flights**: 81
- **Date Range**: Day 0 to Day 100 (covers ~3.5 months from service start)
- **New York (JFK) → London (LHR)**: 36 flights across all periods

## Flight Distribution by Time Period

From January 17, 2026:

| Period | Date Range | Total Flights | NY→London |
|--------|-----------|---------------|-----------|
| Next 7 days | Jan 17-24 | 47 | 7 |
| Early February | Feb 1-10 | 4 | 4 |
| Mid February | Feb 11-20 | 4 | 4 |
| Late February | Feb 21-28 | 3 | 3 |
| Early March | Mar 1-10 | 4 | 3 |
| Mid March | Mar 11-20 | 4 | 3 |
| Late March | Mar 21-31 | 4 | 4 |
| Early April | Apr 1-10 | 3 | 2 |
| Mid April | Apr 11-20 | 4 | 3 |
| Late April | Apr 21-30 | 4 | 3 |

## Airlines Flying NY (JFK) → London (LHR)
- **BA112** - British Airways (Boeing 777)
- **AA100** - American Airlines (Boeing 787)
- **VS4** - Virgin Atlantic (Airbus A350)
- **BA178** - British Airways (Boeing 777)
- **DL4** - Delta (Airbus A330)

## Sample Demo Prompts for February 2026

1. **"Give me flights from New York to London for this month"**
   - Will show 3-4 flights depending on the current date
   
2. **"Show me flights from New York to London next week"**
   - Will show flights in the next 7-day window
   
3. **"What flights are available from New York to London in February?"**
   - Should return all February flights (11 total)

4. **"Find me a British Airways flight from New York to London"**
   - Will show BA112 and BA178 flights

5. **"Show me all flights from New York to London under $900"**
   - Will filter by price

## Other Popular Routes
- Los Angeles (LAX) → Tokyo (NRT)
- San Francisco (SFO) → Paris (CDG)
- San Francisco (SFO) → Frankfurt (FRA)
- New York (JFK) → Dubai (DXB)
- Los Angeles (LAX) → Singapore (SIN)

## Notes
- Prices range from $860-$965 for NY→London flights
- All flights have available seats (18-37 seats)
- Multiple daily departure times spread throughout the day
- Service calculates actual dates dynamically when started, so flights are always in the future
