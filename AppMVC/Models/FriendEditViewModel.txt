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
        public Guid? Id { get; set; }

        public string PageHeader { get; set; } = "Edit friend";

        public FriendIM FriendInput { get; set; } = new FriendIM();

        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);

        public List<SelectListItem> PetMoodItems { set; get; } = new List<SelectListItem>().PopulateSelectList<AnimalMood>();

        public List<SelectListItem> PetKindItems { set; get; } = new List<SelectListItem>().PopulateSelectList<AnimalKind>();

        // Convenience
        public bool IsNew => !Id.HasValue;
    }

    // public enum StatusIM { Unknown, Unchanged, Inserted, Modified, Deleted }


    // Friend Input Model
    public class FriendIM
    {
        public StatusIM StatusIM { get; set; } = StatusIM.Unchanged;
        public Guid FriendId { get; set; }

        [Required(ErrorMessage = "You must provide a first name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "You must provide a last name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "You must provide an email")]
        [EmailAddress(ErrorMessage = "You must provide a valid email address")]
        public string Email { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? Birthday { get; set; }

        // Collections are NEVER null
        public List<PetIM> Pets { get; private set; }
        public List<QuoteIM> Quotes { get; private set; }

        // Single navigation
        public AddressIM Address { get; set; }

        // Always available for binding
        public PetIM NewPet { get; set; }
        public QuoteIM NewQuote { get; set; }
        public AddressIM NewAddress { get; set; }

        #region Constructors

        public FriendIM()
        {
            InitializeCollections();
            InitializeNewItems();
            // StatusIM = StatusIM.Inserted;
        }

        // Used for "Edit Friend"
        public FriendIM(IFriend model)
        {
            InitializeCollections();
            InitializeNewItems();

            if (model == null) return;

            // StatusIM = StatusIM.Unchanged;
            FriendId = model.FriendId;
            FirstName = model.FirstName ?? string.Empty;
            LastName = model.LastName ?? string.Empty;
            Email = model.Email ?? string.Empty;
            Birthday = model.Birthday;

            // EF nav props MAY be null → safe projections
            Pets.AddRange(model.Pets?.Select(p => new PetIM(p)) ?? Enumerable.Empty<PetIM>());
            Quotes.AddRange(model.Quotes?.Select(q => new QuoteIM(q)) ?? Enumerable.Empty<QuoteIM>());
            Address = model.Address != null ? new AddressIM(model.Address) : null;
        }

        public FriendCUdto CreateCUdto()
        {
            return new FriendCUdto
            {
                FriendId = FriendId,
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Birthday = Birthday,
                AddressId = Address?.AddressId,
                PetsId = Pets
                    .Where(p => p.StatusIM != StatusIM.Deleted)
                    .Select(p => p.PetId)
                    .ToList(),
                QuotesId = Quotes
                    .Where(q => q.StatusIM != StatusIM.Deleted)
                    .Select(q => q.QuoteId)
                    .ToList()
            };
        }
        #endregion

        #region Private helpers

        private void InitializeCollections()
        {
            Pets = new List<PetIM>();
            Quotes = new List<QuoteIM>();
        }

        private void InitializeNewItems()
        {
            NewPet = new PetIM();
            NewQuote = new QuoteIM();
            NewAddress = new AddressIM();
        }



        #endregion
    }

    // Quote Input Model
    public class QuoteIM
    {
        public StatusIM StatusIM { get; set; } = StatusIM.Unchanged;

        public Guid QuoteId { get; set; }

        [Required(ErrorMessage = "You must provide a quote text")]
        public string QuoteText { get; set; }

        [Required(ErrorMessage = "You must provide a author")]
        public string Author { get; set; }

        //This is because I want to confirm modifications in PostEditQuote
        [Required(ErrorMessage = "You must provide a quote text")]
        public string editQuoteText { get; set; }

        [Required(ErrorMessage = "You must provide a author")]
        public string editAuthor { get; set; }

        public QuoteIM() { }
        public QuoteIM(QuoteIM original)
        {
            // StatusIM = original.StatusIM;
            QuoteId = original.QuoteId;
            QuoteText = original.QuoteText;
            Author = original.Author;

            editQuoteText = original.editQuoteText;
            editAuthor = original.editAuthor;
        }
        public QuoteIM(IQuote model)
        {
            // StatusIM = StatusIM.Unchanged;
            QuoteId = model.QuoteId;
            QuoteText = editQuoteText = model.QuoteText;
            Author = editAuthor = model.Author;
        }

        //to update the model in database
        public IQuote UpdateModel(IQuote model)
        {
            model.QuoteId = this.QuoteId;
            model.QuoteText = this.QuoteText;
            model.Author = this.Author;
            return model;
        }

        //to create new artist in the database
        public QuoteCUdto CreateCUdto() => new QuoteCUdto()
        {
            QuoteId = null,
            Quote = this.QuoteText,
            Author = this.Author
        };
    }

    // Pet Input Model
    public class PetIM
    {
        public StatusIM StatusIM { get; set; } = StatusIM.Unchanged;

        public Guid PetId { get; set; }

        [Required(ErrorMessage = "You must enter a pet name")]
        public string Name { get; set; }

        // [Range(1900, 2024, ErrorMessage = "You must provide a year between 1900 and 2024")]
        // public int ReleaseYear { get; set; }
        [Required(ErrorMessage = "You must enter an animal kind")]
        public AnimalKind Kind { get; set; }
        [Required(ErrorMessage = "You must enter an animal mood")]
        public AnimalMood Mood { get; set; }


        [Required(ErrorMessage = "You must enter a pet name")]
        public string editPetName { get; set; }
        [Required(ErrorMessage = "You must enter an animal kind")]
        public AnimalKind editPetKind { get; set; }
        [Required(ErrorMessage = "You must enter an animal mood")]
        public AnimalMood editPetMood { get; set; }

        // [Range(1900, 2024, ErrorMessage = "You must provide a year between 1900 and 2024")]
        // public int editReleaseYear { get; set; }

        public PetIM() { }
        public PetIM(PetIM original)
        {
            // StatusIM = original.StatusIM;
            PetId = original.PetId;
            Name = original.Name;
            Kind = original.Kind;
            Mood = original.Mood;


            editPetName = original.editPetName;
            editPetKind = original.editPetKind;
            editPetMood = original.editPetMood;
        }
        public PetIM(IPet model)
        {
            // StatusIM = StatusIM.Unchanged;
            PetId = model.PetId;
            Name = editPetName = model.Name;
            Kind = editPetKind = model.Kind;
            Mood = editPetMood = model.Mood;
        }

        //to update the model in database
        public IPet UpdateModel(IPet model)
        {
            model.PetId = this.PetId;
            model.Name = this.Name;
            model.Kind = this.Kind;
            model.Mood = this.Mood;
            return model;
        }

        //to create new pet in the database
        public PetCUdto CreateCUdto() => new PetCUdto()
        {

            PetId = null,
            Name = this.Name,
            Kind = this.Kind,
            Mood = this.Mood
        };
    }


    // Address Input Model
    public class AddressIM
    {
        public StatusIM StatusIM { get; set; } = StatusIM.Unchanged;

        public Guid AddressId { get; set; }

        [Required(ErrorMessage = "You must enter a street address")]
        public string StreetAddress { get; set; }
        [Required(ErrorMessage = "You must enter a zip code")]
        public int ZipCode { get; set; }
        [Required(ErrorMessage = "You must enter a city")]
        public string City { get; set; }
        [Required(ErrorMessage = "You must enter a country")]
        public string Country { get; set; }
        [Required(ErrorMessage = "You must enter a street address")]

        public string editStreetAddress { get; set; }
        [Required(ErrorMessage = "You must enter a zip code")]
        public int editZipCode { get; set; }
        [Required(ErrorMessage = "You must enter a city")]
        public string editCity { get; set; }
        [Required(ErrorMessage = "You must enter a country")]
        public string editCountry { get; set; }

        public AddressIM() { }
        public AddressIM(AddressIM original)
        {
            // StatusIM = original.StatusIM;
            AddressId = original.AddressId;
            StreetAddress = original.StreetAddress;
            ZipCode = original.ZipCode;
            City = original.City;
            Country = original.Country;


            editStreetAddress = original.editStreetAddress;
            editZipCode = original.editZipCode;
            editCity = original.editCity;
            editCountry = original.editCountry;
        }
        public AddressIM(IAddress model)
        {
            // StatusIM = StatusIM.Unchanged;
            AddressId = model.AddressId;
            StreetAddress = editStreetAddress = model.StreetAddress;
            ZipCode = editZipCode = model.ZipCode;
            City = editCity = model.City;
            Country = editCountry = model.Country;
        }

        //to update the model in database
        public IAddress UpdateModel(IAddress model)
        {
            model.AddressId = this.AddressId;
            model.StreetAddress = this.StreetAddress;
            model.ZipCode = this.ZipCode;
            model.City = this.City;
            model.Country = this.Country;
            return model;
        }

        //to create new pet in the database
        public AddressCUdto CreateCUdto() => new AddressCUdto()
        {

            AddressId = null,
            StreetAddress = this.StreetAddress,
            ZipCode = this.ZipCode,
            City = this.City,
            Country = this.Country
        };
    }

    // Status Input Model
    public enum StatusIM
    {
        Unchanged = 0,
        Inserted = 1,
        Updated = 2,
        Deleted = 3
    }

}
