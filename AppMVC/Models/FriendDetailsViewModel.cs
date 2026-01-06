using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Models.Interfaces;
using Services;
using Services.Interfaces;

namespace AppMVC.Models
{
    // ViewModel for Friend details view
    public class FriendDetailsViewModel
    {
        public Guid Id { get; set; }
        public FriendVM Friend { get; set; }
        public FriendDetailsViewModel()
        { }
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
