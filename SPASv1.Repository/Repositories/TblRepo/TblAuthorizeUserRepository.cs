using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblAuthorizeUserRepository : IRepository<tblAuthorizeUser>
    {

        #region Private Member Variables

        private AbstractRepository<tblAuthorizeUser> _AbstractRepository;
        StringBuilder sb;

        #endregion

          #region Constructors
        public TblAuthorizeUserRepository()
        {
            _AbstractRepository = new AbstractRepository<tblAuthorizeUser>();
        }

        #endregion


        public void Create(tblAuthorizeUser entity)
        {
            throw new NotImplementedException();
        }

        public tblAuthorizeUser Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(tblAuthorizeUser entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string CheckSuperiorEmpIDByEmployeeID(string EmpID)
        {
            sb = new StringBuilder();
            sb.Append("select a.EmpID from tblAuthorizeUser a ");
            sb.Append("inner join tblAsignatory b on a.EmpID = b.SuperiorEmpID and a.EmpCode=b.SuperiorEmpCode ");
            sb.Append("where b.EmpID = '"+ EmpID +"'");
            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public string GetSuperiorEmpCodeByEmpID(string EmpID)
        {
            sb = new StringBuilder();
            sb.Append("select a.EmpCode from tblAuthorizeUser a ");
            sb.Append("inner join tblAsignatory b on a.EmpID = b.SuperiorEmpID and a.EmpCode=b.SuperiorEmpCode ");
            sb.Append("where b.EmpID = '" + EmpID + "'");
            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public string CheckAuthorizeUserByEmpID(string EmpID)
        {
            sb = new StringBuilder();
            sb.Append("select EmpID from tblAuthorizeUser where EmpID='"+EmpID+"'");
            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }
    }
}
    