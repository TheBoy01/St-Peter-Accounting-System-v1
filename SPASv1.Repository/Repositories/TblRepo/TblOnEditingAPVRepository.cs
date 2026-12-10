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
    public class TblOnEditingAPVRepository : IRepository<TblOnEditingAPV>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblOnEditingAPV> _AbstractRepository;
        StringBuilder sb;

        #endregion

        public TblOnEditingAPVRepository()
        {
            _AbstractRepository = new AbstractRepository<TblOnEditingAPV>();
        }

        public void Create(TblOnEditingAPV entity)
        {
            throw new NotImplementedException();
        }

        public TblOnEditingAPV Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblOnEditingAPV entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void InsertOnEditing(string InvoiceNo,string _EmpCode, DateTime DateToday)
        {
            sb = new StringBuilder();
            //sb.Append("Update TblPaymentRequestHdr set RequestStatus='" + Status + "',EditDate='" + _CurrentDate + "',EditUser='" + Empcode + "' where Reference='" + Reference + "' and VendorID='" + VendorID + "'");

            sb.Append("Delete from TblOnEditingAPV where InvoiceNo= '" + InvoiceNo +"' ");
            sb.Append("Insert into TblOnEditingAPV values ( '" + InvoiceNo + "', '" + _EmpCode + "','" + DateToday + "' )");
            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString()); 
            }
        }

        public void RemoveAPVOnEditing(string InvoiceNo_OnEditing)
        {
            sb = new StringBuilder();
            //sb.Append("Update TblPaymentRequestHdr set RequestStatus='" + Status + "',EditDate='" + _CurrentDate + "',EditUser='" + Empcode + "' where Reference='" + Reference + "' and VendorID='" + VendorID + "'");

            sb.Append("Delete from TblOnEditingAPV where InvoiceNo= '" + InvoiceNo_OnEditing + "' ");
            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void RemoveAPVOnEditingByUser(string EmpCode)
        {
            sb = new StringBuilder();
            //sb.Append("Update TblPaymentRequestHdr set RequestStatus='" + Status + "',EditDate='" + _CurrentDate + "',EditUser='" + Empcode + "' where Reference='" + Reference + "' and VendorID='" + VendorID + "'");

            sb.Append("Delete from TblOnEditingAPV where AuditUser= '" + EmpCode + "' ");
            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string CheckApvOnEdit(string InvoiceNo)
        {
            sb = new StringBuilder();

            //sb.Append("Select Reference from tblPaymentRequestHdr where Reference='" + Reference + "' and VendorID='" + VendorID + "' and RequestStatus != 'DE' and RequestStatus != 'DN'");
            sb.Append("Select Top 1 InvoiceNo From TblOnEditingAPV where InvoiceNo='" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}
