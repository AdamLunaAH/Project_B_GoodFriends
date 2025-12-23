using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Services;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;
// using WebAppStudies.SeidoHelpers;
using AppRazor.SeidoHelpers;
using DbModels;
using Models;


namespace AppRazor.Pages
{
    public class EditFriendModel : PageModel
    {
        //Just like for WebApi
        readonly IFriendsService _fr_service = null;
        readonly IAddressesService _add_service = null;
        readonly IPetsService _pet_service = null;
        readonly IQuotesService _qu_service = null;

        readonly ILogger<EditFriendModel> _logger = null;

        //InputModel (IM) is locally declared classes that contains ONLY the properties of the Model
        //that are bound to the <form> tag
        //EVERY property must be bound to an <input> tag in the <form>
        [BindProperty]
        public FriendIM FriendInput { get; set; }

        //I also use BindProperty to keep between several posts, bound to hidden <input> field
        [BindProperty]
        public string PageHeader { get; set; }

        //Used to populate the dropdown select
        //Notice how it will be populate every time the class is instansiated, i.e. before every get and post

        public List<SelectListItem> PetMoodItems { set; get; } = new List<SelectListItem>().PopulateSelectList<AnimalMood>();

        public List<SelectListItem> PetKindItems { set; get; } = new List<SelectListItem>().PopulateSelectList<AnimalKind>();

        //For Validation
        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);

        #region HTTP Requests
        public async Task<IActionResult> OnGet()
        {
            if (Guid.TryParse(Request.Query["id"], out Guid _friendId))
            {
                //Read a friend from
                var fr = await _fr_service.ReadFriendAsync(_friendId, false);

                //Populate the InputModel from the friend
                FriendInput = new FriendIM(fr.Item);
                PageHeader = "Edit details of a friend";

            }
            else
            {
                //Create an empty friend
                // FriendInput = new FriendIM();
                // FriendInput.StatusIM = StatusIM.Inserted;
                // FriendInput.FirstName = null;
                // FriendInput.LastName = null;
                // FriendInput.Email = null;
                // FriendInput.Birthday = null;

                FriendInput = new FriendIM
                {
                    StatusIM = StatusIM.Inserted,
                    FirstName = null,
                    LastName = null,
                    Email = null,
                    Birthday = null,

                    Pets = new List<PetIM>(),
                    Quotes = new List<QuoteIM>(),
                    Address = null,
                    NewPet = new PetIM(),
                    NewQuote = new QuoteIM(),
                    NewAddress = new AddressIM()
                };

                PageHeader = "Create a new a friend";
            }

            return Page();
        }

        public IActionResult OnPostDeleteQuote(Guid quoteId)
        {
            //Set the Quote as deleted, it will not be rendered
            FriendInput.Quotes.First(a => a.QuoteId == quoteId).StatusIM = StatusIM.Deleted;

            return Page();
        }

        public IActionResult OnPostAddQuote()
        {
            string[] keys = {
                                "FriendInput.NewQuote.QuoteText",
                                "FriendInput.NewQuote.Author"
                            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //Set the Quote as Inserted, it will later be inserted in the database
            FriendInput.NewQuote.StatusIM = StatusIM.Inserted;

            //Need to add a temp Guid so it can be deleted and editited in the form
            //A correct Guid will be created by the DTO when Inserted into the database
            FriendInput.NewQuote.QuoteId = Guid.NewGuid();
            //Add it to the Input Models quotes
            // FriendInput.Quotes.Add(new Quote(FriendInput.NewQuote));
            FriendInput.Quotes.Add(new QuoteIM(FriendInput.NewQuote));


            //Clear the NewQuote so another quote can be added
            // FriendInput.NewQuote = new QuoteDbM();
            FriendInput.NewQuote = new QuoteIM();


            return Page();
        }

        public IActionResult OnPostEditQuote(Guid quoteId)
        {
            int idx = FriendInput.Quotes.FindIndex(a => a.QuoteId == quoteId);
            string[] keys = { $"FriendInput.Quotes[{idx}].editQuoteText",
                            $"FriendInput.Quotes[{idx}].editAuthor"};
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //Set the Quote as Modified, it will later be updated in the database
            var a = FriendInput.Quotes.First(a => a.QuoteId == quoteId);
            if (a.StatusIM != StatusIM.Inserted)
            {
                a.StatusIM = StatusIM.Modified;
            }

            //Implement the changes
            a.QuoteText = a.editQuoteText;
            a.Author = a.editAuthor;

            return Page();
        }


        public IActionResult OnPostDeletePet(Guid petId)
        {
            //Set the Pet as deleted, it will not be rendered
            FriendInput.Pets.First(a => a.PetId == petId).StatusIM = StatusIM.Deleted;

            return Page();
        }

        public IActionResult OnPostAddPet()
        {
            string[] keys = {
                                "FriendInput.NewPet.Name",
                                "FriendInput.NewPet.Kind",
                                "FriendInput.NewPet.Mood"
                            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //Set the Pet as Inserted, it will later be inserted in the database
            FriendInput.NewPet.StatusIM = StatusIM.Inserted;

            //Need to add a temp Guid so it can be deleted and editited in the form
            //A correct Guid will be created by the DTO when Inserted into the database
            FriendInput.NewPet.PetId = Guid.NewGuid();
            //Add it to the Input Models pets
            FriendInput.Pets.Add(new PetIM(FriendInput.NewPet));

            //Clear the NewPet so another pet can be added
            FriendInput.NewPet = new PetIM();

            return Page();
        }

        public IActionResult OnPostEditPet(Guid petId)
        {
            int idx = FriendInput.Pets.FindIndex(a => a.PetId == petId);
            string[] keys = { $"FriendInput.Pets[{idx}].editPetName",
                            $"FriendInput.Pets[{idx}].editPetKind",
                            $"FriendInput.Pets[{idx}].editPetMood"};
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //Set the Pet as Modified, it will later be updated in the database
            var a = FriendInput.Pets.First(a => a.PetId == petId);
            if (a.StatusIM != StatusIM.Inserted)
            {
                a.StatusIM = StatusIM.Modified;
            }

            //Implement the changes
            a.Name = a.editPetName;
            a.Kind = a.editPetKind;
            a.Mood = a.editPetMood;

            return Page();
        }

        public IActionResult OnPostDeleteAddress(Guid addressId)
        {
            //Set the Address as deleted, it will not be rendered
            if (FriendInput.Address != null && FriendInput.Address.AddressId == addressId)
            {
                FriendInput.Address.StatusIM = StatusIM.Deleted;
            }

            return Page();
        }

        public IActionResult OnPostAddAddress()
        {
            string[] keys = {
                                "FriendInput.NewAddress.StreetAddress",
                                "FriendInput.NewAddress.City",
                                "FriendInput.NewAddress.ZipCode",
                                "FriendInput.NewAddress.Country"
                            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //Set the Address as Inserted, it will later be inserted in the database
            FriendInput.NewAddress.StatusIM = StatusIM.Inserted;

            //Need to add a temp Guid so it can be deleted and edited in the form
            //A correct Guid will be created by the DTO when Inserted into the database
            FriendInput.NewAddress.AddressId = Guid.NewGuid();
            //Set it as the InputModel Address (replacing any existing address)
            FriendInput.Address = new AddressIM(FriendInput.NewAddress);

            //Clear the NewAddress so another address can be added
            FriendInput.NewAddress = new AddressIM();
            return Page();
        }

        public IActionResult OnPostEditAddress(Guid addressId)
        {
            if (FriendInput.Address == null || FriendInput.Address.AddressId != addressId)
            {
                return Page();
            }

            string[] keys = { "FriendInput.Address.editStreetAddress",
                            "FriendInput.Address.editCity",
                            "FriendInput.Address.editZipCode",
                            "FriendInput.Address.editCountry"};
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //Set the Address as Modified, it will later be updated in the database
            if (FriendInput.Address.StatusIM != StatusIM.Inserted)
            {
                FriendInput.Address.StatusIM = StatusIM.Modified;
            }

            //Implement the changes
            FriendInput.Address.StreetAddress = FriendInput.Address.editStreetAddress;
            FriendInput.Address.City = FriendInput.Address.editCity;
            FriendInput.Address.ZipCode = FriendInput.Address.editZipCode;
            FriendInput.Address.Country = FriendInput.Address.editCountry;

            return Page();
        }

        public async Task<IActionResult> OnPostUndo()
        {
            //Reload Friend from Database
            var fr = await _fr_service.ReadFriendAsync(FriendInput.FriendId, false);

            //Repopulate the InputModel
            FriendInput = new FriendIM(fr.Item);
            return Page();
        }

        public async Task<IActionResult> OnPostSave()
        {
            string[] keys = {
                            "FriendInput.FirstName",
                            "FriendInput.LastName",
                            "FriendInput.Email",
                            "FriendInput.Birthday",
                            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //This is where the music plays
            //First, are we creating a new Friend or editing another
            if (FriendInput.StatusIM == StatusIM.Inserted)
            {
                var newFr = await _fr_service.CreateFriendAsync(FriendInput.CreateCUdto());
                //get the newly created FriendId
                FriendInput.FriendId = newFr.Item.FriendId;
            }

            //Do all updates for Albums
            await SavePets();

            await SaveAddress();

            // Do all updates for Artists
            var fr = await SaveQuotes();

            //Finally, update the Friend itself
            fr = FriendInput.UpdateModel(fr);
            await _fr_service.UpdateFriendAsync(new FriendCUdto(fr));

            if (FriendInput.StatusIM == StatusIM.Inserted)
            {
                return Redirect($"~/ListOfFriends");
            }

            return Redirect($"~/ViewFriend?id={FriendInput.FriendId}");
        }
        #endregion

        #region InputModel Pets, Address and Quotes saved to database
        private async Task<IFriend> SavePets()
        {
            //Check if there are deleted pets, if so simply remove them
            var deletedPets = FriendInput.Pets.FindAll(a => (a.StatusIM == StatusIM.Deleted));
            foreach (var item in deletedPets)
            {
                //Remove from the database
                await _pet_service.DeletePetAsync(item.PetId);
            }

            //Note that now the deleted pets will be removed and I can focus on Pet creation
            await _fr_service.ReadFriendAsync(FriendInput.FriendId, false);

            //Check if there are any new pets added, if so create them in the database
            var newPets = FriendInput.Pets.FindAll(a => (a.StatusIM == StatusIM.Inserted));
            foreach (var item in newPets)
            {
                //Create the corresposning model and CUdto objects
                var cuDto = item.CreateCUdto();

                //Set the relationships of a newly created item and write to database
                cuDto.FriendId = FriendInput.FriendId;
                await _pet_service.CreatePetAsync(cuDto);
            }

            //Note that now the deleted pets will be removed and created pets added. I can focus on Pet update
            var fr = await _fr_service.ReadFriendAsync(FriendInput.FriendId, false);

            //Check if there are any modified pets , if so update them in the database
            var modifiedPets = FriendInput.Pets.FindAll(a => (a.StatusIM == StatusIM.Modified));
            foreach (var item in modifiedPets)
            {
                var model = fr.Item.Pets.First(a => a.PetId == item.PetId);

                //Update the model from the InputModel
                model = item.UpdateModel(model);

                //Updatet the model in the database
                model.Friend = fr.Item;      //ensure that FriendId can be set, Pet must belong to a friend
                await _pet_service.UpdatePetAsync(new PetCUdto(model));
            }

            return fr.Item;
        }

        private async Task<IFriend> SaveAddress()
        {
            //Check if address was deleted, if so remove it from database
            if (FriendInput.Address != null && FriendInput.Address.StatusIM == StatusIM.Deleted)
            {
                //Remove from the database
                await _add_service.DeleteAddressAsync(FriendInput.Address.AddressId);
            }

            //Check if a new address was added, if so create it in the database
            if (FriendInput.Address != null && FriendInput.Address.StatusIM == StatusIM.Inserted)
            {
                //Create the corresponding model and CUdto objects
                var cuDto = FriendInput.Address.CreateCUdto();

                //Set the relationships of a newly created item and write to database
                cuDto.FriendsId = [FriendInput.FriendId];

                //Create if does not exists.
                await _add_service.CreateAddressAsync(cuDto);
            }

            //To update modified addresses, let's first read the original
            var fr = await _fr_service.ReadFriendAsync(FriendInput.FriendId, false);

            //Check if there are any modified addresses, if so update them in the database
            if (FriendInput.Address != null && FriendInput.Address.StatusIM == StatusIM.Modified)
            {
                var item = FriendInput.Address;
                var model = fr.Item.Address;

                //Update the model from the InputModel
                model = item.UpdateModel(model);

                //Update the model in the database
                //Ensure the friend is in the address's Friends list
                if (!model.Friends.Any(f => f.FriendId == fr.Item.FriendId))
                {
                    model.Friends.Add(fr.Item);
                }
                await _add_service.UpdateAddressAsync(new AddressCUdto(model));
            }

            return fr.Item;
        }
        private async Task<IFriend> SaveQuotes()
        {
            //Check if there are deleted artists, if so simply remove them
            var deletedQuotes = FriendInput.Quotes.FindAll(a => (a.StatusIM == StatusIM.Deleted));
            foreach (var item in deletedQuotes)
            {
                //Remove from the database
                await _qu_service.DeleteQuoteAsync(item.QuoteId);
            }

            //Check if there are any new quote added, if so create them in the database
            var newQuotes = FriendInput.Quotes.FindAll(a => (a.StatusIM == StatusIM.Inserted));
            foreach (var item in newQuotes)
            {
                //Create the corresposning model and CUdto objects
                var cuDto = item.CreateCUdto();

                //Set the relationships of a newly created item and write to database
                cuDto.FriendsId = [FriendInput.FriendId];

                //Create if does not exists.
                await _qu_service.CreateQuoteAsync(cuDto);
            }

            //To update modified and deleted Quotes, lets first read the original
            //Note that now the deleted quotes will be removed and created quotes will be nicely included
            var fr = await _fr_service.ReadFriendAsync(FriendInput.FriendId, false);


            //Check if there are any modified quotes , if so update them in the database
            var modifiedQuotes = FriendInput.Quotes.FindAll(a => (a.StatusIM == StatusIM.Modified));
            foreach (var item in modifiedQuotes)
            {
                var model = fr.Item.Quotes.First(a => a.QuoteId == item.QuoteId);

                //Update the model from the InputModel
                model = item.UpdateModel(model);

                //Updatet the model in the database
                await _qu_service.UpdateQuoteAsync(new QuoteCUdto(model));
            }

            return fr.Item;
        }
        #endregion

        #region Constructors
        //Inject services just like in WebApi
        public EditFriendModel(IFriendsService fr_service, IAddressesService add_service, IPetsService pet_service,
                                IQuotesService qu_service, ILogger<EditFriendModel> logger)
        {
            _fr_service = fr_service;
            _add_service = add_service;
            _pet_service = pet_service;
            _qu_service = qu_service;
            _logger = logger;
        }
        #endregion

        #region Input Model
        //InputModel (IM) is locally declared classes that contains ONLY the properties of the Model
        //that are bound to the <form> tag
        //EVERY property must be bound to an <input> tag in the <form>
        //These classes are in center of ModelBinding and Validation
        public enum StatusIM { Unknown, Unchanged, Inserted, Modified, Deleted }
        public class QuoteIM
        {
            public StatusIM StatusIM { get; set; }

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
                StatusIM = original.StatusIM;
                QuoteId = original.QuoteId;
                QuoteText = original.QuoteText;
                Author = original.Author;

                editQuoteText = original.editQuoteText;
                editAuthor = original.editAuthor;
            }
            public QuoteIM(IQuote model)
            {
                StatusIM = StatusIM.Unchanged;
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
        public class PetIM
        {
            public StatusIM StatusIM { get; set; }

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
                StatusIM = original.StatusIM;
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
                StatusIM = StatusIM.Unchanged;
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

        // Addresses
        public class AddressIM
        {
            public StatusIM StatusIM { get; set; }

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
                StatusIM = original.StatusIM;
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
                StatusIM = StatusIM.Unchanged;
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


        public class FriendIM
        {
            public StatusIM StatusIM { get; set; }

            public Guid FriendId { get; set; }

            [Required(ErrorMessage = "You must provide a first name")]
            public string FirstName { get; set; }
            [Required(ErrorMessage = "You must provide a last name")]
            public string LastName { get; set; }
            [Required(ErrorMessage = "You must provide an email")]
            [EmailAddress(ErrorMessage = "You must provide a valid email address")]
            public string Email { get; set; }
            [DataType(DataType.Date)]
            public DateTime? Birthday { get; set; } = null;
            public List<PetIM> Pets { get; set; } = new List<PetIM>();
            public AddressIM Address { get; set; }

            //public List<AddressIM> Address { get; set; } = new List<AddressIM>();
            public List<QuoteIM> Quotes { get; set; } = new List<QuoteIM>();

            // [Range(1900, 2024, ErrorMessage = "You must provide a year between 1900 and 2024")]
            // public int EstablishedYear { get; set; }

            //Made nullable and required to force user to make an active selection when creating new friend
            // [Required(ErrorMessage = "You must select a music genre")]
            // public MusicGenre? Genre { get; set; }

            // public List<AlbumIM> Albums { get; set; } = new List<AlbumIM>();
            // public List<ArtistIM> Artists { get; set; } = new List<ArtistIM>();

            public FriendIM() { }
            public FriendIM(IFriend model)
            {
                StatusIM = StatusIM.Unchanged;
                FriendId = model.FriendId;
                FirstName = model.FirstName;
                LastName = model.LastName;
                Email = model.Email;
                Birthday = model.Birthday;
                Pets = model.Pets?.Select(m => new PetIM(m)).ToList();

                Address = model.Address != null ? new AddressIM(model.Address) : null;
                // Addresses = model.Addresses?.Select(m => new AddressIM(m)).ToList();
                Quotes = model.Quotes?.Select(m => new QuoteIM(m)).ToList();
            }

            //to update the model in database
            public IFriend UpdateModel(IFriend model)
            {
                model.FirstName = this.FirstName;
                model.LastName = this.LastName;
                model.Email = this.Email;
                model.Birthday = this.Birthday;
                return model;
            }

            //to create new friend in the database
            public FriendCUdto CreateCUdto() => new()
            {

                FriendId = null,
                FirstName = this.FirstName,
                LastName = this.LastName,
                Email = this.Email,
                Birthday = this.Birthday
            };

            //to allow a new pet being specified and bound in the form
            public PetIM NewPet { get; set; } = new PetIM();

            //to allow a new address being specified and bound in the form
            public AddressIM NewAddress { get; set; } = new AddressIM();

            //to allow a new quote being specified and bound in the form
            public QuoteIM NewQuote { get; set; } = new QuoteIM();

        }
        #endregion
    }
}
