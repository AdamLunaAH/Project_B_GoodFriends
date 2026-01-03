using System;
using System.Collections.Generic;
using System.Linq;
using Models.DTO;
using Models.Interfaces;

namespace AppMVC.Models
{
    public class QuoteIM : IQuote
    {
        public Guid QuoteId { get; set; }
        public string QuoteText { get; set; }
        public string Author { get; set; }
        public List<IFriend> Friends { get; set; } = new List<IFriend>();

        // Needed for adding
        public List<Guid> FriendsId { get; set; } = new List<Guid>();

        public QuoteIM() { }

        public QuoteIM(IQuote quote)
        {
            if (quote == null) return;
            QuoteId = quote.QuoteId;
            QuoteText = quote.QuoteText;
            Author = quote.Author;
            Friends = quote.Friends?.ToList() ?? new List<IFriend>();
            FriendsId = Friends.Select(f => f.FriendId).ToList();
        }

        public void EnsureValidity()
        {
            var dto = new QuoteCUdto
            {
                QuoteId = QuoteId,
                Quote = QuoteText,
                Author = Author,
                FriendsId = FriendsId
            };
            dto.EnsureValidity();
        }

        public QuoteCUdto ToDTO()
        {
            return new QuoteCUdto
            {
                QuoteId = QuoteId,
                Quote = QuoteText,
                Author = Author,
                FriendsId = FriendsId
            };
        }
    }
}
