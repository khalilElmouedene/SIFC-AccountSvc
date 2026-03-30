using Sifc.Domain;

namespace Sifc.AccountSvc.Domain.Tests.ValueObjects;

public class ValueObjectTest
{
    [Fact]
    public void TwoValueObjectShouldBeEqual()
    {
        var one = new Address("225 Toits Rouges", "Yopougon", "ABJ", "CI", "98052");
        var two = new Address("225 Toits Rouges", "Yopougon", "ABJ", "CI", "98052");

        Assert.True(EqualityComparer<Address>.Default.Equals(one, two));
        Assert.True(Equals(one, two));
        Assert.True(one.Equals(two));
        Assert.True(one == two);
    }

    private class Address(string street, string city, string state, string country, string zipcode) : ValueObject
    {
        public string Street = street;
        public string City = city;
        public string State = state;
        public string Country = country;
        public string ZipCode = zipcode;
    }
}