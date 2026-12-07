using CookBook.Models;
using CookBook.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace CookBook.Controllers
{
	public class RecipesController : Controller
	{
		private readonly ICategoryService _categoryService;


		private readonly IRecipeService _recipeService;


		public RecipesController(IRecipeService recipeService, ICategoryService categoryService)
		{
			_recipeService = recipeService;
			_categoryService = categoryService;
		}

		public IActionResult Index(string? search, int pageNumber = 1)
		{
			int pageSize = 5;
			int totalPages = (int)Math.Ceiling(_recipeService.GetCount(search) / (double)pageSize);

			if (pageNumber > totalPages)
			{
				pageNumber = totalPages;
			}

			if (pageNumber < 1)
			{
				pageNumber = 1;
			}

			List<Recipe> recipes = _recipeService.GetPage(search, pageNumber, pageSize);

			ViewData["Search"] = search;
			ViewBag.PageNumber = pageNumber;
			ViewBag.TotalPages = totalPages;

			return View(recipes);
		}

		public IActionResult Details(int id)
		{
			Recipe? recipe = _recipeService.GetById(id);

			if (recipe == null)
			{
				return NotFound();
			}

			return View(recipe);
		}

		[Authorize]
		public IActionResult Create()
		{
			ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize]
		public IActionResult Create(Recipe recipe)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
				return View(recipe);
			}

			_recipeService.Add(recipe);

			return RedirectToAction(nameof(Index));
		}

		[Authorize]
		public IActionResult Edit(int id)
		{
			Recipe? recipe = _recipeService.GetById(id);

			if (recipe == null)
			{
				return NotFound();
			}

			ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
			return View(recipe);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize]
		public IActionResult Edit(Recipe recipe)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
				return View(recipe);
			}

			_recipeService.Update(recipe);

			return RedirectToAction(nameof(Details), new { id = recipe.Id });
		}

		[Authorize(Roles = "Administrator")]
		public IActionResult Delete(int id)
		{
			Recipe? recipe = _recipeService.GetById(id);

			if (recipe == null)
			{
				return NotFound();
			}

			return View(recipe);
		}


		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Administrator")]
		public IActionResult DeleteConfirmed(int id)
		{
			Recipe? recipe = _recipeService.GetById(id);

			if (recipe == null)
			{
				return NotFound();
			}

			_recipeService.Delete(recipe);
			return RedirectToAction(nameof(Index));
		}
	}
}