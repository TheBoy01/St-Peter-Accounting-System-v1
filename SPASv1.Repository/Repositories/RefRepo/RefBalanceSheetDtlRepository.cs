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
   public  class RefBalanceSheetDtlRepository
    {

       #region Private Member Variables

       StringBuilder sb;

       #endregion



       public IList<RefBalanceSheetDtl> GetBSDtlByBSHdr(int BSHdr_Idx)
       {
           sb = new StringBuilder();
           sb.Append("select * from RefBalanceSheetDtl where Idx='"+BSHdr_Idx+"'");

           using (var _context = new DBContext())
           {
               return _context.Database.SqlQuery<RefBalanceSheetDtl>(sb.ToString()).ToList();
           }
       }
     
       public List<int> GetDistinctGroupCodeByIdx(int Idx)
       {
           sb = new StringBuilder();
           sb.Append("select distinct GroupCode from RefBalanceSheetDtl where idx='"+Idx+"' and IsFP_HiddenDeduction=0 ");

           using (var _context = new DBContext())
           {
               return _context.Database.SqlQuery<int>(sb.ToString()).ToList();
           }
       }

       public List<string> GetFPHiddentDeductionByIdx(int Idx)
       {
           sb = new StringBuilder();
           sb.Append("select AccountCode from RefBalanceSheetDtl where idx='" + Idx + "' and IsFP_HiddenDeduction=1 ");

           using (var _context = new DBContext())
           {
               return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
           }
       }
    }
}
