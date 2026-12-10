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
    public class TblAsignatoryRepository : IRepository<tblAsignatory>
    {

        #region Private Member Variables

        private AbstractRepository<tblAsignatory> _AbstractRepository;
        StringBuilder sb;

        #endregion

        public TblAsignatoryRepository()
        {
            _AbstractRepository = new AbstractRepository<tblAsignatory>();
        }

        public void Create(tblAsignatory entity)
        {
            throw new NotImplementedException();
        }

        public tblAsignatory Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(tblAsignatory entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<tblAsignatory> GetAsignatory(String Superior)
        {
            sb = new StringBuilder();
            sb.Append("SELECT * FROM TblAsignatory WHERE SuperiorEmpID = '" + Superior + "'");

            using (SPASDbContext db = new SPASDbContext())
            {
                return db.Database.SqlQuery<tblAsignatory>(sb.ToString()).ToList();
            }
        }

        public string CheckAuthorization(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("SELECT top 1  SuperiorEmpID FROM TblAsignatory WHERE SuperiorEmpCode = '" + EmpCode + "'");

            using (SPASDbContext db = new SPASDbContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}
