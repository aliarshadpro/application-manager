using System.ComponentModel.DataAnnotations;

namespace AliArshadPro.ApplicationManager.Application.Users.Dto;

public class UpdateUserRequest : CreateUserRequest
{
    [Required]
    public Guid Id
    {
        get => field;
        set => field = value;
    }
}