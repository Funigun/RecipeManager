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

public sealed record GetAllUnitsResponse(
    Guid UnitId,
    string Name,
    string? ShortName,
    string PluralName,
    string? PluralShortName,
    string Group,
    bool IsReferenceUnit,
    decimal ConversionFactor,
    ItemActionDto Actions
)
{
    internal static GetAllUnitsResponse FromProjection(GetAllUnitsProjection unit, bool canEdit)
    {
        return new GetAllUnitsResponse
        (
            unit.Id,
            unit.Name,
            unit.ShortName,
            unit.PluralName,
            unit.PluralShortName,
            unit.Group.ToFriendlyString(),
            unit.IsReferenceUnit,
            unit.ConversionFactor,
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
                                                                     unit.Id,
                                                                     unit.Name,
                                                                     unit.ShortName,
                                                                     unit.PluralName,
                                                                     unit.PluralShortName,
                                                                     unit.Group,
                                                                     unit.IsReferenceUnit,
                                                                     unit.ConversionFactor))
                                                                 .ToListAsync(cancellationToken);

        bool canEdit = currentUser.HasRole(UserRoles.Admin);
        IEnumerable<GetAllUnitsResponse> responses = units.Select(unit => GetAllUnitsResponse.FromProjection(unit, canEdit));

        return new GetAllUnitsCollectionResponse(new CollectionActionDto(canEdit), responses);
    }
}
