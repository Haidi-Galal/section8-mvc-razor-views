using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using section8_mvc_razor_views.Models;

namespace section8_mvc_razor_views.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [Route("/")]
        public IActionResult Index()
        {
            List<CityWeather> weatherData = new List<CityWeather>
            {
                new CityWeather
                {
                    CityName = "New York",
                    CityUniqueCode = 101,
                    DateAndTime = DateTime.Now,
                    TemperatureFahrenheit = 75
                },
                new CityWeather
                {
                    CityName = "Los Angeles",
                    CityUniqueCode = 102,
                    DateAndTime = DateTime.Now,
                    TemperatureFahrenheit = 85
                },
                new CityWeather
                {
                    CityName = "Chicago",
                    CityUniqueCode = 103,
                    DateAndTime = DateTime.Now,
                    TemperatureFahrenheit = 70
                }
            };
            return View(weatherData);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("/weather/{cityCode}")]
        public IActionResult WeatherCityDetails(int cityCode)
        {
            List<CityWeather> weatherData = new List<CityWeather>
            {
                new CityWeather
                {
                    CityName = "New York",
                    CityUniqueCode = 101,
                    DateAndTime = DateTime.Now,
                    TemperatureFahrenheit = 75
                },
                new CityWeather
                {
                    CityName = "Los Angeles",
                    CityUniqueCode = 102,
                    DateAndTime = DateTime.Now,
                    TemperatureFahrenheit = 85
                },
                new CityWeather
                {
                    CityName = "Chicago",
                    CityUniqueCode = 103,
                    DateAndTime = DateTime.Now,
                    TemperatureFahrenheit = 70
                }
            };
           var citydata= weatherData.Where(weatherData => weatherData.CityUniqueCode == cityCode).FirstOrDefault();
          if(citydata is null)
           return Json(new { message = "City not found" });

            return View(citydata);
        }


    }
}
