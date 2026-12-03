using Microsoft.AspNetCore.Mvc;
using CookBook.Models;
using CookBook.Services;
using Microsoft.AspNetCore.Authorization;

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
		[Authorize]
		public IActionResult Add(Ingredient ingredient)
		{
			if (ModelState.IsValid)
			{

				_ingredientService.Add(ingredient);
			}
					
			return RedirectToAction("Details", "Recipes", new { id = ingredient.RecipeId });
		}
		
		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize]
		public IActionResult Delete(int id)
		{
			Ingredient? ingredient = _ingredientService.GetById(id);

			if (ingredient == null)
			{
				return NotFound();
			}

			int recipeId = ingredient.RecipeId;

			_ingredientService.Delete(ingredient);

			return RedirectToAction("Details", "Recipes", new { id = recipeId });
		}

	}
}
