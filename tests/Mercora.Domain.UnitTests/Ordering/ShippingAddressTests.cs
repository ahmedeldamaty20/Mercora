using Mercora.Domain.ValueObjects.Ordering;
using Xunit;

namespace Mercora.Domain.UnitTests.Ordering;

public class ShippingAddressTests
{
    private static ShippingAddress CreateAddress(
        string firstName = "Ahmed",
        string lastName = "Ali",
        string phoneNumber = "01012345678",
        string street = "Main Street",
        string city = "Tanta",
        string country = "Egypt",
        string? postalCode = "31511")
    {
        return new ShippingAddress(
            firstName,
            lastName,
            phoneNumber,
            street,
            city,
            country,
            postalCode);
    }

    [Fact]
    public void Constructor_ValidValues_CreatesAddress()
    {
        var address = CreateAddress();

        Assert.Equal("Ahmed", address.FirstName);
        Assert.Equal("Ali", address.LastName);
        Assert.Equal("01012345678", address.PhoneNumber);
        Assert.Equal("Main Street", address.Street);
        Assert.Equal("Tanta", address.City);
        Assert.Equal("Egypt", address.Country);
        Assert.Equal("31511", address.PostalCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidFirstName_ThrowsException(
        string? firstName)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => CreateAddress(firstName: firstName!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidLastName_ThrowsException(
        string? lastName)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => CreateAddress(lastName: lastName!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidPhoneNumber_ThrowsException(
        string? phoneNumber)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => CreateAddress(phoneNumber: phoneNumber!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidStreet_ThrowsException(
        string? street)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => CreateAddress(street: street!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidCity_ThrowsException(
        string? city)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => CreateAddress(city: city!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidCountry_ThrowsException(
        string? country)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => CreateAddress(country: country!));
    }

    [Fact]
    public void Constructor_RequiredValuesWithWhitespace_TrimsValues()
    {
        var address = CreateAddress(
            firstName: " Ahmed ",
            lastName: " Ali ",
            phoneNumber: " 01012345678 ",
            street: " Main Street ",
            city: " Tanta ",
            country: " Egypt ");

        Assert.Equal("Ahmed", address.FirstName);
        Assert.Equal("Ali", address.LastName);
        Assert.Equal("01012345678", address.PhoneNumber);
        Assert.Equal("Main Street", address.Street);
        Assert.Equal("Tanta", address.City);
        Assert.Equal("Egypt", address.Country);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyPostalCode_SetsNull(
        string? postalCode)
    {
        var address = CreateAddress(postalCode: postalCode);

        Assert.Null(address.PostalCode);
    }

    [Fact]
    public void Constructor_PostalCodeWithWhitespace_TrimsValue()
    {
        var address = CreateAddress(postalCode: " 31511 ");

        Assert.Equal("31511", address.PostalCode);
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var first = CreateAddress();
        var second = CreateAddress();

        Assert.NotSame(first, second);
        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
    }

    [Fact]
    public void Equality_DifferentFirstName_AreNotEqual()
    {
        var first = CreateAddress();
        var second = CreateAddress(firstName: "Mohamed");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentLastName_AreNotEqual()
    {
        var first = CreateAddress();
        var second = CreateAddress(lastName: "Hassan");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentPhoneNumber_AreNotEqual()
    {
        var first = CreateAddress();
        var second = CreateAddress(phoneNumber: "01112345678");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentStreet_AreNotEqual()
    {
        var first = CreateAddress();
        var second = CreateAddress(street: "Second Street");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentCity_AreNotEqual()
    {
        var first = CreateAddress();
        var second = CreateAddress(city: "Cairo");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentCountry_AreNotEqual()
    {
        var first = CreateAddress();
        var second = CreateAddress(country: "Italy");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentPostalCode_AreNotEqual()
    {
        var first = CreateAddress();
        var second = CreateAddress(postalCode: null);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_NormalizedValues_AreEqual()
    {
        var first = CreateAddress(postalCode: null);

        var second = CreateAddress(
            firstName: " Ahmed ",
            lastName: " Ali ",
            phoneNumber: " 01012345678 ",
            street: " Main Street ",
            city: " Tanta ",
            country: " Egypt ",
            postalCode: "   ");

        Assert.Equal(first, second);
    }

    [Fact]
    public void GetHashCode_EqualAddresses_ReturnsEqualHashCodes()
    {
        var first = CreateAddress();
        var second = CreateAddress();

        Assert.Equal(
            first.GetHashCode(),
            second.GetHashCode());
    }
}