using System.ComponentModel.DataAnnotations;

namespace Charity.PL.ViewModel
{
	public class RegisterViewModel
	{
		[Required(ErrorMessage = "First Name is required")]
		public string FName { get; set; }
		[Required(ErrorMessage = "Last Name is required")]

		public string LName { get; set; }
		[Required(ErrorMessage = "Email is required")]

		public string Email { get; set; }


		[Required(ErrorMessage = "Password is required")]
		[Compare("Password", ErrorMessage = "Password doesn't match")]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		[DataType(DataType.Password)]
		[Required(ErrorMessage = "Password is required")]
		[Compare("Password", ErrorMessage = "Password doesn't match")]

		public string ConfirmPassword { get; set; }




		

		public bool Isagree { get; set; }
		



	}
}
