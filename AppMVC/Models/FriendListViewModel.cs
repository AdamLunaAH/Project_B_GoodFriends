using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Models.Interfaces;
using Services;
using Services.Interfaces;

namespace AppMVC.Models
{
    public class FriendsListViewModel
    // : PageModel
    {
        // readonly IFriendsService _service = null;
        // readonly ILogger<FriendsListViewModel> _logger = null;

        // [BindProperty(SupportsGet = true)]
        public bool UseSeeds { get; set; } = true;

        // [BindProperty(SupportsGet = true)]
        public string SearchFilter { get; set; }

        // [BindProperty(SupportsGet = true)]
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
        // public async Task<IActionResult> OnGet()
        // {
        //     var resp = await _service.ReadFriendsAsync(
        //         UseSeeds,
        //         false,
        //         SearchFilter,
        //         ThisPageNr,
        //         PageSize);

        //     Friends = resp.PageItems;
        //     NrOfFriends = resp.DbItemsCount;

        //     UpdatePagination(resp.DbItemsCount);

        //     return Page();
        // }


        public void UpdatePagination(int nrOfItems)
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


        // public async Task<IActionResult> OnPostSearch()
        // {
        //     //Use the Service
        //     var resp = await _service.ReadFriendsAsync(UseSeeds, false, SearchFilter, ThisPageNr, PageSize);
        //     Friends = resp.PageItems;
        //     NrOfFriends = resp.DbItemsCount;

        //     //Pagination
        //     UpdatePagination(resp.DbItemsCount);

        //     //Page is rendered as the postback is part of the form tag
        //     return Page();
        // }

        // public async Task<IActionResult> OnPostDeleteFriend(Guid friendId)
        // {
        //     await _service.DeleteFriendAsync(friendId);

        //     //Use the Service
        //     var resp = await _service.ReadFriendsAsync(UseSeeds, false, SearchFilter, ThisPageNr, PageSize);
        //     Friends = resp.PageItems;
        //     NrOfFriends = resp.DbItemsCount;

        //     //Pagination
        //     UpdatePagination(resp.DbItemsCount);

        //     return Page();
        // }

        //Inject services just like in WebApi
        public FriendsListViewModel(
        // IFriendsService service
        // , ILogger<FriendsListViewModel> logger
        )
        {
            // _service = service;
            // _logger = logger;
        }


    }
        public class FriendsQuery
        {
            public bool UseSeeds { get; set; } = true;
            public string SearchFilter { get; set; }
            public int ThisPageNr { get; set; }
        }
}
