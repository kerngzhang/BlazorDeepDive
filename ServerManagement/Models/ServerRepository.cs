namespace ServerManagement.Models
{
    public class ServerRepository
    {
        private static List<Server> _servers = GetTestServers();

        public static void AddServer(Server server)
        {
            var maxId = _servers.Max(c => c.ServerId);
            server.ServerId = maxId+1;
            _servers.Add(server);
        }

        public static List<Server> GetServers()=>_servers;

        public static List<Server> GetServersByCity(string city)
            =>_servers.Where(c=>c.City.Equals(city,StringComparison.OrdinalIgnoreCase)).ToList();

        public static Server? GetServerById(int id)
        {
            var server = _servers.FirstOrDefault(c=>c.ServerId == id);
            if(server is not null)
            {
                return new Server
                {
                    ServerId = server.ServerId,
                    Name = server.Name,
                    City = server.City,
                    IsOnline = server.IsOnline,
                };
            }
            return null;
        }

        public static void UpdateServer(int serverId,Server server)
        {
            if (serverId != server.ServerId) return;
            var serverToUpdate = _servers.FirstOrDefault(c=>c.ServerId == serverId);
            if (serverToUpdate is not null)
            {
                serverToUpdate.IsOnline = server.IsOnline;
                serverToUpdate.Name = server.Name;
                serverToUpdate.City = server.City;
            }
        }

        public static void DeleteServer(int serverId)
        {
            var server = _servers.FirstOrDefault(c=>c.ServerId==serverId);
            if(server is not null)
            {
                _servers.Remove(server);
            }
        }

        public static List<Server> SearchServers(string serverFilter)
        {
            return _servers.Where(c => c.Name.Contains(serverFilter, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        private static List<Server> GetTestServers()
        {
            string[] citys = CitiesRepository.GetCities().ToArray();
            

            var result = new List<Server>();
            for (int i = 0; i < 15; i++)
            {
                var rd = new Random();
                var index = rd.Next(0,citys.Length);
                result.Add(new Server
                {
                    ServerId = i + 1,
                    Name = $"Server {i + 1}",
                    City = $"{citys[i%citys.Length]}"
                });
            }
            return result;
        }
    }
}
