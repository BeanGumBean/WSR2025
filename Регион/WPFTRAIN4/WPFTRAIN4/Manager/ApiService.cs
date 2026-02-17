using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Newtonsoft.Json;

namespace WPFTRAIN4.Manager
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        public ApiService()
        {
            try
            {
                _httpClient = new HttpClient();
                _httpClient.BaseAddress = new Uri("https://localhost:7214");
            }
            catch
            {
                MessageBox.Show("API сервер недоступен", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task<List<DBLib.Post>> GetPost()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Posts");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<DBLib.Post>>(json);
            }
            catch
            {
                return null;
            }
        }
        public async Task<List<DBLib.Cabinet>> GetCabinets()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Cabinets");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<DBLib.Cabinet>>(json);
            }
            catch
            {
                return null;
            }
        }
        public async Task<List<DBLib.Division>> GetDivision()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Divisions");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<DBLib.Division>>(json);
            }
            catch
            {
                return null;
            }
        }
        public async Task<List<DBLib.Subdivision>> GetSubdivision()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Subdivisions");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<DBLib.Subdivision>>(json);
            }
            catch
            {
                return null;
            }
        }
        public async Task<List<Manager.ClassWorker>> GetWorker()
        {
            try
            {
                var wr = await _httpClient.GetAsync("/api/Workers");
                var pr = await _httpClient.GetAsync("/api/Posts");
                var cr = await _httpClient.GetAsync("/api/Cabinets");
                var sr = await _httpClient.GetAsync("/api/Subdivisions");
                wr.EnsureSuccessStatusCode();
                pr.EnsureSuccessStatusCode();
                cr.EnsureSuccessStatusCode();
                sr.EnsureSuccessStatusCode();

                var wjs = await wr.Content.ReadAsStringAsync();
                var pjs = await pr.Content.ReadAsStringAsync();
                var cjs = await cr.Content.ReadAsStringAsync();
                var sjs = await sr.Content.ReadAsStringAsync();
                var lworkers =  JsonConvert.DeserializeObject<List<DBLib.Worker>>(wjs);
                var lposts = JsonConvert.DeserializeObject<List<DBLib.Post>>(pjs).ToDictionary(p => p.Id, p => p.Name);
                var lcabinets = JsonConvert.DeserializeObject<List<DBLib.Cabinet>>(cjs).ToDictionary(p => p.Id, p => p.Name);
                var lsubs = JsonConvert.DeserializeObject<List<DBLib.Subdivision>>(sjs).ToDictionary(p => p.Id, p => p.Name);

                var classworker = lworkers.Select(p => new ClassWorker
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    MiddleName = p.MiddleName,
                    Email = p.Email,
                    Password = p.Password,
                    Phone = p.Phone,
                    DateOfBirth = p.DateOfBirth,
                    Fired = p.Fired,
                    Post = lposts.ContainsKey(p.PostId) ? lposts[p.PostId] : null,
                    Cabinet = lcabinets.ContainsKey(p.CabinetId) ? lcabinets[p.CabinetId] : null,
                    Subdivision = lsubs.ContainsKey(p.SubdivisionId) ? lsubs[p.SubdivisionId] : null,
                }).ToList();

                return classworker;
            }
            catch
            {
                return null;
            }
        }
        public async Task<List<DBLib.Event>> GetEvent()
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
        public async Task<DBLib.TypeOfEvent> GetEventType()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/TypeOfEvents");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<DBLib.TypeOfEvent>(json);
            }
            catch
            {
                return null;
            }
        }

        public async Task AddWorker(DBLib.Worker newworker)
        {
            try
            {
                var json = JsonConvert.SerializeObject(newworker);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/Workers", content);
                response.EnsureSuccessStatusCode();
            }
            catch
            {
                MessageBox.Show("Функция недоступна", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task PutWorker(DBLib.Worker newworker, int Id)
        {
            try
            {
                var json = JsonConvert.SerializeObject(newworker);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"/api/Workers/{Id}", content);
                response.EnsureSuccessStatusCode();
            }
            catch
            {
                MessageBox.Show("Функция недоступна", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
