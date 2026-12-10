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

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefPREmailListRepository : IRepository<RefPREmailList>
    { 
        #region Private Member Variables

        private AbstractRepository<RefPREmailList> _AbstractRepository;
        StringBuilder sb;
            
        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefPREmailListRepository()
        {
            _AbstractRepository = new AbstractRepository<RefPREmailList>();
        }
        #endregion

        public List<RefPREmailList> GetEmailList()
        {
            sb = new StringBuilder();
            sb.Append("select * from RefPREmailList");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefPREmailList>(sb.ToString()).ToList();
            }
        }

        public void Create(RefPREmailList entity)
        {
            throw new NotImplementedException();
        }

        public RefPREmailList Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefPREmailList entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
