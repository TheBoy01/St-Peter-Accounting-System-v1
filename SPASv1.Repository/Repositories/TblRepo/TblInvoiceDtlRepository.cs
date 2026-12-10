using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
//using SPASv1.Domain.Lookup;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
//using SPASv1.Repository.Utilities;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repository
{
    public class TblInvoiceDtlRepository : IRepository<TblInvoiceDtl>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblInvoiceDtl> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public TblInvoiceDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblInvoiceDtl>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(TblInvoiceDtl entity)
        {
            bool _Created = false;
            while (!_Created)
            {
                try
                {
                    entity.InvoiceDtlNo = GenerateInvoiceDtlNo(); 
                    _AbstractRepository.Insert(entity);
                    _Created = true;
                }
                catch (Exception ex)
                {
                    if (ex.InnerException.InnerException.Message.Contains("Violation of PRIMARY KEY"))
                    {
                        continue;
                    }
                    throw ex;
                }
            }
        }

        public void Update(TblInvoiceDtl entityNewVal)
        {
            var oldEntity = this.Read(entityNewVal.InvoiceNo);

            if (oldEntity.EditDate < entityNewVal.EditDate)
            {
                entityNewVal.AuditUser = oldEntity.AuditUser;
                entityNewVal.AuditDate = oldEntity.AuditDate;

                _AbstractRepository.Update(entityNewVal);
            }

            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }
         
        #endregion

        #region Public Functions

        public TblInvoiceDtl Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<TblInvoiceDtl> InvoiceDtlList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from TblInvoiceDtl");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblInvoiceDtl>(sb.ToString()).ToList();
            }
        }

        #endregion


        public string GenerateInvoiceDtlNo()
        {
            string YearMonth = DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(InvoiceDtlNo,6) as NewInvoiceDtlNo from TblInvoiceDtl where left(InvoiceDtlNo,5)= '" + YearMonth + "' order by NewInvoiceDtlNo desc;");
            string latestInvoiceDtlNo = string.Empty;

            using (_compContext = new DBContext())
            {
                latestInvoiceDtlNo = _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestInvoiceDtlNo != null) //meron data
            {
                int NewInvoiceDtlNo = int.Parse(latestInvoiceDtlNo) + 1;
                return YearMonth + "-" + NewInvoiceDtlNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }


        public void DeleteDtlByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Delete from TblInvoiceDtl where InvoiceNo = '" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<TblInvoiceDtl> GetListInvoiceDtlByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select * from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblInvoiceDtl>(sb.ToString()).ToList();
            }
        }

        public decimal SumDebitByInvoice(string InvoiceNo)
        {
             sb = new StringBuilder();
             sb.Append("select sum(Debit) from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal SumCreditByInvoice(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select sum(Credit) from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckInvoiceDtlAndAPVNoByDtlNo(string InvoiceDtlNo,string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceDtlNo from TblInvoiceDtl where InvoiceDtlNo='" + InvoiceDtlNo + "' and InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckInvoiceDtlByDtlNo(string InvoiceDtlNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceDtlNo from TblInvoiceDtl where InvoiceDtlNo='" + InvoiceDtlNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryPaymentDetails> GetPaymentDetailsByAPVNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select a.AccountCode,b.AccountDesc,a.TerritoryCode,a.DivisionCode,c.DeptCode,a.Debit,a.Credit From TblPaymentDtl a ");
            sb.Append("Inner Join TblChartOfAccounts b on a.AccountCode = b.AccountCode ");
            sb.Append("Inner Join TblChartOfAccountsDepartment c on a.DepartmentCode=c.AccountCode ");
            sb.Append("Inner Join TblPaymentHdr d on a.PaymentNumber=d.PaymentNumber ");
            sb.Append("where d.InvoiceNo='" + InvoiceNo + "' and d.PaymentStatus != 'VOID'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentDetails>(sb.ToString()).ToList();
            }
        }

        public string CheckDtlByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceDtlNo from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public List<decimal> GetCreditEntriesWithMoreThan2Decimal(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select Credit from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "' and FLOOR(LOG10(REVERSE(ABS(Credit)+1)))+1 > 2");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).ToList();
            }
        }

        public List<decimal> GetDebitEntriesWithMoreThan2Decimal(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select Debit from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "' and FLOOR(LOG10(REVERSE(ABS(Debit)+1)))+1 > 2");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).ToList();
            }
        }

        public string CheckDoubleAmount(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceDtlNo from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "' and Debit > 0 and Credit > 0");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckZeroAmountEntry(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceDtlNo from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "' and Debit <= 0 and Credit <= 0");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckCOAEntry(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceDtlNo from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "' and accountCode=''");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetExpDeptCode(string APVNo)
        {
            string _AcctCode = string.Empty;

            sb = new StringBuilder();
            sb.Append("select top 1 a.DepartmentCode from TblInvoiceDtl a inner join TblChartOfAccounts b on a.AccountCode=b.AccountCode and b.Type='EXPENSE' and a.InvoiceNo='" + APVNo +"'");
            using (var _context = new DBContext())
            {
                _AcctCode = _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }

            return _AcctCode;
        }

        public string CheckDepartmentByAPVNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceDtlNo from TblInvoiceDtl where InvoiceNo='" + InvoiceNo + "' and (TerritoryCode = '' or DivisionCode = '' or DepartmentCode='')");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetInputTax(string _InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select * from fn_GetInputTax('" + _InvoiceNo + "')");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetAPAmount(string _InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select * from fn_GetAP('" + _InvoiceNo + "')");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetWTaxAmount(string _InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select * from fn_GetWTAX('" + _InvoiceNo + "')");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}

