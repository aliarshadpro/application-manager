namespace AliArshadPro.ApplicationManager.Application.Accounts.Dto;

public class AuthenticationRequestDto
{
    public string Username
    {
        get => field;
        set => field = value;
    } = null!;

    public string Password
    {
        get => field;
        set => field = value;
    } = null!;

    [JsonIgnore]
    public string? DeviceIdentifier
    {
        get => field;
        set => field = value;
    }
}