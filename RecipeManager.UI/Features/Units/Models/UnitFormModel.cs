namespace RecipeManager.UI.Features.Units.Models;

public sealed class UnitFormModel
{
    public string Name { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string PluralName { get; set; } = string.Empty;

    public string? PluralShortName { get; set; }

    public string? Group { get; set; }

    public bool IsReferenceUnit { get; set; }

    public decimal ConversionFactor { get; set; } = 1m;
}

public sealed class UnitDialogState
{
    public string? FormError { get; set; }

    public Dictionary<string, string[]> FieldErrors { get; } = new(StringComparer.OrdinalIgnoreCase);

    public string? ErrorFor(string fieldName)
    {
        return FieldErrors.TryGetValue(fieldName, out string[]? errors)
            ? string.Join(Environment.NewLine, errors)
            : null;
    }

    public void Clear()
    {
        FormError = null;
        FieldErrors.Clear();
    }
}
