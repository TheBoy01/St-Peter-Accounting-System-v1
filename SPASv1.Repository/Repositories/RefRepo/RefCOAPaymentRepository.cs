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
    public class RefCOAPaymentRepository : IRepository<RefCOAPayment>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<RefCOAPayment> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public RefCOAPaymentRepository()
        {
            _AbstractRepository = new AbstractRepository<RefCOAPayment>();
        }

        #endregion


        public void Create(RefCOAPayment entity)
        {
            throw new NotImplementedException();
        }

        public RefCOAPayment Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefCOAPayment entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public List<RefCOAPayment> GetAccountList()
        {
            sb = new StringBuilder();
            sb.Append("select * from RefCOAPayment order by Hierarchy asc");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefCOAPayment>(sb.ToString()).ToList();
            }
        }
    }
}
