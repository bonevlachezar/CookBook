using Microsoft.AspNetCore.Mvc;
using CookBook.Models;
using CookBook.Services;

namespace CookBook.Controllers
{
	public class IngredientsController : Controller
	{
		private readonly IIngredientService _ingredientService;

		public IngredientsController(IIngredientService ingredientService)
		{
			_ingredientService = ingredientService;
		}

		[HttpPost]
		[ValidateAntiForgeryToken]

		public IActionResult Add(Ingredient ingredient)
		{
			if (ModelState.IsValid)
			{

				_ingredientService.Add(ingredient);
			}
					
			return RedirectToAction("Details", "Recipes", new { id = ingredient.RecipeId });
		}

	}
}
