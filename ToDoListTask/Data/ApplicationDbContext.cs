using Microsoft.EntityFrameworkCore;
using ToDoListTask.Models;
namespace ToDoListTask.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<ToDoListTask.Models.Task> Tasks { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=MSI;initial catalog = ToDoListTask;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
    }
}
