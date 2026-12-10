using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefIncomeStatementHdrRepository
    {

        #region Private Member Variables

        StringBuilder sb;

        #endregion

        public IList<RefIncomeStatementHdr> GeIBSHdr_List()
        {
            sb = new StringBuilder();
            sb.Append("select * from RefIncomeStatementHdr");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefIncomeStatementHdr>(sb.ToString()).ToList();
            }
        }
    }
}
