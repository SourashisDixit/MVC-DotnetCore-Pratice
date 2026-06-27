using First_MVC_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace First_MVC_Project.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User>Users { get; set; }
    }

}
