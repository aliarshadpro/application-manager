using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Common.Helpers;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Common.UnitTests.Helpers;

public class EnumHelperTests
{
    private enum DummyEnum
    {
        Value
    }

    [Fact]
    public void DescriptionAttr_ReturnsDescription()
    {
        var description = HttpVerbs.Get.DescriptionAttr();

        description.Should().Be("GET");
    }

    [Fact]
    public void GetEnumDescription_ReturnsDescription()
    {
        var description = EnumHelper.GetEnumDescription(HttpVerbs.Post);

        description.Should().Be("POST");
    }

    [Fact]
    public void DescriptionAttr_WhenNoDescription_ReturnsName()
    {
        var description = DummyEnum.Value.DescriptionAttr();

        description.Should().Be("Value");
    }

    [Fact]
    public void GetEnumDescription_WhenNoDescription_ReturnsName()
    {
        var description = EnumHelper.GetEnumDescription(DummyEnum.Value);

        description.Should().Be("Value");
    }
}
