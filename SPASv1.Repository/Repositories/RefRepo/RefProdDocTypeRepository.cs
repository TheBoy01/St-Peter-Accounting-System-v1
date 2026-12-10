using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefProdDocTypeRepository
    {
        public RefProdDocTypeRepository()
        {
        }

        public IList<RefProdDocType> getRefProdDocType()
        {
            using (DBContext db = new DBContext())
            {
                return db.RefProdDocType.Where(a => a.Active == true).ToList();
            }
        }
    }
}
