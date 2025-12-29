using Models.Interfaces;

namespace AppMvc.Models
{
    public class ListOfFriendsViewModel
    {
        public bool UseSeeds { get; set; } = true;
        public string? SearchFilter { get; set; }

        public int ThisPageNr { get; set; } = 0;

        public List<IFriend>? Friends { get; set; }

        public int NrOfFriends { get; set; }

        // Pagination
        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;

        public int PrevPageNr { get; set; }
        public int NextPageNr { get; set; }

        public int StartPage { get; set; }
        public int EndPage { get; set; }

        public int MaxVisiblePages { get; } = 10;
    }
}
