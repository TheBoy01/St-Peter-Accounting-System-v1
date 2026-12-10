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
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblSplitPaymentRepository : IRepository<TblSplitPayment>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblSplitPayment> _AbstractRepository;
        StringBuilder sb;

        #endregion

          #region Constructors
        public TblSplitPaymentRepository()
        {
            _AbstractRepository = new AbstractRepository<TblSplitPayment>();
        }

        #endregion

        public void Create(TblSplitPayment entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblSplitPayment Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblSplitPayment entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
