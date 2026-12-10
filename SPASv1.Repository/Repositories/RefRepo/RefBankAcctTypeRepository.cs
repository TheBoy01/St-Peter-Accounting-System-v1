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
    public class RefBankAcctTypeRepository 
    {
         #region Private Member Variables

        private AbstractRepository<RefBankAcctType> _AbstractRepository;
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
        public RefBankAcctTypeRepository()
        {
            _AbstractRepository = new AbstractRepository<RefBankAcctType>();
        }

        #endregion


    }
}
