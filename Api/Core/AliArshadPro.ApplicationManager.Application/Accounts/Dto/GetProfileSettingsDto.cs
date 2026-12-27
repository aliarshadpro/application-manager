namespace AliArshadPro.ApplicationManager.Application.Accounts.Dto;

public class GetProfileSettingsDto
{
    public string FirstName
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public string LastName
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public string Email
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
    } = null!;

    public string? ProfileImage
    {
        get => field;
        set => field = value;
    }

    public string Address
    {
        get => field;
        set => field = value;
    } = null!;

    public int GenderId
    {
        get => field;
        set => field = value;
    }

    public long? MilitaryBranchId
    {
        get => field;
        set => field = value;
    }

    public long? MilitaryStatusId
    {
        get => field;
        set => field = value;
    }

    public List<MilitaryBranchDto>? MilitaryBranches
    {
        get => field;
        set => field = value;
    } = null!;

    public List<MilitaryStatusDto>? MilitaryStatuses
    {
        get => field;
        set => field = value;
    } = null!;
}