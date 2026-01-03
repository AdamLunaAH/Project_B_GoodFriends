using System;
using System.Collections.Generic;
using System.Linq;
using Models.DTO;
using Models.Interfaces;

namespace AppMVC.Models
{
    public class FriendIM : IFriend
    {
        public Guid FriendId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public IAddress Address { get; set; }
        public DateTime? Birthday { get; set; }
        public List<IPet> Pets { get; set; } = new List<IPet>();
        public List<IQuote> Quotes { get; set; } = new List<IQuote>();

        // New entities for adding
        public PetIM NewPet { get; set; }
        public QuoteIM NewQuote { get; set; }
        public AddressIM NewAddress { get; set; }

        public FriendIM() { }

        public FriendIM(IFriend friend)
        {
            if (friend == null) return;
            FriendId = friend.FriendId;
            FirstName = friend.FirstName;
            LastName = friend.LastName;
            Email = friend.Email;
            Birthday = friend.Birthday;

            Address = friend.Address != null ? new AddressIM(friend.Address) : null;
            Pets = friend.Pets?.Select(p => new PetIM(p)).Cast<IPet>().ToList() ?? new List<IPet>();
            Quotes = friend.Quotes?.Select(q => new QuoteIM(q)).Cast<IQuote>().ToList() ?? new List<IQuote>();
        }

        public void EnsureValidity()
        {
            // Leverage DTO validation
            var dto = ToDTO();
            dto.EnsureValidity();
        }

        public FriendCUdto ToDTO()
        {
            return new FriendCUdto
            {
                FriendId = FriendId,
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Birthday = Birthday,
                AddressId = Address?.AddressId,
                PetsId = Pets?.Select(p => p.PetId).ToList(),
                QuotesId = Quotes?.Select(q => q.QuoteId).ToList()
            };
        }
    }
}
