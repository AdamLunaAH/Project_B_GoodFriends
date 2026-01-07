using AppMVC.SeidoHelpers;

namespace AppMVC.Models
{
	public class ConfirmEmailViewModel
    {
        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);
    }
}
