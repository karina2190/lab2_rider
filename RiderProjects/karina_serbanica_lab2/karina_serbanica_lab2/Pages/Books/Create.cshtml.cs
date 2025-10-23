using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using karina_serbanica_lab2.Data;
using karina_serbanica_lab2.Models;

namespace karina_serbanica_lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly karina_serbanica_lab2.Data.karina_serbanica_lab2Context _context;

        public CreateModel(karina_serbanica_lab2.Data.karina_serbanica_lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["PublisherId"] = new SelectList(_context.Set<Publisher>(), "Id",
                "PublisherName");
            ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID",
                "FirstName");
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;
        

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
          if (!ModelState.IsValid || _context.Book == null || Book == null)
            {
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
