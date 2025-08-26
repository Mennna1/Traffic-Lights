using Charity.DAL.Models;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Charity.BL.Interfaces
{
    public interface IDonerRepo
    {
        IEnumerable<Doners> GetAll();
        Doners Get(int id);
        int Add(Doners doner);
        int Delete(Doners doner);
        int Update(Doners doner);



    }
}
