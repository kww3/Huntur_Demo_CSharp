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
        public static async Task Main(/*string a*/)
        {
            const string Username = "";
            const string Password = "";

            var parameters = new
            {
                source = "google_search",
                query = "Jobs near 41017" /*{}*/,
                parse = true,
                context = new dynamic[] {
                    new { key = "filter", value = 1 },
                }
            };

            var client = new HttpClient();

            Uri baseUri = new Uri("https://realtime.oxylabs.io");
            client.BaseAddress = baseUri;

            var requestMessage = new HttpRequestMessage(HttpMethod.Post, "/v1/queries");
            requestMessage.Content = JsonContent.Create(parameters);

            var authenticationString = $"{Username}:{Password}";
            var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(authenticationString));
            requestMessage.Headers.Add("Authorization", "Basic " + base64EncodedAuthenticationString);

            var response = await client.SendAsync(requestMessage);
            var contents = await response.Content.ReadAsStringAsync();

            Console.WriteLine(contents);
        }
    }
}