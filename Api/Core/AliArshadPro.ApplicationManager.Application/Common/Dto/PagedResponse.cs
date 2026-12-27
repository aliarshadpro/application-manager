namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public class PagedResponse<T> where T : class
{
    public List<T> Data
    {
        get => field;
        set => field = value;
    } = new List<T>();

    public int TotalRecords
    {
        get => field;
        set => field = value;
    }
}