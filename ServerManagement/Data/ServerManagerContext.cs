using Microsoft.EntityFrameworkCore;
using ServerManagement.Models;

namespace ServerManagement.Data
{
    public class ServerManagerContext:DbContext
    {
        public ServerManagerContext(DbContextOptions<ServerManagerContext> options):base(options)
        {
            
        }
        public DbSet<Server> Servers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Server>().HasData(
                ServerRepository.GetServers()
                );
        }
    }
}
