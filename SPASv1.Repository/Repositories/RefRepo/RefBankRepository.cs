using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories
{
   public class RefBankRepository
    {
        private DBContext _compContext;
        private SPASDbContext _DatabaseContext;
        StringBuilder sb;

       public IList<RefBank> readRefBankList()
       {
           sb = new StringBuilder();
           sb.Append("select * from RefBank");
           //sb.Append("update TblInvoiceHdr set Status='VOID',EditUser='" + EmpCode + "',EditDate=GETDATE() where InvoiceNo='" + InvoiceNo + "'");
           using (var _context = new DBContext())
           {
               return _context.Database.SqlQuery<RefBank>(sb.ToString()).ToList();
           } 
       }

       public IList<RefBankAcctType> readRefBankAcctType()
       {
           using (_compContext = new DBContext())
           {
               var qry = _compContext.Database.SqlQuery<RefBankAcctType>("select * from RefBankAcctType").ToList();
               return qry;
           }
       }

       public RefBank ReadBankName(qryBankinfo qryBankAccount_Grid)
       {
           try
           {
               using (_compContext = new DBContext())
               {
                   return _compContext.Database.SqlQuery<RefBank>("Select * from RefBank where BankName='" + qryBankAccount_Grid.BankName + "'").FirstOrDefault();
                    
               }
           }
           catch (Exception e)
           {
               return null;
           }
       } 

       public string GetBankDescByBankCode(string BankCode)
       {
           sb = new StringBuilder();
           sb.Append("select BankName from RefBank where BankCode='" + BankCode +"'");
           using (var _context = new DBContext())
           {
               return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
           }
       } 

       public List<RefBank> GetBankList()
       {
           sb = new StringBuilder();
           sb.Append("select * from RefBank");
           using (var _context = new DBContext())
           {
               return _context.Database.SqlQuery<RefBank>(sb.ToString()).ToList();
           }
       }
    }
}
