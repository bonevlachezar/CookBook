using CookBook.Data;
using CookBook.Models;
using CookBook.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CookBook.Tests
{
	public class RecipeServiceTests
	{
		private readonly ApplicationDbContext _context;
		private readonly RecipeService _service;

		public RecipeServiceTests()
		{
			var options = new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			_context = new ApplicationDbContext(options);
			_service = new RecipeService(_context);

			_context.Categories.Add(new Category { Id = 1, Name = "Soups" });
			_context.Recipes.Add(new Recipe { Id = 1, Name = "Tomato soup", Description = "Soup with tomatoes", Minutes = 30, CategoryId = 1 });
			_context.Recipes.Add(new Recipe { Id = 2, Name = "Chicken soup", Description = "Soup with chicken", Minutes = 60, CategoryId = 1 });
			_context.Recipes.Add(new Recipe { Id = 3, Name = "Apple pie", Description = "Pie with apples", Minutes = 50, CategoryId = 1 });
			_context.SaveChanges();
		}

		[Fact]
		public void GetAll_WithoutSearch_ReturnsAllRecipes()
		{
			List<Recipe> result = _service.GetAll(null);

			Assert.Equal(3, result.Count);
		}

		[Fact]
		public void GetById_MissingId_ReturnsNull()
		{
			Recipe? result = _service.GetById(999);

			Assert.Null(result);
		}

		[Fact]
		public void Delete_RemovesRecipe()
		{
			Recipe recipe = _context.Recipes.First(r => r.Id == 1);

			_service.Delete(recipe);

			Assert.Equal(2, _context.Recipes.Count());
		}

		[Fact]
		public void GetAll_WithSearch_ReturnsOnlyMatching()
		{
			List<Recipe> result = _service.GetAll("soup");

			Assert.Equal(2, result.Count);
		}

		[Fact]
		public void GetById_ExistingId_ReturnsRecipeWithCategory()
		{
			Recipe? result = _service.GetById(1);

			Assert.NotNull(result);
			Assert.Equal("Tomato soup", result.Name);
			Assert.Equal("Soups", result.Category?.Name);
		}

		[Fact]
		public void GetPage_SecondPage_ReturnsRemainingRecipes()
		{
			List<Recipe> result = _service.GetPage(null, 2, 2);

			Assert.Single(result);
			Assert.Equal(3, result[0].Id);
		}

		[Fact]
		public void GetCount_WithSearch_CountsOnlyMatching()
		{
			int result = _service.GetCount("soup");

			Assert.Equal(2, result);
		}

		[Fact]
		public void Add_SavesRecipe()
		{
			_service.Add(new Recipe { Name = "Salad", Description = "Green salad", Minutes = 10, CategoryId = 1 });

			Assert.Equal(4, _context.Recipes.Count());
		}

		[Fact]
		public void Update_ChangesRecipe()
		{
			Recipe recipe = _context.Recipes.First(r => r.Id == 1);
			recipe.Name = "New name";

			_service.Update(recipe);

			Assert.Equal("New name", _context.Recipes.First(r => r.Id == 1).Name);
		}

		
	}
}