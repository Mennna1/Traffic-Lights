using Charity.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charity.DAL.Contexts
{
    public class CharityDbcontext:IdentityDbContext<Application>
    {
    //    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    {
    //        optionsBuilder.UseSqlServer("Server=.;database=Charity;trusted_connection=true");
    
    //    }
        public CharityDbcontext(DbContextOptions<CharityDbcontext> options) : base(options)
        {

        }

        public DbSet<Doners> doners { get; set; }
        public DbSet<Recipitants> recipitants { get; set; }
         

    }
}
