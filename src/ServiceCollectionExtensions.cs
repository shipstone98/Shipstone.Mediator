using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Shipstone.Mediator;

/// <summary>
/// Provides a set of <c>static</c> methods (<c>Shared</c> in Visual Basic) methods for registering services with objects that implement <see cref="IServiceCollection" />.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers mediatable handlers required by mediator services in the specified assemblies.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> to register services with.</param>
    /// <param name="assemblies">The assemblies to register mediatable handlers from.</param>
    /// <returns>A reference to <c><paramref name="services" /></c> that can be further used to register services.</returns>
    /// <exception cref="ArgumentException"><c><paramref name="assemblies" /></c> contains one or more elements that are <c>null</c>.</exception>
    /// <exception cref="ArgumentNullException"><c><paramref name="services" /></c> is <c>null</c> -or- <c><paramref name="assemblies" /></c> is <c>null</c>.</exception>
    /// <exception cref="ReflectionTypeLoadException">One or more of the provided assemblies contains one or more types that cannot be loaded.</exception>
    /// <exception cref="TargetInvocationException">A static initializer is invoked and throws an exception.</exception>
    public static IServiceCollection AddMediatableHandlersFromAssemblies(
        this IServiceCollection services,
        params Assembly[] assemblies
    )
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblies);

        if (assemblies.Any(a => a is null))
        {
            throw new ArgumentException(
                $"{nameof (assemblies)} contains one or more elements that are null.",
                nameof (assemblies)
            );
        }

        Type handlerType = typeof (IMediatableHandler<>);
        Type handlerResultType = typeof (IMediatableHandler<,>);

        foreach (Assembly assembly in assemblies)
        {
            foreach (Type type in assembly.GetTypes())
            {
                IEnumerable<Type> interfaceTypes =
                    type
                        .GetInterfaces()
                        .Where(i => i.IsGenericType);

                foreach (Type interfaceType in interfaceTypes)
                {
                    Type genericInterfaceType =
                        interfaceType.GetGenericTypeDefinition();

                    if (
                        handlerType.Equals(genericInterfaceType)
                        || handlerResultType.Equals(genericInterfaceType)
                    )
                    {
                        services.AddTransient(interfaceType, type);
                    }
                }
            }
        }

        return services;
    }

    /// <summary>
    /// Registers services required by mediator services.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> to register services with.</param>
    /// <returns>A reference to <c><paramref name="services" /></c> that can be further used to register services.</returns>
    /// <exception cref="ArgumentNullException"><c><paramref name="services" /></c> is <c>null</c>.</exception>
    public static IServiceCollection AddMediator(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.AddTransient<IMediator, Mediator>();
    }
}
