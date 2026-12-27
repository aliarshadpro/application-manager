using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class RouteTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var entity = new Route();

        entity.IsPublished.Should().BeTrue();
        entity.Order.Should().Be(0);
        entity.AllowedMethods.Should().BeNull();
        entity.PathPrefixToRemove.Should().BeNull();
    }
}
