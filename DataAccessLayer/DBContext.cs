using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer
{
    public class DBContext : DbContext
    {
        public DbSet<Agent> Agents { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite(DataAccessLayer.Database.ConnectionString());
        }
    }
}
