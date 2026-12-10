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
    public class RefIncomeStatementDtlRepository
    {
        #region Private Member Variables

        StringBuilder sb;

        #endregion 

        public IList<RefIncomeStatementDtl> GetISDtlByISHdrIdx(int idx)
        {
            sb = new StringBuilder();
            sb.Append("select * from RefIncomeStatementDtl");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefIncomeStatementDtl>(sb.ToString()).ToList();
            }
        }

        public List<int> GetDistinctGroupCodeByIdx(int Idx)
        {
            sb = new StringBuilder();
            sb.Append("select distinct GroupCode from RefIncomeStatementDtl where idx='" + Idx + "'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<int>(sb.ToString()).ToList();
            }
        }
    }
}
