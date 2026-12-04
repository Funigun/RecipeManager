using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Persistance.Configuration.Id;

public class GuidFinalizingConvention : IModelFinalizingConvention
{
    public void ProcessModelFinalizing(IConventionModelBuilder modelBuilder, IConventionContext<IConventionModelBuilder> context)
    {
        foreach (IConventionEntityType entityType in modelBuilder.Metadata.GetEntityTypes())
        {
            foreach (IConventionProperty property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(Guid) &&
                    property.ValueGenerated == ValueGenerated.OnAdd)
                {
                    property.SetValueGeneratorFactory((_, _) => new GuidValueGenerator());
                }
                else if (typeof(IEntityId).IsAssignableFrom(property.ClrType) &&
                         property.ValueGenerated == ValueGenerated.OnAdd)
                {
                    Type generatorType = typeof(StrongIdValueGenerator<>).MakeGenericType(property.ClrType);
                    property.SetValueGeneratorFactory((_, _) =>
                        (Microsoft.EntityFrameworkCore.ValueGeneration.ValueGenerator)Activator.CreateInstance(generatorType)!);
                }
            }
        }
    }
}
