using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;
using System.Data;
using SPASv1.Repository.Utility;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblEntryRepository : IRepository<TblEntry>
    {
        private StringBuilder _sb;
        private MSExcelDBManager _Connection;
        private AbstractRepository<TblEntry> _AbstractRepository;

        public TblEntryRepository()
        {
            _AbstractRepository = new AbstractRepository<TblEntry>();
        }

        private String GenerateDetailID(String Reference)
        {
            String EntryReference = Reference + "-";
            String LatestEntry = String.Empty;

            _sb = new StringBuilder();
            _sb.Append("SELECT TOP 1 RIGHT(EntryID, 6) AS 'NewEntryID' FROM [TblEntry] WHERE LEFT(EntryID, '" + EntryReference.Length + "') = '" + EntryReference + "' ORDER BY EntryID DESC");

            using (DBContext db = new DBContext())
            {
                LatestEntry = db.Database.SqlQuery<String>(_sb.ToString()).FirstOrDefault();
            }

            switch (LatestEntry)
            {
                case null: return EntryReference + "000001";

                default: return EntryReference + (int.Parse(LatestEntry) + 1).ToString().PadLeft(6, '0');
            }
        }

        public IList<TblEntry> GetEntry(String Reference)
        {
            //_sb = new StringBuilder();
            //_sb.Append("SELECT A.Reference, A.EntryID, A.AccountCode, A.AccountDesc, BranchCode = B.DeptCode, A.RegionCode, A.TerritoryCode, ");
            //_sb.Append("A.Debit, A.Credit, A.Note, A.AuditUser, A.AuditDate, A.EditUser, A.EditDate FROM TblEntry AS A ");
            //_sb.Append("LEFT JOIN TblChartOfAccountsDepartment AS B ON A.BranchCode = B.AccountCode ");
            //_sb.Append("WHERE A.Reference = '" + Reference + "'");

            using (DBContext db = new DBContext())
            {
                //return db.Database.SqlQuery<TblEntry>(_sb.ToString()).ToList();
                return db.TblEntry.Where(a => a.Reference == Reference).ToList();
            }
        }

        public DataTable DataFromExcel(String SourceFile)
        {
            //var missing = System.Reflection.Missing.Value;

            //xlApp = new Excel.Application();
            //xlWorkBook = xlApp.Workbooks.Open(SourceFile, false, true, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
            //xlWorkSheet = (Excel.Worksheet)xlApp.ActiveWorkbook.Sheets[1];

            //_Connection = new MSExcelDBManager(SourceFile);
            //sb = new StringBuilder();
            //sb.Append("SELECT * FROM [" + xlWorkSheet.Name + "$]");

            //xlWorkBook.Close(false, missing, missing);
            //xlApp.Quit();

            //Marshal.ReleaseComObject(xlWorkSheet);
            //Marshal.ReleaseComObject(xlWorkBook);
            //Marshal.ReleaseComObject(xlApp);

            _Connection = new MSExcelDBManager(SourceFile);
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM [Sheet1$]");

            return _Connection.FetchData(_sb);
        }

        public IList<qryUploadCMDM> UploadCMDMTemplate(String Filename)
        {
            _Connection = new MSExcelDBManager(Filename);
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM [Header$] WHERE [Type] <> ''");

            return _Connection.FetchData(_sb).AsEnumerable().Select(a => new qryUploadCMDM()
            {
                CMDMType = a["Type"].ToString(),
                TransactionDate = Convert.ToDateTime(a["Transaction Date"].ToString()).Date,
                ReferenceNo = a["Reference No"].ToString(),
                Remarks = a["Remarks"].ToString(),
                CustomerId = a["EmpCode"].ToString(),
                AdvancesType = a["Advances Type"].ToString(),
                Settlement = a["Settlement Option"].ToString(),
                Amount = !String.IsNullOrWhiteSpace(a["Amount"].ToString()) ? Convert.ToDecimal(a["Amount"].ToString()) : 0,
                HandlingFee = !String.IsNullOrWhiteSpace(a["Handling Fee"].ToString()) ? Convert.ToDecimal(a["Handling Fee"].ToString()) : 0,
                EntryCode = a["Entry Code"].ToString(),
            }).ToList();
        }

        public IList<qryUploadCMDMEntry> UploadCMDMEntry(String Filename)
        {
            _Connection = new MSExcelDBManager(Filename);
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM [Entry$] WHERE [Reference No] <> ''");

            return _Connection.FetchData(_sb).AsEnumerable().Select(a => new qryUploadCMDMEntry()
                {
                    ReferenceNo = a["Reference No"].ToString(),
                    AccountCode = a["Account Code"].ToString(),
                    Debit = a["DC marker"].ToString().ToUpper() == "D" ? !String.IsNullOrWhiteSpace(a["Amount"].ToString()) ? Convert.ToDecimal(a["Amount"].ToString()) : 0 : 0,
                    Credit = a["DC marker"].ToString().ToUpper() == "C" ? !String.IsNullOrWhiteSpace(a["Amount"].ToString()) ? Convert.ToDecimal(a["Amount"].ToString()) : 0 : 0
                }).ToList();
        }

        public void InsertDefaultEntry(TblCMDM entity)
        {
            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand("sp_DefaultEntry '" + entity.CMDMType + "', '" + entity.CMDMNo + "', '" + entity.BranchCode + "', " + entity.Amount + ", " + entity.HandlingFee + ", '" + entity.AuditUser + "'");
            }
        }

        public IList<TblEntry> ImportEntry(String SourceFile)
        {
            return this.DataFromExcel(SourceFile).AsEnumerable().Select(a => new TblEntry()
            {
                AccountCode =a["AccountCode"].ToString(),
                BranchCode = a["BranchCode"].ToString(),
                Debit = a["DCmarker"].ToString().ToUpper() == "D" ? !String.IsNullOrWhiteSpace(a["Amount"].ToString()) ? Convert.ToDecimal(a["Amount"].ToString()) : 0 : 0,
                Credit = a["DCmarker"].ToString().ToUpper() == "C" ? !String.IsNullOrWhiteSpace(a["Amount"].ToString()) ? Convert.ToDecimal(a["Amount"].ToString()) : 0 : 0,
                Note = a["Note"].ToString()
            }).ToList();
        }

        public IList<qryPostedEntry> GetPostedEntry()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT A.JVNo AS 'Reference', A.JVDate AS 'TransactionDate', B.AccountCode, B.AccountDesc, B.TerritoryCode, B.RegionCode, B.BranchCode, B.Debit, B.Credit ");
            _sb.Append("FROM TblJournalVoucher AS A LEFT JOIN TblEntry AS B ON A.JVNo = B.Reference WHERE A.Status = 'POSTED'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryPostedEntry>(_sb.ToString()).ToList();
            }
        }

        public IList<qryMatch> GetRefMatch()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM vw_CMDMBalance WHERE Balance > 0");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryMatch>(_sb.ToString()).ToList();
            }
        }

        #region IRepository

        public void Create(TblEntry entity)
        {
            entity.EntryID = this.GenerateDetailID(entity.Reference);
            _AbstractRepository.Insert(entity);
        }

        public TblEntry Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblEntry entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            using (DBContext db = new DBContext())
            {
                _sb = new StringBuilder();
                _sb.Append("DELETE FROM TblEntry WHERE Reference = '" + PrimaryKey + "'");

                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        #endregion
    }
}
