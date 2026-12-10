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

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCarboncopyemailRepository : IRepository<TblCarboncopyemail>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblCarboncopyemail> _AbstractRepository;
        StringBuilder sb;

        #endregion

           #region Constructors
        public TblCarboncopyemailRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCarboncopyemail>();
        }

        #endregion

        public void Create(TblCarboncopyemail entity)
        {
            throw new NotImplementedException();
        }

        public TblCarboncopyemail Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblCarboncopyemail entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public List<string> GetCreditAdvice_CC()
        {
            sb = new StringBuilder();
            sb.Append("Select Email from TblCarboncopyemail");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }
    }
}
