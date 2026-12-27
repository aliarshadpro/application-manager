namespace AliArshadPro.ApplicationManager.Application.Accounts.Dto;

public class PasswordResetRequestDto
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