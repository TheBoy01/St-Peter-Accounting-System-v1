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
    public class  TblAdviseHistoryRepository : IRepository<TblAdviseHistory>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblAdviseHistory> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblAdviseHistoryRepository()
        {
            _AbstractRepository = new AbstractRepository<TblAdviseHistory>();
        }

        #endregion

        public void Create(TblAdviseHistory entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblAdviseHistory Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblAdviseHistory entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string CheckSMSAdviceByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentNo from TblAdviseHistory where NotificationType='PH SMS' and PaymentNo='" + PaymentNo +"' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}
