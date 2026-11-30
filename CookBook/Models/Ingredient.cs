using System.ComponentModel.DataAnnotations;

namespace CookBook.Models
{
    public class Ingredient
    {
        public int Id { get; set; }

		[Required(ErrorMessage = "Името на съставката е задължително")]
		[StringLength(100, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 100 символа")]
		[Display(Name = "Съставка")]
		public string Name { get; set; }
        
        public int RecipeId { get; set; }

        public Recipe? Recipe { get; set; }  
    }
}
