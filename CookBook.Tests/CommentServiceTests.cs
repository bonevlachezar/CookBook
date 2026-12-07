using CookBook.Data;
using CookBook.Models;
using CookBook.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CookBook.Tests
{
	public class CommentServiceTests
	{
		private readonly ApplicationDbContext _context;
		private readonly CommentService _service;

		public CommentServiceTests()
		{
			var options = new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;

			_context = new ApplicationDbContext(options);
			_service = new CommentService(_context);

			_context.Comments.Add(new Comment { Id = 1, Text = "Very tasty", RecipeId = 1 });
			_context.SaveChanges();
		}

		[Fact]
		public void GetById_ExistingId_ReturnsComment()
		{
			Comment? result = _service.GetById(1);

			Assert.Equal("Very tasty", result?.Text);
		}

		[Fact]
		public void Add_SavesComment()
		{
			_service.Add(new Comment { Text = "I like it", RecipeId = 1 });

			Assert.Equal(2, _context.Comments.Count());
		}

		[Fact]
		public void Delete_RemovesComment()
		{
			Comment comment = _context.Comments.First(c => c.Id == 1);

			_service.Delete(comment);

			Assert.Equal(0, _context.Comments.Count());
		}
	}
}