namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public class PageSortDto : PageDto
{
    public string? SortBy
    {
        get => field;
        set => field = value;
    }

    public bool SortOrder
    {
        get => field;
        set => field = value;
    }
}