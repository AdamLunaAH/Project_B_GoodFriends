using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Models.DTO;
using Models.Interfaces;
using AppMVC.Models; // FriendIM, FriendEditViewModel
using AppMVC.SeidoHelpers; // ValidationResult, SeidoExtension
using Services.Interfaces;
using System;
using System.Linq;

using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;

namespace AppMVC.Controllers
{
    [Authorize]
    public class SelectDataSourceController : Controller
    {
        readonly ILogger<SeedController> _logger;
        readonly IFriendsServiceActive _friendServiceActive;

        public SelectDataSourceController(IFriendsServiceActive friendServiceActive, ILogger<SeedController> logger)
        {
            _friendServiceActive = friendServiceActive;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult SelectDataSource()
        {
            var vm = new SelectDataSourceViewModel{ SelectedDataSource = _friendServiceActive.ActiveDataSource };
            return View("SelectDataSource", vm);
        }

        [HttpPost]
        public IActionResult SelectDataSource(SelectDataSourceViewModel vm)
        {
            if (ModelState.IsValid)
            {
                _friendServiceActive.ActiveDataSource = vm.SelectedDataSource;
                return RedirectToAction(nameof(Index), "Friends");
            }
            return View("SelectDataSource", vm);


        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}
