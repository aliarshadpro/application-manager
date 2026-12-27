using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class ApplicationTests
{
    [Fact]
    public void Constructor_InitializesCollections()
    {
        var entity = new Application();

        entity.Services.Should().NotBeNull();
        entity.Services.Should().BeEmpty();
    }
}
