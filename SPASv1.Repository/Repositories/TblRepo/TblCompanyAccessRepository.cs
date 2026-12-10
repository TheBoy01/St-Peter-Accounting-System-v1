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
    public class TblCompanyAccessRepository : IRepository<TblCompanyAccess>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblCompanyAccess> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblCompanyAccessRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCompanyAccess>();
        }

        #endregion 
         
    
        public void Create(TblCompanyAccess entity)
        {
            throw new NotImplementedException();
        }

        public TblCompanyAccess Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblCompanyAccess entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<TblCompanyAccess> readCompanyAccessByEmpCode(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("Select* from TblCompanyAccess where EmpCode='" + EmpCode +"'");
            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<TblCompanyAccess>(sb.ToString()).ToList();
            }
        }
    }
}
