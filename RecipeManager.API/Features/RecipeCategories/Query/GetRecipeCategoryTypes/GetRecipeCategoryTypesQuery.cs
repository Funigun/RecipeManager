using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryTypes;

public sealed record GetRecipeCategoryTypesQuery;

public sealed record RecipeCategoryTypeOptionDto(string Id, string Name);

public sealed class GetRecipeCategoryTypesQueryHandler(
    IAuthorizationPolicy<GetRecipeCategoryTypesQuery> authorizationPolicy)
{
    public async Task<Result<RecipeCategoryTypeOptionDto[]>> Handle(
        GetRecipeCategoryTypesQuery query,
        CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(query))
        {
            return new AuthorizationError();
        }

        cancellationToken.ThrowIfCancellationRequested();
        RecipeCategoryTypeOptionDto[] options = Enum.GetValues<RecipeCategoryType>()
            .Select(type => new RecipeCategoryTypeOptionDto(type.ToString(), type.ToFriendlyString()))
            .ToArray();
        return options;
    }
}
