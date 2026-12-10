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
    public class RefCategoryRepository : IRepository<RefCategory>
    {

        #region Private Member Variables

        private AbstractRepository<RefCategory> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefCategoryRepository()
        {
            _AbstractRepository = new AbstractRepository<RefCategory>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefCategory entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(RefCategory entityNewVal)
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

        public RefCategory Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<RefCategory> CategoryList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefCategory");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefCategory>(sb.ToString()).ToList();
            }
        }

        #endregion

    }
}

