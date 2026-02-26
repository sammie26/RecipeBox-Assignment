// Models/Recipe.cs
namespace RecipeBoxApp.Models;

public class Recipe {
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Ingredients { get; set; } = string.Empty;
    public int CategoryId { get; set; }
}


