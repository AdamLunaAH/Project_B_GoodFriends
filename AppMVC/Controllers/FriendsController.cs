using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Models.DTO;
using Models.Interfaces;
using AppMVC.Models; // FriendIM, FriendEditViewModel
using AppMVC.SeidoHelpers; // ValidationResult, SeidoExtension
using Services.Interfaces;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;

// Controllers for Friends functions, list, details, edit
namespace AppMVC.Controllers
{
    [Authorize]
    public class FriendsController : Controller
    {
        readonly IFriendsService _friendService;
        readonly IPetsService _petService;
        readonly IQuotesService _quoteService;
        readonly IAddressesService _addressService;
        readonly ILogger<FriendsController> _logger;

        public FriendsController(
            IFriendsService friendService,
            IPetsService petService,
            IQuotesService quoteService,
            IAddressesService addressService)
        {
            _friendService = friendService;
            _petService = petService;
            _quoteService = quoteService;
            _addressService = addressService;
        }

        #region Friends list and its controller actions
        [AllowAnonymous]
        private async Task LoadFriends(FriendsListViewModel vm)
        {
            var resp = await _friendService.ReadFriendsAsync(
                vm.UseSeeds,
                false,
                vm.SearchFilter,
                vm.ThisPageNr,
                vm.PageSize);

            vm.Friends = resp.PageItems;
            vm.NrOfFriends = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);
        }

        [HttpGet]
        [Route("/Friends")]
        [AllowAnonymous]
        public async Task<IActionResult> Index(FriendsQuery query)
        {
            var vm = new FriendsListViewModel()
            {
                UseSeeds = query.UseSeeds,
                SearchFilter = query.SearchFilter,
                ThisPageNr = query.ThisPageNr
            };

            await LoadFriends(vm);
            return View("Friends", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFriend(Guid FriendId, FriendsQuery query)
        {
            if (FriendId == Guid.Empty)
                return RedirectToAction(nameof(Index));

            await _friendService.DeleteFriendAsync(FriendId);

            return RedirectToAction(nameof(Index), new
            {
                UseSeeds = query.UseSeeds,
                SearchFilter = query.SearchFilter,
                ThisPageNr = query.ThisPageNr
            });
        }


        #endregion


        #region Friend details and its controller actions
        [HttpGet]
        [Route("/Friends/Details/{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> Details(Guid id)
        {

            var result = await _friendService.ReadFriendAsync(id, false);

            if (result?.Item == null)
                return NotFound();

            var vm = new FriendDetailsViewModel
            {
                Id = id,
                Friend = new FriendVM(result.Item)
            };

            return View(vm);
        }
        #endregion


        #region Friend edit and its controller actions
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id.HasValue)
            {
                var fr = await _friendService.ReadFriendAsync(id.Value, false);

                var vm = new FriendEditViewModel
                {
                    PageHeader = $"Edit Friend: {fr.Item.FirstName} {fr.Item.LastName}",
                    FriendInput = new FriendEditViewModel.FriendIM(fr.Item)
                };

                return View(vm);
            }
            else
            {
                var vm = new FriendEditViewModel
                {
                    PageHeader = "Create a new friend",
                    FriendInput = new FriendEditViewModel.FriendIM()
                };
                vm.FriendInput.StatusIM = FriendEditViewModel.StatusIM.Inserted;


                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePet(Guid petId, FriendEditViewModel vm)
        {
            vm.FriendInput.Pets.FirstOrDefault(p => p.PetId == petId).StatusIM = FriendEditViewModel.StatusIM.Deleted;
            return View("Edit", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteQuote(Guid quoteId, FriendEditViewModel vm)
        {
            vm.FriendInput.Quotes.FirstOrDefault(p => p.QuoteId == quoteId).StatusIM = FriendEditViewModel.StatusIM.Deleted;
            return View("Edit", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAddress(Guid addressId, FriendEditViewModel vm)
        {
            vm.FriendInput.Address.AddressId = addressId;
            vm.FriendInput.Address.StatusIM = FriendEditViewModel.StatusIM.Deleted;
            return View("Edit", vm);
        }


        [HttpPost]
        public IActionResult AddPet(FriendEditViewModel vm)
        {
            string[] keys = { "FriendInput.NewPet.Name",
                                "FriendInput.NewPet.Kind",
                                "FriendInput.NewPet.Mood" };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                vm.ValidationResult = validationResult;
                return View("Edit", vm);
            }

            // Validate the pet using DTO validation
            try
            {
                var petDto = vm.FriendInput.NewPet.CreateCUdto();
                petDto.FriendId = vm.FriendInput.FriendId;
                petDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                vm.ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return View("Edit", vm);
            }

            //Set the pet as Inserted, it will later be inserted in the database
            vm.FriendInput.NewPet.StatusIM = FriendEditViewModel.StatusIM.Inserted;
            //Need to add a temp Guid so it can be deleted and editited in the form
            //A correct Guid will be created by the DTO when Inserted into the database
            vm.FriendInput.NewPet.PetId = Guid.NewGuid();

            //Add it to the Input Models pets
            vm.FriendInput.Pets.Add(new FriendEditViewModel.PetIM(vm.FriendInput.NewPet));

            //Clear the NewPet so another pet can be added
            vm.FriendInput.NewPet = new FriendEditViewModel.PetIM();

            return View("Edit", vm);


        }

        [HttpPost]
        public IActionResult AddQuote(FriendEditViewModel vm)
        {
            string[] keys = { "FriendInput.NewQuote.QuoteText",
                                "FriendInput.NewQuote.Author" };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                vm.ValidationResult = validationResult;
                return View("Edit", vm);
            }

            // Validate the quote using DTO validation
            try
            {
                var quoteDto = vm.FriendInput.NewQuote.CreateCUdto();
                quoteDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                vm.ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return View("Edit", vm);
            }

            //Set the quote as Inserted, it will later be inserted in the database
            vm.FriendInput.NewQuote.StatusIM = FriendEditViewModel.StatusIM.Inserted;
            //Need to add a temp Guid so it can be deleted and editited in the form
            //A correct Guid will be created by the DTO when Inserted into the database
            vm.FriendInput.NewQuote.QuoteId = Guid.NewGuid();

            //Add it to the Input Models quotes
            vm.FriendInput.Quotes.Add(new FriendEditViewModel.QuoteIM(vm.FriendInput.NewQuote));

            //Clear the NewQuote so another quote can be added
            vm.FriendInput.NewQuote = new FriendEditViewModel.QuoteIM();

            return View("Edit", vm);
        }

        [HttpPost]
        public IActionResult AddAddress(FriendEditViewModel vm)
        {
            string[] keys = { "FriendInput.NewAddress.StreetAddress",
                                "FriendInput.NewAddress.City",
                                "FriendInput.NewAddress.ZipCode",
                                "FriendInput.NewAddress.Country" };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                vm.ValidationResult = validationResult;
                return View("Edit", vm);
            }

            // Validate the address using DTO validation
            try
            {
                var addressDto = vm.FriendInput.NewAddress.CreateCUdto();
                addressDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                vm.ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return View("Edit", vm);
            }

            //Set the address as Inserted, it will later be inserted in the database
            vm.FriendInput.NewAddress.StatusIM = FriendEditViewModel.StatusIM.Inserted;
            //Need to add a temp Guid so it can be deleted and editited in the form
            //A correct Guid will be created by the DTO when Inserted into the database
            vm.FriendInput.NewAddress.AddressId = Guid.NewGuid();

            //Add it to the Input Models address
            vm.FriendInput.Address = new FriendEditViewModel.AddressIM(vm.FriendInput.NewAddress);

            //Clear the NewAddress so another address can be added
            vm.FriendInput.NewAddress = new FriendEditViewModel.AddressIM();

            return View("Edit", vm);
        }

        [HttpPost]
        public IActionResult EditPet(Guid petId, FriendEditViewModel vm)
        {
            int idx = vm.FriendInput.Pets.FindIndex(a => a.PetId == petId);
            // if (idx < 0)
            // {
            //     return View("Edit", vm);
            // }
            string[] keys = { $"FriendInput.Pets[{idx}].editPetName",
                            $"FriendInput.Pets[{idx}].editPetKind",
                            $"FriendInput.Pets[{idx}].editPetMood"};
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                vm.ValidationResult = validationResult;
                return View("Edit", vm);
            }

            //Set the Pet as Modified, it will later be updated in the database
            var a = vm.FriendInput.Pets.FirstOrDefault(a => a.PetId == petId);
            if (a == null)
            {
                return View("Edit", vm);
            }

            // Validate the pet using DTO validation
            try
            {
                var petDto = new PetCUdto
                {
                    PetId = a.PetId,
                    FriendId = vm.FriendInput.FriendId,
                    Name = a.editPetName,
                    Kind = a.editPetKind,
                    Mood = a.editPetMood
                };
                petDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                vm.ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return View("Edit", vm);
            }

            if (a.StatusIM != FriendEditViewModel.StatusIM.Inserted)
            {
                a.StatusIM = FriendEditViewModel.StatusIM.Modified;
            }

            //Implement the changes
            a.Name = a.editPetName;
            a.Kind = a.editPetKind;
            a.Mood = a.editPetMood;

            return View("Edit", vm);
        }

        [HttpPost]
        public IActionResult EditQuote(Guid quoteId, FriendEditViewModel vm)
        {
            int idx = vm.FriendInput.Quotes.FindIndex(a => a.QuoteId == quoteId);
            if (idx < 0)
            {
                return View("Edit", vm);
            }
            string[] keys = { $"FriendInput.Quotes[{idx}].editQuoteText",
                            $"FriendInput.Quotes[{idx}].editAuthor"};
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                vm.ValidationResult = validationResult;
                return View("Edit", vm);
            }

            //Set the Quote as Modified, it will later be updated in the database
            var a = vm.FriendInput.Quotes.FirstOrDefault(a => a.QuoteId == quoteId);
            if (a == null)
            {
                return View("Edit", vm);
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
                vm.ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return View("Edit", vm);
            }

            if (a.StatusIM != FriendEditViewModel.StatusIM.Inserted)
            {
                a.StatusIM = FriendEditViewModel.StatusIM.Modified;
            }

            //Implement the changes
            a.QuoteText = a.editQuoteText;
            a.Author = a.editAuthor;

            return View("Edit", vm);
        }

        public IActionResult EditAddress(Guid addressId, FriendEditViewModel vm)
        {
            if (vm.FriendInput.Address == null || vm.FriendInput.Address.AddressId != addressId)
            {
                return View("Edit", vm);
            }

            string[] keys = { "FriendInput.Address.editStreetAddress",
                            "FriendInput.Address.editCity",
                            "FriendInput.Address.editZipCode",
                            "FriendInput.Address.editCountry"};
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                vm.ValidationResult = validationResult;
                return View("Edit", vm);
            }

            // Validate the address using DTO validation
            try
            {
                var addressDto = new AddressCUdto
                {
                    AddressId = vm.FriendInput.Address.AddressId,
                    StreetAddress = vm.FriendInput.Address.editStreetAddress,
                    City = vm.FriendInput.Address.editCity,
                    ZipCode = vm.FriendInput.Address.editZipCode,
                    Country = vm.FriendInput.Address.editCountry
                };
                addressDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                vm.ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return View("Edit", vm);
            }

            //Set the Address as Modified, it will later be updated in the database
            if (vm.FriendInput.Address.StatusIM != FriendEditViewModel.StatusIM.Inserted)
            {
                vm.FriendInput.Address.StatusIM = FriendEditViewModel.StatusIM.Modified;
            }

            //Implement the changes
            vm.FriendInput.Address.StreetAddress = vm.FriendInput.Address.editStreetAddress;
            vm.FriendInput.Address.City = vm.FriendInput.Address.editCity;
            vm.FriendInput.Address.ZipCode = vm.FriendInput.Address.editZipCode;
            vm.FriendInput.Address.Country = vm.FriendInput.Address.editCountry;

            return View("Edit", vm);
        }


        [HttpPost]
        public async Task<IActionResult> Undo(FriendEditViewModel vm)
        {
            //Reload friend from Database
            var mg = await _friendService.ReadFriendAsync(vm.FriendInput.FriendId, false);

            //Repopulate the InputModel
            vm.FriendInput = new FriendEditViewModel.FriendIM(mg.Item);

            //Clear ModelState to ensure the page displays the updated values
            ModelState.Clear();

            return View("Edit", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Save(FriendEditViewModel vm)
        {
            string[] keys = {
                "FriendInput.FirstName",
                "FriendInput.LastName",
                "FriendInput.Email",
                "FriendInput.Birthday"
            };
            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                vm.ValidationResult = validationResult;
                return View("Edit", vm);
            }

            // Validate the friend using DTO validation
            try
            {
                var friendDto = vm.FriendInput.CreateCUdto();
                friendDto.EnsureValidity();
            }
            catch (ArgumentException ex)
            {
                vm.ValidationResult = new ModelValidationResult(true, new List<string> { ex.Message }, null);
                return View("Edit", vm);
            }

            // Create new Friend if needed
            if (vm.FriendInput.StatusIM == FriendEditViewModel.StatusIM.Inserted)
            {
                var newFr = await _friendService.CreateFriendAsync(vm.FriendInput.CreateCUdto());
                //get the newly created FriendId
                vm.FriendInput.FriendId = newFr.Item.FriendId;
            }

            // Update entities
            await SavePets(vm);
            await SaveQuotes(vm);
            await SaveAddress(vm);

            // Update the Friend itself
            var fr = await _friendService.UpdateFriendAsync(
                new FriendCUdto
                {
                    FriendId = vm.FriendInput.FriendId,
                    FirstName = vm.FriendInput.FirstName,
                    LastName = vm.FriendInput.LastName,
                    Email = vm.FriendInput.Email,
                    Birthday = vm.FriendInput.Birthday,
                    AddressId = vm.FriendInput.Address?.AddressId,
                    PetsId = vm.FriendInput.Pets
                        .Where(p => p.StatusIM != FriendEditViewModel.StatusIM.Deleted)
                        .Select(p => p.PetId)
                        .ToList(),
                    QuotesId = vm.FriendInput.Quotes
                        .Where(q => q.StatusIM != FriendEditViewModel.StatusIM.Deleted)
                        .Select(q => q.QuoteId)
                        .ToList()
                });
            if (vm.FriendInput.StatusIM == FriendEditViewModel.StatusIM.Inserted)
            {
                // After creating a new friend go back to the list
                return RedirectToAction(nameof(Index), "Friends");
            }
            // After updating an existing friend go to details
            return RedirectToAction(nameof(Details), "Friends", new { id = vm.FriendInput.FriendId });
        }
        #endregion

        // Error handling
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        #region InputModel Pets, Address and Quotes saved to database
        private async Task<IFriend> SavePets(FriendEditViewModel vm)
        {
            //Check if there are deleted pets, if so simply remove them
            var deletedPets = vm.FriendInput.Pets.FindAll(a => a.StatusIM == FriendEditViewModel.StatusIM.Deleted);
            foreach (var item in deletedPets)
            {
                //Remove from the database
                await _petService.DeletePetAsync(item.PetId);
            }

            //Note that now the deleted pets will be removed and I can focus on Pet creation
            await _friendService.ReadFriendAsync(vm.FriendInput.FriendId, false);
            //Check if there are any new pets added, if so create them in the database
            var newPets = vm.FriendInput.Pets.FindAll(a => (a.StatusIM == FriendEditViewModel.StatusIM.Inserted));
            foreach (var item in newPets)
            {
                //Create the corresposning model and CUdto objects
                var cuDto = item.CreateCUdto();

                //Set the relationships of a newly created item and write to database
                cuDto.FriendId = vm.FriendInput.FriendId;
                var createdPet = await _petService.CreatePetAsync(cuDto);

                //Update the temporary ID with the actual database-generated ID
                item.PetId = createdPet.Item.PetId;
                item.StatusIM = FriendEditViewModel.StatusIM.Unchanged;
            }

            //Note that now the deleted pets will be removed and created pets added. I can focus on Pet update
            var fr = await _friendService.ReadFriendAsync(vm.FriendInput.FriendId, false);
            //Check if there are any modified pets , if so update them in the database
            var modifiedPets = vm.FriendInput.Pets.FindAll(a => (a.StatusIM == FriendEditViewModel.StatusIM.Modified));
            foreach (var item in modifiedPets)
            {
                var model = fr.Item.Pets.First(a => a.PetId == item.PetId);

                //Update the model from the InputModel
                model = item.UpdateModel(model);

                //Updatet the model in the database
                model.Friend = fr.Item;      //ensure that FriendId can be set, Pet must belong to a friend
                await _petService.UpdatePetAsync(new PetCUdto(model));
            }

            return fr.Item;
        }

        private async Task SaveAddress(FriendEditViewModel vm)
        {
            // Address removed from friend
            if (vm.FriendInput.Address?.StatusIM == FriendEditViewModel.StatusIM.Deleted)
            {
                var addressId = vm.FriendInput.Address.AddressId;

                // Detach from friend (Deletes AddressId on the friend)
                vm.FriendInput.Address = null;

                // Check if address is still used by others
                var addr = await _addressService.ReadAddressAsync(addressId, false);
                var usedByOthers = addr.Item.Friends
                    .Any(f => f.FriendId != vm.FriendInput.FriendId);

                // If not used by others, delete the address
                if (!usedByOthers)
                {
                    await _addressService.DeleteAddressAsync(addressId);
                }

                return;
            }

            // Address added or modified
            if (vm.FriendInput.Address != null &&
                (vm.FriendInput.Address.StatusIM == FriendEditViewModel.StatusIM.Inserted ||
                vm.FriendInput.Address.StatusIM == FriendEditViewModel.StatusIM.Modified))
            {
                var cuDto = vm.FriendInput.Address.CreateCUdto();

                // Reuse or create
                var result = await _addressService.CreateOrGetAddressAsync(cuDto);

                // Assign the id
                vm.FriendInput.Address.AddressId = result.Item.AddressId;

                // Mark as unchanged so it does not get recreated
                vm.FriendInput.Address.StatusIM = FriendEditViewModel.StatusIM.Unchanged;
            }
        }


        private async Task SaveQuotes(FriendEditViewModel vm)
        {
            // Handle deleted quotes
            var deletedQuotes = vm.FriendInput.Quotes
                .Where(q => q.StatusIM == FriendEditViewModel.StatusIM.Deleted)
                .ToList();

            foreach (var q in deletedQuotes)
            {
                // Detach quote from friend (handled later via FriendCUdto)
                var quote = await _quoteService.ReadQuoteAsync(q.QuoteId, false);

                // Check if quote is still used by others
                var usedByOthers = quote.Item.Friends
                    .Any(f => f.FriendId != vm.FriendInput.FriendId);
                if (!usedByOthers)
                {
                    await _quoteService.DeleteQuoteAsync(q.QuoteId);
                }
            }

            // Handle inserted / modified quotes
            foreach (var q in vm.FriendInput.Quotes
                .Where(q => q.StatusIM == FriendEditViewModel.StatusIM.Inserted || q.StatusIM == FriendEditViewModel.StatusIM.Modified))
            {
                // For modified quotes, check if content actually changed
                if (q.StatusIM == FriendEditViewModel.StatusIM.Modified)
                {
                    var existingQuote = await _quoteService.ReadQuoteAsync(q.QuoteId, false);
                    if (existingQuote.Item.QuoteText == q.QuoteText && existingQuote.Item.Author == q.Author)
                    {
                        // No actual changes, skip update
                        continue;
                    }
                }

                var cuDto = q.CreateCUdto();

                // Reuse or create
                var result = await _quoteService.CreateOrGetQuoteAsync(cuDto);

                // Assign ID
                q.QuoteId = result.Item.QuoteId;
                q.StatusIM = FriendEditViewModel.StatusIM.Unchanged;
            }
        }

        #endregion


        
    }
}
