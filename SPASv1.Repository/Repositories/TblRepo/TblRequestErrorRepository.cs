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

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblRequestErrorRepository : IRepository<TblRequestError>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblRequestError> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblRequestErrorRepository()
        {
            _AbstractRepository = new AbstractRepository<TblRequestError>();
        }

        #endregion


        public void Create(TblRequestError entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblRequestError Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblRequestError entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
