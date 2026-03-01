using HolidAI.Services.Trips.Domain.Common;
using HolidAI.Services.Trips.Domain.Common.ValueObjects;

namespace HolidAI.Services.Trips.Domain.Entities;

public class Trip : BaseEntity
{
    private Trip(){}
    public Trip(Address destination, DateTimeOffset departureDate, int durationDays, string hotelName,
        int hotelStars, bool passportRequired)
    {
        Destination = destination ?? throw new ArgumentNullException(nameof(destination));
        DepartureDate = departureDate;
        DurationDays = durationDays > 0 ? durationDays : throw new ArgumentOutOfRangeException(nameof(durationDays));
        HotelName = hotelName ?? throw new ArgumentNullException(nameof(hotelName));
        HotelStars = hotelStars is >= 1 and <= 5 ? hotelStars : throw new ArgumentOutOfRangeException(nameof(hotelStars));
        PassportRequired = passportRequired;
    }
    
    public string DepartureCity { get; }
    public string ArrivalCity { get; }
    public Address Destination { get; }
    public DateTimeOffset DepartureDate { get; }
    public int DurationDays { get; }
    public string HotelName { get; }
    public int HotelStars { get; }
    public bool PassportRequired { get; }
    
}
