using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Models.Interfaces;
using Services;
using Services.Interfaces;
using Models.Authorization;


namespace AppRazor.Pages
{
    // Friends list page model
    public class FriendsListModel : PageModel
    {
        private readonly IAuthorizationService _authorizationService;
        readonly IFriendsService _service = null;
        readonly ILogger<FriendsListModel> _logger = null;

        [BindProperty(SupportsGet = true)]
        public bool UseSeeds { get; set; } = true;

        [BindProperty(SupportsGet = true)]
        public string SearchFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public int ThisPageNr { get; set; } = 0;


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
            var resp = await _service.ReadFriendsAsync(
                UseSeeds,
                false,
                SearchFilter,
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


        // Delete Friend
        public async Task<IActionResult> OnPostDeleteFriend(Guid FriendId)
        {
            var fr = (await _service.DeleteFriendAsync(FriendId)).Item;
            var result = await _authorizationService.AuthorizeAsync(User, fr, CrudOperations.Delete);

            if (!result.Succeeded)
            {
                return Forbid();
            }

            //Use the Service
            var resp = await _service.ReadFriendsAsync(UseSeeds, false, SearchFilter, ThisPageNr, PageSize);
            Friends = resp.PageItems;
            NrOfFriends = resp.DbItemsCount;

            //Pagination
            UpdatePagination(resp.DbItemsCount);

            return Page();
        }

        //Inject services just like in WebApi
        public FriendsListModel(IFriendsService service, ILogger<FriendsListModel> logger, IAuthorizationService authorizationService)
        {
            _service = service;
            _logger = logger;
            _authorizationService = authorizationService;
        }
    }
}
