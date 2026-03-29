using System;

namespace HolidAI.Services.Offers.Domain.Common.ValueObjects;

public sealed class Address
{
    private Address() { }

    public Address(string country, string city, string street, string postalCode)
    {
        Country = country ?? throw new ArgumentNullException(nameof(country));
        City = city ?? throw new ArgumentNullException(nameof(city));
        Street = street ?? throw new ArgumentNullException(nameof(street));
        PostalCode = postalCode ?? throw new ArgumentNullException(nameof(postalCode));
    }

    public string Country { get; }
    public string City { get; }
    public string Street { get; }
    public string PostalCode { get; }

    public override bool Equals(object? obj) => obj is Address other
        && Country == other.Country
        && City == other.City
        && Street == other.Street
        && PostalCode == other.PostalCode;

    public override int GetHashCode() => HashCode.Combine(Country, City, Street, PostalCode);
}
