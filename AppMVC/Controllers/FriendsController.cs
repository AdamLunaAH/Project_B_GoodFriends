using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Models.DTO;
using Models.Interfaces;
using AppMVC.Models; // FriendIM, FriendEditViewModel
using AppMVC.SeidoHelpers; // ModelValidationResult, SeidoExtension
using Services.Interfaces;
using System;
using System.Linq;

namespace AppMVC.Controllers
{
    public class FriendsController : Controller
    {
        private readonly IFriendsService _friendService;
        private readonly IPetsService _petService;
        private readonly IQuotesService _quoteService;
        private readonly IAddressesService _addressService;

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

        // ====================== EDIT FRIEND ======================
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var friend = _friendService.GetFriendById(id);
            if (friend == null) return NotFound();

            var vm = new FriendEditViewModel
            {
                PageHeader = $"Edit Friend: {friend.FirstName} {friend.LastName}",
                FriendInput = new FriendIM(friend)
            };

            return View(vm);
        }

        // ====================== SAVE FRIEND ======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(FriendIM friendInput)
        {
            friendInput.EnsureValidity();

            if (!ModelState.IsValid)
            {
                ModelValidationResult validationResult;
                ModelState.IsValidPartially(out validationResult);

                var vm = new FriendEditViewModel
                {
                    PageHeader = friendInput.FriendId == Guid.Empty ? "Add Friend" : "Edit Friend",
                    FriendInput = friendInput,
                    ValidationResult = validationResult
                };
                return View("Edit", vm);
            }

            if (friendInput.FriendId == Guid.Empty || friendInput.FriendId == null)
            {
                _friendService.AddFriend(friendInput.ToDTO());
            }
            else
            {
                _friendService.UpdateFriend(friendInput.ToDTO());
            }

            return RedirectToAction("Index");
        }

        // ====================== ADD PET ======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddPet(FriendIM friendInput)
        {
            if (friendInput.NewPet == null) return RedirectToAction("Edit", new { id = friendInput.FriendId });

            friendInput.NewPet.EnsureValidity();

            if (!ModelState.IsValid)
            {
                ModelValidationResult validationResult;
                ModelState.IsValidPartially(out validationResult);

                var vm = new FriendEditViewModel
                {
                    PageHeader = "Edit Friend",
                    FriendInput = friendInput,
                    ValidationResult = validationResult
                };
                return View("Edit", vm);
            }

            friendInput.NewPet.FriendId = friendInput.FriendId ?? Guid.Empty;
            _petService.AddPet(friendInput.NewPet.ToDTO());

            return RedirectToAction("Edit", new { id = friendInput.FriendId });
        }

        // ====================== DELETE PET ======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePet(Guid petId, Guid friendId)
        {
            _petService.DeletePet(petId);
            return RedirectToAction("Edit", new { id = friendId });
        }

        // ====================== ADD QUOTE ======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddQuote(FriendIM friendInput)
        {
            if (friendInput.NewQuote == null) return RedirectToAction("Edit", new { id = friendInput.FriendId });

            friendInput.NewQuote.FriendsId = new List<Guid> { friendInput.FriendId ?? Guid.Empty };
            friendInput.NewQuote.EnsureValidity();

            if (!ModelState.IsValid)
            {
                ModelValidationResult validationResult;
                ModelState.IsValidPartially(out validationResult);

                var vm = new FriendEditViewModel
                {
                    PageHeader = "Edit Friend",
                    FriendInput = friendInput,
                    ValidationResult = validationResult
                };
                return View("Edit", vm);
            }

            _quoteService.AddQuote(friendInput.NewQuote.ToDTO());
            return RedirectToAction("Edit", new { id = friendInput.FriendId });
        }

        // ====================== DELETE QUOTE ======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteQuote(Guid quoteId, Guid friendId)
        {
            _quoteService.DeleteQuote(quoteId);
            return RedirectToAction("Edit", new { id = friendId });
        }

        // ====================== ADD ADDRESS ======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddAddress(FriendIM friendInput)
        {
            if (friendInput.NewAddress == null) return RedirectToAction("Edit", new { id = friendInput.FriendId });

            friendInput.NewAddress.FriendsId = new List<Guid> { friendInput.FriendId ?? Guid.Empty };
            friendInput.NewAddress.EnsureValidity();

            if (!ModelState.IsValid)
            {
                ModelValidationResult validationResult;
                ModelState.IsValidPartially(out validationResult);

                var vm = new FriendEditViewModel
                {
                    PageHeader = "Edit Friend",
                    FriendInput = friendInput,
                    ValidationResult = validationResult
                };
                return View("Edit", vm);
            }

            _addressService.AddAddress(friendInput.NewAddress.ToDTO());
            return RedirectToAction("Edit", new { id = friendInput.FriendId });
        }

        // ====================== EDIT ADDRESS ======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAddress(FriendIM friendInput)
        {
            if (friendInput.Address == null) return RedirectToAction("Edit", new { id = friendInput.FriendId });

            friendInput.Address.EnsureValidity();

            if (!ModelState.IsValid)
            {
                ModelValidationResult validationResult;
                ModelState.IsValidPartially(out validationResult);

                var vm = new FriendEditViewModel
                {
                    PageHeader = "Edit Friend",
                    FriendInput = friendInput,
                    ValidationResult = validationResult
                };
                return View("Edit", vm);
            }

            _addressService.UpdateAddress(friendInput.Address.ToDTO());
            return RedirectToAction("Edit", new { id = friendInput.FriendId });
        }

        // ====================== DELETE ADDRESS ======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAddress(FriendIM friendInput)
        {
            if (friendInput.Address == null) return RedirectToAction("Edit", new { id = friendInput.FriendId });

            _addressService.DeleteAddress(friendInput.Address.AddressId);
            return RedirectToAction("Edit", new { id = friendInput.FriendId });
        }
    }
}
