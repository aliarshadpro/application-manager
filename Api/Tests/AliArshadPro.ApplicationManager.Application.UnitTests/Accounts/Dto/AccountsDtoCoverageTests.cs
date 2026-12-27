using AliArshadPro.ApplicationManager.Application.Accounts.Dto;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Accounts.Dto;

public class AccountsDtoCoverageTests
{
    [Fact]
    public void GetUserDetailsResponseDto_CanSetAndReadProperties()
    {
        var dto = new GetUserDetailsResponseDto
        {
            Id = 42,
            FullName = "Test User",
            Email = "user@example.com",
            ImageUrl = "https://img.local/u.png",
            Username = "test-user"
        };

        dto.Id.Should().Be(42);
        dto.FullName.Should().Be("Test User");
        dto.Email.Should().Be("user@example.com");
        dto.ImageUrl.Should().Be("https://img.local/u.png");
        dto.Username.Should().Be("test-user");
    }

    [Fact]
    public void GetProfileSettingsDto_CanSetAndReadProperties()
    {
        var dto = new GetProfileSettingsDto
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@example.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            PhoneNumber = "555-0000",
            ProfileImage = "profile.png",
            Address = "123 Main St",
            GenderId = 2,
            MilitaryBranchId = 3,
            MilitaryStatusId = 4,
            MilitaryBranches = [new MilitaryBranchDto { Id = 1, Name = "Branch" }],
            MilitaryStatuses = [new MilitaryStatusDto { Id = 2, Name = "Status" }]
        };

        dto.FirstName.Should().Be("Jane");
        dto.LastName.Should().Be("Doe");
        dto.Email.Should().Be("jane.doe@example.com");
        dto.DateOfBirth.Should().Be(new DateTime(1990, 1, 1));
        dto.PhoneNumber.Should().Be("555-0000");
        dto.ProfileImage.Should().Be("profile.png");
        dto.Address.Should().Be("123 Main St");
        dto.GenderId.Should().Be(2);
        dto.MilitaryBranchId.Should().Be(3);
        dto.MilitaryStatusId.Should().Be(4);
        dto.MilitaryBranches.Should().ContainSingle(b => b.Name == "Branch");
        dto.MilitaryStatuses.Should().ContainSingle(s => s.Name == "Status");
    }

    [Fact]
    public void RegistrationRequestDto_CanSetAndReadProperties()
    {
        var dto = new RegistrationRequestDto
        {
            FirstName = "First",
            LastName = "Last",
            Email = "new@example.com",
            Password = "Password1",
            DateOfBirth = new DateTime(1995, 5, 5),
            PhoneNumber = "555-3333",
            Address = "456 Main St"
        };

        dto.FirstName.Should().Be("First");
        dto.LastName.Should().Be("Last");
        dto.Email.Should().Be("new@example.com");
        dto.Password.Should().Be("Password1");
        dto.DateOfBirth.Should().Be(new DateTime(1995, 5, 5));
        dto.PhoneNumber.Should().Be("555-3333");
        dto.Address.Should().Be("456 Main St");
    }

    [Fact]
    public void UpdateUserRequestDto_CanSetAndReadProperties()
    {
        var dto = new UpdateUserRequestDto
        {
            FirstName = "First",
            LastName = "Last",
            DateOfBirth = new DateTime(1992, 2, 2),
            PhoneNumber = "555-1111",
            Address = "789 Main St",
            GenderId = 1,
            MilitaryBranchId = 2,
            MilitaryStatusId = 3
        };

        dto.FirstName.Should().Be("First");
        dto.LastName.Should().Be("Last");
        dto.DateOfBirth.Should().Be(new DateTime(1992, 2, 2));
        dto.PhoneNumber.Should().Be("555-1111");
        dto.Address.Should().Be("789 Main St");
        dto.GenderId.Should().Be(1);
        dto.MilitaryBranchId.Should().Be(2);
        dto.MilitaryStatusId.Should().Be(3);
    }
}
