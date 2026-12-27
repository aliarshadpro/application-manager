namespace AliArshadPro.ApplicationManager.Application.Accounts.Dto;

public class RegistrationRequestDto
{
    public string FirstName
    {
        get => field;
        set => field = value;
    } = null!;

    public string LastName
    {
        get => field;
        set => field = value;
    } = null!;

    public string Email
    {
        get => field;
        set => field = value;
    } = null!;

    public string Password
    {
        get => field;
        set => field = value;
    } = null!;

    public DateTime DateOfBirth
    {
        get => field;
        set => field = value;
    }

    public string PhoneNumber
    {
        get => field;
        set => field = value;
    } = null!;

    public string Address
    {
        get => field;
        set => field = value;
    } = null!;
}