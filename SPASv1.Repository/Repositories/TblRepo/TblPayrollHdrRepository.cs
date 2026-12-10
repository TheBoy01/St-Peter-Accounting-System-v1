using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.Views;
using SPASv1.Repository.Repository;
using SPASv1.Domain.LookUps;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblPayrollHdrRepository : IRepository<TblPayrollHdr>
    {

        StringBuilder sb;
        private AbstractRepository<TblPayrollHdr> _AbstractRepository;

        public TblPayrollHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPayrollHdr>();
        }

        public void Create(TblPayrollHdr entity)
        {
            throw new NotImplementedException();
        }

        public TblPayrollHdr Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public void Update(TblPayrollHdr entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public qryPayrollInfo GetPayrollList(string SearchString)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_Get_InvoicePayrollList '" + SearchString + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPayrollInfo>(sb.ToString()).FirstOrDefault();
            }
        } 

        public decimal GetDisbursementAmountByPayrollNo(string PayrollNo)
        {
            sb = new StringBuilder();
            sb.Append("select Credit From tblpayrolldtl where PayrollNo='"+PayrollNo+"' and AccountCode='2111001'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<TblInvoiceDtl> GetPayrollDtlByPayrollNo(string PayrollNo)
        {
              sb = new StringBuilder();
              sb.Append("exec sp_Get_PayrollDtlListByPayrollNo '"+PayrollNo+"'");
              using (var _context = new DBContext())
              {
                  return _context.Database.SqlQuery<TblInvoiceDtl>(sb.ToString()).ToList();
              }
        }

        public string GetVendorIDByPayrollNo(string PayrollNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 VendorID from TblPayrollHdr where PayrollNo='" + PayrollNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal ComputeCreditByPayrollNo(string PayrollNo)
        {
            sb = new StringBuilder();
            sb.Append("select SUM(Credit) from TblPayrollDtl where PayrollNo='" + PayrollNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckPayrollNoByPayrollNo(string PayrollNumber)
        {
            sb = new StringBuilder();
            sb.Append("select PayrollNo from TblPayrollDtl where PayrollNo='" + PayrollNumber + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


    }
}
