using RecipeManager.Api.Domain.Recipes.Enums;

namespace RecipeManager.Api.Domain.Recipes.ValueObjects;

public sealed record RecipeSection
{
    private readonly List<RecipeStep> _steps = [];

    public RecipeSectionType Type { get; set; }

    public IReadOnlyList<RecipeStep> Steps => _steps;

    private RecipeSection()
    {
    }

    public static RecipeSection Create(int type, IEnumerable<RecipeStep> steps)
    {
        RecipeSection section = new()
        {
            Type = (RecipeSectionType)type
        };

        section._steps.AddRange(steps);
        return section;
    }

    public void UpdateSection(RecipeSection recipeSection)
    {
        IEnumerable<RecipeStep> stepsToRemove = Steps.Where(step => step.Order > recipeSection.Steps.Count);
        _steps.RemoveAll(step => stepsToRemove.Contains(step));

        foreach (RecipeStep existingStep in Steps)
        {
            RecipeStep updatedStep = recipeSection.Steps.First(step => step.Order == existingStep.Order);
            existingStep.Description = updatedStep.Description;
            existingStep.ImageUrl = updatedStep.ImageUrl;
        }

        IEnumerable<RecipeStep> stepsToAdd = recipeSection.Steps.Where(step => step.Order > Steps.Count);

        foreach (RecipeStep newStep in stepsToAdd)
        {
            _steps.Add(newStep);
        }
    }
}
