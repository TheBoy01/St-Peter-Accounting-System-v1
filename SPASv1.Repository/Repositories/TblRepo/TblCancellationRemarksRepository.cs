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
using System.Threading;
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCancellationRemarksRepository : IRepository<TblCancellationRemarks>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblCancellationRemarks> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblCancellationRemarksRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCancellationRemarks>();
        }
        #endregion


        public void Create(TblCancellationRemarks entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblCancellationRemarks Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblCancellationRemarks entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
