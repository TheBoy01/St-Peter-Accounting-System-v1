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

namespace SPASv1.Repository.Repository
{
    public class TblInvoiceHdrRepository : IRepository<TblInvoiceHdr>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblInvoiceHdr> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public TblInvoiceHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblInvoiceHdr>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(TblInvoiceHdr entity)
        {
            bool _Created = false;
            while (!_Created)
            {
                try
                {
                    if (!string.IsNullOrEmpty(CheckRefNo(entity.ReferenceNo)))
                    {
                        throw new Exception("Reference No: " + entity.ReferenceNo +" is already inserted. Please contact your administrator.");
                    }
                    entity.InvoiceNo = GenerateInvoiceNo();
                    _AbstractRepository.Insert(entity);
                    _Created = true;
                }
                catch (Exception ex)
                {
                    if (!string.IsNullOrEmpty(ex.InnerException.InnerException.Message))
                    {
                        if (ex.InnerException.InnerException.Message.Contains("Violation of PRIMARY KEY"))
                        {
                            continue;
                        }
                    }
                    throw new Exception(ex.Message); 
                }
            }
        }

        public void Update(TblInvoiceHdr entityNewVal)
        {
            var oldEntity = this.Read(entityNewVal.InvoiceNo);

            if (oldEntity.EditDate < entityNewVal.EditDate)
            {
                entityNewVal.AuditUser = oldEntity.AuditUser;
                entityNewVal.AuditDate = oldEntity.AuditDate;

                _AbstractRepository.Update(entityNewVal);
            } 

            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        } 

        #endregion

        #region Public Functions

        public TblInvoiceHdr Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public TblInvoiceHdr Read(object PrimaryKey, object PrimaryKey2)
        {
            return _AbstractRepository.GetByCompositeID(PrimaryKey, PrimaryKey2);
        }

        public IList<TblInvoiceHdr> InvoiceHdrList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from TblInvoiceHdr");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblInvoiceHdr>(sb.ToString()).ToList();
            }
        }

        #endregion 

        public string GenerateInvoiceNo()
        {
            //string YearMonth = DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");
            string APV = "";

            sb = new StringBuilder();
            sb.Append("select top 1 right(InvoiceNo,10) as NewInvoiceNo from TblInvoiceHdr  order by NewInvoiceNo desc;");
            string latestInvoiceNo = string.Empty;

             using (_compContext = new DBContext())
            {
                  latestInvoiceNo = _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestInvoiceNo != null) //meron data
            {
                int NewInvoiceNo = int.Parse(latestInvoiceNo) + 1;
                //return YearMonth + "-" + NewInvoiceNo.ToString().PadLeft(6, '0');
                return  NewInvoiceNo.ToString().PadLeft(10, '0');
            }
            else //wala
            {
                return APV + "0000000001";
            }
        }

        public IList<qryInvoiceLookUp> GetSelectedColInvoiceList(string SearchBy, string SearchString)
        {
            sb = new StringBuilder();

            sb.Append("select ");
            sb.Append("a.InvoiceNo, ");
            sb.Append("a.InvoiceDate, ");
            sb.Append("Vendor.DisplayName as [VendorName], ");
            sb.Append("a.CheckName as [CheckName], ");
	        sb.Append("a.ReferenceNo, ");
	        sb.Append("a.Status, ");
	        sb.Append("a.VendorID, ");
	        sb.Append("a.AmountDue, ");
	        sb.Append("a.Remarks, ");
	        sb.Append("b.FirstName as [Username], ");
	        sb.Append("c.RequestDesc as [ClassID], ");
            sb.Append("ISNULL(Py.PaymentStatus,'') as PaymentStatus ");

            sb.Append("from TblInvoiceHdr a  ");
            sb.Append("inner join SPAS.[dbo].TblEmployee b on a.AuditUser=b.EmpCode ");
            sb.Append("inner join RefPaymentRequestType c on a.ClassID=c.RequestType ");
            sb.Append("inner join Tblvendor Vendor on Vendor.VendorID=a.VendorID ");
            sb.Append("outer Apply (select top 1 Payment.PaymentStatus from TblPaymentHdr  Payment where Payment.InvoiceNo=a.invoiceno and payment.PaymentStatus != 'VOID' order by AuditDate asc) Py  ");

            switch (SearchBy.ToUpper())
            {
                case "VENDOR NAME":
                    sb.Append("where Vendor.DisplayName like '%" + SearchString + "%'")
                        ;
                    break;
                case "APV NO.":
                    sb.Append("where a.InvoiceNo like '%" + SearchString + "%'");
                    break;
                case "REMARKS":
                    sb.Append("where a.Remarks like '%" + SearchString + "%'");
                    break;
                case "CLASS ID":
                    sb.Append("where c.RequestDesc like '%" + SearchString + "%'");
                    break;
                case "USERNAME":
                    sb.Append("where b.FirstName like '%" + SearchString + "%'");
                    break;
            }
 
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryInvoiceLookUp>(sb.ToString()).ToList();
            }
        }

        public string GetInvoiceNo(string RequestNo)
        {
            try
            {
                sb = new StringBuilder();

                sb.Append("select InvoiceNo from TblInvoiceHdr where ReferenceNo='" + RequestNo + "'");

                using (var _context = new DBContext())
                {
                    return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
                }
            }
            catch (NullReferenceException)
            {
                return null;
            }
        }
         
        public IList<qryPostingInvoiceList> GetInvoiceList()
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadInvoiceList");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPostingInvoiceList>(sb.ToString()).ToList();
            }
        }
         
        public void InvoiceUpdatAsPosted(string InvoiceNo, string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("update TblInvoiceHdr set Status='POSTED',EditUser='" + EmpCode + "',EditDate=GETDATE() where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string SelectRefNoByRefNo(string RefNo)
        {
            sb = new StringBuilder();
            sb.Append("select ReferenceNo from TblInvoiceHdr where ReferenceNo='" + RefNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetAmountDueByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select AmountDue from TblInvoiceHdr where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetInvDisbursementAmountByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select Disbursement from TblInvoiceHdr where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryPostingInvoiceList> GetInvoiceListForPosting(qryInvoicePosting _qryInvoicePosting)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadInvoiceListForPosting '" + _qryInvoicePosting.StartDate + "', '" + _qryInvoicePosting.EndDate + "', '" + _qryInvoicePosting.UserName+ "', ");
            sb.Append("'"+ _qryInvoicePosting.Payee + "', '" + _qryInvoicePosting.ClassID + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPostingInvoiceList>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentListingList> GetPaymentListingList(qryListing _qryListing)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentListingList '" + _qryListing.StartDate + "', " + "'" + _qryListing.EndDate + "', " + "'" + _qryListing.ClassID + "'");

            //var _context = new DBContext();
            //return _context.Database.SqlQuery<qryPaymentListingList>(sb.ToString()).ToList();
            using (var _context = new DBContext())
            {
               
                //try
                //{ 
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryPaymentListingList>(sb.ToString()).ToList();

                //}
                //catch (Exception)
                //{
                    //return _context.Database.SqlQuery<qryPaymentListingList>(sb.ToString()).ToList();
                //}
            }
           
        }

        public void UpdatePaymentListing(string AccountNo, int PaymentTypeID, string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Update TblInvoiceHdr set AccountNumber='" + AccountNo + "',PaymentType='"+PaymentTypeID+"' where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<qryTaxListingReport> GetInvoiceTaxInfoList(qryInvoiceWitholdingTax _qryInvoiceWitholdingTax, string CurrentUser)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetWitholdingTax_2307_List '" + _qryInvoiceWitholdingTax.StartDate + "', '" + _qryInvoiceWitholdingTax.EndDate + "', " + "'" + _qryInvoiceWitholdingTax.ClassID + "', " + "'" + _qryInvoiceWitholdingTax.User + "','"+ CurrentUser+"'");
            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryTaxListingReport>(sb.ToString()).ToList();
            }
        }
        
        public IList<qryPostedInvoiceList> GetPostedInvoiceList(int TypeofPayment, qryPaymentsTransactionCriteria _qryPaymentsTransactionCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPostedInvoiceList '" + _qryPaymentsTransactionCriteria.StartDate + "','" + _qryPaymentsTransactionCriteria.EndDate + "','" + _qryPaymentsTransactionCriteria.FormOfPayment + "','" + TypeofPayment +  "','" + _qryPaymentsTransactionCriteria.VendorName + "'");

            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryPostedInvoiceList>(sb.ToString()).ToList();
            }
        }

        public IList<qryPostedInvoiceList> GetPostedInvoiceList_PDC(int TypeofPayment,string APVNo, string PayeeName)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPostedInvoiceList_PDC '" + APVNo + "','" + PayeeName + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPostedInvoiceList>(sb.ToString()).ToList();
            }
        }
         

        public string GetReferenceNoByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select ReferenceNo from TblInvoiceHdr where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
         
        public string GetReferenceNoByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select ReferenceNo from TblInvoiceHdr a ");
            sb.Append("Inner join TblPaymentHdr b on a.InvoiceNo=b.InvoiceNo ");
            sb.Append("where b.PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckRefNo(string RefNo)
        {
            sb = new StringBuilder();
            sb.Append("Select ReferenceNo from TblInvoiceHdr where ReferenceNo='" + RefNo.TrimStart().TrimEnd() + "'"); //"' and Status != 'VOID' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckRefNoByRefAndVendorID(string RefNo)
        {
            sb = new StringBuilder();
            sb.Append("Select ReferenceNo from TblInvoiceHdr where ReferenceNo='" + RefNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string GetVendorIDByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select VendorID from TblInvoiceHdr where InvoiceNo ='" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetCheckNameByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select CheckName from TblInvoiceHdr where InvoiceNo ='" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryMISP_InvoiceList> GetMISP_InvoiceList()
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetMISP_Invoice");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryMISP_InvoiceList>(sb.ToString()).ToList();
            }
        }

        public IList<qryVendorIDAndName> GetInvoiceVendorList()
        {
            sb = new StringBuilder();
            sb.Append("select distinct a.VendorID, ");
            sb.Append("case ");
            sb.Append("when ((d.FirstName = null) or (d.FirstName = ' ') and (d.MiddleName = null) or (d.MiddleName = ' ')  ");
            sb.Append("and (d.LastName = null) or (d.LastName = ' '))  then d.CompanyName  ");
            sb.Append("when ((MiddleName = null) or (MiddleName = ' ')) then concat(FirstName, ' ', LastName)  ");
            sb.Append("when ((LastName = null) or (LastName = ' ')) then concat(FirstName, MiddleName, ' ')  ");
            sb.Append("else (  ");
            sb.Append("case  ");
            sb.Append("when(len(d.MiddleName) = 1) then concat(d.FirstName,' ',d.MiddleName,'. ',d.LastName)  ");
            sb.Append("else concat(d.FirstName,' ', d.MiddleName,' ', d.LastName) end)  ");
            sb.Append("end AS VendorName  ");
            sb.Append("from TblInvoiceHdr a  ");
            sb.Append("inner join TblVendor d on a.VendorID=d.VendorID ");
            sb.Append("left join TblMISP b on a.InvoiceNo=b.InvoiceNo ");
            sb.Append("left join TblPaymentHdr f on a.invoiceno = f.invoiceno ");
            sb.Append("where ");
            sb.Append("a.Status='POSTED' and b.InvoiceNo is null and  f.InvoiceNo is null");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryVendorIDAndName>(sb.ToString()).ToList();
            }
        }

        public List<string> GetReportUsers(string CompanyCode)
        {
            sb = new StringBuilder();
            sb.Append("select distinct ");
            sb.Append("b.FirstName ");
            sb.Append("from "+ CompanyCode +".[dbo].TblInvoiceHdr a ");
            sb.Append("inner join SPAS.[dbo].TblEmployee b on a.AuditUser = b.EmpCode and b.Active=1");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public List<qryUserList> readRefUsernames(string CompanyCode)
        {
            sb = new StringBuilder();
            //sb.Append("select distinct  b.FirstName,a.AuditUser as [EmpCode] from "+ CompanyCode +".[dbo].TblInvoiceHdr a ");
            //sb.Append("inner join SPAS.[dbo].TblEmployee b on a.AuditUser=b.EmpCode where a.Status = 'NEW'");
            sb.Append("select distinct LastName + ' ' + LEFT( FirstName,1) as [FirstName],EmpCode from TblEmployee where  Active=1 and EmpCode in (select distinct AuditUser from " + CompanyCode + ".dbo.TblInvoiceHdr)" );

            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<qryUserList>(sb.ToString()).ToList();
            }
        }

        public IList<qryInvoice_TransStat> GetInvoiceTransStat_List_Invoice(qryInvoiceTransaction _qryInvoiceTransaction)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_Get_InvoiceTransactionStat_Invoice '"+ _qryInvoiceTransaction.StartDate + "'," + "'" + _qryInvoiceTransaction.EndDate + "', ");
            sb.Append("'" + _qryInvoiceTransaction.UserName + "'," + "'" + _qryInvoiceTransaction.Reference + "'," + "'" + _qryInvoiceTransaction.Payee + "', ");
            sb.Append("'" + _qryInvoiceTransaction.ClassID + "'," + "'" + _qryInvoiceTransaction.Status + "'," + "'" + _qryInvoiceTransaction.Reason + "'");
            using (var _compContext = new DBContext())
            {
                var objectContext = (_compContext as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _compContext.Database.SqlQuery<qryInvoice_TransStat>(sb.ToString()).ToList();
            }
        }

        public List<qryVendorName> InvoiceTransStat_GetVendorList()
        {
            sb = new StringBuilder();
            sb.Append("select distinct d.DisplayName AS VendorName, d.DisplayName AS VendorNameValue from tblInvoiceHdr a  inner join tblvendor d on a.VendorID=d.VendorID; ");
            //sb.Append("when ((d.FirstName = null) or (d.FirstName = ' ') and (d.MiddleName = null) or (d.MiddleName = ' ')  ");
            //sb.Append("and (d.LastName = null) or (d.LastName = ' '))  then d.CompanyName ");
            //sb.Append("when ((MiddleName = null) or (MiddleName = ' ')) then concat(FirstName, ' ', LastName) ");
            //sb.Append("when ((LastName = null) or (LastName = ' ')) then concat(FirstName, MiddleName, ' ') ");
            //sb.Append("else ( ");
            //sb.Append("case ");
            //sb.Append("when(len(d.MiddleName) = 1) then concat(d.FirstName,' ',d.MiddleName,'. ',d.LastName) ");
            //sb.Append("else concat(d.FirstName,' ', d.MiddleName,' ', d.LastName) end) ");
            //sb.Append("end AS VendorName, ");
            //sb.Append("case ");
            //sb.Append("when ((d.FirstName = null) or (d.FirstName = ' ') and (d.MiddleName = null) or (d.MiddleName = ' ')  ");
            //sb.Append("and (d.LastName = null) or (d.LastName = ' '))  then d.CompanyName ");
            //sb.Append("when ((MiddleName = null) or (MiddleName = ' ')) then concat(FirstName, ' ', LastName) ");
            //sb.Append("when ((LastName = null) or (LastName = ' ')) then concat(FirstName, MiddleName, ' ') ");
            //sb.Append("else ( ");
            //sb.Append("case ");
            //sb.Append("when(len(d.MiddleName) = 1) then concat(d.FirstName,' ',d.MiddleName,'. ',d.LastName) ");
            //sb.Append("else concat(d.FirstName,' ', d.MiddleName,' ', d.LastName) end) ");
            //sb.Append("end AS VendorNameValue ");

            //sb.Append("from tblInvoiceHdr a  ");

            //sb.Append("inner join tblvendor d on a.VendorID=d.VendorID; ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryVendorName>(sb.ToString()).ToList();
            }
        }

        public IList<qryInvoice_TransStat> GetInvoiceTransStat_List_Payment()
        {
            sb = new StringBuilder();
            sb.Append("exec sp_Get_InvoiceTransactionStat_Payment");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryInvoice_TransStat>(sb.ToString()).ToList();
            }
        }

        public IList<qryUserList> Get_InvoiceTransStat_UserList()
        { 
            sb = new StringBuilder();
            sb.Append("select  ");
            sb.Append("distinct  ");
            sb.Append("g.LastName + ' '  + LEFT(g.FirstName, 1) as [FirstName],a.AuditUser as [EmpCode] ");
            sb.Append("from  ");
            sb.Append("tblinvoicehdr a ");
            sb.Append("left join TblPaymentHdr e on a.invoiceno = e.invoiceno ");
            sb.Append("left join TblMISP f on a.InvoiceNo=f.InvoiceNo ");
            sb.Append("inner join SPAS.[dbo].TblEmployee g on a.AuditUser=g.EmpCode and g.Active=1 ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryUserList>(sb.ToString()).ToList();
            }
        }


        public string GetFOPByInvoiceNo(string item)
        {
            sb = new StringBuilder();
            sb.Append("select ");
            sb.Append("e.PaymentDesc + ' - ' ");
            sb.Append("+ (select c.BankCode + ':' + RIGHT(c.AccountNo,3) + ':' + d.BranchDesc ");
            sb.Append("from RefBankAccount c INNER JOIN refbankbranch d on c.BranchCode=d.BranchCode where c.AccountNo=f.AccountNumber ");
            sb.Append("and c.PaymentType=e.PaymentDesc )TypeOfPayment  ");
            sb.Append("from TblInvoiceHdr f ");
            sb.Append("Inner join RefPaymentType e on f.PaymentType = e.PaymentID ");
            sb.Append("where f.InvoiceNo='"+ item + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetRemarksByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select Remarks From TblInvoiceHdr where InvoiceNo='"+InvoiceNo+"'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string GetAccountNoByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select AccountNumber ");
            sb.Append("from TblInvoiceHdr ");
            sb.Append("where InvoiceNo='"+InvoiceNo+"'"); 
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryVoidAPV>  GetAPVListForVoid(qryVoidAPVCriteria qryVoidAPVCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetInvoiceList_Void '" + qryVoidAPVCriteria.StartDate + "','" + qryVoidAPVCriteria.EndDate + "','" + qryVoidAPVCriteria.ClassID + "','" + qryVoidAPVCriteria.UserName+ "','" + qryVoidAPVCriteria.Status +"' ");
            using (var _compContext = new DBContext())
            {

                var objectContext = (_compContext as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _compContext.Database.SqlQuery<qryVoidAPV>(sb.ToString()).ToList();
            }
        }

        public string GetAPVStatusByAPVNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("select Status From TblInvoiceHdr where InvoiceNo= '"+APVNo+"'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public void InvoiceUpdatAsVOID(string InvoiceNo, string EmpCode,DateTime _ServerDate)
        {
            sb = new StringBuilder();
            sb.Append("update TblInvoiceHdr set Status='VOID',EditUser='" + EmpCode + "',EditDate='" + _ServerDate + "' where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string GetInvoiceTypeByAPVNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceType From TblInvoiceHdr where InvoiceNo= '" + APVNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public DateTime GetInvoiceDateByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceDate From TblInvoiceHdr where InvoiceNo= '" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckInvoiceNoByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceNo From TblInvoiceHdr where InvoiceNo= '" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void ReUseAPV(string InvoiceNo, string EmpCode, DateTime EditDate)
        {
            sb = new StringBuilder();
            sb.Append("update TblInvoiceHdr set Status='NEW',EditUser='" + EmpCode + "',EditDate='" + EditDate + "' where InvoiceNo='" + InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string GetInvoiceNoByRequestNo(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceNo from TblInvoiceHdr a ");
            sb.Append("inner join TblPaymentRequestHdr b on a.ReferenceNo=b.Reference and a.VendorID=b.VendorID ");
            sb.Append("where b.RequestNo='" + RequestNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryPopPRAPVInfo> GetPopPRAPVInfoByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadPopPRAPVInfo '" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryPopPRAPVInfo>(sb.ToString()).ToList();
            }
        }

        public int GetPaymentTypeByInvoiceNo(string _SelectTopOneInvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentType from TblInvoiceHdr where InvoiceNo='" + _SelectTopOneInvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetAccountNoByAPVNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("Select AccountNumber from TblInvoiceHdr where InvoiceNo='" + APVNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetPaymentTypeDescByAPVNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("select b.PaymentDesc From TblInvoiceHdr a inner join RefPaymentType b on a.PaymentType=b.PaymentID where a.InvoiceNo='" + APVNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public int GetClassIDByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select ClassID from TblInvoiceHdr where InvoiceNo='" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<qryPurchaseJournalPerTrx> GetPJPerTrx(qryRptManagerCriteria qryRptManagerCriteria)
        {
            sb = new StringBuilder();
            sb.Append(" Exec sp_RptPurchaseJournal '" + qryRptManagerCriteria.StartDate +"','" + qryRptManagerCriteria.EndDate +"' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryPurchaseJournalPerTrx>(sb.ToString()).ToList();
            }
        }

        public string GetInvoiceTypeByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceType from TblInvoiceHdr ");
            sb.Append("where InvoiceNo='" + InvoiceNo + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckCSPByBatch(string BatchName)
        {
            sb = new StringBuilder();

            sb.Append("select ReferenceNo From TblInvoiceHdr where ReferenceNo='" + BatchName + "' and ClassID=2 AND Status != 'VOID' ");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<string> GetDistinctAuditUser()
        {
            sb = new StringBuilder();

            sb.Append("select distinct Audituser from Tblinvoicehdr");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public qry2307rpt Get2307RptByAPVNo(string APVNo)
        {
            sb = new StringBuilder();

            sb.Append("EXEC sp_Get2307ByAPVNo '" + APVNo +"'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qry2307rpt>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetNotesByAPVNo(string InvoiceNo)
        {
            sb = new StringBuilder();

            sb.Append("select Note From TblInvoiceHdr where InvoiceNo='" + InvoiceNo + "' and Status != 'VOID' ");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}

