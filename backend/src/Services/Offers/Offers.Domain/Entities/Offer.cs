using System;
using HolidAI.Services.Offers.Domain.Common;
using HolidAI.Services.Offers.Domain.Common.ValueObjects;

namespace HolidAI.Services.Offers.Domain.Entities;

public class Offer : BaseEntity
{
    private Offer() { }

    public Offer(
        Address destination,
        DateTimeOffset departureDate,
        int durationDays,
        string hotelName,
        int hotelStars,
        bool passportRequired,
        decimal price,
        string currency,
        string url)
    {
        Destination = destination ?? throw new ArgumentNullException(nameof(destination));
        DepartureDate = departureDate;
        DurationDays = durationDays > 0 ? durationDays : throw new ArgumentOutOfRangeException(nameof(durationDays));
        HotelName = hotelName ?? throw new ArgumentNullException(nameof(hotelName));
        HotelStars = hotelStars is >= 1 and <= 5 ? hotelStars : throw new ArgumentOutOfRangeException(nameof(hotelStars));
        PassportRequired = passportRequired;
        Price = price >= 0 ? price : throw new ArgumentOutOfRangeException(nameof(price));
        Currency = currency ?? throw new ArgumentNullException(nameof(currency));
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("Url cannot be empty.", nameof(url));
        Url = url;
    }

    public Address Destination { get; }
    public DateTimeOffset DepartureDate { get; }
    public int DurationDays { get; }
    public string HotelName { get; }
    public int HotelStars { get; }
    public bool PassportRequired { get; }
    public decimal Price { get; }
    public string Currency { get; }
    public string Url { get; private set; } = null!;
}
