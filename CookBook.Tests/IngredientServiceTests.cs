using CookBook.Data;
using CookBook.Models;
using CookBook.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CookBook.Tests
{
	public class IngredientServiceTests
	{
		private readonly ApplicationDbContext _context;
		private readonly IngredientService _service;

		public IngredientServiceTests()
		{
			var options = new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			_context = new ApplicationDbContext(options);
			_service = new IngredientService(_context);

			_context.Ingredients.Add(new Ingredient { Id = 1, Name = "Tomato", RecipeId = 1 });
			_context.SaveChanges();
		}

		[Fact]
		public void GetById_ExistingId_ReturnsIngredient()
		{
			Ingredient? result = _service.GetById(1);

			Assert.Equal("Tomato", result?.Name);
		}

		[Fact]
		public void Add_SavesIngredient()
		{
			_service.Add(new Ingredient { Name = "Onion", RecipeId = 1 });

			Assert.Equal(2, _context.Ingredients.Count());
		}

		[Fact]
		public void Delete_RemovesIngredient()
		{
			Ingredient ingredient = _context.Ingredients.First(i => i.Id == 1);

			_service.Delete(ingredient);

			Assert.Equal(0, _context.Ingredients.Count());
		}
	}
}