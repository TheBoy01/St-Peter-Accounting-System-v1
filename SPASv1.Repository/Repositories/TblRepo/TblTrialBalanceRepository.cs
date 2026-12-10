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

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblTrialBalanceRepository
    {

        #region Private Member Variables
         
        StringBuilder sb;

        #endregion

        public IList<TblTrialBalance> GetTB()
        {
            sb = new StringBuilder();
            sb.Append("select * from TblTrialBalance order by AccountCode");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblTrialBalance>(sb.ToString()).ToList();
            }
        }
    }
}
