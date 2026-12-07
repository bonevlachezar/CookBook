using CookBook.Data;
using CookBook.Models;

namespace CookBook.Services
{
	public class CommentService : ICommentService
	{
		private readonly ApplicationDbContext _context;

		public CommentService(ApplicationDbContext context)
		{
			_context = context;
		}

		public void Add(Comment coment)
		{
			_context.Comments.Add(coment);
			_context.SaveChanges();
		}

		public void Delete(Comment coment)
		{
			_context.Comments.Remove(coment);
			_context.SaveChanges();

		}



		public Comment? GetById(int id)
		{
			return _context.Comments
				.FirstOrDefault(c => c.Id == id);


		}
	}
}
