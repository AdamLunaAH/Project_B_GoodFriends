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
    // EditFriendModel handles both creating a new friend and editing an existing friend
    public class EditFriendModel : PageModel
    {
        //Just like for WebApi
        readonly IFriendsService _fr_service = null;
        readonly IAddressesService _add_service = null;
        readonly IPetsService _pet_service = null;
        readonly IQuotesService _qu_service = null;

        readonly ILogger<EditFriendModel> _logger = null;

        [BindProperty(SupportsGet = true)]
        public Guid? Id { get; set; }
        public string IsHandler => Id.HasValue ? "edit" : "new";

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
            if (Id.HasValue)

            {
                //Read a friend from
                var fr = await _fr_service.ReadFriendAsync(Id.Value, false);

                if (fr?.Item == null)
                {
                    return NotFound();
                }
                //Populate the InputModel from the friend
                FriendInput = new FriendIM(fr.Item);
                PageHeader = "Edit details of a friend";

            }
            else
            {
                FriendInput = new FriendIM();

                PageHeader = "Create a new a friend";
            }

            return Page();
        }

        public IActionResult OnPostDeleteQuote(Guid quoteId)
        {
            //Set the Quote as deleted, it will not be rendered
            var quote = FriendInput.Quotes.FirstOrDefault(a => a.QuoteId == quoteId);
            if (quote != null)
            {
                quote.StatusIM = StatusIM.Deleted;
            }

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

            // Validate the quote using DTO validation
            try
            {
                var quoteDto = FriendInput.NewQuote.CreateCUdto();
                quoteDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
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
            if (idx < 0)
            {
                return Page();
            }
            string[] keys = { $"FriendInput.Quotes[{idx}].editQuoteText",
                            $"FriendInput.Quotes[{idx}].editAuthor"};
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //Set the Quote as Modified, it will later be updated in the database
            var a = FriendInput.Quotes.FirstOrDefault(a => a.QuoteId == quoteId);
            if (a == null)
            {
                return Page();
            }

            // Validate the quote using DTO validation
            try
            {
                var quoteDto = new QuoteCUdto
                {
                    QuoteId = a.QuoteId,
                    Quote = a.editQuoteText,
                    Author = a.editAuthor
                };
                quoteDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return Page();
            }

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
            var pet = FriendInput.Pets.FirstOrDefault(a => a.PetId == petId);
            if (pet != null)
            {
                pet.StatusIM = StatusIM.Deleted;
            }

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

            // Validate the pet using DTO validation
            try
            {
                var petDto = FriendInput.NewPet.CreateCUdto();
                petDto.FriendId = FriendInput.FriendId;
                petDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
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
            if (idx < 0)
            {
                return Page();
            }
            string[] keys = { $"FriendInput.Pets[{idx}].editPetName",
                            $"FriendInput.Pets[{idx}].editPetKind",
                            $"FriendInput.Pets[{idx}].editPetMood"};
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            //Set the Pet as Modified, it will later be updated in the database
            var a = FriendInput.Pets.FirstOrDefault(a => a.PetId == petId);
            if (a == null)
            {
                return Page();
            }

            // Validate the pet using DTO validation
            try
            {
                var petDto = new PetCUdto
                {
                    PetId = a.PetId,
                    FriendId = FriendInput.FriendId,
                    Name = a.editPetName,
                    Kind = a.editPetKind,
                    Mood = a.editPetMood
                };
                petDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return Page();
            }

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

            // Validate the address using DTO validation
            try
            {
                var addressDto = FriendInput.NewAddress.CreateCUdto();
                addressDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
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

            // Validate the address using DTO validation
            try
            {
                var addressDto = new AddressCUdto
                {
                    AddressId = FriendInput.Address.AddressId,
                    StreetAddress = FriendInput.Address.editStreetAddress,
                    City = FriendInput.Address.editCity,
                    ZipCode = FriendInput.Address.editZipCode,
                    Country = FriendInput.Address.editCountry
                };
                addressDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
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

            // Validate the friend using DTO validation
            try
            {
                var friendDto = FriendInput.CreateCUdto();
                friendDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return Page();
            }

            // Are we creating a new Friend or editing a friend
            if (FriendInput.StatusIM == StatusIM.Inserted)
            {
                var newFr = await _fr_service.CreateFriendAsync(FriendInput.CreateCUdto());
                //get the newly created FriendId
                FriendInput.FriendId = newFr.Item.FriendId;
            }

            // Update dependent entities
            await SavePets();
            await SaveQuotes();
            await SaveAddress();

            // Update the Friend itself
            var fr = await _fr_service.UpdateFriendAsync(
                new FriendCUdto
                {
                    FriendId = FriendInput.FriendId,
                    FirstName = FriendInput.FirstName,
                    LastName = FriendInput.LastName,
                    Email = FriendInput.Email,
                    Birthday = FriendInput.Birthday,
                    AddressId = FriendInput.Address?.AddressId,
                    PetsId = FriendInput.Pets
                        .Where(p => p.StatusIM != StatusIM.Deleted)
                        .Select(p => p.PetId)
                        .ToList(),
                    QuotesId = FriendInput.Quotes
                        .Where(q => q.StatusIM != StatusIM.Deleted)
                        .Select(q => q.QuoteId)
                        .ToList()
                });
            if (FriendInput.StatusIM == StatusIM.Inserted)
            {
                return RedirectToPage("/Friends/Friendslist");
            }

            return RedirectToPage("/Friends/FriendDetails", new { id = FriendInput.FriendId });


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
                var createdPet = await _pet_service.CreatePetAsync(cuDto);

                //Update the temporary ID with the actual database-generated ID
                item.PetId = createdPet.Item.PetId;
                item.StatusIM = StatusIM.Unchanged;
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

        private async Task SaveAddress()
        {
            // Address removed from friend
            if (FriendInput.Address?.StatusIM == StatusIM.Deleted)
            {
                var addressId = FriendInput.Address.AddressId;

                // Detach from friend (Deletes AddressId on the friend)
                FriendInput.Address = null;

                // Check if address is still used by others
                var addr = await _add_service.ReadAddressAsync(addressId, false);
                var usedByOthers = addr.Item.Friends
                    .Any(f => f.FriendId != FriendInput.FriendId);

                // If not used by others, delete the address
                if (!usedByOthers)
                {
                    await _add_service.DeleteAddressAsync(addressId);
                }

                return;
            }

            // Address added or modified
            if (FriendInput.Address != null &&
                (FriendInput.Address.StatusIM == StatusIM.Inserted ||
                FriendInput.Address.StatusIM == StatusIM.Modified))
            {
                var cuDto = FriendInput.Address.CreateCUdto();

                // Reuse or create
                var result = await _add_service.CreateOrGetAddressAsync(cuDto);

                // Assign the id
                FriendInput.Address.AddressId = result.Item.AddressId;

                // Mark as unchanged so it does not get recreated
                FriendInput.Address.StatusIM = StatusIM.Unchanged;
            }
        }


        private async Task SaveQuotes()
        {
            // Handle deleted quotes
            var deletedQuotes = FriendInput.Quotes
                .Where(q => q.StatusIM == StatusIM.Deleted)
                .ToList();

            foreach (var q in deletedQuotes)
            {
                // Detach quote from friend (handled later via FriendCUdto)
                var quote = await _qu_service.ReadQuoteAsync(q.QuoteId, false);

                // Check if quote is still used by others
                var usedByOthers = quote.Item.Friends
                    .Any(f => f.FriendId != FriendInput.FriendId);

                if (!usedByOthers)
                {
                    await _qu_service.DeleteQuoteAsync(q.QuoteId);
                }
            }

            // Handle inserted / modified quotes
            foreach (var q in FriendInput.Quotes
                .Where(q => q.StatusIM == StatusIM.Inserted || q.StatusIM == StatusIM.Modified))
            {
                // For modified quotes, check if content actually changed
                if (q.StatusIM == StatusIM.Modified)
                {
                    var existingQuote = await _qu_service.ReadQuoteAsync(q.QuoteId, false);
                    if (existingQuote.Item.QuoteText == q.QuoteText && existingQuote.Item.Author == q.Author)
                    {
                        // No actual changes, skip update
                        continue;
                    }
                }

                var cuDto = q.CreateCUdto();

                // Reuse or create
                var result = await _qu_service.CreateOrGetQuoteAsync(cuDto);

                // Assign ID
                q.QuoteId = result.Item.QuoteId;
                q.StatusIM = StatusIM.Unchanged;
            }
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

            // [Required(ErrorMessage = "You must provide a author")]
            public string Author { get; set; }

            //This is because I want to confirm modifications in PostEditQuote
            [Required(ErrorMessage = "You must provide a quote text")]
            public string editQuoteText { get; set; }

            // [Required(ErrorMessage = "You must provide a author")]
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

            //to create new quote in the database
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
            public StatusIM StatusIM { get; set; } = StatusIM.Unknown;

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

            public List<PetIM> Pets { get; private set; }
            public List<QuoteIM> Quotes { get; private set; }

            // Single navigation
            public AddressIM Address { get; set; }

            // Always available for binding
            public PetIM NewPet { get; set; }
            public QuoteIM NewQuote { get; set; }
            public AddressIM NewAddress { get; set; }

            #region Constructors


            // Used for "New Friend"
            public FriendIM()
            {
                InitializeCollections();
                InitializeNewItems();
                StatusIM = StatusIM.Inserted;
            }


            // Used for "Edit Friend"
            public FriendIM(IFriend model)
            {
                InitializeCollections();
                InitializeNewItems();

                if (model == null) return;

                StatusIM = StatusIM.Unchanged;
                FriendId = model.FriendId;
                FirstName = model.FirstName ?? string.Empty;
                LastName = model.LastName ?? string.Empty;
                Email = model.Email ?? string.Empty;
                Birthday = model.Birthday;

                Pets.AddRange(model.Pets?.Select(p => new PetIM(p)) ?? Enumerable.Empty<PetIM>());
                Quotes.AddRange(model.Quotes?.Select(q => new QuoteIM(q)) ?? Enumerable.Empty<QuoteIM>());
                Address = model.Address != null ? new AddressIM(model.Address) : null;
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

            #region Mapping helpers

            public IFriend UpdateModel(IFriend model)
            {
                model.FirstName = FirstName;
                model.LastName = LastName;
                model.Email = Email;
                model.Birthday = Birthday;
                return model;
            }

            public FriendCUdto CreateCUdto() => new()
            {
                FriendId = null,
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Birthday = Birthday
            };

            #endregion
        }
        #endregion
    }
}
