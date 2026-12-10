using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefCMDMSettlementRepository : IRepository<RefCMDMSettlement>
    {
        public RefCMDMSettlementRepository()
        {

        }

        public void Create(RefCMDMSettlement entity)
        {
            throw new NotImplementedException();
        }

        public RefCMDMSettlement Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefCMDMSettlement entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<RefCMDMSettlement> getSettlementOptions()
        {
            StringBuilder _sb = new StringBuilder();
            _sb.Append("SELECT * FROM [RefCMDMSettlement]");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<RefCMDMSettlement>(_sb.ToString()).ToList();
            }
        }
    }
}
