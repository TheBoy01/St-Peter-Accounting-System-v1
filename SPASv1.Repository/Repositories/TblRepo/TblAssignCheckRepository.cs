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

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblAssignCheckRepository : IRepository<TblAssignCheck>
    {
        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblAssignCheck> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public TblAssignCheckRepository()
        {
            _AbstractRepository = new AbstractRepository<TblAssignCheck>();
        }

        #endregion

        #region Public Methods

        public void Create(TblAssignCheck entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblAssignCheck Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblAssignCheck entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

        public string GenerateControlNo()
        {
            string Str = "CHK";

            sb = new StringBuilder();
            sb.Append("select top 1 right(ControlNo,7) as NewControlNo from Tblassigncheck where left(ControlNo,3)= '" + Str + "' order by NewControlNo desc;");

            var latestAddressNo = GetControlNo(sb);

            if (latestAddressNo != null) //meron data
            {
                int NewAddressNo = int.Parse(latestAddressNo) + 1;
                return Str + NewAddressNo.ToString().PadLeft(7, '0');
            }
            else //wala
            {
                return Str  + "0000001";
            }
        }

        public string GetControlNo(StringBuilder sb)
        {  
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public IList<TblAssignCheck> GetAssignedCheckByBankAcctNo(string AcctNo, string TypeOfPayment)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select * from Tblassigncheck where BankAcctNo='" + AcctNo + "' and TypeOfPayment='" + TypeOfPayment + "' and RemainingQty > 0 ");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblAssignCheck>(sb.ToString()).ToList();
            }
        }

        public string GetControlNoCheckByBankAcctNo(string CheckNo, string BankAcctNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select top 1 ControlNo from TblAssignCheck where '" + CheckNo + "' between DocStart and DocEnd and BankAcctNo ='" + BankAcctNo + "' order by AuditDate asc");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public int GetCheckTotalQtyByAcctNo(string APVNo, string TypeOfPayment)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select top 1 RemainingQty from TblAssignCheck where BankAcctNo=(select AccountNumber from TblInvoiceHdr where InvoiceNo='" + APVNo + "') and TypeOfPayment='" + TypeOfPayment + "' and RemainingQty > 0 order by Auditdate asc");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public int GetSumOfRemainingQtyByAPVNo(string APVNo, string TypeOfPayment)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select ISNULL(sum(RemainingQty),0) from TblAssignCheck where BankAcctNo=(select AccountNumber from TblInvoiceHdr where InvoiceNo='" + APVNo + "') and TypeOfPayment='" + TypeOfPayment + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetControlNoByBankAcctNo_PaymentType(string TypeOfPayment, string AccountNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select top 1 ControlNo from TblAssignCheck where TypeOfPayment='" + TypeOfPayment +"' and BankAcctNo='" + AccountNo +"' and RemainingQty > 0 order by AuditDate asc ");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateQtyByCtrlNo(string _CtrlNo)
        {
            sb = new StringBuilder();
            sb.Append("update TblAssignCheck set RemainingQty=RemainingQty-1  where ControlNo='" + _CtrlNo +"' ");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

    }
}
