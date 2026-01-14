using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RagChat.Application.Behaviors;

namespace RagChat.Application.Extensions;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services, 
        Assembly assembly)
    {
        services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(assembly);
            
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.AddOpenBehavior(typeof(CachingBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);
        services.AddAutoMapper(assembly);

        return services;
    }
}
