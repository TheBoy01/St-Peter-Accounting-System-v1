using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefCMDMAdvancesTypeRepository : IRepository<RefCMDMAdvancesType>
    {
        public RefCMDMAdvancesTypeRepository()
        {
        }

        public IList<RefCMDMAdvancesType> getAdvancesType()
        {
            StringBuilder _sb = new StringBuilder();
            _sb.Append("SELECT * FROM [RefCMDMAdvancesType]");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<RefCMDMAdvancesType>(_sb.ToString()).ToList();
            }
        }

        public void Create(RefCMDMAdvancesType entity)
        {
            throw new NotImplementedException();
        }

        public RefCMDMAdvancesType Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefCMDMAdvancesType entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
