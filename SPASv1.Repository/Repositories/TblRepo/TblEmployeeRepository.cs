using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;

namespace SPASv1.Repository.Repositories
{
    public class TblEmployeeRepository
    {
        StringBuilder sb;
        
        private SPASDbContext _context;

        public TblEmployeeRepository()
        {
        }

        public TblEmployee read(TblEmployee TblEmployee)
        {
            using (_context = new SPASDbContext())
            {
                var qry = _context.TblEmployee.Where(a => a.EmpCode == TblEmployee.EmpCode).SingleOrDefault();
                return qry;
            }
        }
         
        public string read_deptCode(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("Select DeptCode from TblEmployee where EmpCode='" + EmpCode + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<TblEmployee> GetEmployee()
        {
            using (_context = new SPASDbContext())
            {
                return _context.TblEmployee.ToList();
            }
        }

        public string GetNameByEmpCode(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("Select concat(a.firstname,' ',left(middlename,1),'. ',a.lastname)  from TblEmployee a where EmpCode='" + EmpCode + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string GetUserPOSCode(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("Select PosCode from TblEmployee where EmpCode='" + EmpCode + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetFirstNameByEmpCode(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("Select Firstname from TblEmployee where EmpCode='" + EmpCode + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetFullNameByEmpCode(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("Select Firstname + ' ' + LastName from TblEmployee where EmpCode='" + EmpCode + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
