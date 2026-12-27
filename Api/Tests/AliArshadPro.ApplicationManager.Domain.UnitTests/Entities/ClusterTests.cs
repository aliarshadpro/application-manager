using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class ClusterTests
{
    [Fact]
    public void Constructor_InitializesCollectionsAndDefaults()
    {
        var entity = new Cluster();

        entity.ExposeSwagger.Should().BeTrue();
        entity.Routes.Should().NotBeNull();
        entity.Routes.Should().BeEmpty();
    }
}
