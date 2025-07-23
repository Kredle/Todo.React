using Microsoft.EntityFrameworkCore;
using TodoList.API.Data.Models;

namespace TodoList.API.Data
{
    public class TodoDbContext: DbContext
    {
        public TodoDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<TodoElement> Elements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TodoElement>(entity =>
            {
                entity.ToTable("TodoElements"); 

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.Deadline).HasColumnType("datetime2"); 

                // Enum -> string 
                // Storing enums as string instead of int (0/1/2)
                entity.Property(e => e.Status).HasConversion<string>().IsRequired();
            });
        }

    }
}
