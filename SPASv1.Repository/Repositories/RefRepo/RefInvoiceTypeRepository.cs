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
    public class RefInvoiceTypeRepository : IRepository<RefInvoiceType>
    {

        #region Private Member Variables

        private AbstractRepository<RefInvoiceType> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefInvoiceTypeRepository()
        {
            _AbstractRepository = new AbstractRepository<RefInvoiceType>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefInvoiceType entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(RefInvoiceType entityNewVal)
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

        public RefInvoiceType Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<RefInvoiceType> InvoiceTypeList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefInvoiceType");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefInvoiceType>(sb.ToString()).ToList();
            }
        }

        #endregion

    }
}

