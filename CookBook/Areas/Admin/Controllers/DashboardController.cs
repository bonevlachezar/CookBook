using CookBook.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Authorize(Roles = "Administrator")]
	public class DashboardController : Controller
	{
		private readonly IRecipeService _recipeService;
		private readonly ICategoryService _categoryService;

		public DashboardController(IRecipeService recipeService, ICategoryService categoryService)
		{
			_recipeService = recipeService;
			_categoryService = categoryService;
		}

		public IActionResult Index()
		{
			ViewBag.RecipesCount = _recipeService.GetAll(null).Count;
			ViewBag.CategoriesCount = _categoryService.GetAll().Count;

			return View();
		}
	}
}