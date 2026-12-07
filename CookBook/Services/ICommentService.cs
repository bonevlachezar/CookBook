using CookBook.Models;

namespace CookBook.Services
{
	public interface ICommentService
	{
		Comment? GetById(int id);

		void Add(Comment comment);

		void Delete(Comment comment);
	}
}
