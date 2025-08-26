using Charity.DAL.Models;
using Charity.PL.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Charity.PL.Controllers
{
    public class AccountController : Controller
    {
		private readonly UserManager<Application> userManager;
		private readonly SignInManager<Application> signInManager;

		public AccountController(UserManager<Application> userManager,SignInManager<Application> signInManager)
        {
			this.userManager = userManager;
			this.signInManager = signInManager;
		}


        [HttpGet]
        public IActionResult Register()
        {

            return View();
        }
        [HttpPost]
		public async Task<IActionResult> Register(RegisterViewModel model)
		{
            if (ModelState.IsValid)
            {
                var user = new Application()
                {
                    //dfjldsf@gmail.com
                    FName = model.FName,
                    Email = model.Email,
                    LName = model.LName,
                    IsAgree = model.Isagree,
                    UserName = model.Email.Split('@')[0],
                    

                };
                var result = await userManager.CreateAsync(user,model.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Login));
                }

				foreach (var error in result.Errors)
				{

					ModelState.AddModelError(string.Empty, error.Description);
				}

			}

			return View(model);
		}
        [HttpGet]
        public IActionResult Login()
        {

            return View();
        }
        [HttpPost]
		public async Task<IActionResult> Login(LoginModelView model)
		{

            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);


				if (user is not null)
                {


                    var chkPassword = await userManager.CheckPasswordAsync(user, model.Password) ;

                    if (chkPassword)
                    {

						var result = await signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
                    if (result.Succeeded) { return RedirectToAction("Index", "Home"); }

					
                    }
					ModelState.AddModelError(string.Empty, "Password is Invaild");


				}


				ModelState.AddModelError(string.Empty, "Email is Invaild");

			}


			return View(model);
		}

        public  async Task<IActionResult> SignOut()
        {

            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }




	}
}
