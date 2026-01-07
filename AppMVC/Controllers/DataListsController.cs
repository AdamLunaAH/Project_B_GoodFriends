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

// Controllers for data lists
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

        // Number of Friends by Country list
        [HttpGet]
        [Route("/NrFriendsByCountryList")]
        public async Task<IActionResult> NrFriendsByCountryList(NrFriendsByCountryListViewModel vm)
        {
            var resp = await _addressService.ReadNrFriendsByCountryAsync(vm.UseSeeds, vm.SearchFilter);

            vm.Countries = resp.PageItems;
            vm.NrOfCountries = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);

            return View(vm);
        }

        #region Friends with and without Pets by Country and City
        // Friends without Pets with Country and City list
        [HttpGet]
        [Route("/FriendsListWithCountryCity")]
        public async Task<IActionResult> FriendsListWithCountryCity(FriendsListWithCountryCityViewModel vm)
        {
            var resp = await _friendService.ReadFriendsWithCountryCityAsync(vm.UseSeeds, false, vm.SearchFilter, vm.CountryFilter, vm.CityFilter, vm.SortOrder, vm.ThisPageNr, vm.PageSize);

            vm.Friends = resp.PageItems;
            vm.NrOfFriends = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);

            return View(vm);
        }

        // Delete Friend on page FriendsListWithCountryCity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFriendWithoutPet(Guid FriendId, bool UseSeeds, string SearchFilter, string CountryFilter, string CityFilter, FriendSortOrder SortOrder, int ThisPageNr)
        {
            if (FriendId == Guid.Empty)
                return RedirectToAction(nameof(FriendsListWithCountryCity));

            await _friendService.DeleteFriendAsync(FriendId);

            return RedirectToAction(nameof(FriendsListWithCountryCity), new
            {
                UseSeeds = UseSeeds,
                SearchFilter = SearchFilter,
                CountryFilter = CountryFilter,
                CityFilter = CityFilter,
                SortOrder = SortOrder,
                ThisPageNr = ThisPageNr

            });
        }
        #endregion

        #region Friends with Pets by Country and City
        // Friends with Pets with Country and City list
        [HttpGet]
        [Route("/FriendsPetsListWithCountryCity")]
        public async Task<IActionResult> FriendsPetsListWithCountryCity(FriendsPetsListWithCountryCityViewModel vm)
        {
            var resp = await _friendService.ReadFriendsPetsWithCountryCityAsync(vm.UseSeeds, false, vm.SearchFilter, vm.CountryFilter, vm.CityFilter, vm.SortOrder, vm.ThisPageNr, vm.PageSize);

            vm.Friends = resp.PageItems;
            vm.NrOfFriends = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);

            return View(vm);
        }

        // Delete Friend on page FriendsPetsListWithCountryCity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFriendWithPet(Guid FriendId, bool UseSeeds, string SearchFilter, string CountryFilter, string CityFilter, FriendSortOrder SortOrder, int ThisPageNr)
        {
            if (FriendId == Guid.Empty)
                return RedirectToAction(nameof(FriendsPetsListWithCountryCity));

            await _friendService.DeleteFriendAsync(FriendId);

            return RedirectToAction(nameof(FriendsPetsListWithCountryCity), new
            {
                UseSeeds = UseSeeds,
                SearchFilter = SearchFilter,
                CountryFilter = CountryFilter,
                CityFilter = CityFilter,
                SortOrder = SortOrder,
                ThisPageNr = ThisPageNr

            });
        }
        #endregion

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}