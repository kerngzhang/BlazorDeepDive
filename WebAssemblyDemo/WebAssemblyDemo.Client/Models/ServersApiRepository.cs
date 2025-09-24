using Newtonsoft.Json;
using System.Text;

namespace WebAssemblyDemo.Client.Models
{
    public class ServersApiRepository
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string apiName = "ServersApi";

        public ServersApiRepository(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<string>> GetServersAsync()
        {
            var http = _httpClientFactory.CreateClient(apiName);
            var response = await http.GetAsync("uri");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            if(!string.IsNullOrEmpty(content) && content !="null")
            {
                return JsonConvert.DeserializeObject<List<string>>(content) ?? new List<string>();
            }
            return new List<string>();  
        }

        public async Task AddServerAsync(string server)
        {
            var http = _httpClientFactory.CreateClient(apiName);
            var jsonContent = new StringContent(JsonConvert.SerializeObject(server),Encoding.UTF8,"application/json");
            var response = await http.PutAsync("uri", jsonContent);
            
            response.EnsureSuccessStatusCode();
        }
    }
}
