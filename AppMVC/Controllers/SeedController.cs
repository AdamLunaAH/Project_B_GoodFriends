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
    // Seeder controller
    [Authorize]
    public class SeedController : Controller
    {
        readonly ILogger<SeedController> _logger;
        readonly IAdminService _adminService = null;


        //Inject services just like in WebApi
        public SeedController(IAdminService adminService, ILogger<SeedController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        // Seeder controller actions
        [HttpGet]
        public async Task<IActionResult> Seed()
        {
            //Use the Service
            var info = await _adminService.GuestInfoAsync();

            //Create the viewModel
            var vm = new SeedViewModel() { NrOfFriends = info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends };

            //Render the View
            return View("Seed", vm);
        }


        // Seed friends
        [HttpPost]
        public async Task<IActionResult> Seed(SeedViewModel vm)
        {
            if (ModelState.IsValid)
            {
                if (vm.RemoveSeeds)
                {
                    await _adminService.RemoveSeedAsync(true);
                    await _adminService.RemoveSeedAsync(false);
                }

                await _adminService.SeedAsync(vm.NrOfItemsToSeed);
                return RedirectToAction(nameof(Index), "Friends");
            }

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }


}