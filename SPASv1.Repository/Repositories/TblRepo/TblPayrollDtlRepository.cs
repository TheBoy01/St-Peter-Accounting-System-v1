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
    public class TblPayrollDtlRepository : IRepository<TblPayrollDtl>
    {

        StringBuilder sb;
        private AbstractRepository<TblPayrollDtl> _AbstractRepository;

        public TblPayrollDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPayrollDtl>();
        }

        public void Create(TblPayrollDtl entity)
        {
            throw new NotImplementedException();
        }

        public TblPayrollDtl Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblPayrollDtl entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public List<string> CheckInvalidAcctBranchCodeByPayrollNo(string PayrollNumber)
        {
            sb = new StringBuilder();
            sb.Append("select BranchAcctCode from TblPayrollDtl A ");
            sb.Append("where A.PayrollNo='" + PayrollNumber + "' ");
            sb.Append("and not exists(select BranchAcctCode from TblChartOfAccountsDepartment where AccountCode=A.BranchAcctCode) ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

    }
}
