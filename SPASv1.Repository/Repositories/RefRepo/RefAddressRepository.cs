using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;

namespace SPASv1.Repository.Repositories
{
    public class RefAddressRepository
    {
        private DBContext _compContext;

        public IList<RefAddressType> readRefAddressType()
        {
            using (_compContext = new DBContext())
            {
                var qry = _compContext.Database.SqlQuery<RefAddressType>("select * from RefAddressType").ToList();
                return qry;
            }
        }
    }
}
