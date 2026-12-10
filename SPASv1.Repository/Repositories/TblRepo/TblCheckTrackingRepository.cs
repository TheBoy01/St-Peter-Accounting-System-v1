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
    public class TblCheckTrackingRepository : IRepository<TblCheckTracking>
    {

         #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblCheckTracking> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblCheckTrackingRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCheckTracking>();
        }

        #endregion

        #region IRepo
        public void Create(TblCheckTracking entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblCheckTracking Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblCheckTracking entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

        public string CheckPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select TrackingNo from TblCheckTracking Where PaymentNo='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
