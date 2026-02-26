using RecipeBoxApp.Models;       // ← this brings in Category
using RecipeBoxApp.Interfaces;

namespace RecipeBoxApp.Services; // Ensure this matches your folder structure

public class MockCategoryService : ICategoryService {
    private List<Category> _categories = new() {
        new Category { Id = 1, Name = "Mexican" },
        new Category { Id = 2, Name = "Salads" },
        new Category { Id = 3, Name = "Desserts" }
    };

    public IEnumerable<Category> GetAll() => _categories;

    public Category? GetById(int id) => _categories.FirstOrDefault(c => c.Id == id);

    public void Add(Category category) {
        category.Id = _categories.Max(c => c.Id) + 1;
        _categories.Add(category);
    }
}