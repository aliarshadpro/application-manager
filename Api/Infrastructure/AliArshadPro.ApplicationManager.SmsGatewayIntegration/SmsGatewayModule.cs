using AliArshadPro.ApplicationManager.Common.Models.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.SmsGatewayIntegration;


public static class SmsGatewayModule
{
    public static IServiceCollection AddSmsGatewayModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SmsGatewaySettings>(configuration.GetSection("SmsGatewaySettings"));
        return services;
    }
}
