using Models.Interfaces;

namespace AppMVC.ViewModels
{
    public class FriendsListViewModel
    {
        public bool UseSeeds { get; set; } = true;
        public string? SearchFilter { get; set; }

        public int ThisPageNr { get; set; } = 0;

        public List<IFriend>? Friends { get; set; }
        public int NrOfFriends { get; set; }

        // Paging
        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;

        public int PrevPageNr { get; set; }
        public int NextPageNr { get; set; }

        public int StartPage { get; set; }
        public int EndPage { get; set; }

        public int MaxVisiblePages { get; } = 10;

        public void UpdatePagination(int totalItems)
        {
            NrOfPages = (int)Math.Ceiling((double)totalItems / PageSize);

            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);

            if (NrOfPages == 0)
            {
                StartPage = EndPage = 0;
                return;
            }

            int half = MaxVisiblePages / 2;

            StartPage = ThisPageNr - half;
            EndPage = StartPage + MaxVisiblePages - 1;

            if (StartPage < 0)
            {
                StartPage = 0;
                EndPage = Math.Min(MaxVisiblePages - 1, NrOfPages - 1);
            }

            if (EndPage >= NrOfPages)
            {
                EndPage = NrOfPages - 1;
                StartPage = Math.Max(0, EndPage - MaxVisiblePages + 1);
            }
        }
    }
}
