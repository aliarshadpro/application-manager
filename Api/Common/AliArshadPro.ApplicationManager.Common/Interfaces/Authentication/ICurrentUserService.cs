namespace AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;

public interface ICurrentUserService
{
    public Guid UserId { get; }

    bool IsAuthenticated { get; }
}