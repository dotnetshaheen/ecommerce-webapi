using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ECommerceWebApi.Infrastructure;

public static class DynamicServiceRegistration
{
    public static IServiceCollection AddDynamicServices(this IServiceCollection services)
    {
        var assemblies = new[]
        {
            Assembly.Load("ECommerceWebApi.Domain"),
            Assembly.Load("ECommerceWebApi.Application"),
            Assembly.Load("ECommerceWebApi.Infrastructure"),
            Assembly.Load("ECommerceWebApi.Api")
        };

        var types = assemblies.SelectMany(a => a.GetTypes())
            .Where(t => t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var type in types)
        {
            if (typeof(ITransientService).IsAssignableFrom(type))
                RegisterService(services, type, ServiceLifetime.Transient);
            else if (typeof(IScopedService).IsAssignableFrom(type))
                RegisterService(services, type, ServiceLifetime.Scoped);
            else if (typeof(ISingletonService).IsAssignableFrom(type))
                RegisterService(services, type, ServiceLifetime.Singleton);
        }

        return services;
    }

    private static void RegisterService(IServiceCollection services, Type type, ServiceLifetime lifetime)
    {
        var interfaces = type.GetInterfaces()
            .Where(i => i != typeof(ITransientService) && 
                        i != typeof(IScopedService) && 
                        i != typeof(ISingletonService))
            .ToList();

        if (interfaces.Any())
        {
            foreach (var @interface in interfaces)
            {
                services.Add(new ServiceDescriptor(@interface, type, lifetime));
            }
        }
        else
        {
            services.Add(new ServiceDescriptor(type, type, lifetime));
        }
    }
}
