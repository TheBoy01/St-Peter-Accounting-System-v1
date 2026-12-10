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
    public class RefCSPCompDeductionRepository : IRepository<RefCSPCompDeduction>
    {

        #region Private Member Variables

        private AbstractRepository<RefCSPCompDeduction> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Constructors
        public RefCSPCompDeductionRepository()
        {
            _AbstractRepository = new AbstractRepository<RefCSPCompDeduction>();
        }

        #endregion




        public void Create(RefCSPCompDeduction entity)
        {
            throw new NotImplementedException();
        }

        public RefCSPCompDeduction Read(object PrimaryKey)
        {
           return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(RefCSPCompDeduction entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
