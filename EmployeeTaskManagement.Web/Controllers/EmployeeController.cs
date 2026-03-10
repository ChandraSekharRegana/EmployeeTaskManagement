using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using EmployeeTaskManagement.Web.Models;

namespace EmployeeTaskManagement.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly HttpClient _httpClient;

        public EmployeeController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5199/");
        }

        public async Task<IActionResult> Index()    
        {
            var response = await _httpClient.GetAsync("api/Employee");

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<Employee>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var employees = JsonSerializer.Deserialize<List<Employee>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return View(employees);
        }
    }
}