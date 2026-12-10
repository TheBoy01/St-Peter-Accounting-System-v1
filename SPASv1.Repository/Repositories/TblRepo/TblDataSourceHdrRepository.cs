using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblDataSourceHdrRepository : IRepository<TblDataSourceHdr>
    {

         #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblDataSourceHdr> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblDataSourceHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblDataSourceHdr>();
        }

        #endregion

        public void Create(TblDataSourceHdr entity)
        {
            throw new NotImplementedException();
        }

        public TblDataSourceHdr Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblDataSourceHdr entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public TblDataSourceHdr ReadByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select * from TblDataSourceHdr where ReferenceNo = '" + ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblDataSourceHdr>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryROPList> GetNewROPList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            sb = new StringBuilder();
             sb.Append("select * From vw_IntegratedBatch ");
             sb.Append("where  ");
             sb.Append("BatchName like '%" + qryReadPRUploadedBatchCriteria.TrxName + "%' and ClassID='" + qryReadPRUploadedBatchCriteria.ClassID.ToUpper() + "'");
             sb.Append("and ");
             sb.Append("CAST(AuditDate as DATE) >= '" + qryReadPRUploadedBatchCriteria.StartDate + "' and CAST(AuditDate as DATE) <= '" + qryReadPRUploadedBatchCriteria.EndDate + "'");
            //sb.Append("exec sp_GetNewROPList '" + qryReadPRUploadedBatchCriteria.StartDate + "','" + qryReadPRUploadedBatchCriteria.EndDate + "','" + qryReadPRUploadedBatchCriteria.TrxName + "'");
            using (DBContext db = new DBContext())
            {
                var objectContext = (db as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;
                return db.Database.SqlQuery<qryROPList>(sb.ToString()).ToList();
            }
        }

        public IList<qryCSVList> GetNewCSVList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            sb = new StringBuilder();
            sb.Append("select * From vw_IntegratedBatch ");
            sb.Append("where  ");
            sb.Append("BatchName like '%" + qryReadPRUploadedBatchCriteria.TrxName + "%' and ClassID='" + qryReadPRUploadedBatchCriteria.ClassID.ToUpper() + "' ");
            sb.Append("and ");
            sb.Append("CAST(AuditDate as DATE) >= '" + qryReadPRUploadedBatchCriteria.StartDate + "' and CAST(AuditDate as DATE) <= '" + qryReadPRUploadedBatchCriteria.EndDate + "'");
            //sb.Append("exec sp_GetNewROPList '" + qryReadPRUploadedBatchCriteria.StartDate + "','" + qryReadPRUploadedBatchCriteria.EndDate + "','" + qryReadPRUploadedBatchCriteria.TrxName + "'");
            using (DBContext db = new DBContext())
            {
                var objectContext = (db as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;
                return db.Database.SqlQuery<qryCSVList>(sb.ToString()).ToList();
            }
        }

        public IList<qryCSVList> GetNewCSVFinanceList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            sb = new StringBuilder();
            sb.Append("select * From vw_IntegratedBatch ");
            sb.Append("where  ");
            sb.Append("BatchName like '%" + qryReadPRUploadedBatchCriteria.TrxName + "%' and ClassID='" + qryReadPRUploadedBatchCriteria.ClassID + "' ");
            sb.Append("and ");
            sb.Append("CAST(AuditDate as DATE) >= '" + qryReadPRUploadedBatchCriteria.StartDate + "' and CAST(AuditDate as DATE) <= '" + qryReadPRUploadedBatchCriteria.EndDate + "'");
            //sb.Append("exec sp_GetNewROPList '" + qryReadPRUploadedBatchCriteria.StartDate + "','" + qryReadPRUploadedBatchCriteria.EndDate + "','" + qryReadPRUploadedBatchCriteria.TrxName + "'");
            using (DBContext db = new DBContext())
            {
                var objectContext = (db as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;
                return db.Database.SqlQuery<qryCSVList>(sb.ToString()).ToList();
            }
        }

        public IList<qryUSBList> GetNewUSBList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            sb = new StringBuilder();
            sb.Append("select * From vw_IntegratedBatch ");
            sb.Append("where  ");
            sb.Append("BatchName like '%" + qryReadPRUploadedBatchCriteria.TrxName + "%' and ClassID='" + qryReadPRUploadedBatchCriteria.ClassID + "' ");
            sb.Append("and ");
            sb.Append("CAST(AuditDate as DATE) >= '" + qryReadPRUploadedBatchCriteria.StartDate + "' and CAST(AuditDate as DATE) <= '" + qryReadPRUploadedBatchCriteria.EndDate + "'");
            //sb.Append("exec sp_GetNewROPList '" + qryReadPRUploadedBatchCriteria.StartDate + "','" + qryReadPRUploadedBatchCriteria.EndDate + "','" + qryReadPRUploadedBatchCriteria.TrxName + "'");
            using (DBContext db = new DBContext())
            {
                var objectContext = (db as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;
                return db.Database.SqlQuery<qryUSBList>(sb.ToString()).ToList();
            }
        }

        public IList<qryCABList> GetNewCABList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            sb = new StringBuilder();
            sb.Append("select * From vw_IntegratedBatch ");
            sb.Append("where  ");
            sb.Append("BatchName like '%" + qryReadPRUploadedBatchCriteria.TrxName + "%' and ClassID='" + qryReadPRUploadedBatchCriteria.ClassID.ToUpper() + "' ");
            sb.Append("and ");
            sb.Append("CAST(AuditDate as DATE) >= '" + qryReadPRUploadedBatchCriteria.StartDate + "' and CAST(AuditDate as DATE) <= '" + qryReadPRUploadedBatchCriteria.EndDate + "'");
            //sb.Append("exec sp_GetNewROPList '" + qryReadPRUploadedBatchCriteria.StartDate + "','" + qryReadPRUploadedBatchCriteria.EndDate + "','" + qryReadPRUploadedBatchCriteria.TrxName + "'");
            using (DBContext db = new DBContext())
            {
                var objectContext = (db as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;
                return db.Database.SqlQuery<qryCABList>(sb.ToString()).ToList();
            }
        }

        public string GetBankCodeByReferenceNo(string _referenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select BankCode from TblDataSourceHdr where ReferenceNo = '" + _referenceNo +"'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public IList<string> GetROPListBySelectedBatchName(string SelectedROP_BatchName, string ClassID)
        {
            sb = new StringBuilder();
            sb.Append("select ReferenceNo from TblDataSourceHdr where BatchName = '" + SelectedROP_BatchName + "' and ClassID='" + ClassID + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public Decimal GetTFTotalSaved(DateTime Start, DateTime End, String Type)
        {
            using (var _context = new DBContext())
            {
                sb = new StringBuilder();
                sb.Append("[sp_GetTFTotalSaved] '" + Start.ToString("MM/dd/yyyy") + " 00:00:00', '" + End.ToString("MM/dd/yyyy") + " 23:59:59', '" + Type + "'");

                return _context.Database.SqlQuery<Decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<TmpTFROPReport> GetROPSummary(DateTime Start, DateTime End, String UserView)
        {
            sb = new StringBuilder();
            sb.Append("[sp_GenerateTFROP] '" + Start.ToString("MM/dd/yyyy") + " 00:00:00', '" + End.ToString("MM/dd/yyyy") + " 23:59:59', '" + UserView + "'");

            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;

                return _context.Database.SqlQuery<TmpTFROPReport>(sb.ToString()).ToList();
            }
        }

        public IList<TmpTFCSVReport> GetCSVSPFCReport(DateTime Start, DateTime End, String UserView)
        {
            sb = new StringBuilder();
            sb.Append("[sp_GenerateTFCSV_SPFC] '" + Start.ToString("MM/dd/yyyy") + " 00:00:00', '" + End.ToString("MM/dd/yyyy") + " 23:59:59', '" + UserView + "'");

            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;

                return _context.Database.SqlQuery<TmpTFCSVReport>(sb.ToString()).ToList();
            }
        }

        public IList<TmpTFCSVReport> GetCSVTFReport(DateTime Start, DateTime End, String UserView)
        {
            sb = new StringBuilder();
            sb.Append("[sp_GenerateTFCSV] '" + Start.ToString("MM/dd/yyyy") + " 00:00:00', '" + End.ToString("MM/dd/yyyy") + " 23:59:59', '" + UserView + "'");

            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;

                return _context.Database.SqlQuery<TmpTFCSVReport>(sb.ToString()).ToList();
            }
        }

        public IList<TmpTFCABReport> GetCABTFReport(DateTime Start, DateTime End, String UserView)
        {
            sb = new StringBuilder();
            sb.Append("[sp_GenerateTFCABeCAB] '" + Start.ToString("MM/dd/yyyy") + " 00:00:00', '" + End.ToString("MM/dd/yyyy") + " 23:59:59', '" + UserView + "'");

            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;

                return _context.Database.SqlQuery<TmpTFCABReport>(sb.ToString()).ToList();
            }
        }

        public IList<TmpTFUSBReport> GetUSBTFReport(DateTime Start, DateTime End, String UserView)
        {
            sb = new StringBuilder();
            sb.Append("[sp_GenerateTFUSB] '" + Start.ToString("MM/dd/yyyy") + " 00:00:00', '" + End.ToString("MM/dd/yyyy") + " 23:59:59', '" + UserView + "'");

            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;

                return _context.Database.SqlQuery<TmpTFUSBReport>(sb.ToString()).ToList();
            }
        }

        public string GetAccountNoByRefNo(string _ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select BankAccountNumber from TblDataSourceHdr where ReferenceNo = '" + _ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetDeptCodeByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select AccountDeptCode from TblDataSourceHdr where ReferenceNo = '" + ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public TblDataSourceHdr GetDataSourceByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select * from TblDataSourceHdr where ReferenceNo = '" + ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblDataSourceHdr>(sb.ToString()).FirstOrDefault();
            }
        }

        public DateTime GetEndorsedDateByBatchName(string BatchName)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 AuditDate from TblDataSourceHdr where BatchName = '" + BatchName + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetBatchNameByRefNo(string _ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 BatchName from TblDataSourceHdr where ReferenceNo = '" + _ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<string> GetRefNoArrayByBatchName(string SelectedBatchName)
        {
            sb = new StringBuilder();
            sb.Append("select '*' + ReferenceNo from TblDataSourceHdr where BatchName = '" + SelectedBatchName + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public IList<qryROPList> GetNewEstoreROPList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            sb = new StringBuilder();
            sb.Append("select * From vw_IntegratedBatch ");
            sb.Append("where  ");
            sb.Append("BatchName like '%" + qryReadPRUploadedBatchCriteria.TrxName + "%' and ClassID='EROP' ");
            sb.Append("and ");
            sb.Append("CAST(AuditDate as DATE) >= '" + qryReadPRUploadedBatchCriteria.StartDate + "' and CAST(AuditDate as DATE) <= '" + qryReadPRUploadedBatchCriteria.EndDate + "'");
            //sb.Append("exec sp_GetNewROPList '" + qryReadPRUploadedBatchCriteria.StartDate + "','" + qryReadPRUploadedBatchCriteria.EndDate + "','" + qryReadPRUploadedBatchCriteria.TrxName + "'");
            using (DBContext db = new DBContext())
            {
                var objectContext = (db as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;
                return db.Database.SqlQuery<qryROPList>(sb.ToString()).ToList();
            }
        }

        public string CheckEmailByRefNo(string ReferenceNo, string BatchName)
        {
            sb = new StringBuilder();
            sb.Append("select Email from TblDataSourceHdr where ReferenceNo = '" + ReferenceNo + "' and BatchName ='" + BatchName + "' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckMobileNoByRefNo(string ReferenceNo, string BatchName)
        {
            sb = new StringBuilder();
            sb.Append("select ContactNo from TblDataSourceHdr where ReferenceNo = '" + ReferenceNo + "' and BatchName ='" + BatchName + "' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckRefNoByRefNo(string _ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select ReferenceNo from TblDataSourceHdr where ReferenceNo = '" + _ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public DateTime GetEndorsedDateByRefNo(string _ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select AuditDate from TblDataSourceHdr where ReferenceNo = '" + _ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }

        public qryDataSource GetTopDataSource(string SelectedBatchName)
        {
            sb = new StringBuilder();
            sb.Append("select ReferenceNo,SystemCode,ClassID,AuditDate as [EndorsedDate] from TblDataSourceHdr where batchname = '" + SelectedBatchName + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryDataSource>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<TblDataSourceHdr> GetSPASv2DataSource(string SelectedBatchName)
        {
            sb = new StringBuilder();
            sb.Append("select * from TblDataSourceHdr where batchname = '" + SelectedBatchName + "' and SystemCode='SPASv2' and ReferenceNo not in (select ReferenceNo from TblInvoiceHdr) order by ReferenceNo Asc ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblDataSourceHdr>(sb.ToString()).ToList();
            }
        }

        public string GetSystemCodeByRefNo(string _Reference)
        {
            sb = new StringBuilder();
            sb.Append("select SystemCode from TblDataSourceHdr where ReferenceNo='" + _Reference +"' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<TblDataSourceHdr> CollectDataSourceByBatchAndClassID(string BatchName, string ClassID)
        {
            sb = new StringBuilder();
            sb.Append("select * from TblDataSourceHdr where batchname = '" + BatchName + "' and ClassID='" + ClassID + "' and ReferenceNo not in (select ReferenceNo from TblInvoiceHdr) order by ReferenceNo Asc ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblDataSourceHdr>(sb.ToString()).ToList();
            }
        }

        public string CheckLocOutsourcedCasket(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select VendorID From TblDataSourceHdr where UPPER(ClassID)='INVENTORY' and VendorID='" + VendorID + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
