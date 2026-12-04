using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Domain.Units.Enums;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Units.Query.GetUnitById;

public sealed record GetUnitByIdQuery(Guid UnitId);

internal sealed record GetUnitByIdProjection(
    Guid Id,
    string Name,
    string? ShortName,
    string PluralName,
    string? PluralShortName,
    UnitGroup Group,
    bool IsReferenceUnit,
    decimal ConversionFactor);

public sealed record GetUnitByIdResponse(
    Guid UnitId,
    string Name,
    string? ShortName,
    string PluralName,
    string? PluralShortName,
    int Group,
    bool IsBaseUnit,
    Guid? PrimaryUnit,
    decimal ConversionFactor,
    ItemActionDto Actions
)
{
    internal static GetUnitByIdResponse FromProjection(GetUnitByIdProjection unit, Guid? primaryUnit, bool canEdit)
    {
        return new GetUnitByIdResponse
        (
            unit.Id,
            unit.Name,
            unit.ShortName,
            unit.PluralName,
            unit.PluralShortName,
            (int)unit.Group,
            unit.IsReferenceUnit,
            primaryUnit,
            unit.ConversionFactor,
            new ItemActionDto(true, canEdit, canEdit)
        );
    }
}

public sealed class GetUnitByIdQueryHandler(IAppDbContext dbContext, ICurrentUser currentUser)
{
    public async Task<Result<GetUnitByIdResponse>> Handle(GetUnitByIdQuery query, CancellationToken cancellationToken)
    {
        UnitId id = new(query.UnitId);
        GetUnitByIdProjection? unit = await dbContext.Units.AsNoTracking()
            .Where(unit => unit.Id == id)
            .Select(unit => new GetUnitByIdProjection(
                unit.Id.Value,
                unit.Name,
                unit.ShortName,
                unit.PluralName,
                unit.PluralShortName,
                unit.Group,
                unit.IsReferenceUnit,
                unit.ConversionFactor))
            .FirstOrDefaultAsync(cancellationToken);

        if (unit is null)
        {
            return new NotFoundError();
        }

        Guid? primaryUnit = unit.IsReferenceUnit
            ? null
            : await dbContext.Units.AsNoTracking()
                .Where(candidate => candidate.Group == unit.Group && candidate.IsReferenceUnit)
                .Select(candidate => (Guid?)candidate.Id.Value)
                .FirstOrDefaultAsync(cancellationToken);

        bool canEdit = currentUser.HasRole(UserRoles.Admin);
        return GetUnitByIdResponse.FromProjection(unit, primaryUnit, canEdit);
    }
}
