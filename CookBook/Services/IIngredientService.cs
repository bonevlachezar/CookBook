using CookBook.Models;

namespace CookBook.Services
{
	public interface IIngredientService
	{
		Ingredient? GetById(int id);

		void Add(Ingredient ingredient);

		void Delete(Ingredient ingredient);
	}
}
