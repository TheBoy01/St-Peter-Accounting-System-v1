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
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblPREmailHistoryRepository : IRepository<TblPREmailHistory>
    {

        #region Private Member Variables

        private AbstractRepository<TblPREmailHistory> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblPREmailHistoryRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPREmailHistory>();
        }

        #endregion



        public void Create(TblPREmailHistory entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblPREmailHistory Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblPREmailHistory entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
