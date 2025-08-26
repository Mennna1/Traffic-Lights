using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charity.DAL.Models
{
    public class Recipitants
    {

        [DisplayName("ID")]
        public int Id { get; set; }
        
        [DisplayName("Name")]
        [Required(ErrorMessage = "Name must be filled")]
        [MinLength(8, ErrorMessage = "Name mustn't be less than 8 characters.")]
        [MaxLength(50, ErrorMessage = "Name mustn't exceed 50 characters.")]
        public string Name { get; set; }


        [Required(ErrorMessage = "Email must be filled")]
        public string Email { get; set; }


        [RegularExpression("^01\\d{9}$", ErrorMessage = "Invalid phone number")]
        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Gender { get; set; }
        public DateTime DataOfBirth { get; set; }

      
        public ICollection<Doners> doners=new HashSet<Doners>();

    }
}
