using Contracts.Abstractions.Messaging;

namespace UI.UnitTests.Common;

internal sealed class FakeDispatcher : IDispatcher
{
    private readonly Dictionary<Type, Func<object, Task<object>>> _handlers = new();

    public FakeDispatcher When<TRequest, TResponse>(Func<TRequest, TResponse> handler)
        where TRequest : IRequest<TResponse>
    {
        _handlers[typeof(TRequest)] = request => Task.FromResult<object>(handler((TRequest)request)!);
        return this;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        if (!_handlers.TryGetValue(request.GetType(), out var handler))
            throw new InvalidOperationException($"No fake handler registered for {request.GetType().Name}.");

        return (TResponse)await handler(request);
    }
}