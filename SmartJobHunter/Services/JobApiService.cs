using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Newtonsoft.Json;
using SmartJobHunter.Models;

namespace SmartJobHunter.Services
{
    /// <summary>
    /// Сервіс для взаємодії з локальним Python-мікросервісом.
    /// Виправлено помилку модифікації властивостей HttpClient під час виконання запитів.
    /// </summary>
    public class JobApiService
    {
        // Використовуємо один статичний екземпляр для всієї програми
        private static readonly HttpClient _httpClient;

        static JobApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(3);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        private const string BaseUrl = "http://127.0.0.1:8000";

        public async Task<List<JobOffer>> FetchJobsAsync(string keyword, string location, int limit = 5)
        {
            var jobs = new List<JobOffer>();
            try
            {
                string requestUrl = $"{BaseUrl}/search";
                var requestData = new { keyword = keyword, location = location, limit = limit };
                string jsonContent = JsonConvert.SerializeObject(requestData);

                Debug.WriteLine($"[API] Відправка запиту на пошук: {jsonContent}");

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Використовуємо PostAsync без модифікації властивостей клієнта всередині
                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                var results = JsonConvert.DeserializeObject<List<dynamic>>(responseBody);

                if (results != null)
                {
                    foreach (var item in results)
                    {
                        jobs.Add(new JobOffer
                        {
                            Id = Guid.NewGuid().ToString(),
                            Title = item.job_title,
                            Company = item.company,
                            Location = item.location,
                            Url = item.url,
                            Description = item.description,
                            Score = (double)item.match_score
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[API] ПОМИЛКА ПОШУКУ: {ex.Message}");
                throw;
            }
            return jobs;
        }

        public async Task SyncProfileAsync(List<Skill> mySkills, string userId = "default_user")
        {
            try
            {
                if (mySkills == null) return;

                string requestUrl = $"{BaseUrl}/profile/update";
                var skillsData = new List<object>();
                foreach (var skill in mySkills)
                {
                    skillsData.Add(new { name = skill.Name, weight = skill.Weight });
                }

                var requestData = new { user_id = userId, skills = skillsData };
                string jsonContent = JsonConvert.SerializeObject(requestData);

                Debug.WriteLine($"[API] Синхронізація навичок...");

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                //ConfigureAwait(false) допомагає уникнути дедлоків у WinForms
                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content).ConfigureAwait(false);

                Debug.WriteLine($"[API] Статус синхронізації: {response.StatusCode}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[API] ПОМИЛКА СИНХРОНІЗАЦІЇ: {ex.Message}");
                throw;
            }
        }
    }
}