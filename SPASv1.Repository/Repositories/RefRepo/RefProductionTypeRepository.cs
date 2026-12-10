using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefProductionTypeRepository
    {
        public RefProductionTypeRepository()
        {
        }

        public IList<RefProductionType> getRefProductionType()
        {
            using (DBContext db = new DBContext())
            {
                return db.RefProductionType.Where(a => a.Active == true).OrderBy(a => a.ProdDesc).ToList();
            }
        }
    }
}
