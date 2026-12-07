using CookBook.Data;
using CookBook.Models;
using CookBook.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CookBook.Tests
{
	public class CategoryServiceTests
	{
		private readonly ApplicationDbContext _context;
		private readonly CategoryService _service;

		public CategoryServiceTests()
		{
			var options = new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			_context = new ApplicationDbContext(options);
			_service = new CategoryService(_context);

			_context.Categories.Add(new Category { Id = 1, Name = "Soups" });
			_context.Categories.Add(new Category { Id = 2, Name = "Desserts" });
			_context.SaveChanges();
		}

		[Fact]
		public void GetAll_ReturnsAllCategories()
		{
			Assert.Equal(2, _service.GetAll().Count);
		}

		[Fact]
		public void GetById_ExistingId_ReturnsCategory()
		{
			Category? result = _service.GetById(1);

			Assert.Equal("Soups", result?.Name);
		}

		[Fact]
		public void Add_SavesCategory()
		{
			_service.Add(new Category { Name = "Salads" });

			Assert.Equal(3, _context.Categories.Count());
		}

		[Fact]
		public void Update_ChangesCategory()
		{
			Category category = _context.Categories.First(c => c.Id == 1);
			category.Name = "New name";

			_service.Update(category);

			Assert.Equal("New name", _context.Categories.First(c => c.Id == 1).Name);
		}

		[Fact]
		public void Delete_RemovesCategory()
		{
			Category category = _context.Categories.First(c => c.Id == 1);

			_service.Delete(category);

			Assert.Equal(1, _context.Categories.Count());
		}
	}
}