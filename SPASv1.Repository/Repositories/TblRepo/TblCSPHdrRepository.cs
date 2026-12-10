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
    public class TblCSPHdrRepository : IRepository<TblCSPHdr>
    {
        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblCSPHdr> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblCSPHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCSPHdr>();
        }

        #endregion


        public void Create(TblCSPHdr entity)
        {
            throw new NotImplementedException();
        }

        public TblCSPHdr Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblCSPHdr entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<qryCSPList> GetNewCSPList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            sb = new StringBuilder();
            sb.Append("Select AuditDate as [BillingDate],BillingNo,UPPER(VendorID) as [VendorID],Remarks as [Purpose],DisbursementAmount,AmountDue,'' as [Remarks] From TblCSPHdr where ");
            sb.Append("CAST(Auditdate as Date)  >= '" + qryReadPRUploadedBatchCriteria.StartDate + "' ");
            sb.Append("and  ");
            sb.Append("CAST(Auditdate as Date) <= '" + qryReadPRUploadedBatchCriteria.EndDate + "' ");
            sb.Append("and ");
            sb.Append("BillingNo like '%" + qryReadPRUploadedBatchCriteria.TrxName + "%' and not exists(select ReferenceNo from TblInvoiceHdr where ReferenceNo=BillingNo )");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryCSPList>(sb.ToString()).ToList();
            }
        }

        public IList<TmpTFCSPReport> GetCSPSummary(DateTime Start, DateTime End, String UserView)
        {
            sb = new StringBuilder();
            sb.Append("[sp_GenerateTFCSP] '" + Start.ToString("MM/dd/yyyy") + " 00:00:00', '" + End.ToString("MM/dd/yyyy") + " 23:59:59', '" + UserView + "'");

            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;

                return _context.Database.SqlQuery<TmpTFCSPReport>(sb.ToString()).ToList();
            }
        }

        public string GetDeptCodeByBillingNo(string _Remarks, string _BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select dbo.GetCSPDeptCode('" + _Remarks + "','" + _BillingNo + "')");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public decimal GetCSPAmountByBillingNo(string _BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Select AmountDue from TblCSPHdr where BillingNo='" + _BillingNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetDisbursementAmountByBillingNo(string _BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Select DisbursementAmount from TblCSPHdr where BillingNo='" + _BillingNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal CheckWreathAmountByBillingNo(string BillingNo)
        {
            sb = new StringBuilder();
            sb.Append("select WreathAmount From TblCSPHdr where BillingNo= '" + BillingNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckEndorsedDateByBillNo(string BillingNo)
        {
            sb = new StringBuilder();
            sb.Append("select BillingNo From TblCSPHdr where BillingNo= '" + BillingNo + "' and cast(AuditDate as date) > '09/20/2023'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public DateTime GetEndorsedDateByBatchName(string BatchName)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 AuditDate from TblCSPHdr where BillingNo like '%" + BatchName + "%'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
