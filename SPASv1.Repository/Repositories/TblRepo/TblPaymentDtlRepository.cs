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
using System.Threading;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblPaymentDtlRepository : IRepository<tblPaymentDtl>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<tblPaymentDtl> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblPaymentDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<tblPaymentDtl>();
        }

        #endregion
         
        public string GeneratePaymentDtlNo()
        {
            string YearMonth = DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            
            sb = new StringBuilder();
            sb.Append("select top 1 right(PaymentDtlNo,6) as NewPaymentDtlNo from  tblPaymentDtl where left(PaymentDtlNo,5)= '" + YearMonth + "' order by NewPaymentDtlNo desc;");
            string latestPaymentDtlNo = string.Empty;

            using (_compContext = new DBContext())
            {
                latestPaymentDtlNo = _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestPaymentDtlNo != null) //meron data
            {
                int NewPaymentDtlNo = int.Parse(latestPaymentDtlNo) + 1;
                return YearMonth + "-" + NewPaymentDtlNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        public void Create(tblPaymentDtl entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public tblPaymentDtl Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public void Update(tblPaymentDtl entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }


        public void CreateCVPaymentDtl_Debit(string _PaymentDtlNo, string PaymentNo, string EmpCode, string CVInvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_CreatePaymentDtl_Debit '" + _PaymentDtlNo + "','" + PaymentNo + "','" + EmpCode + "','" + CVInvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void CreateSIMPPaymentDtl_Debit(string _PaymentDtlNo, string PaymentNo, string EmpCode, string CVInvoiceNo, decimal PaymentAmount)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_SIMP_CreatePaymentDtlDebit '" + _PaymentDtlNo + "','" + PaymentNo + "','" + EmpCode + "','" + CVInvoiceNo + "','" + PaymentAmount + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void CreateCVPaymentDtl_Credit(string _PaymentDtlNo, string PaymentNo, string EmpCode, string CVInvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_CreatePaymentDtl_Credit '" + _PaymentDtlNo + "','" + PaymentNo + "','" + EmpCode + "','" + CVInvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void CreateSIMPPaymentDtl_Credit(string _PaymentDtlNo, string PaymentNo, string EmpCode, string CVInvoiceNo, decimal PaymentAmount)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_SIMP_CreatePaymentDtlCredit '" + _PaymentDtlNo + "','" + PaymentNo + "','" + EmpCode + "','" + CVInvoiceNo + "','" + PaymentAmount + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public List<string> GetPaymentDtlList(string SelectedPaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentDtlNo  from TblPaymentDtl where PaymentNumber='" + SelectedPaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public List<qryPaymentDtl_UBP> GetPaymentDtlByPaymentNoList(string SelectedPaymentNo)
        {
            sb = new StringBuilder();
            //sb.Append("select a.AccountCode+'-'+a.TerritoryCode+'-'+a.DivisionCode+'-'+a.DepartmentCode as [AccountCode],b.AccountDesc,a.Debit,a.Credit ");
            sb.Append("select a.AccountCode as [AccountCode],b.AccountDesc,a.Debit,a.Credit ");
            sb.Append("from TblPaymentDtl a ");
            sb.Append("inner join TblChartOfAccounts b on a.AccountCode=b.AccountCode ");
            sb.Append("where a.PaymentNumber='" + SelectedPaymentNo + "'"); 
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentDtl_UBP>(sb.ToString()).ToList();
            }
        }


        public decimal SumDebitByInvoice(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select sum(Debit) from TblPaymentDtl where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal SumCreditByInvoice(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select sum(Credit) from TblPaymentDtl where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public void CreateMISPPaymentDtl_Credit(string DtlNo, string PaymentNumber, string EmpCode, string InvoiceNo, decimal PaymentAmount)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_MISP_CreatePaymentDtlCredit '" + DtlNo + "','" + PaymentNumber + "','" + EmpCode + "','" + InvoiceNo + "','" + PaymentAmount + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void CreateMISPPaymentDtl_Debit(string DtlNo, string PaymentNumber, string EmpCode, string InvoiceNo, decimal PaymentAmount)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_MISP_CreatePaymentDtlDebit '" + DtlNo + "','" + PaymentNumber + "','" + EmpCode + "','" + InvoiceNo + "', '" + PaymentAmount + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void DeleteCreatedDtlNoByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Delete from TblPaymentDtl where PaymentNumber='" + PaymentNo +"'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public int CountCreatedPaymentDtlByPaymentNumber(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select COUNT(PaymentNumber) from TblPaymentDtl where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryPopPaymentInfoDtl> PopPayment_GetPaymentDtlInfoByPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadPopPaymentDtlByPaymentNo '" + PaymentNumber + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryPopPaymentInfoDtl>(sb.ToString()).ToList();
            }
        }

        public List<qryPaymentDtl_MBTC> GetMBTCPaymentDtl(string PaymentNumber)
        {
            sb = new StringBuilder();
            //sb.Append("select a.AccountCode+'-'+a.TerritoryCode+'-'+a.DivisionCode+'-'+a.DepartmentCode as [AccountCode],b.AccountDesc,a.Debit,a.Credit ");
            sb.Append("select a.AccountCode as [AccountCode],b.AccountDesc,a.Debit,a.Credit ");
            sb.Append("from TblPaymentDtl a ");
            sb.Append("inner join TblChartOfAccounts b on a.AccountCode=b.AccountCode ");
            sb.Append("where a.PaymentNumber='" + PaymentNumber + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentDtl_MBTC>(sb.ToString()).ToList();
            }
        }

        public string GetAPAcctByPayNo(string PaymentNo)
        {
            sb = new StringBuilder();
            //sb.Append("select a.AccountCode+'-'+a.TerritoryCode+'-'+a.DivisionCode+'-'+a.DepartmentCode as [AccountCode],b.AccountDesc,a.Debit,a.Credit ");
            sb.Append("select a.DepartmentCode ");
            sb.Append("from TblPaymentDtl a ");
            sb.Append("inner join TblChartOfAccounts b on a.AccountCode=b.AccountCode ");
            sb.Append("where a.PaymentNumber='" + PaymentNo + "' and b.AccountDesc like '%Accounts Payable%'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
