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

namespace SPASv1.Repository.Repository
{
    public class RefNormalBalanceRepository : IRepository<RefNormalBalance>
    {

        #region Private Member Variables

        private AbstractRepository<RefNormalBalance> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefNormalBalanceRepository()
        {
            _AbstractRepository = new AbstractRepository<RefNormalBalance>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefNormalBalance entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(RefNormalBalance entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        //public void Delete(object PrimaryKey, object PrimaryKey2)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2);
        //}

        //public void Delete(object PrimaryKey, object PrimaryKey2, object PrimaryKey3)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2, PrimaryKey3);
        //}

        #endregion

        #region Public Functions

        public RefNormalBalance Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<RefNormalBalance> NormalBalanceList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefNormalBalance");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefNormalBalance>(sb.ToString()).ToList();
            }
        }


        #endregion

    }
}

