using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charity.DAL.Models
{
	public class Application:IdentityUser
	{
		
		public string FName { get; set; }
		

		public string LName { get; set; }


		public bool IsAgree { get; set; }
	}
}
