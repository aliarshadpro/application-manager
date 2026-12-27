using System.ComponentModel.DataAnnotations;

namespace AliArshadPro.ApplicationManager.Application.Accounts.Dto;

public class ResetPasswordRequestDto
{
    [Required]
    [DataType(DataType.Password)]
    public string Password
    {
        get => field;
        set => field = value;
    } = null!;

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword
    {
        get => field;
        set => field = value;
    } = null!;

    public string Email
    {
        get => field;
        set => field = value;
    } = null!;

    public string Token
    {
        get => field;
        set => field = value;
    } = null!;
}