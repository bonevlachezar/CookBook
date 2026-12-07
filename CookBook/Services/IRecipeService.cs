using CookBook.Models;

namespace CookBook.Services
{
	public interface IRecipeService
	{
		List<Recipe> GetAll(string? search);
		List<Recipe> GetPage(string? search, int pageNumber, int pageSize);

		int GetCount(string? search);

		Recipe? GetById(int id);

		void Add(Recipe recipe);

		void Update(Recipe recipe);

		void Delete(Recipe recipe);
	}
}
