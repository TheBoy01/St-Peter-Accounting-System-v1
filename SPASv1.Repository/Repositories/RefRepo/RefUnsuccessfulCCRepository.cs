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
    public class RefUnsuccessfulCCRepository : IRepository<RefUnsuccessfulCC>
    {

        #region Private Member Variables

        private AbstractRepository<RefUnsuccessfulCC> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

          #region Constructors
        public RefUnsuccessfulCCRepository()
        {
            _AbstractRepository = new AbstractRepository<RefUnsuccessfulCC>();
        }

        #endregion

        public void Create(RefUnsuccessfulCC entity)
        {
            throw new NotImplementedException();
        }

        public RefUnsuccessfulCC Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefUnsuccessfulCC entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public List<string> GetEmailList()
        {
            sb = new StringBuilder();
            sb.Append("select Email from RefUnsuccessfulCC");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }
    }
}
