namespace AliArshadPro.ApplicationManager.Application.Accounts.Dto;

public class GetUserDetailsResponseDto
{
    public int Id
    {
        get => field;
        set => field = value;
    }

    public string FullName
    {
        get => field;
        set => field = value;
    } = null!;

    public string Email
    {
        get => field;
        set => field = value;
    } = null!;

    public string? ImageUrl
    {
        get => field;
        set => field = value;
    }

    public string Username
    {
        get => field;
        set => field = value;
    } = null!;
}