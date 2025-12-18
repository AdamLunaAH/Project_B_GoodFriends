using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Services;
using Services.Interfaces;


namespace AppRazor.Pages
{
    public class SelectDataSourceModel : PageModel
    {
        readonly IFriendsServiceActive _service = null;
        readonly ILogger<ListOfFriendsModel> _logger = null;

        //ModelBinding for Selections
        [BindProperty]
        public FriendsDataSource SelectedDataSource { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public IActionResult OnPost()
        {
            _service.ActiveDataSource = SelectedDataSource;
            return Page();
        }

        public SelectDataSourceModel(IFriendsServiceActive service, ILogger<ListOfFriendsModel> logger)
        {
            _service = service;
            _logger = logger;

            SelectedDataSource = _service.ActiveDataSource;
        }
    }
}
