using RecipeManager.UI.Features.Units.Shared;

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

    public static UnitFormModel FromApiResponse(UnitResponse response)
    {
        return new UnitFormModel
        {
            Name = response.Name,
            ShortName = response.ShortName,
            PluralName = response.PluralName,
            PluralShortName = response.PluralShortName,
            Group = response.Group,
            IsReferenceUnit = response.IsReferenceUnit,
            ConversionFactor = response.ConversionFactor
        };
    }

    public UnitRequest ToApiRequest()
    {
        int group = Group switch
        {
            "Weight" => 0,
            "Volume" => 1,
            "Quantity" => 2,
            _ => throw new InvalidOperationException("The selected unit group is not supported.")
        };

        return new UnitRequest(
            Name,
            ShortName,
            PluralName,
            PluralShortName,
            group,
            IsReferenceUnit,
            ConversionFactor);
    }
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
