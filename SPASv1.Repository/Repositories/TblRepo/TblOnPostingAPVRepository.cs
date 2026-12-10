using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblOnPostingAPVRepository : IRepository<TblOnPostingAPV>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblOnPostingAPV> _AbstractRepository;
        StringBuilder sb;

        #endregion

        public TblOnPostingAPVRepository()
        {
            _AbstractRepository = new AbstractRepository<TblOnPostingAPV>();
        }


        public void Create(TblOnPostingAPV entity)
        {
            throw new NotImplementedException();
        }

        public TblOnPostingAPV Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblOnPostingAPV entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void InsertOnPosting(string InvoiceNo, string _EmpCode, DateTime DateToday)
        {
            sb = new StringBuilder();
            //sb.Append("Update TblPaymentRequestHdr set RequestStatus='" + Status + "',EditDate='" + _CurrentDate + "',EditUser='" + Empcode + "' where Reference='" + Reference + "' and VendorID='" + VendorID + "'");

            sb.Append("Insert into TblOnPostingAPV values ( '" + InvoiceNo + "', '" + _EmpCode + "','" + DateToday + "' )");
            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void ClearOnPosting()
        {
            sb = new StringBuilder();
            //sb.Append("Update TblPaymentRequestHdr set RequestStatus='" + Status + "',EditDate='" + _CurrentDate + "',EditUser='" + Empcode + "' where Reference='" + Reference + "' and VendorID='" + VendorID + "'");

            sb.Append("Delete from TblOnPostingAPV");
            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string CheckOnPostingAPV(string EditingAPVNo)
        {
            sb = new StringBuilder();

            //sb.Append("Select Reference from tblPaymentRequestHdr where Reference='" + Reference + "' and VendorID='" + VendorID + "' and RequestStatus != 'DE' and RequestStatus != 'DN'");
            sb.Append("Select Top 1 InvoiceNo From TblOnPostingAPV where InvoiceNo='" + EditingAPVNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
