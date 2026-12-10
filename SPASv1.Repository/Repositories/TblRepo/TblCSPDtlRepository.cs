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
    public class TblCSPDtlRepository : IRepository<TblCSPDtl>
    {

         #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblCSPDtl> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblCSPDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCSPDtl>();
        }

        #endregion


        public void Create(TblCSPDtl entity)
        {
            throw new NotImplementedException();
        }

        public TblCSPDtl Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblCSPDtl entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public decimal GetTotalCreditByBillingNo(string BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select SUM(CREDIT) From Tblcspdtl where billingno='" + BillingNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetTotalDebitByBillingNo(string BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select SUM(DEBIT) From Tblcspdtl where billingno='" + BillingNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }


        public string CheckMissingAccountCodeByBillingNo(string BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select top 1 a.AccountCode from TblCSPdtl a ");
            sb.Append("where not exists(select accountcode from TblChartOfAccounts where AccountCode=a.AccountCode) and a.BillingNo='" + BillingNo +"'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<TblCSPDtl> GetCSPDtlListByBillingNo(string BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select * from TblCSPdtl where BillingNo= '" + BillingNo + "'"); 
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblCSPDtl>(sb.ToString()).ToList();
            }
        }

        public string CheckMissingDeptCodeByBillingNo(string BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select top 1 a.BranchAcctCode from TblCSPdtl a ");
            sb.Append("where not exists(select DeptCode from TblChartOfAccountsDepartment where DeptCode=a.BranchAcctCode) and a.BillingNo='" + BillingNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckDebitCreditByBillingNo(string BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select top 1 BillingNo from TblCSPdtl where BillingNo='" + BillingNo +"' ");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal CheckDebitNegativeAmount(string BillingNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select top 1 debit from TblCSPDtl where BillingNo like '%" + BillingNo + "%' and debit < 0 ");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}
