namespace Contracts.Abstractions.Messaging;

public interface IValidatableRequest
{
    IReadOnlyList<string> Validate();
}
