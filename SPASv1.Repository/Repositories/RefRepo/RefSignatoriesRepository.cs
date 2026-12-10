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
    public class RefSignatoriesRepository : IRepository<RefSignatories>
    {
        
        #region Private Member Variables

        private AbstractRepository<RefSignatories> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefSignatoriesRepository()
        {
            _AbstractRepository = new AbstractRepository<RefSignatories>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefSignatories entity)
        {
            throw new NotImplementedException();
        }

        public RefSignatories Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public void Update(RefSignatories entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
