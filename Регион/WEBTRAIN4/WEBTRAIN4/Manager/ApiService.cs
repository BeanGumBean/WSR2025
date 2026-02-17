using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;

namespace WEBTRAIN4.Manager
{
    public class ApiService
    {
        private HttpClient _httpClient;
        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7214");
        }

        public async Task<List<Manager.ClassWorker>> GetWorkers()
        {
            try
            {
                var wr = await _httpClient.GetAsync("/api/Workers");
                var pr = await _httpClient.GetAsync("/api/Posts");
                wr.EnsureSuccessStatusCode();
                pr.EnsureSuccessStatusCode();

                var wjs = await wr.Content.ReadAsStringAsync();
                var pjs = await pr.Content.ReadAsStringAsync();
                var workerList = JsonConvert.DeserializeObject<List<DBLib.Worker>>(wjs);
                var postList = JsonConvert.DeserializeObject<List<DBLib.Post>>(pjs).ToDictionary(p => p.Id, p => p.Name);

                var classWorker = workerList.Select(w => new ClassWorker
                {
                    Id = w.Id,
                    FirstName = w.FirstName,
                    LastName = w.LastName,
                    MiddleName = w.MiddleName,
                    Email = w.Email,
                    Password = w.Password,
                    Phone = w.Phone,
                    DateOfBirth = w.DateOfBirth.ToLongDateString().Remove(w.DateOfBirth.ToLongDateString().LastIndexOf(' ') - 4, 7),
                    Post = postList.ContainsKey(w.PostId) ? postList[w.PostId] : null,
                }).ToList();

                return classWorker;
            }
            catch
            {
                return null;
            }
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

        public async Task<List<DBLib.WorkingCalendar>> GetWorkingCalendars()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/WorkingCalendars");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<DBLib.WorkingCalendar>>(json);
            }
            catch
            {
                return null;
            }
        }
    }
}