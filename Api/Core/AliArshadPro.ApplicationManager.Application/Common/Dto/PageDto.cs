namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public class PageDto
{
    public int PageNumber
    {
        get => field;
        set => field = value;
    } = 1;

    public int PageSize
    {
        get => field;
        set => field = value;
    } = 10;
}