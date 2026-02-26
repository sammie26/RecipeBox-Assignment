namespace RecipeBoxApp.Interfaces; // Add 'App' here

using RecipeBoxApp.Models;

public interface ICategoryService {
    IEnumerable<Category> GetAll();
    Category? GetById(int id);
    void Add(Category category);
}