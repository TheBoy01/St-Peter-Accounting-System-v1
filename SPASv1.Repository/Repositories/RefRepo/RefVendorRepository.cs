using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;

namespace SPASv1.Repository.Repositories
{
    public class RefVendorRepository
    {
        StringBuilder sb;

        private DBContext _compContext;

        public IList<RefVendorType> readRefVendorType()
        {
            using (_compContext = new DBContext())
            {
                var qry = _compContext.Database.SqlQuery<RefVendorType>("select * from RefVendorType").ToList();
                return qry;
            }
        }



        public IList<qryVendorLookUp> LookUpVendor(string VendorID)
        {
              sb = new StringBuilder();
              sb.Append("select ");
              sb.Append("VendorID,DisplayName as [FullName],VendorType,CompanyName ");
              sb.Append(" from ");
              sb.Append(" TblVendor where VendorId Like '%" + VendorID + "%' and active=1 Order by VendorID");   
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryVendorLookUp>(sb.ToString()).ToList();
            }
        }


    }
}
