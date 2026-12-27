using AliArshadPro.ApplicationManager.Application.Common.Dto;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Dto;

public class CommonDtoTests
{
    [Fact]
    public void CanSetAndGet_CommonDtos()
    {
        var entityWithSequence = new EntityWithSequenceNumberDto { Id = Guid.NewGuid(), SequenceNumber = 5 };
        entityWithSequence.SequenceNumber.Should().Be(5u);

        var lookupWithCode = new LookupWithCodeDto
        {
            Id = Guid.NewGuid(),
            Name = "Name",
            Code = "CODE",
            Description = "Desc",
            IsActive = true
        };
        lookupWithCode.Code.Should().Be("CODE");

        var page = new PageDto { PageNumber = 2, PageSize = 25 };
        page.PageSize.Should().Be(25);

        var pageSort = new PageSortDto { SortBy = "Name", SortOrder = true };
        pageSort.SortOrder.Should().BeTrue();

        var sort = new SortDto { SortBy = "CreatedDate", SortOrder = true };
        sort.SortOrder.Should().BeTrue();

        var useSequence = new UseSequenceNumberDto { SequenceNumber = 3 };
        useSequence.SequenceNumber.Should().Be(3u);
    }
}
