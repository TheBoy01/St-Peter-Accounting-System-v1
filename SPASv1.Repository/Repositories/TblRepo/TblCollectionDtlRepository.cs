using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Utility;
using System.Data;
using SPASv1.Repository.Repository;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCollectionDtlRepository: IRepository<TblCollectionDtl>
    {
        private StringBuilder sb;
        private MSExcelDBManager _Connection;
        private AbstractRepository<TblCollectionDtl> _AbstractRepository;

        public TblCollectionDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCollectionDtl>();
        }

        public System.Data.DataTable DataFromExcel(String SourceFile)
        {
            //var missing = System.Reflection.Missing.Value;

            //Excel.Application xlApp = new Excel.Application();
            //Excel.Workbook xlWorkBook = xlApp.Workbooks.Open(SourceFile, false, true, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
            //Excel.Worksheet xlWorkSheet = (Excel.Worksheet)xlApp.ActiveWorkbook.Sheets[1];

            //_Connection = new MSExcelDBManager(SourceFile);
            //sb = new StringBuilder();
            //sb.Append("SELECT * FROM [" + xlWorkSheet.Name + "$]");

            //xlWorkBook.Close(false, missing, missing);
            //xlApp.Quit();

            //Marshal.ReleaseComObject(xlWorkSheet);
            //Marshal.ReleaseComObject(xlWorkBook);
            //Marshal.ReleaseComObject(xlApp);

            _Connection = new MSExcelDBManager(SourceFile);
            sb = new StringBuilder();
            sb.Append("SELECT * FROM [Sheet1$]");

            return _Connection.FetchData(sb);
        }

        public IList<TblCollectionDtl> ImportEntry(String SourceFile)
        {
            var _list = this.DataFromExcel(SourceFile).AsEnumerable().Where(a => a["Transaction Date"].ToString() != null).Select(a => new TblCollectionDtl()
            {
                TrxDate = Convert.ToDateTime(a["Transaction Date"].ToString()).Date,
                Remarks = a["Remarks"].ToString(),
                AccountCode = a["Account Code"].ToString(),
                BranchCode = String.IsNullOrWhiteSpace(a["BranchCode"].ToString()) ? String.Empty : a["BranchCode"].ToString(),
                Debit = !String.IsNullOrWhiteSpace(a["Debit"].ToString()) ? Convert.ToDecimal(a["Debit"].ToString()) : 0,
                Credit = !String.IsNullOrWhiteSpace(a["Credit"].ToString()) ? Convert.ToDecimal(a["Credit"].ToString()) : 0,
                Note = a["Note"].ToString()
            }).ToList();

            return _list;
        }

        public void VoidPostedCollection(String Reference, String AuditUser)
        {
            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand("sp_VoidPostedCollection '" + Reference + "', '" + AuditUser + "'");
            }
        }

        private String GenerateDetailID(String Reference)
        {
            String YearMonth = Reference + "-";
            String LatestDetailID = String.Empty;

            sb = new StringBuilder();
            sb.Append("SELECT TOP 1 RIGHT(DetailID, 6) AS 'NewDetailID' FROM [TblCollectionDtl] WHERE LEFT(DetailID, " + YearMonth.Length + ") = '" + YearMonth + "' ORDER BY DetailID DESC");

            using (DBContext db = new DBContext())
            {
                LatestDetailID = db.Database.SqlQuery<String>(sb.ToString()).FirstOrDefault();
            }

            switch (LatestDetailID)
            {
                case null: return YearMonth + "000001";

                default: return YearMonth + (int.Parse(LatestDetailID) + 1).ToString().PadLeft(6, '0');
            }
        }

        public void Create(TblCollectionDtl entity)
        {
            entity.DetailID = this.GenerateDetailID(entity.Reference);
            entity.AuditDate = DateTime.Now;

            _AbstractRepository.Insert(entity);
        }

        public IList<TblCollectionDtl> GetCollectionDtl(String RefNo)
        {
            using (DBContext db = new DBContext ())
            {
                return db.TblCollectionDtl.Where(a => a.Reference == RefNo).ToList();
            }
        }

        public void Update(TblCollectionDtl entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            using (DBContext db = new DBContext())
            {
                sb = new StringBuilder();
                sb.Append("DELETE FROM TblCollectionDtl WHERE Reference = '" + PrimaryKey + "'");

                db.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public TblCollectionDtl Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
