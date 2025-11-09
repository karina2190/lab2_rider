using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using karina_serbanica_lab2.Models;

namespace karina_serbanica_lab2.Data
{
    public class karina_serbanica_lab2Context : DbContext
    {
        public karina_serbanica_lab2Context (DbContextOptions<karina_serbanica_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<karina_serbanica_lab2.Models.Book> Book { get; set; } = default!;

        public DbSet<karina_serbanica_lab2.Models.Publisher> Publisher { get; set; } = default!;

        public DbSet<karina_serbanica_lab2.Models.Author> Author { get; set; } = default!;

        public DbSet<karina_serbanica_lab2.Models.Category> Category { get; set; } = default!;

        public DbSet<karina_serbanica_lab2.Models.Member> Member { get; set; } = default!;

        public DbSet<karina_serbanica_lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
