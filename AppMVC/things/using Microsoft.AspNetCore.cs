using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services;
using AppMVC.Models;

namespace AppMVC.Controllers
{
    public class FriendsController : Controller
    {
        private readonly IFriendsService _frService;
        private readonly IAddressesService _addService;
        private readonly IPetsService _petService;
        private readonly IQuotesService _quoteService;
        private readonly ILogger<FriendsController> _logger;

        public FriendsController(
            IFriendsService frService,
            IAddressesService addService,
            IPetsService petService,
            IQuotesService quoteService,
            ILogger<FriendsController> logger)
        {
            _frService = frService;
            _addService = addService;
            _petService = petService;
            _quoteService = quoteService;
            _logger = logger;
        }

        // GET: /Friends
        [HttpGet]
        [Route("/Friends")]
        // [Route("/{search?}")]
        public async Task<IActionResult> Index(FriendsQuery query)
        {
            var vm = new FriendsListViewModel()
            {
                UseSeeds = query.UseSeeds,
                SearchFilter = query.SearchFilter,
                ThisPageNr = query.ThisPageNr
            };

            await LoadFriends(vm);
            return View(vm);
        }

        [HttpGet]
        [Route("/Friends/Details/{id:guid}")]
        // [Route("/{search?}")]
        public async Task<IActionResult> Details(Guid id)
        {
            var result = await _frService.ReadFriendAsync(id, false);

            if (result?.Item == null)
                return NotFound();

            var vm = new FriendDetailsViewModel
            {
                Id = id,
                Friend = new FriendVM(result.Item)
            };

            return View(vm);
        }

        // GET: /Friends/Edit
        [HttpGet]
        [Route("/Friends/Edit/{id?}")]
        public async Task<IActionResult> Edit(Guid? id)
        {
            var vm = new FriendEditViewModel();

            if (id.HasValue)
            {
                var result = await _frService.ReadFriendAsync(id.Value, false);
                if (result?.Item == null)
                    return NotFound();

                vm.Id = id;
                vm.FriendInput = new FriendIM(result.Item);
                vm.PageHeader = "Edit friend";
            }
            else
            {
                vm.FriendInput = new FriendIM();
                vm.PageHeader = "Create new friend";
            }

            return View(vm);
        }

        // POST: /Friends/Edit:Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(FriendEditViewModel model)
        {
            string[] keys =
            {
                "FriendInput.FirstName",
                "FriendInput.LastName",
                "FriendInput.Email",
                "FriendInput.Birthday"
            };

            if (!ModelState.IsValidPartially(out var validation, keys))
            {
                model.ValidationResult = validation;
                return View("Edit", model);
            }

            // CREATE
            if (model.FriendInput.StatusIM == StatusIM.Inserted)
            {
                var created = await _frService.CreateFriendAsync(
                    model.FriendInput.CreateCUdto());

                model.FriendInput.FriendId = created.Item.FriendId;
            }

            // UPDATE
            await _frService.UpdateFriendAsync(new FriendCUdto
            {
                FriendId = model.FriendInput.FriendId,
                FirstName = model.FriendInput.FirstName,
                LastName = model.FriendInput.LastName,
                Email = model.FriendInput.Email,
                Birthday = model.FriendInput.Birthday,
                AddressId = model.FriendInput.Address?.AddressId,
                PetsId = model.FriendInput.Pets
                    .Where(p => p.StatusIM != StatusIM.Deleted)
                    .Select(p => p.PetId)
                    .ToList(),
                QuotesId = model.FriendInput.Quotes
                    .Where(q => q.StatusIM != StatusIM.Deleted)
                    .Select(q => q.QuoteId)
                    .ToList()
            });

            await SavePets(model);
            await SaveQuotes(model);
            await SaveAddress(model);

            return RedirectToAction(nameof(Details), new { id = model.FriendInput.FriendId });
        }

        // POST: /Friends/Edit:AddPet
        [HttpPost]
        public IActionResult AddPet(FriendEditViewModel model)
        {
            string[] keys =
            {
                "FriendInput.NewPet.Name",
                "FriendInput.NewPet.Kind",
                "FriendInput.NewPet.Mood"
            };

            if (!ModelState.IsValidPartially(out var validation, keys))
            {
                model.ValidationResult = validation;
                return View("Edit", model);
            }

            model.FriendInput.NewPet.StatusIM = StatusIM.Inserted;
            model.FriendInput.NewPet.PetId = Guid.NewGuid();

            model.FriendInput.Pets.Add(new PetIM(model.FriendInput.NewPet));
            model.FriendInput.NewPet = new PetIM();

            return View("Edit", model);
        }

        // POST: /Friends/Edit:EditPet
        [HttpPost]
        public IActionResult DeletePet(Guid petId, FriendEditViewModel model)
        {
            var pet = model.FriendInput.Pets.FirstOrDefault(p => p.PetId == petId);
            if (pet != null)
                pet.StatusIM = StatusIM.Deleted;

            return View("Edit", model);
        }



        // POST: /Friends/Edit:AddQuote
        [HttpPost]
        public IActionResult AddQuote(FriendEditViewModel model)
        {
            string[] keys = { "FriendInput.NewQuote.Text" };

            if (!ModelState.IsValidPartially(out var validation, keys))
            {
                model.ValidationResult = validation;
                return View("Edit", model);
            }

            model.FriendInput.NewQuote.StatusIM = StatusIM.Inserted;
            model.FriendInput.NewQuote.QuoteId = Guid.NewGuid();

            model.FriendInput.Quotes.Add(new QuoteIM(model.FriendInput.NewQuote));
            model.FriendInput.NewQuote = new QuoteIM();

            return View("Edit", model);
        }

        // POST: /Friends/Edit:EditQuote
        [HttpPost]
        public IActionResult DeleteQuote(Guid quoteId, FriendEditViewModel model)
        {
            var quote = model.FriendInput.Quotes.FirstOrDefault(q => q.QuoteId == quoteId);
            if (quote != null)
                quote.StatusIM = StatusIM.Deleted;

            return View("Edit", model);
        }

        // POST: /Friends/Edit:EditAddress
        [HttpPost]
        public IActionResult AddAddress(FriendEditViewModel model)
        {
            model.FriendInput.Address.StatusIM = StatusIM.Inserted;
            return View("Edit", model);
        }

        // POST: /Friends/Edit:DeleteAddress
        [HttpPost]
        public IActionResult DeleteAddress(FriendEditViewModel model)
        {
            if (model.FriendInput.Address != null)
                model.FriendInput.Address.StatusIM = StatusIM.Deleted;

            return View("Edit", model);
        }

        // POST: /Friends:Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid friendId, FriendsQuery query)
        {
            if (friendId == Guid.Empty)
                return RedirectToAction(nameof(Index));

            await _frService.DeleteFriendAsync(friendId);

            return RedirectToAction(nameof(Index), new
            {
                useSeeds = query.UseSeeds,
                searchFilter = query.SearchFilter,
                thisPageNr = query.ThisPageNr
            });
        }


        // Helper methods
        private async Task SavePets(FriendEditViewModel model)
        {
            foreach (var pet in model.FriendInput.Pets)
            {
                if (pet.StatusIM == StatusIM.Inserted)
                    await _petService.CreatePetAsync(pet.CreateCUdto(model.FriendInput.FriendId));

                else if (pet.StatusIM == StatusIM.Updated)
                    await _petService.UpdatePetAsync(pet.CreateCUdto(model.FriendInput.FriendId));

                else if (pet.StatusIM == StatusIM.Deleted)
                    await _petService.DeletePetAsync(pet.PetId);
            }
        }

        private async Task SaveQuotes(FriendEditViewModel model)
        {
            foreach (var quote in model.FriendInput.Quotes)
            {
                if (quote.StatusIM == StatusIM.Inserted)
                    await _quoteService.CreateQuoteAsync(quote.CreateCUdto(model.FriendInput.FriendId));

                else if (quote.StatusIM == StatusIM.Updated)
                    await _quoteService.UpdateQuoteAsync(quote.CreateCUdto(model.FriendInput.FriendId));

                else if (quote.StatusIM == StatusIM.Deleted)
                    await _quoteService.DeleteQuoteAsync(quote.QuoteId);
            }
        }

        private async Task SaveAddress(FriendEditViewModel model)
        {
            var addr = model.FriendInput.Address;
            if (addr == null) return;

            if (addr.StatusIM == StatusIM.Inserted)
                await _addService.CreateAddressAsync(addr.CreateCUdto(model.FriendInput.FriendId));

            else if (addr.StatusIM == StatusIM.Updated)
                await _addService.UpdateAddressAsync(addr.CreateCUdto(model.FriendInput.FriendId));

            else if (addr.StatusIM == StatusIM.Deleted)
                await _addService.DeleteAddressAsync(addr.AddressId);
        }

        private async Task LoadFriends(FriendsListViewModel vm)
        {
            var resp = await _frService.ReadFriendsAsync(
                vm.UseSeeds,
                false,
                vm.SearchFilter,
                vm.ThisPageNr,
                vm.PageSize);

            vm.Friends = resp.PageItems;
            vm.NrOfFriends = resp.DbItemsCount;

            vm.UpdatePagination(resp.DbItemsCount);
        }



        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> Delete(Guid friendId, bool useSeeds, string searchFilter, int thisPageNr)
        // {
        //     if (friendId == Guid.Empty)
        //     {
        //         ModelState.AddModelError("", "Invalid friend id.");
        //         return RedirectToAction(nameof(Index));
        //     }

        //     await _service.DeleteFriendAsync(friendId);

        //     return RedirectToAction(nameof(Index), new
        //     {
        //         UseSeeds = useSeeds,
        //         SearchFilter = searchFilter,
        //         ThisPageNr = thisPageNr
        //     });

        // }


        // // POST: /Friends/Delete
        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> Delete( Guid friendId, bool useSeeds, string searchFilter, int thisPageNr)
        // {
        //     await _service.DeleteFriendAsync(friendId);
        //     return RedirectToAction(nameof(Index), new { useSeeds, searchFilter, thisPageNr });
        // }

        // // POST: /Friends/Delete
        // [HttpGet]
        // public async Task<IActionResult> Delete(Guid id)
        // {
        //     var result = await _service.ReadFriendAsync(id, false);

        //     if (result?.Item == null)
        //         return NotFound();

        //     return View(new FriendDetailsViewModel
        //     {
        //         Id = id,
        //         Friend = new FriendVM(result.Item)
        //     });
        // }

        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> DeleteConfirmed(
        //     Guid id,
        //     bool useSeeds,
        //     string searchFilter,
        //     int thisPageNr)
        // {
        //     await _service.DeleteFriendAsync(id);

        //     return RedirectToAction("Index");
        // }


    }
}
