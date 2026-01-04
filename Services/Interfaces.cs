using Models.Interfaces;
using Models.DTO;

namespace Services.Interfaces;

public interface IAdminService
{
    public Task<ResponseItemDto<GstUsrInfoAllDto>> GuestInfoAsync();
    public Task<ResponseItemDto<GstUsrInfoAllDto>> SeedAsync(int nrOfItems);
    public Task<ResponseItemDto<GstUsrInfoAllDto>> RemoveSeedAsync(bool seeded);
}

public interface IFriendsService
{
    Task<ResponsePageDto<IFriend>> ReadFriendsWithCountryCityAsync(
        bool seeded, bool flat, string filter, string countryFilter, string cityFilter, FriendSortOrder sortOrder, int pageNumber, int pageSize);
    Task<ResponsePageDto<IFriend>> ReadFriendsPetsWithCountryCityAsync(
bool seeded, bool flat, string filter, string countryFilter, string cityFilter, FriendSortOrder sortOrder, int pageNumber, int pageSize);
    public Task<ResponsePageDto<IFriend>> ReadFriendsAsync(bool seeded, bool flat, string filter, int pageNumber, int pageSize);
    public Task<ResponseItemDto<IFriend>> ReadFriendAsync(Guid id, bool flat);
    public Task<ResponseItemDto<IFriend>> DeleteFriendAsync(Guid id);
    public Task<ResponseItemDto<IFriend>> UpdateFriendAsync(FriendCUdto item);
    public Task<ResponseItemDto<IFriend>> CreateFriendAsync(FriendCUdto item);
}

public interface IAddressesService
{
    public Task<ResponsePageDto<FriendsByCountryDto>> ReadNrFriendsByCountryAsync(bool seeded, string filter);
    public Task<ResponsePageDto<IAddress>> ReadAddressesAsync(bool seeded, bool flat, string filter, int pageNumber, int pageSize);
    public Task<ResponseItemDto<IAddress>> ReadAddressAsync(Guid id, bool flat);
    public Task<ResponseItemDto<IAddress>> DeleteAddressAsync(Guid id);
    public Task<ResponseItemDto<IAddress>> UpdateAddressAsync(AddressCUdto item);
    public Task<ResponseItemDto<IAddress>> CreateAddressAsync(AddressCUdto item);
    public Task<ResponseItemDto<IAddress>> CreateOrGetAddressAsync(AddressCUdto item);

}

public interface IPetsService
{
    public Task<ResponsePageDto<IPet>> ReadPetsAsync(bool seeded, bool flat, string filter, int pageNumber, int pageSize);
    public Task<ResponseItemDto<IPet>> ReadPetAsync(Guid id, bool flat);
    public Task<ResponseItemDto<IPet>> DeletePetAsync(Guid id);
    public Task<ResponseItemDto<IPet>> UpdatePetAsync(PetCUdto item);
    public Task<ResponseItemDto<IPet>> CreatePetAsync(PetCUdto item);
}

public interface IQuotesService
{
    public Task<ResponsePageDto<IQuote>> ReadQuotesAsync(bool seeded, bool flat, string filter, int pageNumber, int pageSize);
    public Task<ResponseItemDto<IQuote>> ReadQuoteAsync(Guid id, bool flat);
    public Task<ResponseItemDto<IQuote>> DeleteQuoteAsync(Guid id);
    public Task<ResponseItemDto<IQuote>> UpdateQuoteAsync(QuoteCUdto item);
    public Task<ResponseItemDto<IQuote>> CreateQuoteAsync(QuoteCUdto item);
    public Task<ResponseItemDto<IQuote>> CreateOrGetQuoteAsync(QuoteCUdto item);

}

public interface ILoginService
{
    public Task<ResponseItemDto<LoginUserSessionDto>> LoginUserAsync(LoginCredentialsDto usrCreds);
}


// public enum FriendsDataSource { SQLDatabase, WebApi }
public enum FriendsDataSource { SQLDatabase }

public interface IFriendsServiceActive
{
    public FriendsDataSource ActiveDataSource { get; set; }
}
