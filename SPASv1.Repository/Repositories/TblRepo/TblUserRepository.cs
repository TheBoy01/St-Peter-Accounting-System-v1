using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;

namespace SPASv1.Repository.Repositories
{
    public class TblUserRepository
    {
        private SPASDbContext _context;
        StringBuilder sb;
        private string SQLQuery;

        public  TblUserRepository()
        {
        }

        public TblUser read(TblUser entity)
        {
            using (_context = new SPASDbContext())
            {
                var qry = _context.TblUser.Where(a => a.UserName == entity.UserName && a.UserPassword == entity.UserPassword).SingleOrDefault();
                return qry;
            }
        }

        public IList<TblUser> getTblUserPerClient()
        {
            using (_context = new SPASDbContext ())
            {
                var qry = _context.Database.SqlQuery<TblUser>("select * from TblUser where ClientName = HOST_NAME()").ToList();
                return qry;
            }
        }

        public void setTblUserRemember(TblUser TblUser)
        {
            using (_context = new SPASDbContext ())
            {
                SQLQuery = "UPDATE TblUser SET RememberMe = " + Convert.ToInt32(TblUser.RememberMe).ToString() + ",ClientName = HOST_NAME() where EmpCode = '" + TblUser.EmpCode + "' and UserName = '" + TblUser.UserName + "'";
                _context.Database.ExecuteSqlCommand(SQLQuery);
            }
        }

        public string GetUsernameByUserandPw(string Username, string Password, string _SuperiorEmpID)
        {
            sb = new StringBuilder();
            sb.Append("select UserName from tbluser where EmpID='"+ _SuperiorEmpID +"' and UserName= '" + Username + "' and UserPassword='" + Password +"'");
            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public void UpdateUserPassword(TblUser entity, String DesiredPass)
        {
            using (_context = new SPASDbContext())
            {
                var qry = _context.TblUser.Where(a => a.UserName == entity.UserName && a.UserPassword == entity.UserPassword).SingleOrDefault();
                qry.UserPassword = DesiredPass;
                qry.EditUser = qry.EmpCode;
                qry.EditDate = DateTime.Now;
                _context.SaveChanges();
            }
        }
    }
}
