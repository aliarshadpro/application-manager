using AliArshadPro.ApplicationManager.Common.Models.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.EmailIntegration;

//public class EmailModule: Module
//{
//    protected override void Load(ContainerBuilder builder)
//    {
//        builder
//            .Register(c =>
//            {
//                var configuration = c.Resolve<IConfiguration>();
//                return Options.Create(configuration.GetSection("SmtpSettings").Get<SmtpSettings>());
//            }).AsImplementedInterfaces();
//    }
//}


public static class EmailModule
{
    public static IServiceCollection AddEmailModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SmtpSettings>(configuration.GetSection("SmtpSettings"));
        return services;
    }
}