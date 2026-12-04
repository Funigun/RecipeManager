using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Persistance.Configuration.Id;

public sealed class StrongIdValueGenerator<TId> : ValueGenerator<TId>
    where TId : struct, IEntityId
{
    public override bool GeneratesTemporaryValues => false;

    public override TId Next(EntityEntry entry)
    {
        return (TId)Activator.CreateInstance(typeof(TId), Guid.CreateVersion7())!;
    }
}
