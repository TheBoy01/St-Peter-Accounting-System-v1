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

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefClassIDDescRepository : IRepository<RefClassIDDesc>
    {

         #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<RefClassIDDesc> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public RefClassIDDescRepository()
        {
            _AbstractRepository = new AbstractRepository<RefClassIDDesc>();
        }

        #endregion

        public void Create(RefClassIDDesc entity)
        {
            throw new NotImplementedException();
        }

        public RefClassIDDesc Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefClassIDDesc entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string GetDescByClassID(string _ClassID)
        {
            sb = new StringBuilder();
            sb.Append("Select ClassIDDesc from RefClassIDDesc where ClassID='" + _ClassID + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
