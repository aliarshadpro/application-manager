using AliArshadPro.ApplicationManager.Common.Models.Exceptions;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Models.Exceptions;

public class ApiExceptionTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var exception = new ApiException(404, "not found", "detail");

        exception.StatusCode.Should().Be(404);
        exception.Message.Should().Be("not found");
        exception.Details.Should().Be("detail");
    }
}
