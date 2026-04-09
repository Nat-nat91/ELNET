using LuxAuto.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuxAuto.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Users> User { get; set; }
        public DbSet<Cars> Car { get; set; }
        public DbSet<Transactions> Transaction { get; set; }
    }
}
