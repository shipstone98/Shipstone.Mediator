using System;
using System.Threading;
using System.Threading.Tasks;

using Shipstone.Mediator;

namespace Shipstone.MediatorTest.Mocks;

internal sealed class MockMediatableHandler
    : IMediatableHandler<MockMediatable>
{
    internal Action<MockMediatable> _handleAction;

    internal MockMediatableHandler() =>
        this._handleAction = _ => throw new NotImplementedException();

    Task IMediatableHandler<MockMediatable>.HandleAsync(
        MockMediatable mediatable,
        CancellationToken cancellationToken
    )
    {
        this._handleAction(mediatable);
        return Task.CompletedTask;
    }
}

internal sealed class MockMediatableHandler<TResult>
    : IMediatableHandler<MockMediatable<TResult>, TResult>
{
    internal Func<MockMediatable<TResult>, TResult> _handleFunc;

    internal MockMediatableHandler() =>
        this._handleFunc = _ => throw new NotImplementedException();

    Task<TResult> IMediatableHandler<MockMediatable<TResult>, TResult>.HandleAsync(
        MockMediatable<TResult> mediatable,
        CancellationToken cancellationToken
    )
    {
        TResult result = this._handleFunc(mediatable);
        return Task.FromResult(result);
    }
}
