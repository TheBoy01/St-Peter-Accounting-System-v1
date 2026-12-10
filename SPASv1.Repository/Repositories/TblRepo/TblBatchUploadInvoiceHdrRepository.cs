using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.Views;


namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblBatchUploadInvoiceHdrRepository : IRepository<TblBatchUploadInvoiceHdr>
    {
        StringBuilder sb;

        public void Create(TblBatchUploadInvoiceHdr entity)
        {
            throw new NotImplementedException();
        }

        public TblBatchUploadInvoiceHdr Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblBatchUploadInvoiceHdr entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string GenerateBatchNo()
        {
            string YearMonth = "BI" + DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(BatchNo,6) as NewBatchNo from TblBatchUploadInvoiceHdr where left(BatchNo,7)= '" + YearMonth + "' order by NewBatchNo desc;");
            string latestBatchNo = string.Empty;

            using (var _context = new DBContext())
            {
                latestBatchNo = _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestBatchNo != null) //meron data
            {
                int NewBatchNo = int.Parse(latestBatchNo) + 1;
                return YearMonth + "-" + NewBatchNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        public void CreateBatch(string SelectedInvoice, string GeneratedBatchNo, string EmpCode)
        {
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand("Exec sp_CreateBatch '" + SelectedInvoice + "','" + GeneratedBatchNo + "','" + EmpCode + "'");
            }
        }

        public List<TblBatchUploadInvoiceHdr> ReadBatchNoList()
        {
            sb = new StringBuilder();
            sb.Append("select * from TblBatchUploadInvoiceHdr");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblBatchUploadInvoiceHdr>(sb.ToString()).ToList();
            }
        }

        public List<string> readBatchNumbers()
        {
            sb = new StringBuilder();
            sb.Append("select distinct BatchNo from TblBatchUploadInvoiceHdr a ");
            sb.Append("INNER JOIN TblInvoiceHdr b on a.InvoiceNo = b.InvoiceNo ");
            sb.Append("where ");
            sb.Append("b.Status='NEW'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public IList<qryPostingInvoiceList> GetInvoiceListByBatchNo(string BatchNo)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadInvoiceListByBatchNo '" + BatchNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPostingInvoiceList>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentsListByBatch> readInvoiceListByBatch()
        {
            sb = new StringBuilder();
            sb.Append("select ");
	        sb.Append("a.BatchNo, ");
	        sb.Append("count(a.AmountDue) as TotalNoOfTransactions, ");
	        sb.Append("sum(a.AmountDue) TotalAmount ");
            sb.Append("from ");
	        sb.Append("TblBatchUploadInvoiceHdr a ");
	        sb.Append("inner join TblInvoiceHdr b on a.InvoiceNo=b.InvoiceNo ");
            sb.Append("where b.Status='NEW' ");
            sb.Append("group by ");
            sb.Append("a.batchno ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentsListByBatch>(sb.ToString()).ToList();
            }
        }

        public List<string> GetInvoiceNoListByBatchNo(string BatchNo)
        {
            sb = new StringBuilder();
            sb.Append("select a.InvoiceNo from TblBatchUploadInvoiceHdr a ");
	        sb.Append("inner join TblInvoiceHdr b on a.InvoiceNo=b.InvoiceNo ");
            sb.Append("where b.Status='NEW' and a.BatchNo='" + BatchNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public string GetTop1AuditUserByBatchNo(string BatchNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 AuditUser from TblBatchUploadInvoiceHdr where batchno='" + BatchNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public DateTime GetTop1AuditDateByBatchNo(string BatchNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 AuditDate from TblBatchUploadInvoiceHdr where batchno='" + BatchNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}   