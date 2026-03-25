using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Shipstone.Mediator;

internal sealed class Mediator : IMediator
{
    private readonly IServiceProvider _provider;

    public Mediator(IServiceProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        this._provider = provider;
    }

    Task IMediator.MediateAsync(
        IMediatable mediatable,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(mediatable);
        Type type = mediatable.GetType();
        Type handlerType = typeof (IMediatableHandler<>).MakeGenericType(type);
        Object? handler = this._provider.GetService(handlerType);

        if (handler is null)
        {
            throw new MediatorException("The provided object could not be mediated.");
        }

        MethodInfo handleMethod =
            handlerType
                .GetMethods()
                .First(m => m.Name.Equals("HandleAsync"));

        Object?[]? parameters =
            new Object?[2] { mediatable, cancellationToken };

        return (Task) handleMethod.Invoke(handler, parameters)!;
    }

    Task<TResult> IMediator.MediateAsync<TResult>(
        IMediatable<TResult> mediatable,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(mediatable);
        Type type = mediatable.GetType();

        Type handlerType =
            typeof (IMediatableHandler<,>).MakeGenericType(
                type,
                typeof (TResult)
            );

        Object? handler = this._provider.GetService(handlerType);

        if (handler is null)
        {
            throw new MediatorException("The provided object could not be mediated.");
        }

        MethodInfo handleMethod =
            handlerType
                .GetMethods()
                .First(m => m.Name.Equals("HandleAsync"));

        Object?[]? parameters =
            new Object?[2] { mediatable, cancellationToken };

        return (Task<TResult>) handleMethod.Invoke(handler, parameters)!;
    }
}
