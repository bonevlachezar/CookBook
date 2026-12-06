using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CookBook.Models
{
	public class Comment
	{
		public int Id { get; set; }
		[Required(ErrorMessage = "Коментарът е задължителен")]
		[StringLength(500, MinimumLength = 2, ErrorMessage = "Коментарът трябва да е между 2 и 500 символа")]
		[Display(Name = "Коментар")]

		public string Text { get; set; }
		public int RecipeId { get; set; }

		public Recipe? Recipe { get; set; }

		public DateTime CreatedAt { get; set; }
		public string? UserId { get; set; }

		public IdentityUser? User { get; set; }

	

	}
}
