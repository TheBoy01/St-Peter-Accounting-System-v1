using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefPaymentRequestPurposeRepository : IRepository<RefPaymentRequestPurpose>
    {
        private StringBuilder sb;

        public void Create(RefPaymentRequestPurpose entity)
        {
            throw new NotImplementedException();
        }

        public RefPaymentRequestPurpose Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefPaymentRequestPurpose entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<RefPaymentRequestPurpose> readRefPurpose()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefPaymentRequestPurpose");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefPaymentRequestPurpose>(sb.ToString()).ToList();
            }
        }
    }
}
