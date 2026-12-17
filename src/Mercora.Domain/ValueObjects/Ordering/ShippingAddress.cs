namespace Mercora.Domain.ValueObjects.Ordering;

public sealed record ShippingAddress
{
    public string FirstName { get; }

    public string LastName { get; }

    public string PhoneNumber { get; }

    public string Street { get; }

    public string City { get; }

    public string Country { get; }

    public string? PostalCode { get; }

    public ShippingAddress(string firstName, string lastName, string phoneNumber, string street, string city, string country, string? postalCode = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(street);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        PhoneNumber = phoneNumber.Trim();
        Street = street.Trim();
        City = city.Trim();
        Country = country.Trim();

        PostalCode = string.IsNullOrWhiteSpace(postalCode) ? null : postalCode.Trim();
    }
}