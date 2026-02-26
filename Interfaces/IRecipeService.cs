namespace RecipeBoxApp.Interfaces;

using RecipeBoxApp.Models;

public interface IRecipeService 
{
    IEnumerable<Recipe> GetAll();
    Recipe? GetById(int id);
    void Add(Recipe recipe);
}