using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOBILETRAIN4.Manager
{
    public class ApiServices
    {
        private readonly HttpClient _httpClient;

        public ApiServices()
        {
            var handler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (HttpRequestMessage rq, X509Certificate2 cert, X509Chain ch, SslPolicyErrors ssl) => true
            };

            _httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://192.168.1.88:4444")};
        }

        public async Task<List<DBLib.Event>> GetEvents()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Events");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<DBLib.Event>>(json);
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<DBLib.News>> GetNews()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/News");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<DBLib.News>>(json);
            }
            catch
            {
                return null;
            }
        }

        public async Task PutNews(DBLib.News editnews, int Id)
        {
            try
            {
                var json = JsonConvert.SerializeObject(editnews);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"/api/News/{Id}", content);
                response.EnsureSuccessStatusCode();
            }
            catch
            {
                return;
            }
        }
    }
}
