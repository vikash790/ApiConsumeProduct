using System.Diagnostics;
using Apipractise8.Models;
using System.Text.Json;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace Apipractise8.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;
        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClient=httpClientFactory.CreateClient();
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var post = await _httpClient.GetAsync("https://fakestoreapi.com/products");
                var response = await post.Content.ReadAsStringAsync();
                var po = JsonSerializer.Deserialize<List<User>>(response,
                   new JsonSerializerOptions
                   {
                       PropertyNameCaseInsensitive = true,

                   });
                return View(po);
            }
            catch (Exception) {

                return View(null);
            }
        }
        
    }
}
