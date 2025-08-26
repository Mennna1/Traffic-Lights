using Charity.BL.Interfaces;
using Charity.DAL.Contexts;
using Charity.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charity.BL.Repos
{
    public class ReciptantsRepo : IRecipiantRepo
    {
        readonly CharityDbcontext dbcontext;
        public ReciptantsRepo(CharityDbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public int Add(Recipitants recipitants)
        {
            dbcontext.Add(recipitants);
            return dbcontext.SaveChanges();
        }

        public int Delete(Recipitants recipitants)
        {
            dbcontext.Remove(recipitants);
            return dbcontext.SaveChanges();
        }

        public Recipitants Get(int id)
        {
            return dbcontext.Find<Recipitants>(id);
        }

        public IEnumerable<Recipitants> GetAll()
        {
            return dbcontext.recipitants.ToList();
        }

        public int Update(Recipitants recipitants)
        {
            dbcontext.Update(recipitants);
            return dbcontext.SaveChanges();
        }
    }
}
