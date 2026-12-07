using CookBook.Models;
using CookBook.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CookBook.Controllers
{
	public class CommentsController : Controller
	{
		private readonly ICommentService _commentService;

		public CommentsController(ICommentService commentService)
		{
			_commentService = commentService;
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize]
		public IActionResult Add([Bind("Text,RecipeId")] Comment comment)
		{
			if (ModelState.IsValid)
			{
				comment.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
				comment.CreatedAt = DateTime.Now;
				_commentService.Add(comment);
			}

			return RedirectToAction("Details", "Recipes", new { id = comment.RecipeId });
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Administrator")]
		public IActionResult Delete(int id)
		{
			Comment? comment = _commentService.GetById(id);

			if (comment == null)
			{
				return NotFound();
			}

			int recipeId = comment.RecipeId;

			_commentService.Delete(comment);

			return RedirectToAction("Details", "Recipes", new { id = recipeId });
		}
	}
}
