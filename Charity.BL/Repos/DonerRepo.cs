using Charity.BL.Interfaces;
using Charity.DAL.Contexts;
using Charity.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charity.BL.Repos
{
    public class DonerRepo : IDonerRepo
    {
        CharityDbcontext dbContext;
        public DonerRepo(CharityDbcontext dbContext)
        {
            this.dbContext = dbContext;
        }
        public int Add(Doners doner)
        {
            dbContext.Add(doner);
            return dbContext.SaveChanges();
        }

        public int Delete(Doners doner)
        {
            dbContext.Remove(doner);
            return dbContext.SaveChanges();
        }

        public Doners Get(int id)
        {
            return dbContext.Find<Doners>(id);
        }

        public IEnumerable<Doners> GetAll()
        {
            var rec= dbContext.doners.Include(d => d.recipitants).ToList();
            return rec;
        }

        public int Update(Doners doner)
        {
            dbContext.Update(doner);
            return dbContext.SaveChanges();
        }

    }
}
