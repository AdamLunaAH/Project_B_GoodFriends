using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Models.Interfaces;
using Services;
using Services.Interfaces;
using Models.Authorization;

namespace AppRazor.Pages
{
    // PageModel for Friends list with Country and City filters
    public class FriendsListWithCountryCityModel : PageModel
    {
        private readonly IAuthorizationService _authorizationService;
        readonly IFriendsService _service = null;
        readonly ILogger<FriendsListWithCountryCityModel> _logger = null;

        [BindProperty(SupportsGet = true)]
        public bool UseSeeds { get; set; } = true;

        [BindProperty(SupportsGet = true)]
        public string SearchFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string CountryFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string CityFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public int ThisPageNr { get; set; } = 0;

        [BindProperty(SupportsGet = true)]
        public FriendSortOrder SortOrder { get; set; } = FriendSortOrder.Name;

        public List<IFriend> Friends { get; set; }

        public int NrOfFriends { get; set; }

        //Pagination
        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;

        public int PrevPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int NrVisiblePages { get; set; } = 0;
        public int StartPage { get; set; }
        public int EndPage { get; set; }

        public int MaxVisiblePages { get; } = 10;


        //ModelBinding for the form

        //will execute on a Get request
        public async Task<IActionResult> OnGet()
        {
            var resp = await _service.ReadFriendsWithCountryCityAsync(
                UseSeeds,
                false,
                SearchFilter,
                CountryFilter,
                CityFilter,
                SortOrder,
                ThisPageNr,
                PageSize);

            Friends = resp.PageItems;
            NrOfFriends = resp.DbItemsCount;

            UpdatePagination(resp.DbItemsCount);

            return Page();
        }

        // Pagination
        private void UpdatePagination(int nrOfItems)
        {
            NrOfPages = (int)Math.Ceiling((double)nrOfItems / PageSize);

            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);

            if (NrOfPages == 0)
            {
                StartPage = 0;
                EndPage = 0;
                return;
            }

            int half = MaxVisiblePages / 2;

            StartPage = ThisPageNr - half;
            EndPage = StartPage + MaxVisiblePages - 1;

            // Shift right if starting too early
            if (StartPage < 0)
            {
                StartPage = 0;
                EndPage = Math.Min(MaxVisiblePages - 1, NrOfPages - 1);
            }

            // Shift left if ending too late
            if (EndPage >= NrOfPages)
            {
                EndPage = NrOfPages - 1;
                StartPage = Math.Max(0, EndPage - MaxVisiblePages + 1);
            }
        }



        // Delete Friend on page FriendsListWithCountryCity
        public async Task<IActionResult> OnPostDeleteFriendWithoutPet(Guid FriendId, bool UseSeeds, string SearchFilter, string CountryFilter, string CityFilter, FriendSortOrder SortOrder, int ThisPageNr)
        {
            var fr = (await _service.DeleteFriendAsync(FriendId)).Item;
            var result = await _authorizationService.AuthorizeAsync(User, fr, CrudOperations.Delete);

            if (!result.Succeeded)
            {
                return Forbid();
            }

            //Use the Service
            var resp = await _service.ReadFriendsWithCountryCityAsync(UseSeeds, false, SearchFilter, CountryFilter, CityFilter, SortOrder, ThisPageNr, PageSize);
            Friends = resp.PageItems;
            NrOfFriends = resp.DbItemsCount;

            //Pagination
            UpdatePagination(resp.DbItemsCount);

            return Page();
        }

        //Inject services just like in WebApi
        public FriendsListWithCountryCityModel(IFriendsService service, ILogger<FriendsListWithCountryCityModel> logger, IAuthorizationService authorizationService)
        {
            _service = service;
            _logger = logger;
            _authorizationService = authorizationService;
        }
    }
}
