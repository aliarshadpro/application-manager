using Microsoft.AspNetCore.Http;

namespace AliArshadPro.ApplicationManager.Application.Accounts.Dto;

public class UpdateUserRequestDto
{
    public string FirstName
    {
        get => field;
        set => field = value;
    } = null!;

    public string LastName
    {
        get => field;
        set => field = value;
    } = null!;

    public DateTime DateOfBirth
    {
        get => field;
        set => field = value;
    }

    public string PhoneNumber
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public IFormFile? ImageUrl
    {
        get => field;
        set => field = value;
    }

    public string Address
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public int GenderId
    {
        get => field;
        set => field = value;
    }

    public int? MilitaryBranchId
    {
        get => field;
        set => field = value;
    }

    public int? MilitaryStatusId
    {
        get => field;
        set => field = value;
    }
}