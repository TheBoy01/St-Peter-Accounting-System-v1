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
    public class RefBankCurrencyRepository : IRepository<RefBankCurrency>
    {
        #region Private Member Variables

        private AbstractRepository<RefBankCurrency> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefBankCurrencyRepository()
        {
            _AbstractRepository = new AbstractRepository<RefBankCurrency>();
        }

        #endregion

        public void Create(RefBankCurrency entity)
        {
            throw new NotImplementedException();
        }

        public RefBankCurrency Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefBankCurrency entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public List<string> GetBankCurrencyList()
        {
            sb = new StringBuilder();
            sb.Append("select Currency from refbankCurrency");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

    }
}


