using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charity.DAL.Models
{
    public class Doners
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage ="Name must be filled")]
        [MaxLength(50)]
        public string Name { get; set; }
        
        public bool Trusted { get; set; }
        
        [Required(ErrorMessage = "Gender must be filled")]
        public string Gender { get; set; }
        [Required]
        public DateTime DataOfBirth { get; set; }
        [Required(ErrorMessage = "Email must be filled")]
        public string Email { get; set; }
        [ForeignKey("recipitants")]
        public int? reciptantId {  get; set; }
        public Recipitants recipitants { get; set; }




    }
}
