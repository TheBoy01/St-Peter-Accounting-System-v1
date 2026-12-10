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

namespace SPASv1.Repository.Repository
{
    public class TblPaymentRequestHdrRepository : IRepository<TblPaymentRequestHdr>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblPaymentRequestHdr> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public TblPaymentRequestHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPaymentRequestHdr>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(TblPaymentRequestHdr entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(TblPaymentRequestHdr entityNewVal)
        {
            var OldEntity = this.Read(entityNewVal.RequestNo);

            if (OldEntity.EditDate < entityNewVal.EditDate)
            {
                entityNewVal.AuditUser = OldEntity.AuditUser;
                entityNewVal.AuditDate = OldEntity.AuditDate;

                _AbstractRepository.Update(entityNewVal);
            }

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

        public TblPaymentRequestHdr Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<TblPaymentRequestHdr> ReadListPaymentByReqNo(string PrimaryKey)
        {
            sb = new StringBuilder();
            sb.Append("Select *  from TblPaymentRequestHdr where RequestNo='" + PrimaryKey + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblPaymentRequestHdr>(sb.ToString()).ToList();
            }
        }


        public IList<TblPaymentRequestHdr> LookUpPaymentRequestHdr(string SearchType, string SearchString, string DeptCode)
        {
            sb = new StringBuilder();

            if (DeptCode == "FINACC")
            {
                switch (SearchType)
                {
                    case "VendorID":
                        sb.Append("Select *  from TblPaymentRequestHdr where VendorID like '%" + SearchString + "%'");
                        break;

                    case "RequestNo":
                        sb.Append("Select *  from TblPaymentRequestHdr where RequestNo like '%" + SearchString + "%'");
                        break;

                    case "Reference":
                        sb.Append("Select *  from TblPaymentRequestHdr where Reference like '%" + SearchString + "%'");
                        break;
                } 
            }
            else
            {
                switch (SearchType)
                {
                    case "VendorID":
                        sb.Append("Select *  from TblPaymentRequestHdr where VendorID like '%" + SearchString + "%' and DeptCode='" + DeptCode +"'");
                        break;

                    case "RequestNo":
                        sb.Append("Select *  from TblPaymentRequestHdr where RequestNo like '%" + SearchString + "%' and DeptCode='" + DeptCode + "'");
                        break;

                    case "Reference":
                        sb.Append("Select *  from TblPaymentRequestHdr where Reference like '%" + SearchString + "%' and DeptCode='" + DeptCode + "'");
                        break;
                } 
            }
             
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblPaymentRequestHdr>(sb.ToString()).ToList();
            }
        }

        #endregion

        public string GetLatestRequestNo()
        {
            string YearMonth = DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(RequestNo,6) as NewRequestNo from TblPaymentRequestHdr where left(RequestNo,5)= '" +  YearMonth + "' order by NewRequestNo desc;");

            var latestRequestNo = GenerateRequestNo(sb);
               
            if (latestRequestNo != null) //meron data
            {
                int NewRequestNo = int.Parse(latestRequestNo) + 1;
                return YearMonth + "-" + NewRequestNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        public string GenerateRequestNo(StringBuilder sb)
        {
            //StringBuilder sb = new StringBuilder();

            using (_compContext = new DBContext())
            {

                return _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public IList<qryPaymentRequestList> readEncodedPaymentRequest(string EmpCode, string UserPosCode, string DeptCode)
        {
            sb = new StringBuilder();

            sb.Append("Exec sp_ReadEncodedRequestList '" + EmpCode + "','FA', '" + UserPosCode + "', '" + DeptCode + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryPaymentRequestList>(sb.ToString()).ToList();
            }
        }

        public IList<qryUploadedRequestList> readUploadedBatchRequest(string EmpCode, string UserPosCode, string DeptCode)
        {
            sb = new StringBuilder();

            sb.Append("Exec sp_ReadUploadedBatchRequest '" + EmpCode + "','FA', '" + UserPosCode + "', '" + DeptCode + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryUploadedRequestList>(sb.ToString()).ToList();
            }
        }

        public void UpdateApproveStatusByRequestNo(string RequestNo, DateTime CurrentDate, ref bool success)
        {
            try
            {
                sb = new StringBuilder();

                sb.Append("Update TblPaymentRequestHdr set RequestStatus='APP' where RequestNo ='" + RequestNo + "' ");
                using (_compContext = new DBContext())
                { 
                    _compContext.Database.ExecuteSqlCommand(sb.ToString());
                    success = true;
                }
            }
            catch (TimeoutException)
            {
                success = false;
            }
        }


        public void UpdateRequestStat(string Reference, DateTime _CurrentDate,ref bool success, string Status, string Empcode, string VendorID)
        {
            try
            {
                sb = new StringBuilder();
                //sb.Append("Update TblPaymentRequestHdr set RequestStatus='" + Status + "',EditDate='" + _CurrentDate + "',EditUser='" + Empcode + "' where Reference='" + Reference + "' and VendorID='" + VendorID + "'");
                
                sb.Append("Update TblPaymentRequestHdr set RequestStatus='" + Status + "' where Reference='" + Reference + "' and VendorID='" + VendorID + "'");
                
                using (_compContext = new DBContext())
                {
                    _compContext.Database.ExecuteSqlCommand(sb.ToString());
                    success = true;
                }
            }
            catch (TimeoutException)
            {
                success = false;
            }
        }


        public void DenyStatusByRequestNo(string RequestNo, DateTime CurrentDate, ref bool success)
        {
            try
            {
                sb = new StringBuilder();

                sb.Append("Update TblPaymentRequestHdr set RequestStatus='DN' where RequestNo ='" + RequestNo + "' ");
                using (_compContext = new DBContext())
                {
                    _compContext.Database.ExecuteSqlCommand(sb.ToString());
                    success = true;
                }
            }
            catch (TimeoutException)
            {
                success = false;
            }
        }

        public qryGetInvoiceInfoByRef GetInvoiceInfoByCreated_InvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();

            sb.Append("Exec sp_GetInvoiceInfoByInvoice '" + InvoiceNo + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryGetInvoiceInfoByRef>(sb.ToString()).FirstOrDefault();
            }
        }

        public qryGetInvoiceInfoByRef GetInvoiceInfoByRefNo(string PRNo)
        {
            sb = new StringBuilder();

            sb.Append("Exec sp_GetInvoiceInfoByReferenceNo '" + PRNo + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryGetInvoiceInfoByRef>(sb.ToString()).FirstOrDefault();
            }
        }

        public string New_CheckPRReference(string Reference, string VendorID)
        {
            sb = new StringBuilder();

            //sb.Append("Select Reference from tblPaymentRequestHdr where Reference='" + Reference + "' and VendorID='" + VendorID + "' and RequestStatus != 'DE' and RequestStatus != 'DN'");
            sb.Append("Select Reference from tblPaymentRequestHdr where Reference='" + Reference.TrimStart().TrimEnd() + "' and RequestStatus != 'DE' and RequestStatus != 'DN' and RequestStatus != 'VO' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
         
        public string GetInvoiceTypeByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select InvoiceType from TblPaymentRequestHdr a ");
            sb.Append("inner join TblInvoiceHdr b on a.RequestNo = b.ReferenceNo ");
            sb.Append("inner join TblPaymentHdr c on b.InvoiceNo = c.InvoiceNo ");
            sb.Append("where c.PaymentNumber='" + PaymentNo + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string CheckReference(string Reference)
        {
            sb = new StringBuilder();
            sb.Append("select RequestNo from TblPaymentRequestHdr where Reference='" + Reference.TrimStart().TrimEnd() + "' and RequestStatus != 'DE' and RequestStatus != 'DN'  and RequestStatus != 'VO' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryEncodedRequestList> ReadPRListEncodedByUser(string EmpCode, qryRequestListCriteria _qryRequestList, string UserPosCode, string _DeptCode)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadPaymentRequestList '" + EmpCode + "','" + _qryRequestList.StartDate + "','"
                                                         + _qryRequestList.EndDate + "','" + _qryRequestList.ClassID + "','" + UserPosCode + "','" + _DeptCode + "', '" + _qryRequestList.DeptCode.ToUpper() +"'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryEncodedRequestList>(sb.ToString()).ToList();
            }
        }

        public string Update_CheckPRReference(string Reference, string VendorID, string RequestNo)
        {
            sb = new StringBuilder();

            sb.Append("Select Reference from tblPaymentRequestHdr where Reference='" + Reference.TrimStart().TrimEnd() + "' and RequestNo != '" + RequestNo + "' and RequestStatus != 'DE' and RequestStatus != 'DN' and RequestStatus != 'VO' ");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateToDeleteByReqNo(string RequestNo, string Empcode, DateTime _Date)
        {
            sb = new StringBuilder();

            sb.Append("UPDATE tblPaymentRequestHdr set RequestStatus='DE',EditUser='" + Empcode + "',EditDate='" + _Date + "' where RequestNo='" + RequestNo + "'");

            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string GetReferenceByPRNo(string PRNo)
        {
            sb = new StringBuilder();

            sb.Append("Select Reference from TblPaymentRequestHdr where RequestNo='" + PRNo + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetRequestNoByRefAndVendorID(string RefNo, string VendorID)
        {
            sb = new StringBuilder();

            sb.Append("Select RequestNo from TblPaymentRequestHdr where VendorID='"+VendorID+"' and Reference='" + RefNo + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetRequestNoByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder(); // top1 para sure/ pero icheck parin dapat hindi magdoble
            sb.Append("select top 1 a.RequestNo from TblPaymentRequestHdr a ");
            sb.Append("inner join TblInvoiceHdr b on a.Reference = b.ReferenceNo ");
            sb.Append("where  ");
            sb.Append("a.VendorID = b.VendorID and b.InvoiceNo='" + InvoiceNo +"'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateRequestStatByRequestNo(string RequestNo,string Status,DateTime EditDate,string EditUser)
        {
            sb = new StringBuilder();
            sb.Append("Update TblPaymentRequestHdr set RequestStatus='" + Status + "' where RequestNo='" + RequestNo + "'");
            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<qryBatchPaymentRequestList> readPRListUploadedByUser(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadBatchPaymentRequestList '"+ EmpCode +"'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryBatchPaymentRequestList>(sb.ToString()).ToList();
            }
        }

        public IList<qryPopupRequestList> GetListRequestByBatchName(string SelectedBatchFilename)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPopUpRequestsByBatchFileName '" + SelectedBatchFilename.ToUpper() + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryPopupRequestList>(sb.ToString()).ToList();
            }
        }

        public IList<qryUploadedRequestList> GetReprintPaymentRequestList_Uploaded(qryReprintCriteria qryReprintCriteria, string EmpCode, string _DeptCode, string _POSCode)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadReprintUploadedPR '" + EmpCode + "','" + _POSCode + "','" + _DeptCode + "','" + qryReprintCriteria.StartDate + "','" + qryReprintCriteria.EndDate + "','" + qryReprintCriteria .ClassID + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryUploadedRequestList>(sb.ToString()).ToList();
            }
        }



        public IList<qryEncodedRequestList> GetReprintPaymentRequestList_Encoded(qryReprintCriteria qryReprintCriteria, string EmpCode, string _DeptCode, string _POSCode)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadReprintEncodedPR '" + EmpCode + "','" + _POSCode + "','" + _DeptCode + "','" + qryReprintCriteria.StartDate + "','" + qryReprintCriteria.EndDate + "','" + qryReprintCriteria.ClassID + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryEncodedRequestList>(sb.ToString()).ToList();
            }
        }


        public int GetPaymentTypeByRequestNo(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("select RequestType from TblPaymentRequestHdr where RequestNo= '" + RequestNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public qryPopPRAuthInfo GetPopPRAuthInfo(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadPopPRAuthInfo '" + RequestNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryPopPRAuthInfo>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetVendorATCByRequestNo(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("select VendorATC from TblPaymentRequestHdr where RequestNo= '" + RequestNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public decimal GetAmountByRequestNo(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("select AmountDue from TblPaymentRequestHdr where RequestNo= '" + RequestNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetAuditUserByReqNo(string _requestNo)
        {
            sb = new StringBuilder();
            sb.Append("select AuditUser from TblPaymentRequestHdr where RequestNo='" + _requestNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public bool IsValidToSendNotif(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("select dbo.IsValidForPRNotif('" + RequestNo + "')");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}

