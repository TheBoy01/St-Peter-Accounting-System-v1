using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Repositories;
using System.Data.Entity;
using SPASv1.Domain.Views;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefAccountingBooksRepository : IRepository<RefAccountingBooks>
    {
        #region Private Member Variables

        private AbstractRepository<RefAccountingBooks> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Constructors
        public RefAccountingBooksRepository()
        {
            _AbstractRepository = new AbstractRepository<RefAccountingBooks>();
        }
            
        #endregion


        public void Create(RefAccountingBooks entity)
        {
            throw new NotImplementedException();
        }

        public RefAccountingBooks Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefAccountingBooks entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<RefAccountingBooks> GetAcctBooksList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefAccountingBooks order by hierarchy asc");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefAccountingBooks>(sb.ToString()).ToList();
            }
        }
    }
}
