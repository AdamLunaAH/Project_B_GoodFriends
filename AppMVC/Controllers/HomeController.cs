using System.Diagnostics;
using AppMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Models.Authorization;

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

        // Error handling for wrong links etc.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            var statusCode = HttpContext.Response.StatusCode;

            _logger.LogError($"Error occurred. RequestId: {requestId}, StatusCode: {statusCode}, Path: {HttpContext.Request.Path}");

            var errorViewModel = new ErrorViewModel
            {
                RequestId = requestId
            };

            return View(errorViewModel);

        }


    }
}

