using System;
using System.Collections.Generic;
using System.Linq;
using Models.DTO;
using Models.Interfaces;

namespace AppMVC.Models
{
    public class AddressIM : IAddress
    {
        public Guid AddressId { get; set; }
        public string StreetAddress { get; set; }
        public int ZipCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public List<IFriend> Friends { get; set; } = new List<IFriend>();

        // Needed for adding
        public List<Guid> FriendsId { get; set; } = new List<Guid>();

        public AddressIM() { }

        public AddressIM(IAddress address)
        {
            if (address == null) return;
            AddressId = address.AddressId;
            StreetAddress = address.StreetAddress;
            ZipCode = address.ZipCode;
            City = address.City;
            Country = address.Country;
            Friends = address.Friends?.ToList() ?? new List<IFriend>();
            FriendsId = Friends.Select(f => f.FriendId).ToList();
        }

        public void EnsureValidity()
        {
            var dto = new AddressCUdto
            {
                AddressId = AddressId,
                StreetAddress = StreetAddress,
                ZipCode = ZipCode,
                City = City,
                Country = Country,
                FriendsId = FriendsId
            };
            dto.EnsureValidity();
        }

        public AddressCUdto ToDTO()
        {
            return new AddressCUdto
            {
                AddressId = AddressId,
                StreetAddress = StreetAddress,
                ZipCode = ZipCode,
                City = City,
                Country = Country,
                FriendsId = FriendsId
            };
        }
    }
}
