using System.ComponentModel.DataAnnotations;

namespace LibraryRazorApp.DTOs
{
    public class CreateBookDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Author { get; set; }
    }
}