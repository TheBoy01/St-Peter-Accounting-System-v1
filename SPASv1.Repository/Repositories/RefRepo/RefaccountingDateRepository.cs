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
    public class RefaccountingDateRepository : IRepository<RefaccountingDate>
    {
        #region Private Member Variables

        private AbstractRepository<RefaccountingDate> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Constructors
        public RefaccountingDateRepository()
        {
            _AbstractRepository = new AbstractRepository<RefaccountingDate>();
        }

        #endregion

        public void Create(RefaccountingDate entity)
        {
            throw new NotImplementedException();
        }

        public RefaccountingDate Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefaccountingDate entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<RefaccountingDate> GetAcctDateList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefaccountingDate order by hierarchy asc");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefaccountingDate>(sb.ToString()).ToList();
            }
        }

        public DateTime GetDateByQuery(string Query)
        {
            string _Date = string.Empty;

            sb = new StringBuilder();
            sb.Append(Query);
            using (var _context = new DBContext())
            {
                _Date = _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault().Replace("-", "/");
            }

            return Convert.ToDateTime(_Date);
        }
    }
}
