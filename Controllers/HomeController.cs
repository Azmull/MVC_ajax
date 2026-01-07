using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using System.Diagnostics;
using System.Text.Json;

namespace MVC.Controllers
{
  public class HomeController : Controller
  {
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
      _logger = logger;
    }

    public IActionResult Index()
    {
      return View();
    }

    public IActionResult Privacy()
    {
      return View();
    }

    //Get:Home/jQuery
    [HttpGet]
    public IActionResult jQuery()
    {
      return View(); //輸出jQuery.
    }

    //GET:Home/CheckName
    [HttpGet]
    public IActionResult CheckName()
    {
      return View();  //輸出CheckName.cshtml
    }

    //GET:Home/WebApiClient
    [HttpGet]
    public IActionResult WebApiClient()
    {
      return View("Employees");  //輸出 Employees.cshtml
    }

    //GET:Home/Rates
    [HttpGet]
    public IActionResult Rates()
    {
      return View();  //輸出 Rates.cshtml
    }

    //POST: Home/GetRates
    [HttpPost]
    public async Task<string> GetRates()
    {
      HttpClient Client = new HttpClient();
      HttpResponseMessage Response = await Client.GetAsync("https://openapi.taifex.com.tw/v1/DailyForeignExchangeRates");
      Response.EnsureSuccessStatusCode();
      string Json = await Response.Content.ReadAsStringAsync();
      Rates[] RatesArray = JsonSerializer.Deserialize<Rates[]>(Json);
      Client.Dispose();
      return RatesArray.Last().USDNTD;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
      return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
  }
}
