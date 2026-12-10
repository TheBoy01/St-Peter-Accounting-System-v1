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
    public class RefPaymentRequestStatusRepository : IRepository<RefPaymentRequestStatus>
    {

        #region Private Member Variables

        private AbstractRepository<RefPaymentRequestStatus> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefPaymentRequestStatusRepository()
        {
            _AbstractRepository = new AbstractRepository<RefPaymentRequestStatus>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefPaymentRequestStatus entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(RefPaymentRequestStatus entityNewVal)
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

        public RefPaymentRequestStatus Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<RefPaymentRequestStatus> ReadPaymentRequestStatusList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefPaymentRequestStatus");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<RefPaymentRequestStatus>(sb.ToString()).ToList();
            }
        }

        #endregion


        public string CheckStatusByStat(string RequestStat)
        {
            sb = new StringBuilder();
            sb.Append("Select RequestStatus from RefPaymentRequestStatus where RequestStatus='" + RequestStat + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}

