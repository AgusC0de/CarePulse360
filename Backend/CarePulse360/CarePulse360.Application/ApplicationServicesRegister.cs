using Microsoft.Extensions.DependencyInjection;


namespace CarePulse360.Application;

public static class ApplicationServicesRegister
{
    public static void RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddMediator(opts =>
        {
            opts.ServiceLifetime = ServiceLifetime.Scoped;
        });

    }
}
