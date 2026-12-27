namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public class EntityDto
{
    public Guid Id
    {
        get => field;
        set => field = value;
    }

    public bool IsActive
    {
        get => field;
        set => field = value;
    }

    public bool IsDeleted
    {
        get => field;
        set => field = value;
    }
}