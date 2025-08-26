using System.ComponentModel.DataAnnotations;

namespace Charity.PL.ViewModel
{
	public class LoginModelView
	{

		[Required(ErrorMessage = "Email is required")]

		public string Email { get; set; }


		[Required(ErrorMessage = "Password is required")]
		[Compare("Password", ErrorMessage = "Password doesn't match")]
		[DataType(DataType.Password)]
		public string Password { get; set; }
		public bool RememberMe { get; set; }
	}
}
