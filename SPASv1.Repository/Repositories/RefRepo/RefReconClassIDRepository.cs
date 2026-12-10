using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefReconClassIDRepository : IRepository<RefReconClassID>
    {

        #region Private Member Variables

        private AbstractRepository<RefReconClassID> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Constructors
        public RefReconClassIDRepository()
        {
            _AbstractRepository = new AbstractRepository<RefReconClassID>();
        }

        #endregion




        public void Create(RefReconClassID entity)
        {
            throw new NotImplementedException();
        }

        public RefReconClassID Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefReconClassID entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
