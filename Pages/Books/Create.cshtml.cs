using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LibraryRazorApp.Data;
using LibraryRazorApp.DTOs;
using LibraryRazorApp.Models;

namespace LibraryRazorApp.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CreateBookDto BookDto { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var book = new Book
            {
                Title = BookDto.Title,
                Author = BookDto.Author
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}