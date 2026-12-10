using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Repositories;
using System.Data.Entity;
using SPASv1.Domain.Views;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefModulePayTypeRepository : IRepository<RefModulePayType>
    {

        #region Private Member Variables

        private AbstractRepository<RefModulePayType> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Constructors
        public RefModulePayTypeRepository()
        {
            _AbstractRepository = new AbstractRepository<RefModulePayType>();
        }
            
        #endregion

         

        public void Create(RefModulePayType entity)
        {
            throw new NotImplementedException();
        }

        public RefModulePayType Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefModulePayType entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
