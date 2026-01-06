using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Models.Interfaces;
using Services;
using Services.Interfaces;

namespace AppMVC.Models
{
    // ViewModel for Seed data operations
    public class SeedViewModel
    {

        [BindProperty]
        public int NrOfFriends { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "You must enter nr of items to seed")]
        public int NrOfItemsToSeed { get; set; } = 100;

        [BindProperty]
        public bool RemoveSeeds { get; set; } = true;
    }
}