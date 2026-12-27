using AliArshadPro.ApplicationManager.Common.Extensions;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Extensions;

public class QueryableExtensionTests
{
    [Fact]
    public void OrderByIf_WhenConditionTrue_SortsDescendingByDefault()
    {
        var values = new[] { 3, 1, 2 }.AsQueryable();

        var result = values.OrderByIf(true, x => x);

        result.Should().Equal(3, 2, 1);
    }

    [Fact]
    public void OrderByIf_WhenConditionFalse_ReturnsOriginalSequence()
    {
        var values = new[] { 3, 1, 2 }.AsQueryable();

        var result = values.OrderByIf(false, x => x);

        result.Should().Equal(3, 1, 2);
    }

    [Fact]
    public void PageBy_ReturnsRequestedPage()
    {
        var values = Enumerable.Range(1, 10).AsQueryable();

        var page = values.PageBy(2, 3);

        page.Should().Equal(4, 5, 6);
    }
}
