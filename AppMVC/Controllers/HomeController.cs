using Microsoft.AspNetCore.Mvc;

namespace AppMVC.Controllers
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
    }
}


// using System.Diagnostics;
// using Microsoft.AspNetCore.Mvc;
// using AppMVC.Models;
// using Services;
// using System.Net.WebSockets;
// using Services.Interfaces;
// using Models.Interfaces;
// using Models.DTO;

// namespace AppMVC.Controllers;

// public class HomeController : Controller
// {
//     readonly ILogger<HomeController> _logger;
//     readonly IFriendsService _service = null;


//     public HomeController(ILogger<HomeController> logger, IFriendsService service)
//     {
//         _service = service;
//         _logger = logger;
//     }

//     public int CountItems()
//     {
//         var nrTrue = _service.ReadFriendsAsync(true, false, "", 1, 1).Result.DbItemsCount;
//         var nrFalse = _service.ReadFriendsAsync(false, false, "", 1, 1).Result.DbItemsCount;
//         var nrCount = nrTrue + nrFalse;
//         return nrCount;
//     }
//     public IActionResult Index()
//     {
//         ViewData["FriendsCount"] = CountItems();
//         return View();
//     }

//     [Route("private")]
//     [Route("home/privacy")]
//     public IActionResult Privacy()
//     {
//         return View();
//     }

//     public IActionResult Routes()
//     {
//         return View();
//     }

//     [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//     public IActionResult Error()
//     {
//         return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//     }
// }
