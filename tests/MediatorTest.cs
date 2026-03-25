using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

using Shipstone.Mediator;

using Shipstone.MediatorTest.Mocks;
using Shipstone.Test.Mocks;

namespace Shipstone.MediatorTest;

public sealed class MediatorTest
{
    private readonly IServiceCollection _services;

    public MediatorTest()
    {
        ICollection<ServiceDescriptor> collection =
            new List<ServiceDescriptor>();

        MockServiceCollection services = new();
        services._addAction = collection.Add;
        services._getEnumeratorFunc = collection.GetEnumerator;
        this._services = services.AddMediator();
    }

#region MediateAsync methods
#region T parameter
    [Fact]
    public async Task TestMediateAsync_T_Invalid()
    {
        // Arrange
        IServiceProvider provider = new MockServiceProvider(this._services);
        IMediator mediator = provider.GetRequiredService<IMediator>();

        // Act
        ArgumentException ex =
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                mediator.MediateAsync(
                    null!,
                    CancellationToken.None
                ));

        // Assert
        Assert.Equal("mediatable", ex.ParamName);
    }

    [Fact]
    public Task TestMediateAsync_T_Valid_Failure()
    {
        // Arrange
        IServiceProvider provider = new MockServiceProvider(this._services);
        IMediator mediator = provider.GetRequiredService<IMediator>();
        IMediatable mediatable = new MockMediatable();

        // Act and assert
        return Assert.ThrowsAsync<MediatorException>(() =>
            mediator.MediateAsync(mediatable, CancellationToken.None));
    }

    [Fact]
    public Task TestMediateAsync_T_Valid_Success()
    {
        // Arrange
        MockMediatableHandler handler = new();
        this._services.AddSingleton<IMediatableHandler<MockMediatable>>(handler);
        IServiceProvider provider = new MockServiceProvider(this._services);
        IMediator mediator = provider.GetRequiredService<IMediator>();
        IMediatable mediatable = new MockMediatable();
        handler._handleAction = _ => { };

        // Act
        return mediator.MediateAsync(mediatable, CancellationToken.None);

        // Nothing to assert
    }
#endregion

#region T, TResult parameters
    [Fact]
    public async Task TestMediateAsync_T_TResult_Invalid()
    {
        // Arrange
        IServiceProvider provider = new MockServiceProvider(this._services);
        IMediator mediator = provider.GetRequiredService<IMediator>();

        // Act
        ArgumentException ex =
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                mediator.MediateAsync<Object>(
                    null!,
                    CancellationToken.None
                ));

        // Assert
        Assert.Equal("mediatable", ex.ParamName);
    }

    [Fact]
    public Task TestMediateAsync_T_TResult_Valid_Failure()
    {
        // Arrange
        IServiceProvider provider = new MockServiceProvider(this._services);
        IMediator mediator = provider.GetRequiredService<IMediator>();
        IMediatable<Object> mediatable = new MockMediatable<Object>();

        // Act and assert
        return Assert.ThrowsAsync<MediatorException>(() =>
            mediator.MediateAsync(mediatable, CancellationToken.None));
    }

    [Fact]
    public async Task TestMediateAsync_T_TResult_Valid_Success()
    {
        // Arrange
        const int RESULT = 12345;
        MockMediatableHandler<int> handler = new();
        this._services.AddSingleton<IMediatableHandler<MockMediatable<int>, int>>(handler);
        IServiceProvider provider = new MockServiceProvider(this._services);
        IMediator mediator = provider.GetRequiredService<IMediator>();
        IMediatable<int> mediatable = new MockMediatable<int>();
        handler._handleFunc = _ => RESULT;

        // Act
        int result =
            await mediator.MediateAsync(mediatable, CancellationToken.None);

        // Assert
        Assert.Equal(RESULT, result);
    }
#endregion
#endregion
}
