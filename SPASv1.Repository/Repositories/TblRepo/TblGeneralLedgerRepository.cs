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
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repository
{
    public class TblGeneralLedgerRepository : IRepository<TblGeneralLedger>
    {

        #region Private Member Variables

        private AbstractRepository<TblGeneralLedger> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public TblGeneralLedgerRepository()
        {
            _AbstractRepository = new AbstractRepository<TblGeneralLedger>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(TblGeneralLedger entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(TblGeneralLedger entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        //public void Delete(object PrimaryKey, object PrimaryKey2)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2);
        //}

        //public void Delete(object PrimaryKey, object PrimaryKey2, object PrimaryKey3)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2, PrimaryKey3);
        //}

        #endregion

        #region Public Functions

        public TblGeneralLedger Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<TblGeneralLedger> GeneralLedgerList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from TblGeneralLedger");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblGeneralLedger>(sb.ToString()).ToList();
            }
        }

        public string GenerateLedgerNo()
        {
            string YearMonth = "GL" + DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(JournalNo,6) as NewJournalNo from TblGeneralLedger where left(JournalNo,7)= '" + YearMonth + "' order by NewJournalNo desc;");
            string latestLedgerNo = string.Empty;

            using (var _context = new DBContext())
            {
                latestLedgerNo = _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestLedgerNo != null) //meron data
            {
                int NewLedgerNo = int.Parse(latestLedgerNo) + 1;
                return YearMonth + "-" + NewLedgerNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        #endregion

        public void VoidPosted(String ReferenceNo, String Type, String EmpCode)
        {
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand("sp_VoidPostedEntries '" + ReferenceNo + "', '" + Type + "', '" + EmpCode + "'");
            }
        }

        public void PostEntry(String ReferenceNo, String EntryType, String EmpCode)
        {
             bool _Created = false;

             while (!_Created)
             {
                 try
                 {
                     using (var _context = new DBContext())
                     {
                         var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                         objectContext.CommandTimeout = 0;

                         _context.Database.ExecuteSqlCommand("sp_PostEntries '" + ReferenceNo + "', '" + EntryType + "', '" + EmpCode + "'");
                     }
                     _Created = true;
                 }
                 catch (Exception ex)
                 {
                     if (ex.Message.Contains("Violation of PRIMARY KEY"))
                     {
                         continue;
                     }
                     throw ex;
                 }
             }
        }

        public void PostCollection(string RefNo, string EmpCode)
        {
            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;

                _context.Database.ExecuteSqlCommand("sp_PostCollection '" + EmpCode + "','" + RefNo + "'");
            }
        }

        public void PostInvoice(string InvoiceNo, string EmpCode)
        {
            bool _Created = false;

            while (!_Created)
            {
                try
                {
                    sb = new StringBuilder();
                    sb.Append("exec sp_CreateInvoiceGL '" + InvoiceNo + "','" + EmpCode + "'");
                    using (var _context = new DBContext())
                    {
                        var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                        objectContext.CommandTimeout = 0;
                        _context.Database.ExecuteSqlCommand(sb.ToString());
                    }
                    _Created = true;
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("Violation of PRIMARY KEY") || ex.InnerException.Message.Contains("Violation of PRIMARY KEY"))
                    {
                        continue;
                    }
                     
                    throw new Exception("APV Posting Error: " + ex.ToString());
                }
            }
        }

        public void PostPayment(string SelectedPaymentNo, string User)
        {
            bool _Created = false;

            while (!_Created)
            {
                try
                {
                    sb = new StringBuilder();
                    sb.Append("exec sp_CreatePaymentGL '" + SelectedPaymentNo + "','" + User + "'");
                    using (var _context = new DBContext())
                    {
                        var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                        objectContext.CommandTimeout = 0;
                        _context.Database.ExecuteSqlCommand(sb.ToString());
                    }
                    _Created = true;
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("Violation of PRIMARY KEY"))
                    {
                        continue;
                    }
                    throw ex;
                }
            } 
        }

        public IList<qryTrialBalance> GetTrialBalance(DateTime Start, DateTime End)
        {
            sb = new StringBuilder();
            sb.Append("sp_getTrialBalance '" + Start + "', '" + End + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryTrialBalance>(sb.ToString()).ToList();
            }
        }

        //public DataTable GetGLReportTable(DateTime Start, DateTime End, IList<String> SourceType, IList<String> Columns, IList<String> COA)
        //{
        //    sb = new StringBuilder();
        //    sb.Append("SELECT ");

        //    foreach (String _col in Columns)
        //    {
        //        sb.Append(_col + ", ");
        //    }

        //    sb.Append("FROM vw_GL WHERE CAST(JournalDate as DATE) >= '" + Start + "' and CAST(JournalDate as DATE) <= '" + End + "' ");

        //    if (SourceType.Count > 0)
        //    {
        //        sb.Append("AND SourceType IN  (");

        //        foreach (string _type in SourceType)
        //        {
        //            sb.Append("'" + _type + "',");
        //        }

        //        sb.Remove(sb.Length - 1, 1);
        //        sb.Append(")");
        //    }

        //    if (COA.Count > 0)
        //    {
        //        sb.Append(" AND AccountCode IN (");

        //        foreach (string _acc in COA)
        //        {
        //            sb.Append("'" + _acc + "',");
        //        }

        //        sb.Remove(sb.Length - 1, 1);
        //        sb.Append(")");
        //    }

        //    using (DBContext db = new DBContext())
        //    {
        //        return db.Database.SqlQuery<DataTable>(sb.ToString());
        //    }
        //}

        public void UpdateGLAccountDesc()
        {
            sb = new StringBuilder();
            sb.Append("UPDATE A SET A.AccountName = B.AccountDesc ");
            sb.Append("FROM TblGeneralLedger A ");
            sb.Append("LEFT JOIN TblChartOfAccounts B ON A.AccountCode = B.AccountCode ");
            sb.Append("WHERE A.AccountName <> B.AccountDesc");

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<qryGeneralLedger> GetGeneralLedger(DateTime Start, DateTime End)
        {
            sb = new StringBuilder();
            //sb.Append("SELECT JournalDate AS 'Date', SourceDoc AS 'Reference', Remarks AS 'Description', AccountCode, AccountName AS 'AccountTitle', Debit, Credit ");
            //sb.Append("FROM TblGeneralLedger WHERE CAST(JournalDate as DATE) >= '" + Start + "' and CAST(JournalDate as DATE) <= '" + End + "' ");
            sb.Append("exec sp_rptGeneralLedger '" + Start + "', '" + End + "' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryGeneralLedger>(sb.ToString()).ToList();
            }
        }

        public IList<qryGeneralLedger> GetGeneralJournal(DateTime Start, DateTime End)
        {
            sb = new StringBuilder();
            //sb.Append("SELECT JournalDate AS 'Date', SourceDoc AS 'Reference', Remarks AS 'Description', AccountCode, AccountName AS 'AccountTitle', Debit, Credit ");
            //sb.Append("FROM TblGeneralLedger WHERE CAST(JournalDate as DATE) >= '" + Start + "' and CAST(JournalDate as DATE) <= '" + End + "' AND SourceType = 'JV'");
            sb.Append("exec sp_rptGeneralJournal '" + Start + "', '" + End + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryGeneralLedger>(sb.ToString()).ToList();
            }
        }

        public IList<qryGeneralLedger> GetCashReceiptsJournal(DateTime Start, DateTime End)
        {
            sb = new StringBuilder();
            //sb.Append("SELECT JournalDate AS 'Date', SourceDoc AS 'Reference', Remarks AS 'Description', AccountCode, AccountName AS 'AccountTitle', Debit, Credit ");
            //sb.Append("FROM TblGeneralLedger WHERE CAST(JournalDate as DATE) >= '" + Start + "' and CAST(JournalDate as DATE) <= '" + End + "' AND SourceType = 'COL'");
            sb.Append("exec sp_rptCRJ '" + Start + "', '" + End + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryGeneralLedger>(sb.ToString()).ToList();
            }
        }

        public IList<qryGLReport> GetGLReport(DateTime Start, DateTime End, IList<String> SourceType, IList<String> COA, int viewType, IList<String> Territory, IList<String> Division, IList<String> Department)
        {
            sb = new StringBuilder();

            sb.Append("SELECT JournalNo, JournalDate, SourceType, SourceDoc, ReferenceNo, Remarks, TerritoryCode, DivisionCode, DepartmentCode, AccountCode, AccountName, Amount, Vendor, Note, Status ");
            sb.Append("FROM vw_GLReport ");
            sb.Append("WHERE JournalDate BETWEEN '" + Start.ToString("yyyy-MM-dd") + "' AND '" + End.ToString("yyyy-MM-dd") + "'");

            if (SourceType.Count > 0)
            {
                sb.Append(" AND SourceType IN (");
                sb.Append(String.Join(", ", SourceType.Select(a => "'" + a + "'")));
                sb.Append(")");
            }

            if (COA.Count > 0)
            {
                sb.Append(" AND AccountCode IN (");
                sb.Append(String.Join(", ", COA.Select(a => "'" + a + "'")));
                sb.Append(")");
            }

            if (Territory.Count > 0)
            {
                sb.Append(" AND TerritoryCode IN (");
                sb.Append(String.Join(", ", Territory.Select(a => "'" + a + "'")));
                sb.Append(")");
            }

            if (Division.Count > 0)
            {
                sb.Append(" AND DivisionCode IN (");
                sb.Append(String.Join(", ", Division.Select(a => "'" + a + "'")));
                sb.Append(")");
            }

            if (Department.Count > 0)
            {
                sb.Append(" AND DepartmentCode IN (");
                sb.Append(String.Join(", ", Department.Select(a => "'" + a + "'")));
                sb.Append(")");
            }

            //switch (viewType)
            //{
            //    case 0: break;

            //    case 1: sb.Append("WHERE A.Status = 'VOID'"); break;

            //    case 2: sb.Append("WHERE CONVERT(varchar, A.Note) <> ''"); break;
            //}
            
            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryGLReport>(sb.ToString()).ToList();
            }
        }

        public void VoidSelectedAPV(string APVNo)
        {
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand("sp_VoidAPVByAPVNo '" + APVNo + "'");
            }
        }

        public void VoidInvoiceByInvoiceNo(string InvoiceNo, string EmpCode)
        {
            sb = new StringBuilder();
            //sb.Append("exec sp_VoidInvoiceByAPVNo '" + InvoiceNo + "','" + LedgerNo + "','" + EmpCode + "','" + InvoiceDtlNo + "'");
            sb.Append("exec sp_VoidPostedEntries '" + InvoiceNo + "','INV','" + EmpCode + "'");
            //sb.Append("update TblInvoiceHdr set Status='VOID',EditUser='" + EmpCode + "',EditDate=GETDATE() where In\voiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void VoidPaymentByPaymentNo(string SelectedPaymentNo, string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_VoidPostedEntries '"  + SelectedPaymentNo + "','PMT','" + EmpCode + "'");
            //sb.Append("update TblInvoiceHdr set Status='VOID',EditUser='" + EmpCode + "',EditDate=GETDATE() where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }


        public void UpdateAsVOID(string SourceDoc, string SourceType)
        {
            sb = new StringBuilder();
            sb.Append("Update TblGeneralLedger set IsVoid=1 where SourceDoc='" + SourceDoc + "' and SourceType='"+SourceType+"'");
            //sb.Append("update TblInvoiceHdr set Status='VOID',EditUser='" + EmpCode + "',EditDate=GETDATE() where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public List<int> getDistinctGLTrxYear()
        {
            sb = new StringBuilder();
            sb.Append("select distinct YEAR(JournalDate) from TblGeneralLedger");
            //sb.Append("update TblInvoiceHdr set Status='VOID',EditUser='" + EmpCode + "',EditDate=GETDATE() where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<int>(sb.ToString()).ToList();
            }
        }

        public void GetTrialBalance_QueryOnly (DateTime Start, DateTime End)
        {
            sb = new StringBuilder();
            sb.Append("sp_getTrialBalance '" + Start + "', '" + End + "'");

            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }
         
        public string CheckLedgerNo(string JournalNo)
        {
            sb = new StringBuilder();
            sb.Append("select JournalNo from TblGeneralLedger where JournalNo='" + JournalNo + "'");
            //sb.Append("update TblInvoiceHdr set Status='VOID',EditUser='" + EmpCode + "',EditDate=GETDATE() where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void DeleteGlByPaymentNumber(string SelectedPaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Delete from TblGeneralLedger where sourcedoc= '" + SelectedPaymentNo + "' and SourceType='PMT' ");

            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void RunTBSP(DateTime StartDate, DateTime EndDate, string BranchAcctCode)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_getTrialBalance_ISBranch '" + StartDate + "','" + EndDate + "','" + BranchAcctCode + "'");

            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
         }

        public IList<qryCommercialLoans> getCommercialLoans(DateTime StartDate, DateTime EndDate)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GenerateCommercialLoans '" + StartDate + "','" + EndDate + "'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryCommercialLoans>(sb.ToString()).ToList();
            }
        }

        public int CheckVoidedEntryByPyNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("select count(SourceDoc) from TblGeneralLedger where isVoid=1 and SourceType='PMT' and SourceDoc='" + PaymentNumber +"'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}

