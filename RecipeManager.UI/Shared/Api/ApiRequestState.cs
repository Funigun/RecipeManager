namespace RecipeManager.UI.Shared.Api;

public class ApiRequestState
{
    public bool IsRunning { get; private set; }

    public string? ErrorMessage { get; private set; }

    public void ClearError()
    {
        ErrorMessage = null;
    }

    public void SetError(string? message)
    {
        ErrorMessage = message;
    }

    internal void Begin()
    {
        IsRunning = true;
        ErrorMessage = null;
    }

    internal void End()
    {
        IsRunning = false;
    }
}

public sealed class ApiLoadState<T> : ApiRequestState
    where T : class
{
    public T? Value { get; private set; }

    internal void SetValue(T value)
    {
        Value = value;
    }
}
