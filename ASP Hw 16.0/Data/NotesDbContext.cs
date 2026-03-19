using ASP_Hw_16._0.Model;
using Microsoft.EntityFrameworkCore;

namespace ASP_Hw_16._0.Data
{
    public class NotesDbContext : DbContext
    {
        public NotesDbContext(DbContextOptions<NotesDbContext> options) : base(options)
        {
        }

        public DbSet<Note> Notes { get; set; }
    }
}
