using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Unit.Tests.CoreApi.Domain;

public sealed class MealCategoryLifecycleTests
{
    [Fact]
    public void Create_TrimsName_AndStartsActive()
    {
        MealCategory category = MealCategory.Create("  Lunch  ");

        Assert.Equal("Lunch", category.Name);
        Assert.Equal(MealCategoryStatus.Active, category.Status);
        new MealCategoryDomainValidator().Validate(category);
    }

    [Fact]
    public void SoftDelete_AndRestore_ChangeStatus()
    {
        MealCategory category = MealCategory.Create("Lunch");

        category.SoftDelete();
        Assert.Equal(MealCategoryStatus.SoftDeleted, category.Status);

        category.Restore();
        Assert.Equal(MealCategoryStatus.Active, category.Status);
    }

    [Fact]
    public void LifecycleMethods_RejectInvalidTransitions()
    {
        MealCategory category = MealCategory.Create("Lunch");

        Assert.Throws<InvalidOperationException>(category.Restore);
        category.SoftDelete();
        Assert.Throws<InvalidOperationException>(category.SoftDelete);
        category.Restore();
        Assert.Throws<InvalidOperationException>(category.Restore);
    }

    [Theory]
    [InlineData("")]
    [InlineData("                                                                                                                                                                     ")]
    public void DomainValidator_RejectsEmptyOrOverlongNames(string name)
    {
        MealCategory category = MealCategory.Create(name);

        Assert.Throws<DomainValidationException>(() => new MealCategoryDomainValidator().Validate(category));
    }

    [Fact]
    public void DomainValidator_RejectsUntrimmedName()
    {
        MealCategory category = MealCategory.Create("Lunch");
        category.Name = " Lunch ";

        Assert.Throws<DomainValidationException>(() => new MealCategoryDomainValidator().Validate(category));
    }
}
