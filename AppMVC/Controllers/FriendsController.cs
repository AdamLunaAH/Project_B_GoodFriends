using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services;
using AppMVC.Models;

namespace AppMVC.Controllers
{
    public class FriendsController : Controller
    {
        private readonly IFriendsService _frService;
        private readonly IAddressesService _addService;
        private readonly IPetsService _petService;
        private readonly IQuotesService _quoteService;
        private readonly ILogger<FriendsController> _logger;

        public FriendsController(
            IFriendsService frService,
            IAddressesService addService,
            IPetsService petService,
            IQuotesService quoteService,
            ILogger<FriendsController> logger)
        {
            _frService = frService;
            _addService = addService;
            _petService = petService;
            _quoteService = quoteService;
            _logger = logger;
        }

        // GET: /Friends
        [HttpGet]
        [Route("/Friends")]
        // [Route("/{search?}")]
        public async Task<IActionResult> Index(
            FriendsQuery query

        )
        {
            var vm = new FriendsListViewModel()
            {
                UseSeeds = query.UseSeeds,
                SearchFilter = query.SearchFilter,
                ThisPageNr = query.ThisPageNr
            };


            await LoadFriends(vm);
            return View(vm);
        }

        [HttpGet]
        [Route("/Friends/Details/{id:guid}")]
        // [Route("/{search?}")]
        public async Task<IActionResult> Details(Guid id)
        {
            var result = await _frService.ReadFriendAsync(id, false);

            if (result?.Item == null)
                return NotFound();

            var vm = new FriendDetailsViewModel
            {
                Id = id,
                Friend = new FriendVM(result.Item)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
            Guid friendId, FriendsQuery query)
        {
            if (friendId == Guid.Empty)
                return RedirectToAction(nameof(Index));

            await _frService.DeleteFriendAsync(friendId);

            return RedirectToAction(nameof(Index), new
            {
                useSeeds = query.UseSeeds,
                searchFilter = query.SearchFilter,
                thisPageNr = query.ThisPageNr
            });
        }



        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> Delete(Guid friendId, bool useSeeds, string searchFilter, int thisPageNr)
        // {
        //     if (friendId == Guid.Empty)
        //     {
        //         ModelState.AddModelError("", "Invalid friend id.");
        //         return RedirectToAction(nameof(Index));
        //     }

        //     await _service.DeleteFriendAsync(friendId);

        //     return RedirectToAction(nameof(Index), new
        //     {
        //         UseSeeds = useSeeds,
        //         SearchFilter = searchFilter,
        //         ThisPageNr = thisPageNr
        //     });

        // }


        // // POST: /Friends/Delete
        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> Delete( Guid friendId, bool useSeeds, string searchFilter, int thisPageNr)
        // {
        //     await _service.DeleteFriendAsync(friendId);
        //     return RedirectToAction(nameof(Index), new { useSeeds, searchFilter, thisPageNr });
        // }

        // // POST: /Friends/Delete
        // [HttpGet]
        // public async Task<IActionResult> Delete(Guid id)
        // {
        //     var result = await _service.ReadFriendAsync(id, false);

        //     if (result?.Item == null)
        //         return NotFound();

        //     return View(new FriendDetailsViewModel
        //     {
        //         Id = id,
        //         Friend = new FriendVM(result.Item)
        //     });
        // }

        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> DeleteConfirmed(
        //     Guid id,
        //     bool useSeeds,
        //     string searchFilter,
        //     int thisPageNr)
        // {
        //     await _service.DeleteFriendAsync(id);

        //     return RedirectToAction("Index");
        // }

        public async Task LoadFriends(FriendsListViewModel vm)
        {
            var resp = await _frService.ReadFriendsAsync(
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
