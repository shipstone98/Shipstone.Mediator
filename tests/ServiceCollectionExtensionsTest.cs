using System;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

using Shipstone.Mediator;

using Shipstone.Test.Mocks;

namespace Shipstone.MediatorTest;

public sealed class ServiceCollectionExtensionsTest
{
    [Fact]
    public void TestAddMediator_Invalid()
    {
        // Act
        ArgumentException ex =
            Assert.Throws<ArgumentNullException>(() =>
                ServiceCollectionExtensions.AddMediator(null!));

        // Assert
        Assert.Equal("services", ex.ParamName);
    }

    [Fact]
    public void TestAddMediator_Valid()
    {
        // Arrange
        ServiceDescriptor? descriptor = null;
        MockServiceCollection services = new();
        services._addAction = d => descriptor = d;

        // Act
        IServiceCollection result =
            ServiceCollectionExtensions.AddMediator(services);

        // Assert
        Assert.Same(services, result);
        Assert.NotNull(descriptor);
        Assert.Equal(ServiceLifetime.Transient, descriptor.Lifetime);
        Assert.Equal(typeof (IMediator), descriptor.ServiceType);
    }
}
