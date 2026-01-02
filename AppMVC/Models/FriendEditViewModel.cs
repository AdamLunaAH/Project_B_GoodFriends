namespace AppMVC.Models
{
    public class FriendEditViewModel
    {
        public Guid? Id { get; set; }

        public string PageHeader { get; set; }

        public FriendIM FriendInput { get; set; }

        public ModelValidationResult ValidationResult { get; set; }
            = new ModelValidationResult(false, null, null);

        public List<SelectListItem> PetMoodItems { get; set; }
            = new List<SelectListItem>().PopulateSelectList<AnimalMood>();

        public List<SelectListItem> PetKindItems { get; set; }
            = new List<SelectListItem>().PopulateSelectList<AnimalKind>();
    }
}
