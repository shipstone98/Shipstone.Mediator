using System;
using System.Threading;
using System.Threading.Tasks;

using Shipstone.Mediator;

namespace Shipstone.MediatorCli;

internal sealed class MediatableHandler : IMediatableHandler<Mediatable>
{
    Task IMediatableHandler<Mediatable>.HandleAsync(
        Mediatable mediatable,
        CancellationToken cancellationToken
    )
    {
        Console.WriteLine($"The passed value is: {mediatable.Value}");
        return Task.CompletedTask;
    }
}
