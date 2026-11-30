using CookBook.Data;
using CookBook.Models;

namespace CookBook.Services
{
	public class IngredientService : IIngredientService
	{


		private readonly ApplicationDbContext _context;

		public IngredientService(ApplicationDbContext context)
		{
			_context = context;
		}

		public void Add(Ingredient ingredient)
		{
			_context.Ingredients.Add(ingredient);
			_context.SaveChanges();
		}

		public void Delete(Ingredient ingredient)
		{
			_context.Ingredients.Remove(ingredient);
			_context.SaveChanges();

		}

		

		public Ingredient? GetById(int id)
		{
			return _context.Ingredients
				.FirstOrDefault(c => c.Id == id);


		}



	}
}
