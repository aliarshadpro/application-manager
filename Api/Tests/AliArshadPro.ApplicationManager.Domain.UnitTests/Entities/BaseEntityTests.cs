using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Domain.UnitTests.Entities;

public class BaseEntityTests
{
    [Fact]
    public void Constructor_SetsDefaults()
    {
        var before = DateTime.UtcNow;
        var entity = new BaseEntity();
        var after = DateTime.UtcNow;

        entity.IsDeleted.Should().BeFalse();
        entity.IsActive.Should().BeTrue();
        entity.CreatedDate.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        entity.CreatedBy.Should().BeNull();
        entity.ModifiedDate.Should().BeNull();
        entity.ModifiedBy.Should().BeNull();
    }
}
