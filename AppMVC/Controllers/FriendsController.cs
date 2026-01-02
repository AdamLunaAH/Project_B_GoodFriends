using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services;
using AppMVC.Models;

namespace AppMVC.Controllers
{
    public class FriendsController : Controller
    {
        private readonly IFriendsService _service;
        private readonly ILogger<FriendsController> _logger;

        public FriendsController(
            IFriendsService service,
            ILogger<FriendsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: /Friends
        [HttpGet]
        [Route("/Friends")]
        // [Route("/{search?}")]
        public async Task<IActionResult> Index(bool useSeeds = true, string searchFilter = null, int thisPageNr = 0)
        {
            var vm = new FriendsListViewModel() { UseSeeds = useSeeds, SearchFilter = searchFilter, ThisPageNr = thisPageNr };

            await LoadFriends(vm);
            return View(vm);
        }

        [HttpGet]
        [Route("/Friends/Details/{id:guid}")]
        // [Route("/{search?}")]
        public async Task<IActionResult> Details(Guid id)
        {
            var result = await _service.ReadFriendAsync(id, false);

            if (result?.Item == null)
                return NotFound();

            var vm = new FriendDetailsViewModel
            {
                Id = id,
                Friend = new FriendVM(result.Item)
            };

            return View(vm);
        }



        // POST: /Friends/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
            Guid friendId,
            bool useSeeds,
            string searchFilter,
            int thisPageNr)
        {
            await _service.DeleteFriendAsync(friendId);

            return RedirectToAction(nameof(Index), new
            {
                useSeeds,
                searchFilter,
                thisPageNr
            });
        }

        public async Task LoadFriends(FriendsListViewModel vm)
        {
            var resp = await _service.ReadFriendsAsync(
                vm.UseSeeds,
                false,
                vm.SearchFilter,
                vm.ThisPageNr,
                vm.PageSize);

            vm.Friends = resp.PageItems;
            vm.NrOfFriends = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);
        }
    }
}
