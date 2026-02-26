using Microsoft.AspNetCore.Mvc;
using RecipeBoxApp.Models;
using RecipeBoxApp.Interfaces;

namespace RecipeBoxApp.Controllers;

public class RecipeController : Controller
{
    private readonly IRecipeService _service;

    public RecipeController(IRecipeService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        var recipes = _service.GetAll();
        return View(recipes);
    }

    public IActionResult Details(int id)
    {
        var recipe = _service.GetById(id);
        if (recipe == null)
        {
            return NotFound();
        }
        return View(recipe);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Recipe recipe)
    {
        if (!ModelState.IsValid)
        {
            return View(recipe);
        }

        try
        {
            _service.Add(recipe);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Could not save the recipe. Please try again.");
            return View(recipe);
        }
    }
}