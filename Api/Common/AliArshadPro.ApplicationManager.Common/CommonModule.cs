using AliArshadPro.ApplicationManager.Common.Services.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Common;

public static class CommonModule
{
    public static IServiceCollection AddCommon(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IHeaderService, HeaderService>();
        
        return services;
    }

    //private static void ResolveServices(ref IServiceCollection services)
    //{
    //    // todo: refactor
    //    builder.RegisterType<AccountService>()
    //        .As<IAccountService>()
    //        .InstancePerLifetimeScope();
    //}

    //private void AddValidations(ref ContainerBuilder builder)
    //{
    //    builder.RegisterType<AuthenticationRequestValidator>()
    //        .As<IValidator<AuthenticationRequestDto>>()
    //        .InstancePerDependency();

    //    builder.RegisterType<RegistrationRequestValidator>()
    //        .As<IValidator<RegistrationRequestDto>>()
    //        .InstancePerDependency();

    //    builder.RegisterType<PasswordResetValidator>()
    //        .As<IValidator<PasswordResetRequestDto>>()
    //        .InstancePerDependency();
    //}
}