using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class refLifeplanDirectoryRepository
    {
        private DBContext _compContext;

        public string readBranchContact(string BranchCode)
        {
            using (_compContext = new DBContext())
            {
                var qry = _compContext.Database.SqlQuery<string>("select top 1 BM_Cp1andCp2 from refLifeplanDirectory where Branchcode='" + BranchCode +"'").FirstOrDefault();
                return qry;
            }
        }

    }
}
