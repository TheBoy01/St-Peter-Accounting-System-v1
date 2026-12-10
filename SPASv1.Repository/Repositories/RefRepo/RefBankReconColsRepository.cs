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

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefBankReconColsRepository : IRepository<RefBankReconCols>
    {
        #region Private Member Variables

        private AbstractRepository<RefBankReconCols> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public RefBankReconColsRepository()
        {
            _AbstractRepository = new AbstractRepository<RefBankReconCols>();
        }

        #endregion


        public void Create(RefBankReconCols entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public RefBankReconCols Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(RefBankReconCols entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public RefBankReconCols GetBankReconColByTrx_BankCode (string _BankCode, string _TrxType)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 * from RefBankReconCols where BankCode='" + _BankCode + "' and TrxType='" + _TrxType + "' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<RefBankReconCols>(sb.ToString()).FirstOrDefault();
            }
        }

         
    }
}
