using Recept.Models;

namespace Recept.Services;

/// <summary>
/// Ska byggas av er. GetWeekPlan och GetShoppingList visar demodata så att sidorna går att titta på.
/// PlanMeal kastar NotImplementedException, och sidan visar då "Inte implementerat ännu".
/// </summary>
public class MealPlanService : IMealPlanService
{
    private readonly IMealPlanRepository _mealPlans;
    private readonly IRecipeRepository _recipes;
    private readonly ICategoryService _categories;

    public MealPlanService(IMealPlanRepository mealPlans, IRecipeRepository recipes, ICategoryService categories)
    {
        _mealPlans = mealPlans;
        _recipes = recipes;
        _categories = categories;
    }
    public List<string> PlanMeal(int recipeId, DateOnly date)
    {
        Recipe recipe = _recipes.GetRecipe(recipeId) ??
            throw new ArgumentException("Receptet finns inte!");

        Category? category = _categories.GetAll().FirstOrDefault(c => c.Id == recipe.CategoryId);

        DateOnly monday = WeekHelper.GetMonday(date);

        int countBefore = CountCategoryInWeek(monday, recipe.CategoryId);

        if (category?.WeeklyLimit is int limit && countBefore >= limit)
        {
            throw new ArgumentException($"{category.Name} har redan nått gränsen: {limit} gånger denna vecka");
        }
        _mealPlans.Add(new PlannedMeal { Date = date, RecipeId = recipeId });
        //Lägger till varningar vid 80% och 100% i #17 med obsrver
        return [];
    }

    public List<PlannedMeal> GetWeekPlan(int year, int weekNumber)
    {
        DateOnly monday = WeekHelper.GetMonday(year, weekNumber);
        return _mealPlans.GetByWeek(monday);
    }
    private int CountCategoryInWeek(DateOnly monday, int categoryId)
    {
        return _mealPlans.GetByWeek(monday).Count(meal => _recipes.GetRecipe(meal.RecipeId)
        ?.CategoryId == categoryId);
    }
    public List<ShoppingListItem> GetShoppingList(int year, int weekNumber)
    {
        DateOnly monday = WeekHelper.GetMonday(year, weekNumber);

        return _mealPlans.GetByWeek(monday)
            .Select(meal => _recipes.GetRecipe(meal.RecipeId))
            .OfType<Recipe>()
            .SelectMany(recipe => recipe.Ingredients)
            .GroupBy(i => (Name: i.Name.Trim().ToLower(), Unit: i.Unit.Trim().ToLower()))
            .Select(group => new ShoppingListItem
            {
                Name = group.Key.Name,
                Unit = group.Key.Unit,
                Amount = group.Sum(i => i.Amount),
            })
            .OrderBy(item => item.Name)
            .ToList();
    }
}

