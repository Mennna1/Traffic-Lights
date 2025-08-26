using Charity.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charity.BL.Interfaces
{
    public interface IRecipiantRepo
    {
        IEnumerable<Recipitants> GetAll();
        Recipitants Get(int id);
        int Add(Recipitants recipitants);
        int Delete(Recipitants recipitants);
        int Update(Recipitants recipitants);
    }
}
