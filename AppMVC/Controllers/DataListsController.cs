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


namespace AppMVC.Controllers
{
    public class DataListsController : Controller
    {
        readonly IFriendsService _friendService;
        readonly IPetsService _petService;
        readonly IQuotesService _quoteService;
        readonly IAddressesService _addressService;
        readonly ILogger<DataListsController> _logger;

        public DataListsController(
            IFriendsService friendService,
            IPetsService petService,
            IQuotesService quoteService,
            IAddressesService addressService)
        {
            _friendService = friendService;
            _petService = petService;
            _quoteService = quoteService;
            _addressService = addressService;
        }


        [HttpGet]
        [Route("/NrFriendsByCountryList")]
        // [Route("/{search?}")]
        public async Task<IActionResult> NrFriendsByCountryList(NrFriendsByCountryListViewModel vm)
        {
            var resp = await _addressService.ReadNrFriendsByCountryAsync(vm.UseSeeds, vm.SearchFilter);

            vm.Countries = resp.PageItems;
            vm.NrOfCountries = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);

            return View(vm);
        }

        [HttpGet]
        [Route("/FriendsListWithCountryCity")]
        // [Route("/{search?}")]
        public async Task<IActionResult> FriendsListWithCountryCity(FriendsListWithCountryCityViewModel vm)
        {
            var resp = await _friendService.ReadFriendsWithCountryCityAsync(vm.UseSeeds, false, vm.SearchFilter, vm.CountryFilter, vm.CityFilter, vm.SortOrder, vm.ThisPageNr, vm.PageSize);

            vm.Friends = resp.PageItems;
            vm.NrOfFriends = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFriendWithoutPet(Guid friendId, bool UseSeeds, string SearchFilter, string CountryFilter, string CityFilter, FriendSortOrder SortOrder, int ThisPageNr)
        {
            if (friendId == Guid.Empty)
                return RedirectToAction(nameof(FriendsListWithCountryCity));

            await _friendService.DeleteFriendAsync(friendId);

            return RedirectToAction(nameof(FriendsListWithCountryCity), new
            {
                useSeeds = UseSeeds,
                searchFilter = SearchFilter,
                countryFiler = CountryFilter,
                cityFilter = CityFilter,
                sortOrder = SortOrder,
                thisPageNr = ThisPageNr

            });
            // return Redirect("/Friends");
        }


        [HttpGet]
        [Route("/FriendsPetsListWithCountryCity")]
        // [Route("/{search?}")]
        public async Task<IActionResult> FriendsPetsListWithCountryCity(FriendsPetsListWithCountryCityViewModel vm)
        {
            var resp = await _friendService.ReadFriendsPetsWithCountryCityAsync(vm.UseSeeds, false, vm.SearchFilter, vm.CountryFilter, vm.CityFilter, vm.SortOrder, vm.ThisPageNr, vm.PageSize);

            vm.Friends = resp.PageItems;
            vm.NrOfFriends = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);

            return View(vm);
        }

        public async Task<IActionResult> DeleteFriendWithPet(Guid friendId, bool useSeeds, string searchFilter, string countryFilter, string cityFilter, FriendSortOrder sortOrder, int thisPageNr)
        {
            if (friendId == Guid.Empty)
                return RedirectToAction(nameof(FriendsPetsListWithCountryCity));

            await _friendService.DeleteFriendAsync(friendId);

            return RedirectToAction(nameof(FriendsPetsListWithCountryCity), new
            {
                UseSeeds = useSeeds,
                SearchFilter = searchFilter,
                CountryFiler = countryFilter,
                CityFilter = cityFilter,
                SortOrder = sortOrder,
                ThisPageNr = thisPageNr

            });
            // return Redirect("/Friends");
        }


    }
}