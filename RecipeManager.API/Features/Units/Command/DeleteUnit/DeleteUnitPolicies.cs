using FluentValidation;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.Units.Command.DeleteUnit;

public sealed class DeleteUnitAuthorizationPolicy(ICurrentUser currentUser) : IAuthorizationPolicy<DeleteUnitCommand>
{
    public Task<bool> IsAuthorized(DeleteUnitCommand command)
    {
        return Task.FromResult(currentUser.HasRole(UserRoles.Admin));
    }
}

public sealed class DeleteUnitValidationPolicy : BaseValidator<DeleteUnitCommand>
{
    public DeleteUnitValidationPolicy(IAppDbContext dbContext)
    {
        RuleFor(command => command.UnitId)
            .Cascade(CascadeMode.Stop)
            .MustNotBeCurrentGroupReference(dbContext, "Cannot delete a group's reference unit; demote it first")
            .MustNotBeReferencedByIngredientsOrRecipes(dbContext, "Cannot delete a unit that is in use");
    }
}
