using RecipeBoxApp.Models;      // Fixes the 'Recipe' not found errors
using RecipeBoxApp.Interfaces;  // Fixes the 'IRecipeService' not found errors

namespace RecipeBoxApp.Services;

public class MockRecipeService : IRecipeService 
{
    private List<Recipe> _recipes = new() 
    {
        new Recipe { Id = 1, Title = "Spicy Tacos", Ingredients = "Tortillas, Beef, Salsa", CategoryId = 1 },
        new Recipe { Id = 2, Title = "Garden Salad", Ingredients = "Lettuce, Tomato, Cucumber", CategoryId = 2 }
    };

    public IEnumerable<Recipe> GetAll() => _recipes;

    public Recipe? GetById(int id) => _recipes.FirstOrDefault(r => r.Id == id);

    public void Add(Recipe recipe) 
    {
        recipe.Id = _recipes.Any() ? _recipes.Max(r => r.Id) + 1 : 1;
        _recipes.Add(recipe);
    }
}