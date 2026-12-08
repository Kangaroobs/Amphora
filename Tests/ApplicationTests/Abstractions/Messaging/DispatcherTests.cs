using Application.Abstractions.Messaging;
using Contracts.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Application.UnitTests.Abstractions.Messaging;

public class DispatcherTests
{
    private sealed record FakeCommand(bool Invalid) : IRequest<bool>, IValidatableRequest
    {
        public IReadOnlyList<string> Validate() => Invalid ? ["Invalid."] : [];
    }

    private sealed class FakeHandler : IRequestHandler<FakeCommand, bool>
    {
        public bool WasInvoked { get; private set; }

        public Task<bool> Handle(FakeCommand request, CancellationToken cancellationToken = default)
        {
            WasInvoked = true;
            return Task.FromResult(true);
        }
    }

    private static (Dispatcher Dispatcher, FakeHandler Handler) CreateDispatcher()
    {
        var handler = new FakeHandler();
        var services = new ServiceCollection();
        services.AddSingleton<IRequestHandler<FakeCommand, bool>>(handler);

        return (new Dispatcher(services.BuildServiceProvider()), handler);
    }

    [Fact]
    public async Task Send_Throws_And_Does_Not_Invoke_Handler_When_Request_Is_Invalid()
    {
        var (dispatcher, handler) = CreateDispatcher();

        var act = () => dispatcher.Send<bool>(new FakeCommand(Invalid: true));

        await act.Should().ThrowAsync<System.ComponentModel.DataAnnotations.ValidationException>();
        handler.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task Send_Invokes_Handler_When_Request_Is_Valid()
    {
        var (dispatcher, handler) = CreateDispatcher();

        var result = await dispatcher.Send<bool>(new FakeCommand(Invalid: false));

        result.Should().BeTrue();
        handler.WasInvoked.Should().BeTrue();
    }
}
