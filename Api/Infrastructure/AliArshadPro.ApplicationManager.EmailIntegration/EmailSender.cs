using AliArshadPro.ApplicationManager.Common.Interfaces.Email;

namespace AliArshadPro.ApplicationManager.EmailIntegration;

public class EmailSender : IEmailSender
{
    public Task<bool> SendForgotPasswordEmail(string token, string email)
    {
        throw new NotImplementedException();
    }
}