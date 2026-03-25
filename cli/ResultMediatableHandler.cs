using System;
using System.Threading;
using System.Threading.Tasks;

using Shipstone.Mediator;

namespace Shipstone.MediatorCli;

internal sealed class ResultMediatableHandler
    : IMediatableHandler<ResultMediatable, String>
{
    Task<String> IMediatableHandler<ResultMediatable, String>.HandleAsync(
        ResultMediatable mediatable,
        CancellationToken cancellationToken
    )
    {
        int val = mediatable.Value;
        Console.WriteLine($"The passed value is: {val}");
        String result = val.ToString();
        return Task.FromResult(result);
    }
}
