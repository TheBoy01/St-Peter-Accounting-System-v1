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
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefQADetailsRepository : IRepository<RefQADetails>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<RefQADetails> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public RefQADetailsRepository()
        {
            _AbstractRepository = new AbstractRepository<RefQADetails>();
        }

        #endregion




        public void Create(RefQADetails entity)
        {
            throw new NotImplementedException();
        }

        public RefQADetails Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefQADetails entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
