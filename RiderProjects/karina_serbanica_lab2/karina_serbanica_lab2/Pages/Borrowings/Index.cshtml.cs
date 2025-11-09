using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using karina_serbanica_lab2.Data;
using karina_serbanica_lab2.Models;

namespace karina_serbanica_lab2.Pages.Borrowings
{
    public class IndexModel : PageModel
    {
        private readonly karina_serbanica_lab2.Data.karina_serbanica_lab2Context _context;

        public IndexModel(karina_serbanica_lab2.Data.karina_serbanica_lab2Context context)
        {
            _context = context;
        }

        public IList<Borrowing> Borrowing { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Borrowing != null)
            {
                Borrowing = await _context.Borrowing
                .Include(b => b.Book)
                .ThenInclude(b => b.Author)
                .Include(b => b.Member).ToListAsync();
            }
        }
    }
}
