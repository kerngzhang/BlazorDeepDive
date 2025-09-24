using Microsoft.EntityFrameworkCore;
using ServerManagement.Data;

namespace ServerManagement.Models
{
    public class ServersEFCoreRepository : IServersEFCoreRepository
    {
        private readonly IDbContextFactory<ServerManagerContext> _contextFactory;

        public ServersEFCoreRepository(IDbContextFactory<ServerManagerContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public void AddServer(Server server)
        {
            using var db = _contextFactory.CreateDbContext();
            db.Servers.Add(server);
            db.SaveChanges();
        }

        public List<Server> GetServers()
        {
            using var db = _contextFactory.CreateDbContext();
            return db.Servers.ToList();
        }

        public List<Server> GetServersByCity(string city)
        {
            using var db = _contextFactory.CreateDbContext();
            return db.Servers.Where(x => x.City != null && x.City.ToLower().IndexOf(city.ToLower()) >= 0).ToList();
        }

        public Server? GetServerById(int id)
        {
            using var db = _contextFactory.CreateDbContext();
            var server = db.Servers.Find(id);
            if (server is null)
                return new Server();
            return server;
        }

        public void UpdateServer(int serverId, Server server)
        {
            if (server is null) throw new ArgumentNullException(nameof(server));
            using var db = _contextFactory.CreateDbContext();
            if (serverId != server.ServerId) return;
            var serverToUpdate = db.Servers.FirstOrDefault(c => c.ServerId == serverId);
            if (serverToUpdate is not null)
            {
                serverToUpdate.IsOnline = server.IsOnline;
                serverToUpdate.Name = server.Name;
                serverToUpdate.City = server.City;
                db.Servers.Update(serverToUpdate);
                db.SaveChanges();
            }
        }

        public void DeleteServer(int serverId)
        {
            using var db = _contextFactory.CreateDbContext();
            var server = db.Servers.FirstOrDefault(c => c.ServerId == serverId);
            if (server is not null)
            {
                db.Servers.Remove(server);
                db.SaveChanges();
            }
        }

        public List<Server> SearchServers(string serverFilter)
        {
            using var db = _contextFactory.CreateDbContext();
            return db.Servers.Where(c => c.Name != null && c.Name.Contains(serverFilter, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
