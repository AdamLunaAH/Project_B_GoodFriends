using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Models.Interfaces;
using Services;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ViewFriendModel : PageModel
    {
        //Just like for WebApi
        readonly IFriendsService _service = null;
        readonly ILogger<ViewFriendModel> _logger = null;

        public FriendVM Friend { get; private set; }

        public async Task<IActionResult> OnGet()
        {
            if (!Guid.TryParse(Request.Query["id"], out var friendId))
            {
                return NotFound();
            }

            var result = await _service.ReadFriendAsync(friendId, false);

            if (result?.Item == null)
            {
                return NotFound();
            }

            Friend = new FriendVM(result.Item);

            return Page();
        }

        //Inject services just like in WebApi
        public ViewFriendModel(IFriendsService service, ILogger<ViewFriendModel> logger)
        {
            _service = service;
            _logger = logger;
        }
    }

    public sealed class FriendVM
    {
        public Guid FriendId { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string Email { get; }
        public DateTime? Birthday { get; }

        public IReadOnlyList<IPet> Pets { get; }
        public IReadOnlyList<IQuote> Quotes { get; }
        public IAddress Address { get; }

        public FriendVM(IFriend model)
        {
            if (model == null) return;

            FriendId = model.FriendId;
            FirstName = model.FirstName ?? string.Empty;
            LastName = model.LastName ?? string.Empty;
            Email = model.Email ?? string.Empty;
            Birthday = model.Birthday;

            Pets = model.Pets?.ToList() ?? new List<IPet>();
            Quotes = model.Quotes?.ToList() ?? new List<IQuote>();
            Address = model.Address; //can be null
        }
    }

}
