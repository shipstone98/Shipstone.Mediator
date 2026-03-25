using System;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;

using Shipstone.Mediator;
using Shipstone.MediatorCli;

IServiceCollection services = new ServiceCollection();

services
    .AddMediator()
    .AddTransient<IMediatableHandler<Mediatable>, MediatableHandler>()
    .AddTransient<IMediatableHandler<ResultMediatable, String>, ResultMediatableHandler>();

await using ServiceProvider provider = services.BuildServiceProvider();
IMediator mediator = provider.GetRequiredService<IMediator>();
Mediatable mediatable = new(12345);
ResultMediatable resultMediatable = new(67890);
await mediator.MediateAsync(mediatable, CancellationToken.None);

String result =
    await mediator.MediateAsync(resultMediatable, CancellationToken.None);

Console.WriteLine($"The value returned from the mediatable for result is: {result}");
return 0;
