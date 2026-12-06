namespace RecipeManager.Api.Shared.Contracts.Exceptions;

public class DomainValidationException : Exception
{
    public DomainValidationException(string message) : base(message)
    {
    }
}
