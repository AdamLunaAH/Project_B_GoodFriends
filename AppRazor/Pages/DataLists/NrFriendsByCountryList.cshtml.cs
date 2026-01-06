using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages
{
    // PageModel for Number of Friends by Country list
    public class NrFriendsByCountryListModel : PageModel
    {
        private readonly IAddressesService _service;
        private readonly ILogger<NrFriendsByCountryListModel> _logger;

        [BindProperty(SupportsGet = true)]
        public bool UseSeeds { get; set; } = true;

        [BindProperty(SupportsGet = true)]
        public string SearchFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public int ThisPageNr { get; set; } = 0;

        public List<FriendsByCountryDto> Countries { get; set; }

        public int NrOfCountries { get; set; }

        // Pagination
        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;

        public int PrevPageNr { get; set; }
        public int NextPageNr { get; set; }
        public int StartPage { get; set; }
        public int EndPage { get; set; }

        public int MaxVisiblePages { get; } = 10;

        public async Task<IActionResult> OnGet()
        {
            var resp = await _service.ReadNrFriendsByCountryAsync(
                UseSeeds,
                SearchFilter);

            Countries = resp.PageItems;
            NrOfCountries = resp.DbItemsCount;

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

            StartPage = Math.Max(0, ThisPageNr - half);
            EndPage = Math.Min(NrOfPages - 1, StartPage + MaxVisiblePages - 1);
        }

        public NrFriendsByCountryListModel(
            IAddressesService service,
            ILogger<NrFriendsByCountryListModel> logger)
        {
            _service = service;
            _logger = logger;
        }
    }
}
