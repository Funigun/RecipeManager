using RecipeManager.Api.Domain.Units;

namespace RecipeManager.Api.Persistance.Extensions;

public static class UnitQueryExtensions
{
    extension(IQueryable<Unit> query)
    {
        public IOrderedQueryable<Unit> DefaultOrder() => query.OrderBy(unit => unit.Group)
                                                              .ThenBy(unit => unit.IsReferenceUnit ? 0 : 1)
                                                              .ThenBy(unit => unit.ConversionFactor)
                                                              .ThenBy(unit => unit.Name);
    }
}
