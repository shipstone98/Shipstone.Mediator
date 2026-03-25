using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

using Shipstone.Mediator;

using Shipstone.MediatorTest.Mocks;
using Shipstone.Test.Mocks;

namespace Shipstone.MediatorTest;

public sealed class ServiceCollectionExtensionsTest
{
#region AddMediatableHandlersFromAssemblies method
#region Invalid arguments
    [Fact]
    public void TestAddMediatableHandlersFromAssemblies_Invalid_AssembliesContainsNull()
    {
        // Arrange
        IServiceCollection services = new MockServiceCollection();

        // Act
        ArgumentException ex =
            Assert.Throws<ArgumentException>(() =>
                ServiceCollectionExtensions.AddMediatableHandlersFromAssemblies(
                    services,
                    null!,
                    null!
                ));

        // Assert
        Assert.Equal("assemblies", ex.ParamName);
    }

    [Fact]
    public void TestAddMediatableHandlersFromAssemblies_Invalid_AssembliesNull()
    {
        // Arrange
        IServiceCollection services = new MockServiceCollection();

        // Act
        ArgumentException ex =
            Assert.Throws<ArgumentNullException>(() =>
                ServiceCollectionExtensions.AddMediatableHandlersFromAssemblies(
                    services,
                    null!
                ));

        // Assert
        Assert.Equal("assemblies", ex.ParamName);
    }

    [Fact]
    public void TestAddMediatableHandlersFromAssemblies_Invalid_ServicesNull()
    {
        // Act
        ArgumentException ex =
            Assert.Throws<ArgumentNullException>(() =>
                ServiceCollectionExtensions.AddMediatableHandlersFromAssemblies(null!));

        // Assert
        Assert.Equal("services", ex.ParamName);
    }
#endregion

#region Valid arguments
    [Fact]
    public void TestAddMediatableHandlersFromAssemblies_Valid_Empty()
    {
        // Arrange
        IServiceCollection services = new MockServiceCollection();

        // Act
        IServiceCollection result =
            ServiceCollectionExtensions.AddMediatableHandlersFromAssemblies(services);

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void TestAddMediatableHandlersFromAssemblies_Valid_NotEmpty_Contains()
    {
        // Arrange
        ICollection<ServiceDescriptor> collection =
            new List<ServiceDescriptor>();

        MockServiceCollection services = new();
        MockAssembly assembly1 = new();
        MockAssembly assembly2 = new();

        assembly1._getTypesFunc = () =>
            new Type[]
            {
                typeof (IMediatableHandler<IMediatable>),
                typeof (MockMediatableHandler)
            };

        assembly2._getTypesFunc = () =>
            new Type[]
            {
                typeof (IMediatableHandler<IMediatable<Object>, Object>),
                typeof (MockMediatableHandler<Object>)
            };

        services._addAction = collection.Add;

        // Act
        IServiceCollection result =
            ServiceCollectionExtensions.AddMediatableHandlersFromAssemblies(
                services,
                assembly1,
                assembly2
            );

        // Assert
        Assert.Same(services, result);
        Assert.Equal(2, collection.Count);

        ServiceDescriptor handler =
            collection.First(d =>
                d.ServiceType.Equals(typeof (IMediatableHandler<MockMediatable>)));

        ServiceDescriptor resultHandler =
            collection.First(d =>
                d.ServiceType.Equals(typeof (IMediatableHandler<MockMediatable<Object>, Object>)));

        Assert.Equal(ServiceLifetime.Transient, handler.Lifetime);
        Assert.Equal(ServiceLifetime.Transient, resultHandler.Lifetime);
    }

    [Fact]
    public void TestAddMediatableHandlersFromAssemblies_Valid_NotEmpty_NotContains()
    {
        // Arrange
        IServiceCollection services = new MockServiceCollection();
        MockAssembly assembly1 = new();
        MockAssembly assembly2 = new();

        assembly1._getTypesFunc = () =>
            new Type[] { typeof (IMediatableHandler<IMediatable>) };

        assembly2._getTypesFunc = () =>
            new Type[]
            {
                typeof (IMediatableHandler<IMediatable<Object>, Object>)
            };

        // Act
        IServiceCollection result =
            ServiceCollectionExtensions.AddMediatableHandlersFromAssemblies(
                services,
                assembly1,
                assembly2
            );

        // Assert
        Assert.Same(services, result);
    }
#endregion
#endregion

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
