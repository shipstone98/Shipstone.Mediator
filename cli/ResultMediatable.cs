using System;

using Shipstone.Mediator;

namespace Shipstone.MediatorCli;

internal sealed record ResultMediatable(int Value) : IMediatable<String> { }
