using Microsoft.AspNetCore.Mvc;
using AppMvc.Models;
using Services.Interfaces;

namespace AppMvc.Controllers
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
        public async Task<IActionResult> Index(
            bool useSeeds = true,
            string? searchFilter = null,
            int thisPageNr = 0)
        {
            var vm = new ListOfFriendsViewModel
            {
                UseSeeds = useSeeds,
                SearchFilter = searchFilter,
                ThisPageNr = thisPageNr
            };

            await LoadFriends(vm);

            return View(vm);
        }

        // POST: /Friends/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid friendId,
            bool useSeeds,
            string? searchFilter,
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

        private async Task LoadFriends(ListOfFriendsViewModel vm)
        {
            var resp = await _service.ReadFriendsAsync(
                vm.UseSeeds,
                false,
                vm.SearchFilter,
                vm.ThisPageNr,
                vm.PageSize);

            vm.Friends = resp.PageItems;
            vm.NrOfFriends = resp.DbItemsCount;

            UpdatePagination(vm, resp.DbItemsCount);
        }

        private void UpdatePagination(ListOfFriendsViewModel vm, int nrOfItems)
        {
            vm.NrOfPages = (int)Math.Ceiling((double)nrOfItems / vm.PageSize);

            vm.PrevPageNr = Math.Max(0, vm.ThisPageNr - 1);
            vm.NextPageNr = Math.Min(vm.NrOfPages - 1, vm.ThisPageNr + 1);

            if (vm.NrOfPages == 0)
            {
                vm.StartPage = 0;
                vm.EndPage = 0;
                return;
            }

            int half = vm.MaxVisiblePages / 2;

            vm.StartPage = vm.ThisPageNr - half;
            vm.EndPage = vm.StartPage + vm.MaxVisiblePages - 1;

            if (vm.StartPage < 0)
            {
                vm.StartPage = 0;
                vm.EndPage = Math.Min(vm.MaxVisiblePages - 1, vm.NrOfPages - 1);
            }

            if (vm.EndPage >= vm.NrOfPages)
            {
                vm.EndPage = vm.NrOfPages - 1;
                vm.StartPage = Math.Max(0, vm.EndPage - vm.MaxVisiblePages + 1);
            }
        }
    }
}
