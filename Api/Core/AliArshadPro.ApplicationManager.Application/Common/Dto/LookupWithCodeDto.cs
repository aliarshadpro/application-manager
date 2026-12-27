namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public class LookupWithCodeDto : LookupDto
{
    public string Code
    {
        get => field;
        set => field = value;
    } = string.Empty;
}