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
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblDatasourceDtlRepository : IRepository<TblDatasourceDtl>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblDatasourceDtl> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblDatasourceDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblDatasourceDtl>();
        }

        #endregion
         


        public void Create(TblDatasourceDtl entity)
        {
            throw new NotImplementedException();
        }

        public TblDatasourceDtl Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblDatasourceDtl entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public decimal GetTotalDebitByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select sum(Debit) from TblDataSourceDtl where ReferenceNo = '" + ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetTotalCreditByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select sum(Credit) from TblDataSourceDtl where ReferenceNo = '" + ReferenceNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckDepartmentByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 BranchAcctCode from TblDataSourceDtl where BranchAcctCode not in (select DeptCode from TblChartOfAccountsDepartment) and referenceno='" + ReferenceNo +"' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckAccountCodeByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 AccountCode from TblDataSourceDtl where AccountCode not in (select AccountCode from TblChartOfAccounts) and referenceno='" + ReferenceNo + "' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<TblDatasourceDtl> GetCSVFinanceDtlListByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select * from TblDataSourceDtl where ReferenceNo ='" + ReferenceNo + "' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblDatasourceDtl>(sb.ToString()).ToList();
            }
        }

        public List<TblDatasourceDtl> GetDtlListByRefNo(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select * from TblDataSourceDtl where ReferenceNo='" + ReferenceNo + "' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblDatasourceDtl>(sb.ToString()).ToList();
            }
        }

        public List<string> GetReqNoList(string ReferenceNo)
        {
            sb = new StringBuilder();
            sb.Append("select distinct SUBSTRING (Note, CHARINDEX(': ',Note) + 2, 25) From TblDataSourceDtl where SUBSTRING(Note,CHARINDEX(': ',Note) + 2, 25) != '' and ReferenceNo='" + ReferenceNo +"' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public List<TblInvoiceDtl> GetInvoiceDtlDataSourceList(string InvoiceNo, string ReferenceNo, string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("sp_GetInvoiceDtlDataSource '" + InvoiceNo +"','" + ReferenceNo +"','" + EmpCode +"' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblInvoiceDtl>(sb.ToString()).ToList();
            }
        }
    }
}
