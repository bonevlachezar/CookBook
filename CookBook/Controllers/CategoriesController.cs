using CookBook.Models;
using CookBook.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;


namespace CookBook.Controllers
{
	public class CategoriesController : Controller
	{
		private readonly ICategoryService _categoryService;

		public CategoriesController(ICategoryService categoryService)
		{
			_categoryService = categoryService;
		}

		public IActionResult Index()
		{
			List<Category> categories = _categoryService.GetAll();

			
			return View(categories);
		}

		public IActionResult Details(int id)
		{
			Category? category = _categoryService.GetById(id);

			if (category == null)
			{
				return NotFound();
			}

			return View(category);

		}
		
		[Authorize(Roles = "Administrator")]
		public IActionResult Create()
		{
			
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Administrator")]

		public IActionResult Create(Category category)
		{
			if (!ModelState.IsValid)
			{
				
				return View(category);
			}

			_categoryService.Add(category);

			return RedirectToAction(nameof(Index));
		}
		
		[Authorize(Roles = "Administrator")]
		public IActionResult Edit(int id)
		{
			Category? category = _categoryService.GetById(id);

			if (category == null)
			{
				return NotFound();
			}

			return View(category);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Administrator")]
		public IActionResult Edit(Category category)
		{
			if (!ModelState.IsValid)
			{
				return View(category);
			}

			_categoryService.Update(category);

			return RedirectToAction(nameof(Details), new { id = category.Id });
		}
		
		[Authorize(Roles = "Administrator")]
		public IActionResult Delete(int id)
		{
			Category? category = _categoryService.GetById(id);

			if (category == null)
			{
				return NotFound();
			}

			return View(category);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Administrator")]
		public IActionResult DeleteConfirmed(int id)
		{
			Category? category = _categoryService.GetById(id);

			if (category == null)
			{
				return NotFound();
			}

			if (category.Recipes.Count > 0)
			{
				return BadRequest();
			}

			_categoryService.Delete(category);
			return RedirectToAction(nameof(Index));
		}
	}
}
