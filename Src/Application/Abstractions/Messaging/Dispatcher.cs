using Microsoft.Extensions.DependencyInjection;

namespace Application.Abstractions.Messaging;

public sealed class Dispatcher(IServiceProvider serviceProvider) : IDispatcher
{
    public async Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        if (request is IValidatableRequest validatable)
        {
            var errors = validatable.Validate();
            if (errors.Count > 0)
                throw new ValidationException(string.Join(" ", errors));
        }

        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        var handler = serviceProvider.GetRequiredService(handlerType);

        var method = handlerType.GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.Handle))
            ?? throw new InvalidOperationException("Handler method not found.");

        var result = method.Invoke(handler, [request, cancellationToken])
            ?? throw new InvalidOperationException("Handler returned null.");

        return await (Task<TResponse>)result;
    }
}