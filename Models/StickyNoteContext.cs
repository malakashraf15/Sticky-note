using Microsoft.EntityFrameworkCore;

namespace sticky_note.Models
{
    public class StickyNoteContext : DbContext
    {
        public StickyNoteContext(DbContextOptions<StickyNoteContext> options)
       : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<StickyNote> StickyNotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.StickyNotes)
                .WithOne(s => s.User)
                .HasForeignKey(s => s.UserId);
        }
    }
}
