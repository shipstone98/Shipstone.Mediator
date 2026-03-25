using Shipstone.Mediator;

namespace Shipstone.MediatorTest.Mocks;

internal readonly struct MockMediatable : IMediatable { }

internal readonly struct MockMediatable<TResult> : IMediatable<TResult> { }
