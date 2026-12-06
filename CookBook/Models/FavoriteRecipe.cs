using Microsoft.AspNetCore.Identity;
namespace CookBook.Models

{
	public class FavoriteRecipe
	{
		public int Id { get; set; }
		public int RecipeId { get; set; }
		public Recipe? Recipe { get; set; }
		public string? UserId { get; set; }
		public IdentityUser? User { get; set; }
	}
}
