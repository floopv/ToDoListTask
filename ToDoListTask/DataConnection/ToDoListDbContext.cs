using ToDoListTask.Models;
using Microsoft.EntityFrameworkCore;

namespace ToDoListTask.DataConnection
{
    public class ToDoListDbContext : DbContext
    {
        public DbSet<Models.Task> Tasks { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=FLOOPV\\SQLEXPRESS;initial catalog = ToDoListDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;" +
                "Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.Task>().HasKey(t=>t.Id);
        }
    }
}
