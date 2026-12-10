using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Rules;
using SPASv1.Repository.Utility;
using System.Data;
using SPASv1.Presentation.Interfaces;
using System.Runtime.InteropServices;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

namespace SPASv1.Service.Contracts
{
    public class PaymentService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        public PaymentService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        }
        
        public IList<qryPaymentTypeBankAccounts> readCompanyPaymentsBankAccounts()
        {
            return _RepositoryUnit.RefBankAccountRepository.readCompanyPaymentsBankAccounts_ForPaymentModule();
        }

        public IList<RefPaymentRequestType> readClassID()
        {
            return _RepositoryUnit.RefPaymentRequestTypeRepository.ReadRefRequestType();
        }


        public IList<qryPaymentListingList> GetPaymentListingList(qryListing _qryListing)
        {
            IList<qryPaymentListingList> _qryPaymentnListingList = new List<qryPaymentListingList>();
            IList<qryPaymentListingList> Return_qryPaymentnListingList = new List<qryPaymentListingList>();

            _qryPaymentnListingList = _RepositoryUnit.TblInvoiceHdrRepository.GetPaymentListingList(_qryListing);

            foreach (qryPaymentListingList item in _qryPaymentnListingList)
            {
                if (Check_InvoiceDtlByInvoiceNo_AP_Others(item.InvoiceNo))
                {
                    Return_qryPaymentnListingList.Add(item);
                }
            }

            return Return_qryPaymentnListingList;
        }

        public bool Check_InvoiceDtlByInvoiceNo_AP_Others(string InvoiceNo)
        {
            // ask Sir ryan/sir Dave about AP Others not accepting in payment.
            bool _IsOk = true;
            //IList<TblInvoiceDtl> _TblInvoiceDtl = new List<TblInvoiceDtl>();
            //_TblInvoiceDtl = _RepositoryUnit.TblInvoiceDtlRepository.GetListInvoiceDtlByInvoiceNo(InvoiceNo);

            //foreach (TblInvoiceDtl item in _TblInvoiceDtl)
            //{
            //    if (item.AccountDesc == "Accounts Payable - Others" && item.Credit > 0)
            //    {
            //        _IsOk = false;
            //        break;
            //    }
            //}

            return _IsOk;
        }

        public IList<RefPaymentType> GetRefPaymentType()
        {
            return _RepositoryUnit.RefPaymentTypeRepository.PaymentTypeList();
        }

        public bool CanUpdateInvoiceTOP(string ListingInvoiceNo,string AccountNumber, int PaymentID)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.AccountNumber = AccountNumber;
            _PaymentParams.PaymentID = PaymentID;
            _PaymentParams.ListingInvoiceNo = ListingInvoiceNo;

            return _PaymentRules.CanUpdatePaymentListing(_PaymentParams);
        }

        public void UpdatePaymentListing(string AccountNo, int PaymentTypeID, string InvoiceNo, string EmpCode)
        {
            _RepositoryUnit.TblInvoiceHdrRepository.UpdatePaymentListing(AccountNo, PaymentTypeID, InvoiceNo);
            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(InvoiceNo, "INV", "EDITED", EmpCode);
        }

        public IList<qryPaymentTypeBankAccounts> readCVFOP()
        {
            return _RepositoryUnit.RefBankAccountRepository.readCVFOP();
        }

        public IList<qryPostedInvoiceList> GetCVInvoiceList(qryPaymentsTransactionCriteria _qryPaymentsTransactionCriteria)
        {
            IList<qryPostedInvoiceList> _qryPostedInvoiceList = new List<qryPostedInvoiceList>();
            IList<qryPostedInvoiceList> Return_qryPostedInvoiceList = new List<qryPostedInvoiceList>();

            _qryPostedInvoiceList = _RepositoryUnit.TblInvoiceHdrRepository.GetPostedInvoiceList(3, _qryPaymentsTransactionCriteria);

            //foreach (qryPostedInvoiceList item in _qryPostedInvoiceList)
            //{
            //    if (Check_InvoiceDtlByInvoiceNo_AP_Others(item.InvoiceNo))
            //    {
            //        Return_qryPostedInvoiceList.Add(item);
            //    }
            //}

            return _qryPostedInvoiceList;
        }

        public bool CanPost_CV(string SelectedCVInvoiceNo)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            //_PaymentParams.TransmittalTOP = CVFOP;
            //_PaymentParams.CVStat = InvoiceStat;
            _PaymentParams.SelectedInvoiceNo = SelectedCVInvoiceNo; 

            return _PaymentRules.CanPostCV(_PaymentParams);
        }

        public string CreateBatch()
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GenerateBatchNo();
        }

        public string GeneratePaymentNo()
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GeneratePaymentNo();
        }

        public void CreatePaymentHdrAndDtl(DateTime CheckDate,string _BatchNo,string _InvoiceNo, string _EmpCode, string _CIBCheckNo, RefCompany RefCompany)
        {
            string _PaymentNo = string.Empty;
            try
            {
                //HDR
                if (!string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNoByInvoiceNo(_InvoiceNo)))
                {
                    if (_RepositoryUnit.TblPaymentHdrRepository.GetActivePaymentAmount(_InvoiceNo) >= _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(_InvoiceNo))
                    {
                        throw new Exception("Cannot insert more payments for APV: " + _InvoiceNo + ". The amount has accumulated.");
                    }
                }
                _RepositoryUnit.TblPaymentHdrRepository.CreateCVPaymentHdr(CheckDate, _BatchNo,ref _PaymentNo, _EmpCode, _InvoiceNo, _CIBCheckNo); 
                //DTL
                string _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
                _RepositoryUnit.TblPaymentDtlRepository.CreateCVPaymentDtl_Debit(_PaymentDtlNo, _PaymentNo, _EmpCode, _InvoiceNo);
                _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
                _RepositoryUnit.TblPaymentDtlRepository.CreateCVPaymentDtl_Credit(_PaymentDtlNo, _PaymentNo, _EmpCode, _InvoiceNo);

                //Check Count of Payment Dtl if nagawa niya is 2 dtl per 1 payment hdr
                while (_RepositoryUnit.TblPaymentDtlRepository.CountCreatedPaymentDtlByPaymentNumber(_PaymentNo) != 2)
                {
                    _RepositoryUnit.TblPaymentDtlRepository.DeleteCreatedDtlNoByPaymentNo(_PaymentNo);
                    _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
                    _RepositoryUnit.TblPaymentDtlRepository.CreateCVPaymentDtl_Debit(_PaymentDtlNo, _PaymentNo, _EmpCode, _InvoiceNo);
                    _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
                    _RepositoryUnit.TblPaymentDtlRepository.CreateCVPaymentDtl_Credit(_PaymentDtlNo, _PaymentNo, _EmpCode, _InvoiceNo);
                    _RepositoryUnit.TblAPVBalanceRepository.RecomputeAPVBalance(_InvoiceNo);
                }

                if (RefCompany.CompanyClass.Equals("CH"))
                {
                    string _systemcode = string.Empty;
                    _systemcode = _RepositoryUnit.TblDataSourceHdrRepository.GetSystemCodeByRefNo(_RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(_InvoiceNo));
                    qryUpdateStatusAuth _qryUpdateStatusAuth = new qryUpdateStatusAuth();
                    _qryUpdateStatusAuth.PRRefNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(_InvoiceNo);
                    _qryUpdateStatusAuth.PersonID = "TREAS-PAYMENT";
                    _qryUpdateStatusAuth.StatusType = "AP";

                    Utilities.Utility.UpdateSPASv2PRStatus(_qryUpdateStatusAuth, _systemcode);
                }
            }
            catch (Exception e)
            {
                _RepositoryUnit.TblPaymentHdrRepository.Delete(_PaymentNo);
                _RepositoryUnit.TblPaymentDtlRepository.DeleteCreatedDtlNoByPaymentNo(_PaymentNo);
                throw new Exception( "Invoice No:" + _InvoiceNo + "\nError at Creating Payment \n Error Message: " + e.Message);
            }
            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(_PaymentNo, "PMT", "CREATED", _EmpCode);
        }

        public void CreateSplitPayment_Dtl(string PaymentNo, string CVInvoiceNo, string EmpCode)
        {
            try
            {
                string _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
                _RepositoryUnit.TblPaymentDtlRepository.CreateCVPaymentDtl_Debit(_PaymentDtlNo, PaymentNo, EmpCode, CVInvoiceNo);
                _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
                _RepositoryUnit.TblPaymentDtlRepository.CreateCVPaymentDtl_Credit(_PaymentDtlNo, PaymentNo, EmpCode, CVInvoiceNo);

                //Check Count of Payment Dtl if nagawa niya is 2 dtl per 1 payment hdr
                while (_RepositoryUnit.TblPaymentDtlRepository.CountCreatedPaymentDtlByPaymentNumber(PaymentNo) != 2)
                {
                    _RepositoryUnit.TblPaymentDtlRepository.DeleteCreatedDtlNoByPaymentNo(PaymentNo);
                    _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
                    _RepositoryUnit.TblPaymentDtlRepository.CreateCVPaymentDtl_Debit(_PaymentDtlNo, PaymentNo, EmpCode, CVInvoiceNo);
                    _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
                    _RepositoryUnit.TblPaymentDtlRepository.CreateCVPaymentDtl_Credit(_PaymentDtlNo, PaymentNo, EmpCode, CVInvoiceNo);
                }
            }
            catch (Exception e)
            {
                _RepositoryUnit.TblPaymentHdrRepository.Delete(PaymentNo);
                _RepositoryUnit.TblPaymentDtlRepository.DeleteCreatedDtlNoByPaymentNo(PaymentNo);
                throw new Exception("Error at Creating Payment Dtl \n Error Message: " + e.Message);
            }
        }

        public IList<qryPaymentPrintingList> GetPaymentList(bool _IsMISPSelected, qryPaymentPrinting _qryPaymentPrinting, DateTime _PaymentDate)
        {
            //IList<qryPaymentPrintingList> _qryPaymentPrintingList = new List<qryPaymentPrintingList>();
            
            //if (_IsMISPSelected)
            //{
            //    _qryPaymentPrintingList = _RepositoryUnit.TblPaymentHdrRepository.GetMISP_PaymentList(_qryPaymentPrinting, _PaymentDate);
            //}
            //else
            //{
                return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentListForPrinting(_qryPaymentPrinting, _PaymentDate);
            //}
            //return _qryPaymentPrintingList;
        }

        public Report ReadTransmittalReport(string _SelectedBatchNo, TblEmployee tblEmployee, RefCompany refCompany, string BankCode)
        {
            //ensure mo na ung string Invoice mo dito ay multiple invoice na bago ka mag cast ng report.
            string BankDesc = _RepositoryUnit.RefBankRepository.GetBankDescByBankCode(BankCode);
            Report _Report = new Report();
            _Report.WindowName = "Transmittal Report";
            _Report.ReportName = "rptTransmittalReport.rpt";
            _Report.SelectionFormula = "{TblPaymentHdr.BatchNo} IN '" + _SelectedBatchNo + "'";
            //ung stored proc mo parameter mo paisa isa lang. dpat multiple din.
            DataTable ParameterFields = new DataTable();
            RefSignatories _RefSignatories = new RefSignatories();
            _RefSignatories = _RepositoryUnit.RefSignatoriesRepository.Read("TransmittalReport");

            ParameterFields.Columns.Add("ParameterName", typeof(string));
            ParameterFields.Columns.Add("ParameterDetails", typeof(string));
            ParameterFields.Columns.Add("ParameterDataType", typeof(string));
            //formulaFields.Columns.Add("Column3", typeof(string));
            //formulaFields.Columns.Add("Column4", typeof(string));
            //formulaFields.Columns.Add("Column3", typeof(string));

            string ApprovedByPos = "AVP Treasury";

            if (_RefSignatories.ApprovedBy.Contains("-"))
            {
                ApprovedByPos = _RefSignatories.ApprovedBy.Substring(_RefSignatories.ApprovedBy.IndexOf("-") + 1);
            }

            ParameterFields.Rows.Add("CompanyDesc", refCompany.CompanyName, "string");
            ParameterFields.Rows.Add("BankDesc", BankDesc, "string");
            ParameterFields.Rows.Add("BatchNo", _SelectedBatchNo, "string");
            ParameterFields.Rows.Add("ApprovedBy", _RefSignatories.ApprovedBy, "string");
            ParameterFields.Rows.Add("ApprovedBy2", _RefSignatories.ApprovedBy2, "string");
            ParameterFields.Rows.Add("ApprovedByPos", ApprovedByPos, "string");
            //formulaFields.Rows.Add("User", tblEmployee.FirstName + " " + tblEmployee.MiddleName.Substring(0, 1) + ". " + tblEmployee.LastName, "string");

            _Report.ParameterFields = ParameterFields;
            _Report.FormulaFields = null;

            return _Report;
        }

        public Report ReadVoucherReport(string _SelectedPaymentNo, TblEmployee tblEmployee, RefCompany refCompany)
        {
            //ensure mo na ung string Invoice mo dito ay multiple invoice na bago ka mag cast ng report.

            //string _Payment_AuditUser = string.Empty;
            //_Payment_AuditUser = _RepositoryUnit.TblPaymentHdrRepository.GetAuditUserOfPaymentByPaymentNo(_SelectedPaymentNo);

            Report _Report = new Report();
            _Report.WindowName = "Voucher";
            _Report.ReportName = "rptVoucher.rpt";
            _Report.SelectionFormula = "{TblPaymentHdr.PaymentNumber} IN '" + _SelectedPaymentNo + "'";
            //ung stored proc mo parameter mo paisa isa lang. dpat multiple din.
            DataTable ParameterFields = new DataTable();
            RefSignatories _RefSignatories = new RefSignatories();
            _RefSignatories = _RepositoryUnit.RefSignatoriesRepository.Read("VoucherReport");

            ParameterFields.Columns.Add("ParameterName", typeof(string));
            ParameterFields.Columns.Add("ParameterDetails", typeof(string));
            ParameterFields.Columns.Add("ParameterDataType", typeof(string));
            //formulaFields.Columns.Add("Column3", typeof(string));
            //formulaFields.Columns.Add("Column4", typeof(string));

            ParameterFields.Rows.Add("CompanyName", "GLORY TO GOD!\n" + refCompany.CompanyName + "\nCheck Voucher", "string");
            ParameterFields.Rows.Add("CompanyAcronym", "RECEIVED FROM " + refCompany.CompanyCode + " THE SUM OF", "string");
            ParameterFields.Rows.Add("VerifiedBy", _RefSignatories.VerifiedBy, "string");
            ParameterFields.Rows.Add("RecommendedBy", _RefSignatories.RecommendedBy, "string");
            ParameterFields.Rows.Add("ApprovedBy", _RefSignatories.ApprovedBy, "string");

            _Report.ParameterFields = ParameterFields;
            _Report.FormulaFields = null; 

            return _Report;
        }

        public Report ReadTransmittalVoucherReport(string _SelectedPaymentNo, TblEmployee tblEmployee, RefCompany refCompany)
        {
            //ensure mo na ung string Invoice mo dito ay multiple invoice na bago ka mag cast ng report.

            //string _Payment_AuditUser = string.Empty;
            //_Payment_AuditUser = _RepositoryUnit.TblPaymentHdrRepository.GetAuditUserOfPaymentByPaymentNo(_SelectedPaymentNo);

            Report _Report = new Report();
            _Report.WindowName = "Transmittal Voucher";
            _Report.ReportName = "TransmittalVoucher.rpt";
            _Report.SelectionFormula = "{TblPaymentHdr.PaymentNumber} IN '" + _SelectedPaymentNo + "'";
            //ung stored proc mo parameter mo paisa isa lang. dpat multiple din.
            DataTable ParameterFields = new DataTable();
            RefSignatories _RefSignatories = new RefSignatories();
            _RefSignatories = _RepositoryUnit.RefSignatoriesRepository.Read("VoucherReport");

            ParameterFields.Columns.Add("ParameterName", typeof(string));
            ParameterFields.Columns.Add("ParameterDetails", typeof(string));
            ParameterFields.Columns.Add("ParameterDataType", typeof(string));
            //formulaFields.Columns.Add("Column3", typeof(string));
            //formulaFields.Columns.Add("Column4", typeof(string));

            ParameterFields.Rows.Add("CompanyName", "GLORY TO GOD!\n" + refCompany.CompanyName + "\nCheck Voucher", "string");
            ParameterFields.Rows.Add("CompanyAcronym", "RECEIVED FROM " + refCompany.CompanyCode + " THE SUM OF", "string");
            ParameterFields.Rows.Add("VerifiedBy", _RefSignatories.VerifiedBy, "string");
            ParameterFields.Rows.Add("RecommendedBy", _RefSignatories.RecommendedBy, "string");
            ParameterFields.Rows.Add("ApprovedBy", _RefSignatories.ApprovedBy, "string");
            //formulaFields.Rows.Add("User", tblEmployee.FirstName + " " + tblEmployee.MiddleName.Substring(0, 1) + ". " + tblEmployee.LastName, "string");

            _Report.ParameterFields = ParameterFields;
            _Report.FormulaFields = null;

            return _Report;
        }

        public Report ReadCheckReport(string _SelectedPaymentNo, TblEmployee tblEmployee, RefCompany refCompany)
        {
            Report _Report = new Report();
            _Report.WindowName = "Check";
            _Report.ReportName = "rptCheck.rpt";
            _Report.SelectionFormula = "{TblPaymentHdr.PaymentNumber} IN '" + _SelectedPaymentNo + "'";
            //ung stored proc mo parameter mo paisa isa lang. dpat multiple din.
            //DataTable formulaFields = new DataTable();
            _Report.ParameterFields = null;
            _Report.FormulaFields = null;

            if (refCompany.CompanyCode.ToUpper().Contains("SPFC"))
            {
                _Report.ReportName = "rptCheck_SPFC.rpt";
            }

            return _Report;
        }

        public void UpdateIsPrinted(string PaymentNumber)
        {
            _RepositoryUnit.TblPaymentHdrRepository.UpdateIsPrinted(PaymentNumber);
        }

        public List<qryPaymentsListByBatch> readPaymentListByBatch()
        {
             qryPaymentsListByBatch _qryPaymentsListByBatch;
             IList<qryPaymentsListByBatch> _qryPaymentsListByBatch_List = new List<qryPaymentsListByBatch>();

            List<string> BatchNoList = new List<string>();
            BatchNoList = _RepositoryUnit.TblPaymentHdrRepository.ReadPaymentBatchNoList();
          
            foreach (string BatchNo in BatchNoList)
            {
                _qryPaymentsListByBatch = new qryPaymentsListByBatch();

                _qryPaymentsListByBatch.BatchNo = BatchNo;

                List<string> _PaymentNumberList = new List<string>();
                _PaymentNumberList = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentNoListByBatchNo(BatchNo);
                foreach (string PaymentNo in _PaymentNumberList)
                {
                    _qryPaymentsListByBatch.TotalDebit += _RepositoryUnit.TblPaymentDtlRepository.SumDebitByInvoice(PaymentNo);
                    _qryPaymentsListByBatch.TotalCredit += _RepositoryUnit.TblPaymentDtlRepository.SumCreditByInvoice(PaymentNo);
                }
                _qryPaymentsListByBatch.TotalNoOfTransactions = _PaymentNumberList.Count();
                _qryPaymentsListByBatch.AuditUser = _RepositoryUnit.TblPaymentHdrRepository.GetTop1AuditUserByBatchNo(BatchNo);
                _qryPaymentsListByBatch.AuditDate = _RepositoryUnit.TblPaymentHdrRepository.GetTop1AuditDateByBatchNo(BatchNo);

                _qryPaymentsListByBatch_List.Add(_qryPaymentsListByBatch);
            }

            return _qryPaymentsListByBatch_List.ToList();
        }

        public List<qryPaymentsList> readPaymentsList(bool Posting_IsMISPSelected)
        {
            if (Posting_IsMISPSelected)
            {
                return _RepositoryUnit.TblPaymentHdrRepository.MISP_readPaymentsList();
            }
            else
            {
                return _RepositoryUnit.TblPaymentHdrRepository.readPaymentsList();
            }
        }

        //public void PostPaymentByPaymentNo(string SelectedPaymentNo,string User,string RequestStat)
        //{
        //    //List<string> DtlPaymentNo = new List<string>();
        //    //DtlPaymentNo = _RepositoryUnit.TblPaymentDtlRepository.GetPaymentDtlList(SelectedPaymentNo);
        //    //bool Success = false;
        //    //foreach (string _DtlPaymentNo in DtlPaymentNo)
        //    //{
        //    //    string LedgerNo = _RepositoryUnit.TblGeneralLedgerRepository.GenerateLedgerNo();
        //    //    _RepositoryUnit.TblGeneralLedgerRepository.PostPayment(LedgerNo, SelectedPaymentNo, User, _DtlPaymentNo);
        //    //}
        //    //_RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(SelectedPaymentNo,ref Success,RequestStat,User);
        //}

        public IList<qryPostedInvoiceList> GetTransmittal_InvoiceList(qryPaymentsTransactionCriteria _qryPaymentsTransactionCriteria)
        {
            IList<qryPostedInvoiceList> _qryPostedInvoiceList = new List<qryPostedInvoiceList>();
            IList<qryPostedInvoiceList> Return_qryPostedInvoiceList = new List<qryPostedInvoiceList>();

            _qryPostedInvoiceList = _RepositoryUnit.TblInvoiceHdrRepository.GetPostedInvoiceList(2, _qryPaymentsTransactionCriteria);

            foreach (qryPostedInvoiceList item in _qryPostedInvoiceList)
            {
                if (Check_InvoiceDtlByInvoiceNo_AP_Others(item.InvoiceNo))
                {
                    Return_qryPostedInvoiceList.Add(item);
                }
            }

            return Return_qryPostedInvoiceList;
        }

        public bool CanPost_Transmittal(string TransmittalFOP, string SelectedCVInvoiceNo)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.TransmittalTOP = TransmittalFOP;
            _PaymentParams.SelectedInvoiceNo = SelectedCVInvoiceNo;
            //_PaymentParams.InvoiceStat = InvoiceStat;

            return _PaymentRules.CanPostTransmittal(_PaymentParams);
        }

        public IList<qryPostedInvoiceList> GetCWS_InvoiceList(qryPaymentsTransactionCriteria _qryPaymentsTransactionCriteria)
        {
            IList<qryPostedInvoiceList> _qryPostedInvoiceList = new List<qryPostedInvoiceList>();
            IList<qryPostedInvoiceList> Return_qryPostedInvoiceList = new List<qryPostedInvoiceList>();

            _qryPostedInvoiceList = _RepositoryUnit.TblInvoiceHdrRepository.GetPostedInvoiceList(1, _qryPaymentsTransactionCriteria);

            foreach (qryPostedInvoiceList item in _qryPostedInvoiceList)
            {
                if (Check_InvoiceDtlByInvoiceNo_AP_Others(item.InvoiceNo))
                {
                    Return_qryPostedInvoiceList.Add(item);
                }
            }

            return Return_qryPostedInvoiceList;
        }

        public bool CanPost_CWS(string CWSTOP, string SelectedInvoiceNo)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.CWSTOP = CWSTOP;
            _PaymentParams.SelectedInvoiceNo = SelectedInvoiceNo;
            //_PaymentParams.InvoiceStat = InvoiceStat;

            return _PaymentRules.CanPostCWS(_PaymentParams);
        }

        public string GetPrintingBankCode(string Printing_AccountNo, int Printing_TypeOfPayment)
        {
            return _RepositoryUnit.RefBankAccountRepository.GetPrintingBankCode(Printing_AccountNo, Printing_TypeOfPayment);
        }

        public List<qryPaymentDtl_UBP> GetPaymentDtlByPaymentNoList(string PaymentNo)
        {
            return _RepositoryUnit.TblPaymentDtlRepository.GetPaymentDtlByPaymentNoList(PaymentNo);
        }

        //public void PostPaymentByBatchNo(string BatchNo,string User, string RequestStat)
        //{
        //    List<string> _PaymentNoList = new List<string>();
        //    _PaymentNoList = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentNoListByBatchNo(BatchNo);
        //    bool success = false;

        //    foreach (string item in _PaymentNoList)
        //    {
        //        PostPaymentByPaymentNo(item, User, RequestStat);
        //    }

        //}

        public IList<qryIssuedChequeList> GetICList()
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetICList();
        }

        public DataTable ReadExcelFile(string ICR_ExcelFile)
        {
            string SheetName = string.Empty;
            SheetName = GetSheetName(ICR_ExcelFile);
            return _RepositoryUnit.FileUploadRepository.readICRExcelFile(ICR_ExcelFile, SheetName);
        }

        private string GetSheetName(string ICR_ExcelFile)
        {
            string SheetName = string.Empty;
            Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel.Workbook excelBook = xlApp.Workbooks.Open(ICR_ExcelFile);

            //String[] excelSheets = new String[excelBook.Worksheets.Count];
            //int i = 0;
            foreach (Microsoft.Office.Interop.Excel.Worksheet wSheet in excelBook.Worksheets)
            {
                SheetName = wSheet.Name;
                break;
            }

            excelBook.Close();
            xlApp.Quit();
            Marshal.FinalReleaseComObject(xlApp);
            Marshal.FinalReleaseComObject(excelBook);
            GC.Collect();

            return SheetName;
        }

        public bool ICR_CanPostPaymentNo(string PaymentNo)
        { 
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.ICR_PaymentStat = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(PaymentNo);
            _PaymentParams.ICR_SelectedPaymentNo = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNo(PaymentNo);
            //_PaymentParams.ICR_SelectedPaymentNo = PaymentNo;


            return _PaymentRules.CanUpdateICR(_PaymentParams);
             
        }

        public void UpdateCheckNoByPaymentNumber(IList<qryICRCheckNoList> _qryICRCheckNoList, TblEmployee _TblEmployee)
        {
            foreach (qryICRCheckNoList item in _qryICRCheckNoList)
            {
                _RepositoryUnit.TblPaymentHdrRepository.UpdateCheckNoByPaymentNumber(item.PaymentNo, item.CheckNo, _TblEmployee.EmpCode);
            }
        }

        public void UpdateRequestStatusByInvoiceNo(string InvoiceNo, string RequestStat, string EmpCode)
        {
            try
            {
                string ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(InvoiceNo);
                string VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(InvoiceNo);
                string CheckPRNo = _RepositoryUnit.TblPaymentRequestHdrRepository.GetRequestNoByRefAndVendorID(ReferenceNo, VendorID);
                if (!string.IsNullOrEmpty(CheckPRNo))
                {
                    DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStatByRequestNo(CheckPRNo, RequestStat, _CurrentDate, EmpCode);
                }
            }
            catch (Exception e)
            {
                throw new Exception("Updating status error: " + e.Message);
            }
        }

        public void UpdateRequestStatByPaymentList(List<string> SelectedPaymentList,string EmpCode, string Status)
        {
            foreach (string PaymentNo in SelectedPaymentList)
            { 
                string ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(PaymentNo);
                //string InvoiceType = _RepositoryUnit.TblPaymentRequestHdrRepository.GetInvoiceTypeByPaymentNo(PaymentNo);

                //if (InvoiceType == "PR")
                //{
                    bool Success = false;
                    string VendorID = string.Empty;
                    VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(PaymentNo);
                    DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(ReferenceNo, _CurrentDate, ref Success, Status, EmpCode, VendorID);
                     
                    if (!Success)
                    {
                        throw new Exception("Connection Timeout. Please contact your administrator.");
                    }
                //}
            }
        }

        public IList<qryPaymentTypeBankAccounts> GetPrintingTOP_ByDate(bool IsMISP_Selected,DateTime PaymentDate)
        {
            //if (IsMISP_Selected)
            //{ 
            //    return _RepositoryUnit.TblPaymentHdrRepository.GetPrintingTOP_ByDate_MISP(PaymentDate); 
            //}
            //else
            //{
                return _RepositoryUnit.TblPaymentHdrRepository.GetPrintingTOP_ByDate(PaymentDate); 
            //}
            
        }

        public IList<qryPaymentInquiry> GetPaymentInquiry(bool IsMISPSelected,qryPaymentInquiryCriteria qryPaymentInquiryCriteria)
        {
            //if (IsMISPSelected)
            //{
            //    return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentInquiry_MISP(qryPaymentInquiryCriteria);
            //}
            //else
            //{
                return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentInquiry(qryPaymentInquiryCriteria);
            //}
        }

        public IList<qryVendorIDAndName> GetVendorInfo()
        {
            return _RepositoryUnit.TblVendorRepository.GetVendorList();
        }

        public string GetCheckNameByInvoiceNo(string SelectedInvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetCheckNameByInvoiceNo(SelectedInvoiceNo);
        }

        public string Create_SIMP_PaymentHDR(string BatchNo,  string InvoiceNo, string EmpCode, string CheckName, DateTime PaymentDate, string VendorID, decimal Amount)
        {
            string _GeneratedPaymentNo = _RepositoryUnit.TblPaymentHdrRepository.GeneratePaymentNo();
            _RepositoryUnit.TblPaymentHdrRepository.SIMP_CreatePaymentHdr(BatchNo, _GeneratedPaymentNo, EmpCode,
                                                                          InvoiceNo, CheckName,
                                                                          PaymentDate, VendorID,
                                                                          Amount);
            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(_GeneratedPaymentNo, "PMT", "CREATED", EmpCode);

            return _GeneratedPaymentNo;
        } 

        public void Create_SIMP_PaymentDtl(string PaymentNo, string InvoiceNo, string EmpCode, decimal Amount)
        {
            string _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
            _RepositoryUnit.TblPaymentDtlRepository.CreateSIMPPaymentDtl_Debit(_PaymentDtlNo, PaymentNo, EmpCode, InvoiceNo, Amount);
            _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
            _RepositoryUnit.TblPaymentDtlRepository.CreateSIMPPaymentDtl_Credit(_PaymentDtlNo, PaymentNo, EmpCode, InvoiceNo, Amount);
            _RepositoryUnit.TblAPVBalanceRepository.RecomputeAPVBalance(InvoiceNo);
        }

        public bool CanCreate_MISP(List<string> SelectedInvoiceInGrid)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();
            string VendorID = string.Empty;
            string FOP = string.Empty;
            _PaymentParams.Different_VendorID = false;
            _PaymentParams.Different_FOP = false;
            _PaymentParams.HasCheckName = true;
            foreach (string item in SelectedInvoiceInGrid)
            {
                string CheckName = string.Empty;
                if (string.IsNullOrEmpty(VendorID))
                {
                    VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(item);
                    _PaymentParams.Payee_Name = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(VendorID);
                }

                if (VendorID != _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(item))
                {
                    _PaymentParams.Different_VendorID = true;
                    break;
                }

                if (string.IsNullOrEmpty(FOP))
                {
                    FOP = _RepositoryUnit.TblInvoiceHdrRepository.GetFOPByInvoiceNo(item); 
                }

                if (FOP != _RepositoryUnit.TblInvoiceHdrRepository.GetFOPByInvoiceNo(item))
                {
                    _PaymentParams.Different_FOP = true;
                    break;
                }

                CheckName = _RepositoryUnit.TblInvoiceHdrRepository.GetCheckNameByInvoiceNo(item);
                if (string.IsNullOrEmpty(CheckName) && string.IsNullOrWhiteSpace(CheckName))
                {
                    _PaymentParams.HasCheckName = false;
                    _PaymentParams.SelectedInvoiceNo = item;
                    break;
                }

                _PaymentParams.IsAccountCodeNotExists = false;
                string _AccounNo = _RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByAPVNo(item);
                List<string> _accountcode = _RepositoryUnit.RefBankAccountRepository.GetAccountCodeByRefAccountNo(_AccounNo);

                foreach (string acctCode in _accountcode)
                {
                    if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(acctCode)))
                    {
                        _PaymentParams.IsAccountCodeNotExists = true;
                        break;
                    }
                }

                string _TypeOfPayment = string.Empty;
                _TypeOfPayment = _RepositoryUnit.RefPaymentTypeRepository.GetPaymentTypeDescByPayID(_RepositoryUnit.TblInvoiceHdrRepository.GetPaymentTypeByInvoiceNo(item));

                _PaymentParams.IsNoRemainingQty = false;
                _PaymentParams.IsCheckSeriesInsufficient = false;

                if (_TypeOfPayment != "CIB")
                {
                    if (_RepositoryUnit.TblAssignCheckRepository.GetCheckTotalQtyByAcctNo(item, _TypeOfPayment) <= 0)
                    {
                        _PaymentParams.IsNoRemainingQty = true;
                    }

                    if (_RepositoryUnit.TblAssignCheckRepository.GetSumOfRemainingQtyByAPVNo(item, _TypeOfPayment) < SelectedInvoiceInGrid.Count)
                    {
                        _PaymentParams.IsCheckSeriesInsufficient = true;
                    }
                }
            }

            if (_RepositoryUnit.TblPaymentHdrRepository.CheckUnsentAdvise() > 0)
            {
                _PaymentParams.HasUnsentAdvise = true;
            }

            return _PaymentRules.CanCreate_MISP(_PaymentParams); 
        }

        public decimal GetAmountByInvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetAmountDueByInvoiceNo(InvoiceNo);
        }

        public decimal GetInvDisbursementAmountByInvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(InvoiceNo);
        }

        public string GetVendorIDByInvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(InvoiceNo);
        }

        public string GetRemarksByInvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetRemarksByInvoiceNo(InvoiceNo);
        }

        public string CreatePaymentHdr_MISP(decimal TotalAmount, List<string> RemarksList, string VendorID, string AccountNo, 
                                            string CheckNo,string MasterInvoiceNo,string EmpCode, DateTime _PaymentDate)
        {
            string PaymentNumber = string.Empty;

            string _SelectTopOneInvoiceNo = string.Empty;
            _SelectTopOneInvoiceNo = _RepositoryUnit.TblMISPRepository.GetTopOneAPVNoByMasterAPVNo(MasterInvoiceNo);
            int _PaymentType = 0;
            _PaymentType = _RepositoryUnit.TblInvoiceHdrRepository.GetPaymentTypeByInvoiceNo(_SelectTopOneInvoiceNo);

            tblPaymentHdr _tblPaymentHdr = new tblPaymentHdr();
            _tblPaymentHdr.InvoiceNo = MasterInvoiceNo;
            _tblPaymentHdr.PaymentDate = _PaymentDate;
            _tblPaymentHdr.PaymentAmount = TotalAmount;
            _tblPaymentHdr.PaymentStatus = "PAID";
            _tblPaymentHdr.PaymentType = _PaymentType;
            _tblPaymentHdr.VendorID = VendorID;
            _tblPaymentHdr.CheckNo = CheckNo;
            _tblPaymentHdr.CheckName = _RepositoryUnit.TblVendorRepository.ReadVendorNameByVendorID(VendorID);
            _tblPaymentHdr.Remarks = string.Join(",", RemarksList);
            _tblPaymentHdr.AccountNo = AccountNo;
            _tblPaymentHdr.IsPrinted = false;
            _tblPaymentHdr.AuditUser = EmpCode;
            _tblPaymentHdr.AuditDate = DateTime.Now.Date;
            _tblPaymentHdr.EditUser = EmpCode;
            _tblPaymentHdr.EditDate = DateTime.Now.Date;
            _tblPaymentHdr.BatchNo = _RepositoryUnit.TblPaymentHdrRepository.GenerateBatchNo();
            _tblPaymentHdr.PaymentNumber = _RepositoryUnit.TblPaymentHdrRepository.GeneratePaymentNo();
            //_tblPaymentHdr.CheckNo
            PaymentNumber = _tblPaymentHdr.PaymentNumber;

            _RepositoryUnit.TblPaymentHdrRepository.Create(_tblPaymentHdr);

            string _CtrlNo = string.Empty;
            string _PaymentType_str = string.Empty;
            _PaymentType_str = _RepositoryUnit.RefPaymentTypeRepository.GetPaymentTypeDescByPayID(_tblPaymentHdr.PaymentType);

            switch (_PaymentType_str)
            {
                case "CHECK VOUCHER":
                case "CHECK WRITING":

                    _CtrlNo = _RepositoryUnit.TblAssignCheckRepository.GetControlNoByBankAcctNo_PaymentType(_PaymentType_str, _tblPaymentHdr.AccountNo);
                    _RepositoryUnit.TblAssignCheckRepository.UpdateQtyByCtrlNo(_CtrlNo);

                    break;
            }

            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(_tblPaymentHdr.PaymentNumber, "PMT", "CREATED", _tblPaymentHdr.AuditUser);

            return PaymentNumber;
        }

        public string GetAccountNoByInvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByInvoiceNo(InvoiceNo);
        }

        public string GetCheckNoByInvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.RefBankAccountRepository.GetCheckNoByInvoiceNo(InvoiceNo);
        }

        public string GenerateMasterInvoice()
        {
            return _RepositoryUnit.TblMISPRepository.GenerateMasterInvoiceNo();
        }

        public void Create_MISP_Record(string Generated_MasterInvoice, string InvoiceNo)
        {
            TblMISP _TblMISP = new TblMISP();
            _TblMISP.MasterInvoiceNo = Generated_MasterInvoice;
            _TblMISP.InvoiceNo = InvoiceNo;
            _TblMISP.PaymentNo = "";
            _RepositoryUnit.TblMISPRepository.Create(_TblMISP);
        }

        public void CreatePaymentDtl_MISP(string InvoiceNo, decimal PaymentAmount, string EmpCode, string PaymentNumber)
        {
            string DtlNo = string.Empty;
            DtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
            _RepositoryUnit.TblPaymentDtlRepository.CreateMISPPaymentDtl_Credit(DtlNo, PaymentNumber, EmpCode, InvoiceNo, PaymentAmount);
            DtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
            _RepositoryUnit.TblPaymentDtlRepository.CreateMISPPaymentDtl_Debit(DtlNo, PaymentNumber, EmpCode, InvoiceNo, PaymentAmount);
            _RepositoryUnit.TblAPVBalanceRepository.RecomputeAPVBalance(InvoiceNo);
        }

        public void Update_MISP_PaymentInfo(string Generated_MasterInvoice, string InvoiceNo, string Generated_PaymentNumber)
        {
            _RepositoryUnit.TblMISPRepository.Update_PaymentNoByMasterInvNo(Generated_MasterInvoice,InvoiceNo,Generated_PaymentNumber);
        }

        public bool CanPrint_TextFile(string PrintingBankCode,qryPaymentPrintingList _qryPaymentPrintingList)
        {
            bool _CanPrint = false;
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();
            _PaymentParams.SelectedPayment_ForPrinting = _qryPaymentPrintingList;

            switch (PrintingBankCode)
            {
                case "BDO":
                    _CanPrint = _PaymentRules.CanPrint_BDO(_PaymentParams);
                     break;

                case "UBP":
                     _CanPrint = _PaymentRules.CanPrint_UBP(_PaymentParams);
                     break;

                case "PNB":
                     _CanPrint = _PaymentRules.CanPrint_PNB(_PaymentParams);
                     break;
            }
            return _CanPrint;
        }

        public bool CanPrint_CIB_Report(string PrintingBankCode, qryPaymentPrintingList _qryPaymentPrintingList)
        {
              bool _CanPrint = false;
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();
            _PaymentParams.SelectedPayment_ForPrinting = _qryPaymentPrintingList;
            _PaymentParams.VendorHas_AccountNo = false;
            string VendorHasAcct_No = string.Empty;
            _PaymentParams.Payee_Name = _qryPaymentPrintingList.Payee;
            //VendorHasAcct_No = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID
            //    (_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(_qryPaymentPrintingList.PaymentNumber));
            //if (!string.IsNullOrEmpty(VendorHasAcct_No) && !string.IsNullOrWhiteSpace(VendorHasAcct_No))
            //{
            //    _PaymentParams.VendorHas_AccountNo = true;
            //}
            switch (PrintingBankCode)
            {
                case "BDO":
                    _CanPrint = _PaymentRules.CanPrint_CIB_BDO(_PaymentParams);
                    break;

                case "UBP":
                    _CanPrint = _PaymentRules.CanPrint_CIB_UBP(_PaymentParams);
                    break;
            }
            return _CanPrint;
        }

        public bool CanCreate_Transmittal(string APVNo)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.VendorHas_AccountNo = false;
            _PaymentParams.HasCheckName = false;
            string VendorHasAcct_No = string.Empty;
            string VendorID = string.Empty;
            string CheckName = string.Empty;

            VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(APVNo);
            _PaymentParams.Payee_Name = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(VendorID);
            VendorHasAcct_No = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(VendorID);
            CheckName = _RepositoryUnit.TblInvoiceHdrRepository.GetCheckNameByInvoiceNo(APVNo);
            _PaymentParams.SelectedInvoiceNo = APVNo;
            _PaymentParams.IsAmountAccumulated = false;
       
            if (!string.IsNullOrEmpty(CheckName) && !string.IsNullOrWhiteSpace(CheckName))
            {
                _PaymentParams.HasCheckName = true;
            }
            if (!string.IsNullOrEmpty(VendorHasAcct_No) && !string.IsNullOrWhiteSpace(VendorHasAcct_No))
            {
                _PaymentParams.VendorHas_AccountNo = true; 
            }
            else
            {
                if (_ServiceUnit.PaymentService.GetBankCodeByAPVNo(APVNo) == "MBTC")
                {
                    _PaymentParams.VendorHas_AccountNo = true; 
                }
            }

            _PaymentParams.IsAccountCodeNotExists = false;
            string _AccounNo = _RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByAPVNo(APVNo);
            List<string> _accountcode = _RepositoryUnit.RefBankAccountRepository.GetAccountCodeByRefAccountNo(_AccounNo);

            foreach (string item in _accountcode)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(item)))
                {
                    _PaymentParams.IsAccountCodeNotExists = true;
                    break;
                }
            }

            if (_RepositoryUnit.TblPaymentHdrRepository.CheckUnsentAdvise() > 0)
            {
                _PaymentParams.HasUnsentAdvise = true;
            }

            if (_RepositoryUnit.TblPaymentHdrRepository.GetActivePaymentAmount(APVNo) >= _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(APVNo))
            {
                _PaymentParams.IsAmountAccumulated = true;
            }
             
            return _PaymentRules.CanCreate_Transmittal(_PaymentParams);
        }

        private string GetBankCodeByAPVNo(string APVNo)
        {
            string _BankCode = string.Empty;

            string _AcctNo = string.Empty;

            _AcctNo = _RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByAPVNo(APVNo);
            _BankCode = _RepositoryUnit.RefBankAccountRepository.GetCIBBankCode(_AcctNo);

            return _BankCode;
        }

        public List<string> GetBatchNoList()
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetDistinctBatchNo();
        }

        public bool CanSendEmail(string PaymentNumber)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.IsPaymentPosted = false;
            _PaymentParams.IsInvalidVendorEmail = false;
            string _PaymentStatus = string.Empty;
            string _vendorID = string.Empty;
            _PaymentStatus = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(PaymentNumber);
            _vendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(PaymentNumber);
            if (_RepositoryUnit.TblVendorContactRepository.GetVendorEmailByVendorID(_vendorID).Count <= 0)
            {
                _PaymentParams.IsInvalidVendorEmail = true;
            }

            if (_PaymentStatus == "PAYMENT POSTED")
            {
                _PaymentParams.IsPaymentPosted = true;
            } 

            return _PaymentRules.CanSendEmail(_PaymentParams);
        } 

        //public void Send_CreditAdvice_Email(string PaymentNumber)
        //{
        //    string Email_User = string.Empty;
        //    string Email_Pw = string.Empty;
        //    StringBuilder sb = new StringBuilder();
        //    List<string> _CreditAdvice_CC = new List<string>(); 
        //    List<string> _To = new List<string>();
        //    List<string> _Attachment = new List<string>();
        //    qryCreditAdvice _qryCreditAdvice = new qryCreditAdvice();
        //    qryCreditAdviceEmail _qryCreditAdviceEmailUser = new qryCreditAdviceEmail();
        //    _qryCreditAdvice = _RepositoryUnit.TblPaymentHdrRepository.GetCreditAdviceByPaymentNo(PaymentNumber);
        //    _qryCreditAdviceEmailUser = _RepositoryUnit.TblCreditAdviceEmailRepository.Get__CreditAdviceEmailUser();
        //    _CreditAdvice_CC = _RepositoryUnit.TblCarboncopyemailRepository.GetCreditAdvice_CC();
        //    _To.Add(_qryCreditAdvice.Email);

        //    //Email_User = "kaylavb@stpeter.com.ph";
        //    //Email_Pw = "splptrsrystf";

        //    sb.Append("<html> ");
        //    sb.Append("<body> ");
        //    sb.Append("<style> ");
        //    sb.Append("table, td, th { ");
        //    sb.Append("border: 1px solid black; ");
        //    sb.Append("} ");
        //    sb.Append("table { ");
        //    sb.Append("width: 100%; ");
        //    sb.Append("border-collapse: collapse; ");
        //    sb.Append("} ");
        //    sb.Append("</style> ");
        //    sb.Append("<h3>Treasury Department</h3> ");
        //    sb.Append("<h3 style=\"color:blue\">CREDIT ADVICE</h3> ");
        //    sb.Append("<table> ");
        //    sb.Append("<tr> ");
        //    sb.Append("<th>Account No</th> ");
        //    sb.Append("<th>Amount</th>  ");
        //    sb.Append("<th>Credited To</th> ");
        //    sb.Append("<th>Payment Number</th> ");
        //    sb.Append("<th>APV Date</th> ");
        //    sb.Append("<th>Particulars</th> ");
        //    sb.Append("<th>Payment Date</th> ");
        //    sb.Append("<th>Status</th> ");
        //    sb.Append("</tr> ");
        //    sb.Append("<tr> ");
        //    sb.Append("<td> " + _qryCreditAdvice.AccountNo + " </td> "); //ColAccount No
        //    sb.Append("<td> " + Math.Round(_qryCreditAdvice.Amount,2).ToString("N") + "  </td> "); //Amount
        //    sb.Append("<td> " + _qryCreditAdvice.PaymentName + " </td> "); //Credited To
        //    sb.Append("<td> " + _qryCreditAdvice.PaymentNumber + " </td> "); //Check Voucher No
        //    sb.Append("<td> " + _qryCreditAdvice.APVDate.Date.ToString("MM/dd/yyy") + " </td> "); //Doc Date/
        //    sb.Append("<td> " + _qryCreditAdvice.Remarks + "  </td> "); //Remarks
        //    sb.Append("<td> " + _qryCreditAdvice.PaymentDate.Date.ToString("MM/dd/yyy") + " </td> "); //Credit Date/Date Posted
        //    sb.Append("<td>CREDITED</td> "); //Status
        //    sb.Append("</tr> ");
        //    sb.Append("</table> ");
        //    sb.Append("</br> ");
        //    sb.Append("<i><b>***please DO NOT REPLY TO ALL upon acknowledging the receipt</b></i> ");
        //    sb.Append("<p> Thank you. </p>  ");
        //    sb.Append("<p>KAYLA</p> ");
        //    sb.Append("</body> ");
        //    sb.Append("</html> ");
        //    _CreditAdvice_CC.Clear();
        //    SendEmailNew(_qryCreditAdviceEmailUser.Email_User, _To, "Credit Advice", sb.ToString(), _Attachment,
        //        _CreditAdvice_CC);
        //}

        public void SendEmailNew(string From, List<string> To, string Subject, string Body, List<string> AttachmentPath,
                                List<string> EmailCC) //, string Email_User, string Email_Pw)
        {
            EmailCC.RemoveAll(item => item == null || item == " " || item == "");
            To.RemoveAll(item => item == null || item == " " || item == "");
            List<string> DistinctTo = To.Distinct().ToList();
            List<string> DistinctCC = EmailCC.Distinct().ToList();

            //List<string> _refAMDEmail = _RepositoryUnit.EmailRepository.GetAmdEmail();
            ServicePointManager.ServerCertificateValidationCallback = delegate(object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
            SmtpClient mailClient = new SmtpClient();
            mailClient.Host = "smtp.gmail.com";//124.106.103.116
            mailClient.Port = 587;
            mailClient.EnableSsl = true;
            mailClient.UseDefaultCredentials = false;
            mailClient.Credentials = new NetworkCredential("accounting-notification@stpeter.com.ph", "");
            //MailMessage email = new MailMessage();
            MailMessage email = new MailMessage();

            email.From = new MailAddress(From);
            email.Subject = Subject;
            email.Body = Body;

            foreach (string EmailAdd in DistinctTo)
            {
                email.To.Add(EmailAdd);
            }

            email.IsBodyHtml = true;

            //email.Attachments.Add(new System.Net.Mail.Attachment(_SOAAttachmentPath));

            mailClient.Send(email);
            mailClient.Dispose();
            mailClient = null;
            email.Dispose();
        }

        public bool CanCreate_Payment_CWS(string APVNo, int TotalSelectedPayment)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.HasCheckName = false;
            string CheckName = string.Empty;
            string VendorID = string.Empty;
            CheckName = _RepositoryUnit.TblInvoiceHdrRepository.GetCheckNameByInvoiceNo(APVNo);
            VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(APVNo);
            _PaymentParams.Payee_Name = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(VendorID);
            _PaymentParams.SelectedInvoiceNo = APVNo;
            _PaymentParams.IsAmountAccumulated = false;

            if (!string.IsNullOrEmpty(CheckName) && !string.IsNullOrWhiteSpace(CheckName))
            {
                _PaymentParams.HasCheckName = true;
            }

            _PaymentParams.IsAccountCodeNotExists = false; 
            string _AccounNo = _RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByAPVNo(APVNo);
            List<string> _accountcode = _RepositoryUnit.RefBankAccountRepository.GetAccountCodeByRefAccountNo(_AccounNo);

            foreach (string item in _accountcode)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(item)))
                {
                    _PaymentParams.IsAccountCodeNotExists = true;
                    break;
                }
            }

            //_PaymentParams.IsNoRemainingQty = false;
            //string _TypeOfPayment = string.Empty;
            //_TypeOfPayment = _RepositoryUnit.TblInvoiceHdrRepository.GetPaymentTypeDescByAPVNo(APVNo);

            //if (_RepositoryUnit.TblAssignCheckRepository.GetCheckTotalQtyByAcctNo(APVNo, _TypeOfPayment) <= 0)
            //{
            //    _PaymentParams.IsNoRemainingQty = true;
            //}

            //_PaymentParams.IsCheckSeriesInsufficient = false;
            //if (_RepositoryUnit.TblAssignCheckRepository.GetSumOfRemainingQtyByAPVNo(APVNo, _TypeOfPayment) < TotalSelectedPayment)
            //{
            //    _PaymentParams.IsCheckSeriesInsufficient = true;
            //}

            if (_RepositoryUnit.TblPaymentHdrRepository.CheckUnsentAdvise() > 0)
            {
                _PaymentParams.HasUnsentAdvise = true;
            }

            if (_RepositoryUnit.TblPaymentHdrRepository.GetActivePaymentAmount(APVNo) >= _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(APVNo))
            {
                _PaymentParams.IsAmountAccumulated = true;
            }
            
            return _PaymentRules.CanCreate_Payment_CWS(_PaymentParams);
        }

        public bool CanCreate_Payment_CV(string APVNo, int TotalSelectedPayment)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.HasCheckName = false;
            _PaymentParams.HasUnsentAdvise = false;
            string CheckName = string.Empty;
            string VendorID = string.Empty;
            CheckName = _RepositoryUnit.TblInvoiceHdrRepository.GetCheckNameByInvoiceNo(APVNo);
            VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(APVNo);
            _PaymentParams.Payee_Name = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(VendorID);
            _PaymentParams.SelectedInvoiceNo = APVNo;
            _PaymentParams.IsLastUsedChequeEmpty = false;
            _PaymentParams.IsAmountAccumulated = false;

            if (!string.IsNullOrEmpty(CheckName) && !string.IsNullOrWhiteSpace(CheckName))
            {
                _PaymentParams.HasCheckName = true;
            }

            _PaymentParams.IsAccountCodeNotExists = false;
            string _AccounNo = _RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByAPVNo(APVNo);
            List<string> _accountcode = _RepositoryUnit.RefBankAccountRepository.GetAccountCodeByRefAccountNo(_AccounNo);

            foreach (string item in _accountcode)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(item)))
                {
                    _PaymentParams.IsAccountCodeNotExists = true;
                    break;
                }
            }

            _PaymentParams.IsNoRemainingQty = false;
            string _TypeOfPayment = string.Empty;
            _TypeOfPayment = _RepositoryUnit.TblInvoiceHdrRepository.GetPaymentTypeDescByAPVNo(APVNo);

            if (_RepositoryUnit.TblAssignCheckRepository.GetCheckTotalQtyByAcctNo(APVNo, _TypeOfPayment) <= 0)
            {
                _PaymentParams.IsNoRemainingQty = true;
            }

            _PaymentParams.IsCheckSeriesInsufficient = false;
            if (_RepositoryUnit.TblAssignCheckRepository.GetSumOfRemainingQtyByAPVNo(APVNo, _TypeOfPayment) < TotalSelectedPayment)
            {
                _PaymentParams.IsCheckSeriesInsufficient = true;
            }

            if (_RepositoryUnit.TblPaymentHdrRepository.CheckUnsentAdvise() > 0)
            {
                _PaymentParams.HasUnsentAdvise = true;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.RefBankAccountRepository.GetLastUsedCheckNo(_RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByAPVNo(APVNo),"CHECK VOUCHER")))
            {
                _PaymentParams.IsLastUsedChequeEmpty = true;
            }

            if (_RepositoryUnit.TblPaymentHdrRepository.GetActivePaymentAmount(APVNo) >= _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(APVNo))
            {
                _PaymentParams.IsAmountAccumulated = true;
            }

            return _PaymentRules.CanCreate_Payment_CV(_PaymentParams);
        }

        public List<string> GetBatchList_ForPrinting(qryPaymentPrinting qryPaymentPrinting)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetBatchList_ForPrinting(qryPaymentPrinting);
        }

        public IList<qryICR_DailySummary> GetDailySummaryICR(qryICR_DailySummaryCriteria qryICR_DailySummaryCriteria_List)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetDailySummaryICR(qryICR_DailySummaryCriteria_List);
        }

        public bool CanPrint_Summary(IList<qryICR_DailySummary> qryICR_List)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.ICRSummaryHasRows = false;

            if (qryICR_List.Count > 0)
            {
                _PaymentParams.ICRSummaryHasRows = true;
            }

            //_PaymentParams.ICR_SelectedPaymentNo = PaymentNo;

            return _PaymentRules.CanPrint_Summary(_PaymentParams);
        }

        public IList<qryPaymentCancellation> GetPaymentList_PaymentCancellation(qryPaymentCancelationCriteria qryPaymentCancelationCriteria)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentList_PaymentCancellation(qryPaymentCancelationCriteria);
        }

        public bool CanVoidPayment(string PaymentNumber,string EmpCode, string CompanyCode, string CancellationRemarks)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.IsNotAuthorizedToVoid = false;
            _PaymentParams.IsPaymentPosted = true;
            _PaymentParams.PaymentNumber = PaymentNumber;

            if (_RepositoryUnit.TblEmployeeRepository.GetUserPOSCode(EmpCode) == "STAFHO")
            {
                _PaymentParams.IsNotAuthorizedToVoid = true;
            }
            if (_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(PaymentNumber) == "PAID")
            {
                _PaymentParams.IsPaymentPosted = false;

                //if (EmpCode != "MAIN ORYANSA")
                //{
                //    _PaymentParams.IsNotAuthorizedToVoid = true;
                //}
            }
            else
            {
                //if (_RepositoryUnit.TblEmployeeRepository.read_deptCode(EmpCode) != "FINACC")
                //{
                //    _PaymentParams.IsNotAuthorizedToVoid = true;
                //}
            }

            _PaymentParams.IsChequeNoImported = false;
            if (_RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNumber) == 1)
            {
                if (!string.IsNullOrEmpty(_RepositoryUnit.TblPrintedPaymentRepository.CheckPaymentNumber(PaymentNumber)))
                {
                    if (!string.IsNullOrEmpty(_RepositoryUnit.TblUpdatedChequeNoRepository.CheckPaymentIfUploaded(PaymentNumber)))
                    {
                        _PaymentParams.IsChequeNoImported = true;
                    }
                }
            }

            _PaymentParams.HasVoidingAccess = _RepositoryUnit.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("PAYMENT",EmpCode, CompanyCode);
            
            //_PaymentParams.ICR_SelectedPaymentNo = PaymentNo;
            _PaymentParams.Remarks = CancellationRemarks;
            _PaymentParams.CompanyCode = CompanyCode;

            return _PaymentRules.CanVoidPayment(_PaymentParams);
        }

        public void VoidPayment(string SelectedPaymentNo,string EmpCode, string CancellationRemarks)
        {
            string PaymentRequestStatus = string.Empty;
            if (_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(SelectedPaymentNo) == "POSTED PAYMENT")
            {
                //REVERSE PAYMENT kung posted lang
                //List<string> DtlPaymentNo = new List<string>();
                //DtlPaymentNo = _RepositoryUnit.TblPaymentDtlRepository.GetPaymentDtlList(SelectedPaymentNo);
                //foreach (string _DtlPaymentNo in DtlPaymentNo) 
                //{
                //    string LedgerNo = _RepositoryUnit.TblGeneralLedgerRepository.GenerateLedgerNo();
                _RepositoryUnit.TblGeneralLedgerRepository.VoidPaymentByPaymentNo(SelectedPaymentNo, EmpCode);
                PaymentRequestStatus = "VO";
                //}
                //_RepositoryUnit.TblGeneralLedgerRepository.UpdateAsVOID(SelectedPaymentNo, "PMT");
            }
            //UPDATE STATUS OF PAYMENT IN TBLPAYMENTHDR
            _RepositoryUnit.TblPaymentHdrRepository.UpdatePaymentAsVoid(SelectedPaymentNo,EmpCode,_RepositoryUnit.RefServerDateRepository.GetServerDate_Today());
             
            //UPDATE BALANCE OF SPLIT PAYMENT
            if (_RepositoryUnit.TblAPVBalanceRepository.GetBalanceByAPVNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo)) > 0)
            {
                if (_RepositoryUnit.TblPaymentHdrRepository.SumActivePaymentByAPVNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo)) <= 0)
                {
                    _RepositoryUnit.TblAPVBalanceRepository.Delete(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo));
                }
                else
                {
                    decimal _TotalBalance =
                    _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo))
                    -
                    _RepositoryUnit.TblPaymentHdrRepository.SumActivePaymentByAPVNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo));
                    _RepositoryUnit.TblAPVBalanceRepository.UpdateBalance(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo), _TotalBalance);
                }
                
                //insert voided payment to negative
                TblSplitPayment _TblSplitPayment = new TblSplitPayment();
                _TblSplitPayment.APVNo = _RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo);
                _TblSplitPayment.Amount = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(SelectedPaymentNo) * -1;
                _TblSplitPayment.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblSplitPayment.AuditUser = EmpCode;
                _RepositoryUnit.TblSplitPaymentRepository.Create(_TblSplitPayment);
            }

            if (!string.IsNullOrEmpty(CancellationRemarks))
            {
                TblCancellationRemarks _TblCancellationRemarks = new TblCancellationRemarks();
                _TblCancellationRemarks.SourceDoc = SelectedPaymentNo;
                _TblCancellationRemarks.SourceType = "PMT";
                _TblCancellationRemarks.Remarks = CancellationRemarks;
                _TblCancellationRemarks.AuditUser = EmpCode;
                _TblCancellationRemarks.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                _RepositoryUnit.TblCancellationRemarksRepository.Create(_TblCancellationRemarks);
            }
            
           //UPDATE STATUS OF PAYMENT REQUEST
            string VendorID = string.Empty;
            VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(SelectedPaymentNo);
            string _InvoiceNo = _RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo);
            //if (_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTypeByAPVNo(_InvoiceNo) == "PR")
            //{
                bool _success = false;
                string _Reference = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(_InvoiceNo);
                string _VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(_InvoiceNo);
                DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                PaymentRequestStatus = "PINV";
                _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(_Reference, _CurrentDate, ref _success, PaymentRequestStatus, EmpCode, _VendorID);
            //}
            //_RepositoryUnit.TblPaymentHdrRepository.VoidPayment(PaymentNumber);
                _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(SelectedPaymentNo, "PMT", "VOID", EmpCode);
        }

        public bool AuthorizeCheckName(qryCNAuthorizationAccount qryCNAuthorizationAccount, string EmpID)
        {
            bool _IsAuthorize = false;
            string _SuperiorEmpID = string.Empty;
            string _SuperiorUsernameAccnt = string.Empty;
            _SuperiorEmpID = _RepositoryUnit.TblAuthorizeUserRepository.CheckSuperiorEmpIDByEmployeeID(EmpID);
            _SuperiorUsernameAccnt = _RepositoryUnit.TblUserRepository.GetUsernameByUserandPw(qryCNAuthorizationAccount.UserName, qryCNAuthorizationAccount.Password, _SuperiorEmpID);

            CheckNameAuthorizationRules _CheckNameAuthorizationRules = new CheckNameAuthorizationRules();
            CheckNameAuthorizationParams _CheckNameAuthorizationParams = new CheckNameAuthorizationParams();
            _CheckNameAuthorizationParams._SuperiorEmpID = _SuperiorEmpID;
            _CheckNameAuthorizationParams._SuperiorUsernameAccnt = _SuperiorUsernameAccnt;

            return _CheckNameAuthorizationRules.IsAuthorize(_CheckNameAuthorizationParams);
        }

        public qryPopPaymentInfoHdr PopPayment_GetPaymentHdrInfoByPaymentNo(string PaymentNumber)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.PopPayment_GetPaymentHdrInfoByPaymentNo(PaymentNumber);
        }

        public IList<qryPopPaymentInfoDtl> PopPayment_GetPaymentDtlInfoByPaymentNo(string PaymentNumber)
        {
            return _RepositoryUnit.TblPaymentDtlRepository.PopPayment_GetPaymentDtlInfoByPaymentNo(PaymentNumber);
        }

        public bool CanCreate_SIMP_PaymentHDR(string InvoiceNo, int InvoiceNoTotal)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.IsAccountCodeNotExists = false;
            string _AccounNo = _RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByAPVNo(InvoiceNo);
            List<string> _accountcode = _RepositoryUnit.RefBankAccountRepository.GetAccountCodeByRefAccountNo(_AccounNo);

            foreach (string item in _accountcode)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(item)))
                {
                    _PaymentParams.IsAccountCodeNotExists = true;
                    break;
                }
            }

            string _TypeOfPayment = string.Empty;
            _TypeOfPayment = _RepositoryUnit.RefPaymentTypeRepository.GetPaymentTypeDescByPayID(_RepositoryUnit.TblInvoiceHdrRepository.GetPaymentTypeByInvoiceNo(InvoiceNo));

            _PaymentParams.IsNoRemainingQty = false;
            _PaymentParams.IsCheckSeriesInsufficient = false;

            if (_TypeOfPayment == "CHECK VOUCHER")
            {
                if (_RepositoryUnit.TblAssignCheckRepository.GetCheckTotalQtyByAcctNo(InvoiceNo, _TypeOfPayment) <= 0)
                {
                    _PaymentParams.IsNoRemainingQty = true;
                }

                if (_RepositoryUnit.TblAssignCheckRepository.GetSumOfRemainingQtyByAPVNo(InvoiceNo, _TypeOfPayment) < InvoiceNoTotal)
                {
                    _PaymentParams.IsCheckSeriesInsufficient = true;
                }
            }

            if (_RepositoryUnit.TblPaymentHdrRepository.CheckUnsentAdvise() > 0)
            {
                _PaymentParams.HasUnsentAdvise = true;
            }

            //_PaymentParams.ICR_SelectedPaymentNo = PaymentNo;

            return _PaymentRules.CanCreate_SIMP(_PaymentParams);
        }

        public void CreatePrintedPayment(string PaymentNumber, string EmpCode)
        {
            if (string.IsNullOrEmpty(_RepositoryUnit.TblPrintedPaymentRepository.CheckPaymentNumber(PaymentNumber)))
            {
                tblPaymentHdr _tblPaymentHdr = new tblPaymentHdr();
                _tblPaymentHdr = _RepositoryUnit.TblPaymentHdrRepository.Read(PaymentNumber);

                TblPrintedPayment _TblPrintedPayment = new TblPrintedPayment();
                _TblPrintedPayment.PaymentNumber = _tblPaymentHdr.PaymentNumber;
                _TblPrintedPayment.PaymentDate = _tblPaymentHdr.PaymentDate;
                _TblPrintedPayment.CheckName = _tblPaymentHdr.CheckName;
                _TblPrintedPayment.AuditUser = EmpCode;
                _TblPrintedPayment.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                _RepositoryUnit.TblPrintedPaymentRepository.Create(_TblPrintedPayment);
            }
        }

        public decimal GetAmountByPaymentNo(string PaymentNumber)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(PaymentNumber);
        }

        public string GetROPChannelCodeByInvoiceNo(string InvoiceNo)
        {
            string VendorId = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(InvoiceNo);
            string BankCode = _RepositoryUnit.TblVendorBankAccountRepository.GetBankCodeByVendorID(VendorId);
            int ChannelCode = _RepositoryUnit.RefPNBInstapayBankRepository.GetChannelCodeByBankCode(BankCode);

            return ChannelCode.ToString();
            //return _RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(BankValue);

        }

        public string GetVendorNameByPaymentNo(string PaymentNo)
        {
            string _VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(PaymentNo);
            return _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_VendorID);
        }

        public string GetVendorAddressByInvNo(string InvoiceNo)
        {
            string _AddressID = _RepositoryUnit.TblInvoiceVendorAddressRepository.GetAddressIDBy(InvoiceNo);

            string _VendorAddress = string.Empty;

            if (!string.IsNullOrEmpty(_AddressID))
            {
                _VendorAddress = _RepositoryUnit.TblVendorAddressRepository.GetVendorAddressByAdressID(_AddressID);
            }

            return _VendorAddress;
           
        }

        //public string GetVendorEmailByVendorID(string PaymentNo)
        //{
        //    string _VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(PaymentNo);
        //    return _RepositoryUnit.TblVendorContactRepository.GetVendorEmailByVendorID(_VendorID);
        //}

        public bool CanUpdateChk(TblChkHistory _TblChkHistory)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.IsChkCriteriaEmpty = false;
            _PaymentParams.IsBankStatementNotUploaded = false;
            _PaymentParams.IsNewCheckNoInvalid = false;
            if (_TblChkHistory != null)
            {
                if (string.IsNullOrEmpty(_TblChkHistory.PaymentNumber))
                {
                    _PaymentParams.IsChkCriteriaEmpty = true;
                }
                if (string.IsNullOrEmpty(_TblChkHistory.BankReconNo))
                {
                    _PaymentParams.IsBankStatementNotUploaded = true;
                }
                if (string.IsNullOrEmpty(_TblChkHistory.NewCheckNo))
                {
                    _PaymentParams.IsNewCheckNoInvalid = true;
                }
            }
            else
            {
                _PaymentParams.IsChkCriteriaEmpty = true;
            }

            return _PaymentRules.CanCreateChkHistory(_PaymentParams);
        }
         
        public void CreateChkHistory(TblChkHistory tblChkHistory)
        {
            tblChkHistory.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            string _BankReconNo = string.Empty;
            _BankReconNo = _RepositoryUnit.TblBankReconHdrRepository.GetBankReconNoByPaymentNo(tblChkHistory.PaymentNumber);
            _RepositoryUnit.TblChkHistoryRepository.Create(ref tblChkHistory);
            _RepositoryUnit.TblBankReconDtlRepository.UpdateOldCheckNo(tblChkHistory.OldCheckNo, tblChkHistory.NewCheckNo, _BankReconNo);
            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(tblChkHistory.PaymentNumber,"PMTCHK","EDITED",tblChkHistory.AuditUser);
        }

        public string GetBankDescByBankCode(string BankCode)
        {
            return _RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(BankCode);
        }

        public string GetReferenceNoByInvNo(string InvNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(InvNo);
        }

        public string GetDeptCodeByReferenceNo(string ReferenceNo)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetDeptCodeByRefNo(ReferenceNo);
        }

        public bool CanCreateSplitPayment(string APVNo, IList<qrySplitPayment> qrySplitPayment_List)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.IsEmptyPayment = false;
            _PaymentParams.IsNoBalance = false;
            _PaymentParams.qrySplitPayment_List = qrySplitPayment_List;
            _PaymentParams.APVDisbAmt = _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(APVNo);
            _PaymentParams.APVBalance = _RepositoryUnit.TblAPVBalanceRepository.GetBalanceByAPVNo(APVNo);
            if (_RepositoryUnit.TblAPVBalanceRepository.GetBalanceByAPVNo(APVNo) <= 0)
            {
                _PaymentParams.IsNoBalance = true;
            }

            if (qrySplitPayment_List.Count <= 0)
            {
                _PaymentParams.IsEmptyPayment = true;
            } 
             
            return _PaymentRules.CanCreateSplitPayment(_PaymentParams);
        }

        public void CreateSplitPayment(string BatchNo, string APVNo, IList<qrySplitPayment> SplitPayment_List, string EmpCode)
        {
            //decimal _TotalBalance = 0.00m;
            //_TotalBalance = _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(APVNo) - SplitPayment_List.Sum(a => a.Amount);

            //string _GeneratedPaymentNo = _RepositoryUnit.TblPaymentHdrRepository.GeneratePaymentNo(); 
            string _PaymentNo = string.Empty;

            foreach (qrySplitPayment item in SplitPayment_List)
            {
                //Insert payment
                try
                {
                    _PaymentNo = string.Empty;
                    _PaymentNo = _RepositoryUnit.TblPaymentHdrRepository.GeneratePaymentNo();
                    _RepositoryUnit.TblPaymentHdrRepository.CreateSplitPayment(APVNo, item, EmpCode, BatchNo, _PaymentNo);
                    _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(_PaymentNo, "PMT", "CREATED", EmpCode);


                    //TblSplitPayment _TblSplitPayment = new TblSplitPayment();
                    //_TblSplitPayment.APVNo = APVNo;
                    //_TblSplitPayment.Amount = item.Amount;
                    //_TblSplitPayment.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    //_TblSplitPayment.AuditUser = EmpCode;

                    //_RepositoryUnit.TblSplitPaymentRepository.Create(_TblSplitPayment);
                }
                catch (Exception e)
                {
                    _RepositoryUnit.TblPaymentHdrRepository.Delete(_PaymentNo);
                    throw new Exception("APV No: " + APVNo + " encountered an error. Please contact your administrator. Error: " + e.InnerException.Message);
                }
                CreateSplitPayment_Dtl(_PaymentNo,APVNo,EmpCode);
                UpdateRequestStatusByInvoiceNo(APVNo, "NPMT", EmpCode);
            }
        }

        public decimal GetAPVBalanceByAPVNo(string APVNo)
        {
            return _RepositoryUnit.TblAPVBalanceRepository.GetBalanceByAPVNo(APVNo);
        }

        public decimal GetAPVDisbursementAmountByAPVNo(string APVNo)
        {
            decimal _APVAmount = 0.00M;

            _APVAmount = _RepositoryUnit.TblAPVBalanceRepository.GetBalanceByAPVNo(APVNo);

            if (_APVAmount <= 0)
            {
                _APVAmount = _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(APVNo);
            }

            return _APVAmount;
        }

        public List<qryPaymentDtl_MBTC> GetMBTCPaymentDtl(string PaymentNumber)
        {
            return _RepositoryUnit.TblPaymentDtlRepository.GetMBTCPaymentDtl(PaymentNumber);
        }

        public int CheckVoidedEntryByPaymentNo(string PaymentNumber)
        {
            return _RepositoryUnit.TblGeneralLedgerRepository.CheckVoidedEntryByPyNo(PaymentNumber);
        }

        public void CreateCancellationRemarks(TblCancellationRemarks tblCancellationRemarks)
        {
            tblCancellationRemarks.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblCancellationRemarksRepository.Create(tblCancellationRemarks);
        }

        public bool CanCreateRemarks(string Remarks)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();
            _PaymentParams.Remarks = Remarks;

            return _PaymentRules.CanCreateRemarks(_PaymentParams);
        }
    }
}
