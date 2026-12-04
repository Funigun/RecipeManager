using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Persistance.Extensions;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Units.Query.GetAllUnits;

internal sealed record GetAllUnitsProjection(
    Guid Id,
    string Name,
    string? ShortName,
    string PluralName,
    string? PluralShortName,
    UnitGroup Group,
    bool IsReferenceUnit,
    decimal ConversionFactor);

public sealed record GetAllUnitsPrimaryUnitDto(Guid Id, string Name, decimal ConversionFactor);

public sealed record GetAllUnitsResponse(
    Guid UnitId,
    string Name,
    string? ShortName,
    string PluralName,
    string? PluralShortName,
    string Group,
    bool IsBaseUnit,
    GetAllUnitsPrimaryUnitDto? PrimaryUnit,
    ItemActionDto Actions
)
{
    internal static GetAllUnitsResponse FromProjection(GetAllUnitsProjection unit, IReadOnlyDictionary<UnitGroup, GetAllUnitsProjection> units, bool canEdit)
    {
        GetAllUnitsProjection? primaryUnit = unit.IsReferenceUnit ? null : units.GetValueOrDefault(unit.Group);

        return new GetAllUnitsResponse
        (
            unit.Id,
            unit.Name,
            unit.ShortName,
            unit.PluralName,
            unit.PluralShortName,
            unit.Group.ToFriendlyString(),
            unit.IsReferenceUnit,
            primaryUnit is not null ? new GetAllUnitsPrimaryUnitDto(primaryUnit.Id, primaryUnit.Name, Math.Round(unit.ConversionFactor, 2)) : null,
            new ItemActionDto(true, canEdit, canEdit)
        );
    }
}

public sealed record GetAllUnitsCollectionResponse(CollectionActionDto Actions, IEnumerable<GetAllUnitsResponse> Units);

public sealed class GetAllUnitsQueryHandler(IAppDbContext dbContext, ICurrentUser currentUser)
{
    public async Task<GetAllUnitsCollectionResponse> Handle(CancellationToken cancellationToken)
    {
        List<GetAllUnitsProjection> units = await dbContext.Units.AsNoTracking()
                                                                 .DefaultOrder()
                                                                 .Select(unit => new GetAllUnitsProjection(
                                                                     unit.Id.Value,
                                                                     unit.Name,
                                                                     unit.ShortName,
                                                                     unit.PluralName,
                                                                     unit.PluralShortName,
                                                                     unit.Group,
                                                                     unit.IsReferenceUnit,
                                                                     unit.ConversionFactor))
                                                                 .ToListAsync(cancellationToken);

        Dictionary<UnitGroup, GetAllUnitsProjection> referenceUnits = units
            .Where(unit => unit.IsReferenceUnit)
            .ToDictionary(unit => unit.Group);

        bool canEdit = currentUser.HasRole(UserRoles.Admin);
        IEnumerable<GetAllUnitsResponse> responses = units.Select(unit => GetAllUnitsResponse.FromProjection(unit, referenceUnits, canEdit));

        return new GetAllUnitsCollectionResponse(new CollectionActionDto(canEdit), responses);
    }
}
