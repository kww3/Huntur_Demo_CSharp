using Huntur_Demo_API.Models;
using Huntur_Demo_API.Controllers;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Huntur_Demo_API.Services
{
    public class OxylabsService
    {
        private readonly HttpClient _client;

        public OxylabsService(HttpClient client)
        {
            _client = client;
            _client.BaseAddress = new Uri("https://realtime.oxylabs.io");
        }

        public async Task<string> RunJobSearchAsync(string zip_code)
        {
            const string Username = "";
            const string Password = "";

            var parameters = new
            {
                source = "google_search",
                query = $"Jobs near {zip_code}",
                parse = true,
                context = new dynamic[] {
                new { key = "filter", value = 1 },
            }
            };

            var requestMessage = new HttpRequestMessage(HttpMethod.Post, "/v1/queries");
            requestMessage.Content = JsonContent.Create(parameters);

            var auth = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{Username}:{Password}"));
            requestMessage.Headers.Add("Authorization", "Basic " + auth);

            var response = await _client.SendAsync(requestMessage);
            return await response.Content.ReadAsStringAsync();
        }
    }
}