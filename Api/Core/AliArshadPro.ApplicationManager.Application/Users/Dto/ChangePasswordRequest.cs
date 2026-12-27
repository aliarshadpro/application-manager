namespace AliArshadPro.ApplicationManager.Application.Users.Dto;

public class ChangePasswordRequest
{
    public string OldPassword
    {
        get => field;
        set => field = value;
    } = null!;

    public string NewPassword
    {
        get => field;
        set => field = value;
    } = null!;

    public string ConfirmPassword
    {
        get => field;
        set => field = value;
    } = null!;
}