namespace AliArshadPro.ApplicationManager.Common.Interfaces.Email;

public interface IEmailSender
{
    Task<bool> SendForgotPasswordEmail(string token, string email);
}