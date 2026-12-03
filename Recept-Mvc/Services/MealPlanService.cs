using Recept.Models;

namespace Recept.Services;

public class MealPlanService : IMealPlanService
{
    private readonly IMealPlanRepository _mealPlans;
    private readonly IRecipeRepository _recipes;
    private readonly ICategoryService _categories;
    private readonly IEnumerable<ILimitObserver> _observers;

    public MealPlanService(IMealPlanRepository mealPlans,
        IRecipeRepository recipes,
        ICategoryService categories,
        IEnumerable<ILimitObserver> observers)
    {
        _mealPlans = mealPlans;
        _recipes = recipes;
        _categories = categories;
        _observers = observers;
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
        if (category?.WeeklyLimit is int weeklyLimit)
        {
            return _observers
                .Select(observer => observer.OnCategoryUsed(category, countBefore + 1, weeklyLimit, monday))
                .OfType<string>()
                .ToList();
        }

        return [];
    }

    public List<PlannedMeal> GetWeekPlan(int year, int weekNumber)
    {
        DateOnly monday = WeekHelper.GetMonday(year, weekNumber);
        return _mealPlans.GetByWeek(monday);
    }
    // Kategorin slås upp via receptet, eftersom PlannedMeal bara sparar RecipeId
    // Då behöver kategorin inte sparas två gånger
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

