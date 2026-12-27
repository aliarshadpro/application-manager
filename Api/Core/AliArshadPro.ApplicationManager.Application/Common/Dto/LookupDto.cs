namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public class LookupDto
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }

    public string Name
    {
        get => field;
        set => field = value;
    } = string.Empty;

    public string? Description
    {
        get => field;
        set => field = value;
    }

    public bool IsActive
    {
        get => field;
        set => field = value;
    } = true;
}