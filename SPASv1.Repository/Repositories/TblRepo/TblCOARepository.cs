using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repository;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Utility;
using System.Data;

namespace SPASv1.Repository.Repositories
{
    public class TblCOARepository : IRepository<TblChartOfAccounts>
    {
        private AbstractRepository<TblChartOfAccounts> _AbstractRepository;
        private DBContext _compContext;
        StringBuilder sb;
        private MSExcelDBManager _Connection;

        public TblCOARepository()
        {
            _AbstractRepository = new AbstractRepository<TblChartOfAccounts>();
        }


        public IList<qryCOALookUp> GetCOAList()
        {
            sb = new StringBuilder();
            sb.Append("SELECT * FROM TblChartOfAccounts");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryCOALookUp>(sb.ToString()).ToList();
            }
        }



        public Boolean CanDeleteCOA(String AccountCode)
        {
            sb = new StringBuilder();
            sb.Append("SELECT  dbo.[canDeleteCOA]('" + AccountCode + "')");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<Boolean>(sb.ToString()).FirstOrDefault();
            }
        }


        public IList<vwChartOfAccount> getActiveChartOfAccount()
        {
            sb = new StringBuilder();
            sb.Append("SELECT * FROM vw_ChartOfAccount ORDER BY AccountCode");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<vwChartOfAccount>(sb.ToString()).ToList();
            }
        }

       public IList<qryCOALookUp> SearchMainCOA(qryCoa qryCoa)
       {
           sb = new StringBuilder();

           sb.Append("select * from TblChartOfAccounts where AccountCode like '" + qryCoa.COACode + "%' and AccountDesc like '" + qryCoa.COADesc + "%' and StartDate <=  '"+ qryCoa.StartDate +"' and EndDate >= '"+qryCoa.EndDate+"'");

           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<qryCOALookUp>(sb.ToString()).ToList();
           }
       }

       public IList<TblChartOfAccounts> GetChartOfAccounts()
       {
           using (DBContext db = new DBContext())
           {
               return db.TblChartOfAccounts.ToList();
           }
       }

       public DataTable DataFromExcel(String SourceFile)
       {
           _Connection = new MSExcelDBManager(SourceFile);
           sb = new StringBuilder();
           sb.Append("SELECT * FROM [COA$]");

           return _Connection.FetchData(sb);
       }

       public void Create(TblChartOfAccounts entity)
       {
           _AbstractRepository.Insert(entity);
       }

       public TblChartOfAccounts Read(object PrimaryKey)
       {
           return _AbstractRepository.GetByID(PrimaryKey);
       }

       public void Update(TblChartOfAccounts entityNewVal)
       {
           _AbstractRepository.Update(entityNewVal);

           using (DBContext db = new DBContext())
           {
               db.Database.ExecuteSqlCommand("EXEC sp_UpdateCOA '" + entityNewVal.AccountCode + "'");
           }
       }

       public void Delete(object PrimaryKey)
       {
           _AbstractRepository.Delete(PrimaryKey);
       }

       public string GetAccountDescByAccCode(string AccountCode)
       {
           sb = new StringBuilder();

           sb.Append("select AccountDesc from TblChartOfAccounts where AccountCode ='" + AccountCode + "' and StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and EndDate >= CAST(CURRENT_TIMESTAMP AS DATE)");

           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
           }
       }

       public string GetAcctCodeUsingSPByReqType(int ClassID)
       {
           sb = new StringBuilder();
           sb.Append("select a.AccountCode from TblChartOfAccounts a INNER JOIN RefAccountMap b on a.Type = 'EXPENSE' and a.AccountCode = b.AccountCode where b.RequestType='" + ClassID + "' and a.StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and a.EndDate >= CAST(CURRENT_TIMESTAMP AS DATE)");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
           }
       }

       public string GetTaxAcctCode(int ClassID)
       {
           sb = new StringBuilder();
           sb.Append("select a.AccountCode from TblChartOfAccounts a INNER JOIN RefAccountMap b ON a.AccountCode = b.AccountCode where b.RequestType = '" + ClassID + "' and a.NormalBalance='CREDIT' and  a.AccountDesc Like '%TAX%' and a.StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and a.EndDate >= CAST(CURRENT_TIMESTAMP AS DATE)");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
           }
       }

       public string GetDisbursementAccountCode(int ClassID)
       {
           sb = new StringBuilder();
           sb.Append("select a.AccountCode from TblChartOfAccounts a INNER JOIN RefAccountMap b ON a.AccountCode=b.AccountCode where b.RequestType='" + ClassID + "' and AccountDesc Like '%Accounts Payable%' and a.StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and a.EndDate >= CAST(CURRENT_TIMESTAMP AS DATE)");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
           }
       }

       public IList<qryPayablesAccounts> GetPayablesAccounts()
       {
           sb = new StringBuilder();
           sb.Append("select AccountCode,AccountDesc from TblChartOfAccounts where AccountDesc Like '%Accounts Payable%' and StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and EndDate >= CAST(CURRENT_TIMESTAMP AS DATE)");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<qryPayablesAccounts>(sb.ToString()).ToList();
           }
       }
         
       public IList<TblChartOfAccounts> ReadChartOfAccounts()
       {
           sb = new StringBuilder();
           sb.Append("select * from TblChartOfAccounts where StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and EndDate >= CAST(CURRENT_TIMESTAMP AS DATE) ");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<TblChartOfAccounts>(sb.ToString()).ToList();
           }
       } 

        public IList<TblChartOfAccounts> ReadChartOfAccountsAPV()
       {
           sb = new StringBuilder();
           sb.Append("select * from TblChartOfAccounts where StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and EndDate >= CAST(CURRENT_TIMESTAMP AS DATE) and AccountCode != '5511100'");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<TblChartOfAccounts>(sb.ToString()).ToList();
           }
       } 

       public IList<qryGetInvoiceRefCOA> GetInvoiceRefCOADepartments()
       {
           sb = new StringBuilder();
           sb.Append("exec sp_GetInvoiceRefCOADept");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<qryGetInvoiceRefCOA>(sb.ToString()).ToList();
           }
       }

       public string CheckAccountCode(string AccountCode)
       {
           StringBuilder sb = new StringBuilder();
           //sb.Append("exec sp_CheckExcelFileDetails '" + qryExcelFileContent.AccountCode + "','" + qryExcelFileContent.AccountDesc + "'");
           sb.Append("Select AccountCode from TblChartofAccounts where AccountCode='" + AccountCode + "'");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
           }
       }

       public string GetAccountCodeTypeByAccountCode(string AccountCode)
       {
           StringBuilder sb = new StringBuilder();
           sb.Append("Select Type from TblChartOfAccounts where AccountCode='"+AccountCode+"'");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
           }
       }

       public string CheckAccountCodeByDescAndAcctCode(string AcctCode, string AcctDesc)
       {
           StringBuilder sb = new StringBuilder();
           sb.Append("Select AccountCode from TblChartOfAccounts where AccountCode='" + AcctCode + "' and AccountDesc='" + AcctDesc + "'");
           using (_compContext = new DBContext())
           {
               return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
           }
       }

    }
}
