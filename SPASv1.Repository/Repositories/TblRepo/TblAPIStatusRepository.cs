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
    public class TblAPIStatusRepository : IRepository<TblAPIStatus>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblAPIStatus> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblAPIStatusRepository()
        {
            _AbstractRepository = new AbstractRepository<TblAPIStatus>();
        }

        #endregion


        public void Create(TblAPIStatus entity)
        {
            throw new NotImplementedException();
        }

        public TblAPIStatus Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblAPIStatus entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

    }
}
