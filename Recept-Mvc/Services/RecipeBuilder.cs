using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Bygger ett Recipe steg för steg med namn, portioner och ingredienser (Builder pattern).
/// </summary>
    public class RecipeBuilder
    {
    private readonly Recipe _recipe = new();

    public RecipeBuilder WithName(string name)
    {
        _recipe.Name = name;
        return this;    
    }

    public RecipeBuilder WithServings(int servings)
    {
        _recipe.Servings = servings;
        return this;
    }

    public RecipeBuilder WithIngredient(string name, decimal amount, string unit)
    {
        _recipe.Ingredients.Add(new Ingredient
        {
            Name = name,
            Amount = amount,
            Unit = unit
        });
        return this;
    }

    public Recipe Build() => _recipe;
}
