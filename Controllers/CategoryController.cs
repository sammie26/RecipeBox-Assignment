using Microsoft.AspNetCore.Mvc;
using RecipeBoxApp.Models;
using RecipeBoxApp.Interfaces;

namespace RecipeBoxApp.Controllers;

public class CategoryController : Controller
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        var categories = _service.GetAll();
        return View(categories);
    }

    public IActionResult Details(int id)
    {
        var category = _service.GetById(id);
        if (category == null) return NotFound();
        return View(category);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]   // ← important security addition
    public IActionResult Create(Category category)
    {
        if (!ModelState.IsValid)
        {
            return View(category);
        }

        try
        {
            _service.Add(category);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            ModelState.AddModelError("", "Unable to save category. Try again.");
            return View(category);
        }
    }
}