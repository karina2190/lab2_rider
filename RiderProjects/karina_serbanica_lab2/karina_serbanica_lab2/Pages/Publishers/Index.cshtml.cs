using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using karina_serbanica_lab2.Data;
using karina_serbanica_lab2.Models;

namespace karina_serbanica_lab2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly karina_serbanica_lab2.Data.karina_serbanica_lab2Context _context;

        public IndexModel(karina_serbanica_lab2.Data.karina_serbanica_lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Publisher != null)
            {
                Publisher = await _context.Publisher.ToListAsync();
            }
        }
    }
}
