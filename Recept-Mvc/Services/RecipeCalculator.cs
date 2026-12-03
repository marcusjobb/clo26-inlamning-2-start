using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Räknar om ingrediensmängder efter antal portioner och formaterar mängder utan onödiga nollor.
/// </summary>
public class RecipeCalculator : IRecipeCalculator
{
    // Räknar om varje ingrediens utifrån nytt antal portioner
    public List<Ingredient> ScaleIngredients(Recipe recipe, int servings)
    {
        if (recipe.Servings <= 0 || servings <= 0)
        {
            return recipe.Ingredients
                .Select(i => new Ingredient
                {
                    Name = i.Name,
                    Amount = i.Amount,
                    Unit = i.Unit
                })
                .ToList(); 
        }

        decimal factor = (decimal)servings / recipe.Servings;   

        return recipe.Ingredients
            .Select(i => new Ingredient
            {
                Name = i.Name,
                Amount = i.Amount * factor,
                Unit = i.Unit
            })
            .ToList();
    }

    // Tar bort onödiga nollor. t.ex 2,50 > 2,5
    public string FormatAmount(decimal amount, string unit)
    {
        string formatted = amount.ToString("0.##");
        return string.IsNullOrWhiteSpace(unit) ? formatted : $"{formatted} {unit}";
    }
}