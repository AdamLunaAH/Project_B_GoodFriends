using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Models.Interfaces;
using Models.DTO;
using Services.Interfaces;
using Services;
using Models;
using AppMVC.SeidoHelpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace AppMVC.Models
{
    public class FriendEditViewModel
    {
        public string PageHeader { get; set; }

        // The friend being edited
        public FriendIM FriendInput { get; set; }

        // Validation results for the view
        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, Array.Empty<string>(), Array.Empty<KeyValuePair<string, Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateEntry>>());

        public FriendEditViewModel()
        {
            FriendInput = new FriendIM();
        }
    }

    // public enum StatusIM { Unknown, Unchanged, Inserted, Modified, Deleted }


    // // Friend Input Model
    // public class FriendIM
    // {
    //     public StatusIM StatusIM { get; set; } = StatusIM.Unchanged;

    //     public Guid FriendId { get; set; }

    //     [Required(ErrorMessage = "You must provide a first name")]
    //     public string FirstName { get; set; } = string.Empty;

    //     [Required(ErrorMessage = "You must provide a last name")]
    //     public string LastName { get; set; } = string.Empty;

    //     [Required(ErrorMessage = "You must provide an email")]
    //     [EmailAddress]
    //     public string Email { get; set; } = string.Empty;

    //     [DataType(DataType.Date)]
    //     public DateTime? Birthday { get; set; }

    //     // collections
    //     public List<PetIM> Pets { get; private set; }
    //     public List<QuoteIM> Quotes { get; private set; }

    //     // navigation
    //     public AddressIM? Address { get; set; }

    //     // always available for binding
    //     public PetIM NewPet { get; set; }
    //     public QuoteIM NewQuote { get; set; }
    //     public AddressIM NewAddress { get; set; }

    //     public FriendIM()
    //     {
    //         InitializeCollections();
    //         InitializeNewItems();
    //     }

    //     public FriendIM(IFriend model) : this()
    //     {
    //         if (model == null) return;

    //         FriendId = model.FriendId;
    //         FirstName = model.FirstName ?? "";
    //         LastName = model.LastName ?? "";
    //         Email = model.Email ?? "";
    //         Birthday = model.Birthday;

    //         Pets.AddRange(model.Pets?.Select(p => new PetIM(p)) ?? []);
    //         Quotes.AddRange(model.Quotes?.Select(q => new QuoteIM(q)) ?? []);
    //         Address = model.Address != null ? new AddressIM(model.Address) : null;
    //     }

    //     // ============================
    //     // DTO MAPPERS
    //     // ============================

    //     public FriendCUdto ToCreateDto()
    //     {
    //         return new FriendCUdto
    //         {
    //             FirstName = FirstName,
    //             LastName = LastName,
    //             Email = Email,
    //             Birthday = Birthday
    //         };
    //     }

    //     public FriendCUdto ToUpdateDto()
    //     {
    //         return new FriendCUdto
    //         {
    //             FriendId = FriendId,
    //             FirstName = FirstName,
    //             LastName = LastName,
    //             Email = Email,
    //             Birthday = Birthday,
    //             AddressId = Address?.AddressId,
    //             PetsId = Pets
    //                 .Where(p => p.StatusIM != StatusIM.Deleted)
    //                 .Select(p => p.PetId)
    //                 .ToList(),
    //             QuotesId = Quotes
    //                 .Where(q => q.StatusIM != StatusIM.Deleted)
    //                 .Select(q => q.QuoteId)
    //                 .ToList()
    //         };
    //     }

    //     private void InitializeCollections()
    //     {
    //         Pets = new List<PetIM>();
    //         Quotes = new List<QuoteIM>();
    //     }

    //     private void InitializeNewItems()
    //     {
    //         NewPet = new PetIM();
    //         NewQuote = new QuoteIM();
    //         NewAddress = new AddressIM();
    //     }
    // }


    // public class PetIM
    // {
    //     public StatusIM StatusIM { get; set; } = StatusIM.Unchanged;

    //     public Guid PetId { get; set; }

    //     [Required(ErrorMessage = "You must enter a pet name")]
    //     public string Name { get; set; }

    //     [Required]
    //     public AnimalKind Kind { get; set; }

    //     [Required]
    //     public AnimalMood Mood { get; set; }

    //     // edit helpers
    //     public string editPetName { get; set; }
    //     public AnimalKind editPetKind { get; set; }
    //     public AnimalMood editPetMood { get; set; }

    //     public PetIM() { }

    //     public PetIM(IPet model)
    //     {
    //         PetId = model.PetId;
    //         Name = editPetName = model.Name;
    //         Kind = editPetKind = model.Kind;
    //         Mood = editPetMood = model.Mood;
    //     }

    //     public PetIM(PetIM model)
    //     {
    //         PetId = model.PetId;
    //         Name = editPetName = model.Name;
    //         Kind = editPetKind = model.Kind;
    //         Mood = editPetMood = model.Mood;
    //         StatusIM = model.StatusIM;
    //     }

    //     public PetCUdto CreateCUdto(Guid friendId)
    //     {
    //         return new PetCUdto
    //         {
    //             PetId = StatusIM == StatusIM.Inserted ? null : PetId,
    //             FriendId = friendId,
    //             Name = Name,
    //             Kind = Kind,
    //             Mood = Mood
    //         };
    //     }
    // }


    // public class QuoteIM
    // {
    //     public StatusIM StatusIM { get; set; } = StatusIM.Unchanged;

    //     public Guid QuoteId { get; set; }

    //     [Required]
    //     public string QuoteText { get; set; }

    //     [Required]
    //     public string Author { get; set; }

    //     public string editQuoteText { get; set; }
    //     public string editAuthor { get; set; }

    //     public QuoteIM() { }

    //     public QuoteIM(IQuote model)
    //     {
    //         QuoteId = model.QuoteId;
    //         QuoteText = editQuoteText = model.QuoteText;
    //         Author = editAuthor = model.Author;
    //     }

    //     public QuoteIM(QuoteIM model)
    //     {
    //         QuoteId = model.QuoteId;
    //         QuoteText = editQuoteText = model.QuoteText;
    //         Author = editAuthor = model.Author;
    //         StatusIM = model.StatusIM;
    //     }

    //     public QuoteCUdto CreateCUdto(Guid friendId)
    //     {
    //         return new QuoteCUdto
    //         {
    //             QuoteId = StatusIM == StatusIM.Inserted ? null : QuoteId,
    //             FriendsId = new List<Guid> { friendId },
    //             Quote = QuoteText,
    //             Author = Author
    //         };
    //     }
    // }



    // public class AddressIM
    // {
    //     public StatusIM StatusIM { get; set; } = StatusIM.Unchanged;

    //     public Guid AddressId { get; set; }

    //     [Required]
    //     public string StreetAddress { get; set; }

    //     [Required]
    //     public int ZipCode { get; set; }

    //     [Required]
    //     public string City { get; set; }

    //     [Required]
    //     public string Country { get; set; }

    //     public string editStreetAddress { get; set; }
    //     public int editZipCode { get; set; }
    //     public string editCity { get; set; }
    //     public string editCountry { get; set; }

    //     public AddressIM() { }

    //     public AddressIM(IAddress model)
    //     {
    //         AddressId = model.AddressId;
    //         StreetAddress = editStreetAddress = model.StreetAddress;
    //         ZipCode = editZipCode = model.ZipCode;
    //         City = editCity = model.City;
    //         Country = editCountry = model.Country;
    //     }

    //     public AddressCUdto CreateCUdto(Guid friendId)
    //     {
    //         return new AddressCUdto
    //         {
    //             AddressId = StatusIM == StatusIM.Inserted ? null : AddressId,
    //             FriendsId = new List<Guid> { friendId },
    //             StreetAddress = StreetAddress,
    //             ZipCode = ZipCode,
    //             City = City,
    //             Country = Country
    //         };
    //     }
    // }


    // Status Input Model
    public enum StatusIM
    {
        Unchanged = 0,
        Inserted = 1,
        Updated = 2,
        Deleted = 3
    }

}
