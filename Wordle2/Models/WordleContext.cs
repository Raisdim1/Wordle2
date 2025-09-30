using Microsoft.EntityFrameworkCore;

namespace Wordle.Models
{
    public class WordleContext : DbContext
    {
        public WordleContext(DbContextOptions<WordleContext> options)
            : base(options)
        {
        }

        public DbSet<Word> Words { get; set; }
    }
}
