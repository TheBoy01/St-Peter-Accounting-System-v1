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
using System.IO;
using Newtonsoft.Json;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Text.RegularExpressions;
using System.Configuration;

namespace SPASv1.Service.Contracts
{
    public class PaymentMaintenanceService
    {

        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        public PaymentMaintenanceService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        }

        public IList<qryPaymentTypeBankAccounts> GetFOPListByDate(bool IsMISP_Selected, qryPaymentMaintenanceCriteria qryPaymentMaintenanceCriteria)
        {
            if (IsMISP_Selected)
            {
                return _RepositoryUnit.TblPaymentHdrRepository.GetFOPListByDate_MISP(qryPaymentMaintenanceCriteria);
            }
            else
            {
                return _RepositoryUnit.TblPaymentHdrRepository.GetFOPListByDate(qryPaymentMaintenanceCriteria);
            }
        }


        public IList<qryPaymentsList> GetPaymentsList_ForPosting(bool _IsMISPSelected, qryPaymentMaintenanceCriteria qryPaymentMaintenanceCriteria)
        {
            //if (_IsMISPSelected)
            //{
            //    return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentList_MISP(qryPaymentMaintenanceCriteria);
            //}
            //else
            //{
            return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentList(qryPaymentMaintenanceCriteria);
            //}
        }

        public void PostPaymentByPaymentNo(string SelectedPaymentNo, string User, RefCompany RefCompany)
        {
            List<string> DtlPaymentNo = new List<string>();

            if (_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(SelectedPaymentNo) != "PAID")
            {
                //throw new Exception("Payment number ");
                return;
            }

            //bool Success = false; 

            //CSP Insert to 
            //if (_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo))).ToUpper() == "CSP")
            //{
            //    string _BillingNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo));
            //    CreateProdCollection(_BillingNo, _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo)),SelectedPaymentNo,User,CompanyCode);
            //}

            //Insert GL to PDC - Create JV Reversal  Prepayment/PDC
            if (!string.IsNullOrEmpty(_RepositoryUnit.TblPDCRepository.GetPaymentNumberByPaymentNo(SelectedPaymentNo)) &&
                _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo))).ToUpper() == "PREPAYMENT")
            {
                _RepositoryUnit.TblPDCRepository.CreateJVReversalPDC(SelectedPaymentNo, User);
            }

            DtlPaymentNo = _RepositoryUnit.TblPaymentDtlRepository.GetPaymentDtlList(SelectedPaymentNo);

            if (DtlPaymentNo.Count != 2)
            {
                throw new Exception("Posting has been stopped due to Payment number " + SelectedPaymentNo + " invalid Payments DTL");
            }

            _RepositoryUnit.TblGeneralLedgerRepository.PostPayment(SelectedPaymentNo, User);

            //restart:
            //foreach (string _DtlPaymentNo in DtlPaymentNo)
            //{
            //    string LedgerNo = _RepositoryUnit.TblGeneralLedgerRepository.GenerateLedgerNo(); 
            //    try
            //    { 
            //_RepositoryUnit.TblGeneralLedgerRepository.PostPayment(LedgerNo, SelectedPaymentNo, User, _DtlPaymentNo, PostingDate);
            //    }
            //    catch (ConstraintException e)
            //    {
            //        _RepositoryUnit.TblGeneralLedgerRepository.DeleteGlByPaymentNumber(SelectedPaymentNo);
            //        goto restart;
            //    }
            //    //CREATE GL AND Update payment status
            //}

            //string VendorID = string.Empty;
            //VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(SelectedPaymentNo);
            string _InvoiceNo = _RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo);
            //if (_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTypeByAPVNo(_InvoiceNo) == "PR")
            //{
            bool _success = false;
            string _Reference = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(_InvoiceNo);
            string _VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(_InvoiceNo);
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            if (!string.IsNullOrEmpty(_RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(_Reference)))
            {
                _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(_Reference, _CurrentDate, ref _success, "PPMT", User, _VendorID);
            }
            //}


            if (RefCompany.CompanyClass.Equals("CH") && _RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(SelectedPaymentNo).Equals(2))
            {
                string _SystemCode = string.Empty;
                _SystemCode = _RepositoryUnit.TblDataSourceHdrRepository.GetSystemCodeByRefNo(_Reference);
                qryUpdateStatusAuth _qryUpdatePR = new qryUpdateStatusAuth();
                _qryUpdatePR.PRRefNo = _Reference;
                _qryUpdatePR.PersonID = "REQUESTER-VAL";//"TREAS-POST";
                _qryUpdatePR.StatusType = "AP";
                Utilities.Utility.UpdateSPASv2PRStatus(_qryUpdatePR, _SystemCode);
            }
            //EstoreNotif(SelectedPaymentNo);

            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(SelectedPaymentNo, "PMT", "POSTED", User);
        }

        //private void CreateProdCollection(string _BillingNo, string _VendorID, string _PaymentNo, string _EmpCode, string _CurrentCompanyCode)
        //{
        //    string _CompanyCode = string.Empty;
        //    string _DeptCode = string.Empty;
        //    _CompanyCode = _RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName(_RepositoryUnit.TblVendorRepository.GetVendorName_ByVendorID(_VendorID));
        //    _DeptCode = _RepositoryUnit.TblCSPHdrRepository.GetDeptCodeByBillingNo(_BillingNo);

        //    TblProdCollectionHdr _TblProdCollectionHdr = new TblProdCollectionHdr();
        //    List<TblProdCollectionDtl> _TblProdCollectionDtl_List = new List<TblProdCollectionDtl>();
        //    qryAccountCodesByAccountDept _qryAccountCodesByAccountDept;

        //    _TblProdCollectionHdr.IntegrationID = _BillingNo;
        //    _TblProdCollectionHdr.BatchID = _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_PaymentNo);
        //    _TblProdCollectionHdr.TransactionDate = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(_PaymentNo);
        //    _TblProdCollectionHdr.CustomerID = _CurrentCompanyCode;
        //    //_TblProdCollectionHdr.CustomerName = "";
        //    //_TblProdCollectionHdr.AddressID = "";
        //    //_TblProdCollectionHdr.Payment = "";
        //    _TblProdCollectionHdr.CheckBookID = _RepositoryUnit.TblUploadedCollectionReportRepository.GetCheckBookIDByPaymentNo(_PaymentNo);
        //    _TblProdCollectionHdr.Amount = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(_PaymentNo);
        //    _TblProdCollectionHdr.Status = "PENDING";
        //    _TblProdCollectionHdr.AuditUser = _EmpCode;
        //    _TblProdCollectionHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
        //    _TblProdCollectionHdr.EditUser = _EmpCode;
        //    _TblProdCollectionHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

        //    List<TblCSPDtl> _TblCSPDtlList = new List<TblCSPDtl>();
        //    TblCSPHdr _TblCSPHdr = new TblCSPHdr();
        //    List<RefCOAPayment> _RefProdCollAcctList = new List<RefCOAPayment>();
        //    _TblCSPDtlList = _RepositoryUnit.TblCSPDtlRepository.GetCSPCreditByBillingNo(_BillingNo);
        //    _TblCSPHdr = _RepositoryUnit.TblCSPHdrRepository.Read(_BillingNo);
        //    _RefProdCollAcctList = _RepositoryUnit.RefCOAPaymentRepository.GetAccountList();

        //    for (int i = 0; i < _RefProdCollAcctList.Count; i++)
        //    {
        //        TblProdCollectionDtl _TblProdCollectionDtl = new TblProdCollectionDtl();
        //        _TblProdCollectionDtl.IntegrationID = _BillingNo;

        //        _TblProdCollectionDtl.AccountCode = _RefProdCollAcctList[i].EqualAcctCode;
        //        _TblProdCollectionDtl.AccountDesc = _RefProdCollAcctList[i].EqualAcctDesc;
        //        _TblProdCollectionDtl.DepartmentCode = "000000";
        //        _TblProdCollectionDtl.RegionCode = "000000";
        //        _TblProdCollectionDtl.TerritoryCode = "000000";
        //        _TblProdCollectionDtl.Note = "";
        //        _TblProdCollectionDtl.AuditUser = _EmpCode;
        //        _TblProdCollectionDtl.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
        //        _TblProdCollectionDtl.EditUser = _EmpCode;
        //        _TblProdCollectionDtl.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

        //        switch (_RefProdCollAcctList[i].Hierarchy)
        //        {
        //            case 1:
        //            case 2:

        //                for (int row = 0; row < _TblCSPDtlList.Count; row++)
        //                {
        //                    if (_TblCSPDtlList[row].AccountCode == _RefProdCollAcctList[i].AccountCode)
        //                    {
        //                        _TblProdCollectionDtl.Debit = _TblCSPDtlList[row].Credit;
        //                        _TblProdCollectionDtl.Credit = _TblCSPDtlList[row].Debit;
        //                        break;
        //                    }
        //                }
        //                break;

        //            case 3:

        //                _TblProdCollectionDtl.Debit = 0.00m;
        //                _TblProdCollectionDtl.Credit = _TblCSPHdr.AmountDue - _TblCSPHdr.WreathAmount;
        //                break;

        //            case 4:
        //                _TblProdCollectionDtl.Debit = 0.00m;
        //                _TblProdCollectionDtl.Credit = _TblCSPHdr.WreathAmount;
        //                break;
        //        }

        //        _TblProdCollectionDtl_List.Add(_TblProdCollectionDtl);
        //    }

        //    //Use company code to select company where to insert db
        //    Utilities.Utility.updateConfigFile(_CompanyCode);

        //    //Edit DeptCode connected to Chapel COA
        //    for (int i = 0; i < _RefProdCollAcctList.Count; i++)
        //    {
        //        switch (_RefProdCollAcctList[i].Hierarchy)
        //        {
        //            case 3:
        //            case 4:
        //                for (int row = 0; row < _TblProdCollectionDtl_List.Count; row++)
        //                {
        //                    if (_TblProdCollectionDtl_List[row].AccountCode == _RefProdCollAcctList[i].EqualAcctCode)
        //                    {
        //                        _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();
        //                        _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(_DeptCode);
        //                        _TblProdCollectionDtl_List[row].DepartmentCode = _qryAccountCodesByAccountDept.DeptAccountCode;
        //                        _TblProdCollectionDtl_List[row].RegionCode = _qryAccountCodesByAccountDept.DivAccountCode;
        //                        _TblProdCollectionDtl_List[row].TerritoryCode = _qryAccountCodesByAccountDept.TerAccountCode;
        //                        break;
        //                    }
        //                }
        //                break;
        //        }
        //    }

        //    _RepositoryUnit.TblProdCollectionHdrRepository.Create(_TblProdCollectionHdr);

        //    for (int dtl = 0; dtl < _TblProdCollectionDtl_List.Count; dtl++)
        //    {
        //        _RepositoryUnit.TblProdCollectionDtlRepository.Create(_TblProdCollectionDtl_List[dtl]);
        //    }
        //    //Get back the old company
        //    Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
        //}

        public DataTable ReadExcelFileToDataTable(string ICR_ExcelFile)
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

        public bool ICR_CanUpdateChequeNo(string PaymentNo)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.ICR_PaymentStat = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(PaymentNo);
            _PaymentParams.ICR_SelectedPaymentNo = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNo(PaymentNo);
            //_PaymentParams.ICR_SelectedPaymentNo = PaymentNo;

            return _PaymentRules.CanUpdateICR(_PaymentParams);
        }

        public void UpdateCheckNoByPaymentNumber(qryICRCheckNoList _qryICRCheckNoList, string _EmpCode)
        {
            //INSERT PAYMENT CHEQUE NO
            //_RepositoryUnit.TblPaymentHdrRepository.UpdateIsPrinted(_qryICRCheckNoList.PaymentNo);
            TblUpdatedChequeNo _TblUpdatedChequeNo = new TblUpdatedChequeNo();

            _TblUpdatedChequeNo.PaymentNumber = _qryICRCheckNoList.PaymentNo;
            _TblUpdatedChequeNo.OldCheckNo = _RepositoryUnit.TblPaymentHdrRepository.GetCheckNo_ByPaymentNo(_qryICRCheckNoList.PaymentNo);
            _TblUpdatedChequeNo.NewCheckNo = _qryICRCheckNoList.CheckNo;
            _TblUpdatedChequeNo.AuditUser = _EmpCode;
            _TblUpdatedChequeNo.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            _RepositoryUnit.TblUpdatedChequeNoRepository.Insert_PaymentCheque(_TblUpdatedChequeNo);

            _RepositoryUnit.TblPaymentHdrRepository.UpdateCheckNoByPaymentNumber(_qryICRCheckNoList.PaymentNo, _qryICRCheckNoList.CheckNo, _EmpCode);
        }

        public string Check_FileName(string FilePath)
        {
            string _BankCode = string.Empty;
            _BankCode = System.IO.Path.GetFileNameWithoutExtension(FilePath);
            switch (_BankCode.Substring(0, _BankCode.IndexOf("_"))) //Substring(0, 3))
            {
                case "BDO":
                case "UBP":
                case "PNB":
                case "MBTC":
                    _BankCode = _BankCode.Substring(0, _BankCode.IndexOf("_")); //_BankCode.Substring(0, 3);
                    break;
            }

            return _BankCode;
        }

        public bool CanPost(string PaymentNumber, string EmpCode, string CompanyCode, List<string> PaymentNoList)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.PaymentNumber = PaymentNumber;
            _PaymentParams.IsCheckNull = false;
            _PaymentParams.IsInvalidMonth = false;
            _PaymentParams.IsAPVNotYetPosted = false;
            _PaymentParams.IsCollRptEmpty = false;
            _PaymentParams.IsSPGPaymentNotFound = false;
            _PaymentParams.IsNotYetAdvised = false;

            //_PaymentParams.IsCompanyNameNotFound = false;

            int InvalidMonth = DateTime.Today.Month - 2;
            List<string> _PaymentNosInBatch = new List<string>();

            //if (_PostingDate.Month <= InvalidMonth)
            //{
            //    _PaymentParams.IsInvalidMonth = true;
            //}
            int PaymentType = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNumber);
            string _CheckNo = string.Empty;
            _CheckNo = _RepositoryUnit.TblPaymentHdrRepository.GetCheckNo_ByPaymentNo(PaymentNumber);

            switch (PaymentType)
            {
                //case 2:
                //    {
                //        _PaymentParams.IsCheckNull = false;
                //    }
                //    break;

                case 1:
                    {
                        if (string.IsNullOrEmpty(_CheckNo))
                        {
                            _PaymentParams.IsCheckNull = true;
                        }

                        List<string> _PaymentNumbers = new List<string>();
                        _PaymentNumbers = _RepositoryUnit.TblUpdatedChequeNoRepository.GetPaymentNoListByCheckNo(_CheckNo);
                        _PaymentParams.IsCheckNoNotUnique = false;
                        _PaymentParams.IsCheckNoNotEqualToPVNo = false;
                        if (_PaymentNumbers.Count > 1)
                        {
                            _PaymentParams.IsCheckNoNotUnique = true;
                        }
                        foreach (string item in _PaymentNumbers)
                        {
                            if (item != PaymentNumber)
                            {
                                _PaymentParams.IsCheckNoNotEqualToPVNo = true;
                            }
                        }
                    }
                    break;
                default:
                    {
                        if (string.IsNullOrEmpty(_CheckNo))
                        {
                            _PaymentParams.IsCheckNull = true;
                        }
                    }
                    break;
            }

            _PaymentParams.IsInvalidDtlCount = false;

            if (_RepositoryUnit.TblPaymentDtlRepository.CountCreatedPaymentDtlByPaymentNumber(PaymentNumber) != 2)
            {
                _PaymentParams.IsInvalidDtlCount = true;
            }

            _PaymentParams.IsCheckNoUnprinted = false;
            _PaymentParams.IsChequeNotUpdated = false;
            if (_RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNumber) == 1)
            {
                if (!_RepositoryUnit.TblPaymentHdrRepository.IsCheckNoPrintedByPaymentNo(PaymentNumber))
                {
                    _PaymentParams.IsCheckNoUnprinted = true;
                }

                if (string.IsNullOrEmpty(_RepositoryUnit.TblUpdatedChequeNoRepository.CheckPaymentIfUploaded(PaymentNumber)))
                {
                    _PaymentParams.IsChequeNotUpdated = true;
                }
            }

            _PaymentParams.IsNoExpenseAcctCodePDC = false;

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblPDCRepository.GetPaymentNumberByPaymentNo(PaymentNumber)))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblPrepaymentExpenseRepository.CheckExpenseByAPVNo(_RepositoryUnit.TblPaymentHdrRepository.GetAPVNoByPaymentNo(PaymentNumber))))
                {
                    if (_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNumber))).ToUpper() == "PREPAYMENT")
                    {
                        _PaymentParams.IsNoExpenseAcctCodePDC = true;
                    }
                }
            }

            //_PaymentParams.ICR_SelectedPaymentNo = PaymentNo;

            _PaymentParams.HasPostingAccess = _RepositoryUnit.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("Payment", EmpCode, CompanyCode);

            if (_RepositoryUnit.TblInvoiceHdrRepository.GetAPVStatusByAPVNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNumber)) != "POSTED")
            {
                _PaymentParams.IsAPVNotYetPosted = true;
            }

            //CSP && Mktg Uploaded Collection Report Check
            string _ClassID = string.Empty;
            _ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNumber))).ToUpper();
            string[] ClassIDList = { "CSP", "MKTG SRV EXPENSE" };

            if (_ClassID.ToUpper().Equals("INVENTORY") && !string.IsNullOrEmpty(_RepositoryUnit.TblDataSourceHdrRepository.CheckRefNoByRefNo(_RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(PaymentNumber))))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblAdviseHistoryRepository.CheckSMSAdviceByPaymentNo(PaymentNumber)))
                {
                    _PaymentParams.IsNotYetAdvised = true;
                }
            }

            if (ClassIDList.Contains(_ClassID.ToUpper()))
            {
                _PaymentNosInBatch = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentNoListByBatchNo(_RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(PaymentNumber));

                //Check if payments in batch is selected in paymentNolist
                if (!_PaymentNosInBatch.All(str => PaymentNoList.Any(word => word.Equals(str))))
                {
                    //pumapasok dito pag selected lahat ng payment sa PaymentNosInBatch -> TRUE
                    _PaymentParams.IsSPGPaymentNotFound = true;
                    _PaymentParams.BatchNo = _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(PaymentNumber);
                }
                //if (!_PaymentNoList.Except(PaymentNoList).Any())
                //{
                //    _PaymentParams.IsSPGPaymentNotFound = true;
                //}
                //if (PaymentNoList.All(value => _PaymentNoList.Contains(value)))
                //{

                //}
                for (int i = 0; i < _PaymentNosInBatch.Count; i++)
                {
                    bool _break = false; ;
                    if (_PaymentParams.IsCollRptEmpty || _break)
                    {
                        break;
                    }

                    string _CompanyName = string.Empty;
                    switch (_ClassID)
                    {
                        case "CSP":
                            if (!string.IsNullOrEmpty(_RepositoryUnit.TblCSPHdrRepository.CheckEndorsedDateByBillNo(_RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(_PaymentNosInBatch[i]))))
                            {
                                _CompanyName = string.Empty;
                                _CompanyName = _RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName(_RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(_PaymentNosInBatch[i])));

                                if (!string.IsNullOrEmpty(_CompanyName))
                                {
                                    //_PaymentParams.IsCompanyNameNotFound = true;
                                    if (string.IsNullOrEmpty(_RepositoryUnit.TblUploadedCollectionReportRepository.CheckPaymentNo(_PaymentNosInBatch[i])))
                                    {
                                        _PaymentParams.IsCollRptEmpty = true;
                                        break;
                                    }
                                }
                                continue;
                            }
                            break;
                        case "MKTG SRV EXPENSE":
                            _CompanyName = string.Empty;
                            _CompanyName = _RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName(_RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(_PaymentNosInBatch[i])));

                            if (!string.IsNullOrEmpty(_CompanyName))
                            {
                                //_PaymentParams.IsCompanyNameNotFound = true;

                                if (string.IsNullOrEmpty(_RepositoryUnit.TblUploadedCollectionReportRepository.CheckPaymentNo(_PaymentNosInBatch[i])))
                                {
                                    _PaymentParams.IsCollRptEmpty = true;
                                    break;
                                }
                            }
                            break;

                        default:
                            _break = true;
                            break;
                    }
                }
            }

            return _PaymentRules.CanPost_Payment(_PaymentParams);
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

        public bool CanAdvise(qryAdvisePaymentList qryAdvisePaymentList, bool AdviseStat)
        {
            PaymentMaintenanceRules _PaymentMaintenanceRules = new PaymentMaintenanceRules();
            PaymentMaintenanceParams _PaymentMaintenanceParams = new PaymentMaintenanceParams();
            _PaymentMaintenanceParams.qryAdvisePaymentList = qryAdvisePaymentList;
            _PaymentMaintenanceParams.HasNoBranchEmail = false;
            _PaymentMaintenanceParams.HasNoRegisteredContact = true;
            _PaymentMaintenanceParams.IsBranchEmpty = true;
            _PaymentMaintenanceParams.IsAcctNoEmpty = false;

            _PaymentMaintenanceParams.CurrentPaymentNo = qryAdvisePaymentList.PaymentNumber;

            if (!_RepositoryUnit.TblPaymentHdrRepository.GetClassIDDescByPaymentNo(qryAdvisePaymentList.PaymentNumber).Equals("INVENTORY"))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.RefBranchEmailRepository.GetEmailByBranchCode(_RepositoryUnit.TblPaymentHdrRepository.GetChkBranchByPaymentNo(qryAdvisePaymentList.PaymentNumber))))
                {

                    _PaymentMaintenanceParams.HasNoBranchEmail = true;

                }
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblVendorContactRepository.GetVendorContactNoByVendorID
                (_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(qryAdvisePaymentList.PaymentNumber))))
            {
                _PaymentMaintenanceParams.HasNoRegisteredContact = false;
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblVendorContactRepository.GetDeptCodeByVendorID
                (_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(qryAdvisePaymentList.PaymentNumber))))
            {
                _PaymentMaintenanceParams.IsBranchEmpty = false;
            }

            if (!AdviseStat)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(qryAdvisePaymentList.PaymentNumber))))
                {
                    _PaymentMaintenanceParams.IsAcctNoEmpty = true;
                }
            }

            return _PaymentMaintenanceRules.CanAdvise(_PaymentMaintenanceParams);
        }

        public void InsertAuthorization(string InvoiceNo, string OldCheckName, string NewCheckName, string EmpID)
        {
            TblCheckNameAuthorization _TblCheckNameAuthorization = new TblCheckNameAuthorization();
            _TblCheckNameAuthorization.RefNo = InvoiceNo;
            _TblCheckNameAuthorization.SourceDoc = "INV";
            _TblCheckNameAuthorization.OldChequeName = OldCheckName;
            _TblCheckNameAuthorization.NewChequeName = NewCheckName;
            _TblCheckNameAuthorization.AuthorizationUser = _RepositoryUnit.TblAuthorizeUserRepository.GetSuperiorEmpCodeByEmpID(EmpID);
            _RepositoryUnit.TblCheckNameAuthorizationRepository.CreateAuthorization(ref _TblCheckNameAuthorization);

        }

        public bool CanReadFile(string ICR_ExcelFile_Path)
        {
            // gumawa ng rules kung may underscore "_" ang filename and bankcode, error pag wala.

            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();
            _PaymentParams.IsInvalidFileName = true;
            string FIleName = string.Empty;
            FIleName = System.IO.Path.GetFileNameWithoutExtension(ICR_ExcelFile_Path);

            if (FIleName.Contains("_"))
            {
                string BankCode = FIleName.Substring(0, FIleName.IndexOf("_")); //FIleName.Substring(0, 3);
                switch (BankCode)
                {
                    case "BDO":
                    case "UBP":
                    case "PNB":
                    case "MBTC":
                        _PaymentParams.IsInvalidFileName = false;
                        break;
                }
            }

            //_PaymentParams.ICR_SelectedPaymentNo = PaymentNo;

            return _PaymentRules.CanReadFile(_PaymentParams);
        }

        public IList<qryPaymentTypeBankAccounts> GetTypeOfPayment()
        {
            return _RepositoryUnit.RefBankAccountRepository.readCompanyPaymentsBankAccounts();
        }

        public DateTime GetInvoiceDateByPaymentNo(string PaymentNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetInvoiceDateByPaymentNo(PaymentNo);
        }

        public List<string> GetRequestNoListByBatchNo(string BatchRequestFileName)
        {
            List<string> _RequestNoList = new List<string>();
            //foreach (string item in BatchRequestFileName)
            //{
            _RequestNoList.AddRange(_RepositoryUnit.TblUploadedPRBatchRepository.GetAllRequestNoByPRBatchFileName(BatchRequestFileName));
            //}

            return _RequestNoList;
        }

        public List<string> GetVendorATCByVendorID(string VendorID)
        {
            return _RepositoryUnit.TblVendorATCRepository.GetVendorATCByVendorID(VendorID);
        }

        public void CorrectPaymentStatByPaymentNo(string PaymentNo)
        {
            if (_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(PaymentNo) == "VOID")
            {
                string _APVNo = string.Empty;

                _APVNo = _RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNo);

                List<string> _PaymentList = new List<string>();

                _PaymentList = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentNoListByAPVNo(_APVNo);

                if (_PaymentList.Count == 3)
                {
                    _RepositoryUnit.TblPaymentHdrRepository.VoidPaymentByAPVNo(_APVNo);
                    _RepositoryUnit.TblPaymentHdrRepository.UpdatePaymentAsPaidByPaymentNo(PaymentNo);
                }
            }
        }

        public void EstoreNotif(string PaymentNumber)
        {
            string _ReferenceNo = string.Empty;
            string _ROPNo = string.Empty;

        repeat:
            try
            {


                tblPaymentHdr _tblPaymentHdr = new tblPaymentHdr();
                int _ClassID = 0;

                _tblPaymentHdr = _RepositoryUnit.TblPaymentHdrRepository.Read(PaymentNumber);
                _ClassID = _RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_tblPaymentHdr.InvoiceNo);


                _ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(_tblPaymentHdr.InvoiceNo);
                _ROPNo = _RepositoryUnit.TblROPNoRepository.GetROPNoByReferenceNo(_ReferenceNo);

                if (_ClassID != 35 || string.IsNullOrEmpty(_ROPNo))
                {
                    return;
                }

                //if (_RepositoryUnit.RefBankAccountRepository.GetBankCodeByAcctNo(_tblPaymentHdr.AccountNo) == "PNB")
                //{

                //if (_tblPaymentHdr.PaymentType != 2)
                //{
                _tblPaymentHdr.AccountNo = _RepositoryUnit.TblDataSourceHdrRepository.GetAccountNoByRefNo(_ReferenceNo);
                //}
                //do not forget to include this in your source code
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;

                PayOutAccountVerificationDto _PHRequest = new PayOutAccountVerificationDto()
                {
                    ReferenceNo = _ROPNo, //LOOK UP ROP NO 
                    LPANo = _tblPaymentHdr.AccountNo, //LPANO - Account Number
                    RequestCode = "ROP", //dummy lang muna kasi wala pa kami lst ng status codes- PO - rop
                    ForwarderState = "ROP-PO" //PO-CK po-ap
                };

                //down JsonConvert dll via Nuget NewtonSoft.Json

                var stringPayload = JsonConvert.SerializeObject(_PHRequest);
                //var stringPayload = Json(_PHRequest); 
                HttpWebRequest vBranchAPIRequest = (HttpWebRequest)WebRequest.Create("http://192.168.1.5/api/PlanholderRequest/PostPlanholderRequest"); // Live
                //HttpWebRequest vBranchAPIRequest = (HttpWebRequest)WebRequest.Create("http://124.106.103.120:88/api/PlanholderRequest/PostPlanholderRequest/");// Test
                //HttpWebRequest vBranchAPIRequest = (HttpWebRequest)WebRequest.Create("https://localhost:44381/api/PlanholderRequest/PostPlanholderRequest/"); // Local

                vBranchAPIRequest.Method = "POST";
                vBranchAPIRequest.ContentType = "application/json";

                //bool _EstoreNotifSuccess = false;


                //username: Rudy and password: Bautista will be changed later on.
                vBranchAPIRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("AdmIn:s70G3T$CEP@9105pG_21"));
                vBranchAPIRequest.ContentLength = stringPayload.ToString().Length;
                vBranchAPIRequest.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                using (var streamWriter = new StreamWriter(vBranchAPIRequest.GetRequestStream()))
                {
                    streamWriter.Write(stringPayload);
                    streamWriter.Close();

                    using (HttpWebResponse response = (HttpWebResponse)vBranchAPIRequest.GetResponse())
                    {
                        //Your Code here
                    }
                }
            }
            catch (Exception ex)
            {
                Regex r = new Regex("400|500");
                if (r.IsMatch(ex.Message))//(ex.Message.Contains("500"))
                {
                    goto repeat;
                }
                //insert error to table
                TblRequestError _TblRequestError = new TblRequestError();
                _TblRequestError.ReferenceNo = _ReferenceNo;
                _TblRequestError.ROPNo = _ROPNo;
                _TblRequestError.ErrorDesc = ex.Message;
                _TblRequestError.Status = "PENDING";
                _RepositoryUnit.TblRequestErrorRepository.Create(_TblRequestError);
                throw new Exception("Estore Notification Error: " + ex.Message);
            }
        }
        //} 

        public IList<qryAdvisePaymentList> GetPaymentListForSendingAdvise(qryAdvisePaymentListCriteria _qryAdvisePaymentListCriteria)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentListForSendingAdvise(_qryAdvisePaymentListCriteria);
        }

        public void SendEmailNotificationToPH(string PaymentNo, bool IsSuccess, string BranchCode, string EmpCode)
        {
            StringBuilder sb = new StringBuilder();

            qryAdviseEmail _qryAdviseEmail = new qryAdviseEmail();
            string _VendorID = string.Empty;
            List<string> _VendorEmails = new List<string>();
            string _ClassID = string.Empty;
            //string _BranchName = string.Empty;
            string _BankCode = string.Empty;
            List<string> _To = new List<string>();
            List<string> _CC = new List<string>();
            List<string> _BCC = new List<string>();
            List<string> _AttachmentsList = new List<string>();
            string _ErrorString = string.Empty;
            //int _ROPSchedule = 0;
            string _ReferenceNo = string.Empty;
            string _EmailSubject = string.Empty;
            string _ROPSchedule = string.Empty;

            try
            {
                _VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(PaymentNo);
                _VendorEmails = _RepositoryUnit.TblVendorContactRepository.GetVendorEmailByVendorID(_VendorID);
                _ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(PaymentNo);

                if (_VendorEmails.Count <= 0 || _VendorEmails.Where(a => !a.Contains("@")).ToList().Count >= 1)
                {
                    return;
                }

                _ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.
                            GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNo)));
                //_BranchName = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetDescByDeptCode(_RepositoryUnit.TblVendorContactRepository.GetDeptCodeByVendorID(_VendorID));
                _To.AddRange(_VendorEmails);
                _BankCode = _RepositoryUnit.TblVendorBankAccountRepository.GetBankCodeByVendorID(_VendorID);

                if (!_ClassID.ToUpper().Equals("INVENTORY"))
                {
                    _ROPSchedule = _RepositoryUnit.TblROPNoRepository.GetROPSchedByRefNo(_ReferenceNo);
                    _qryAdviseEmail.RefNo = _RepositoryUnit.TblPaymentHdrRepository.GetCheckNo_ByPaymentNo(PaymentNo);
                    _qryAdviseEmail.Payee = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_VendorID);
                    _qryAdviseEmail.AccountNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(_VendorID);
                    _qryAdviseEmail.Amount = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(PaymentNo);
                    _qryAdviseEmail.Bank = _RepositoryUnit.RefBankRepository.GetBankDescByBankCode(_RepositoryUnit.TblVendorBankAccountRepository.GetBankCodeByVendorID(_VendorID));
                    _qryAdviseEmail.TrxDate = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(PaymentNo).ToString("MM/dd/yyyy");
                    _qryAdviseEmail.TypeOfPayout = _RepositoryUnit.RefClassIDDescRepository.GetDescByClassID(_ClassID);

                    _qryAdviseEmail.BranchDesc = _RepositoryUnit.RefBranchRepository.GetBranchDescByBranchCode(BranchCode);
                    _qryAdviseEmail.BranchAddress = _RepositoryUnit.RefBranchRepository.GetBranchAddressByBranchCode(BranchCode);
                    _qryAdviseEmail.BranchContactNo = _RepositoryUnit.RefBranchRepository.GetContactNoByBranchCode(BranchCode);


                    _EmailSubject = "Credit Advise";

                    if (_ClassID.Contains("ROP"))
                    {
                        _qryAdviseEmail.LPANo = _RepositoryUnit.TblPaymentHdrRepository.GetLPANoInRemarksByPaymentNo(PaymentNo);
                        _qryAdviseEmail.ROPNo = _RepositoryUnit.TblROPNoRepository.GetROPNoByReferenceNo(_ReferenceNo);
                    }

                    string _TbStyle = "style=" + (char)34 + "" + (char)34;
                    string _ThStyle = "";
                    string _TdStyle = "style=" + (char)34 + "color:black;" + (char)34;
                    string _Pstyle = "style=" + (char)34 + "color:black;" + (char)34;
                    string _FRed = "<font " + (char)34 + "color=red" + (char)34;

                    sb.Append("<!DOCTYPE>");
                    sb.Append("<html> ");
                    sb.Append("<body> ");

                    sb.Append("<p " + _Pstyle + " > ");

                    if (_ClassID.ToUpper() == "EROP")
                    {
                        sb.Append("Dear " + _qryAdviseEmail.Payee + ", ");
                        sb.Append("<br/>");
                        sb.Append("<br/>");
                    }

                    switch (_RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNo))
                    {
                        case 1:
                            //Cheque
                            //if (string.IsNullOrEmpty(_BankCode))
                            //{
                            //    _BankCode = _RepositoryUnit.RefBankAccountRepository.GetBankCodeByAcctNo(_RepositoryUnit.TblPaymentHdrRepository.GetAcctNoByPaymentNo(PaymentNo));
                            //    _qryAdviseEmail.Bank = _RepositoryUnit.RefBankRepository.GetBankDescByBankCode(_BankCode);
                            //}
                            switch (_ClassID)
                            {
                                case "EROP":
                                    //case "ROP": 
                                    sb.Append("Your " + _qryAdviseEmail.TypeOfPayout + " payout will now be transmitted to " + _qryAdviseEmail.BranchDesc + ". Please wait for our call on when you can claim your cheque. Kindly bring two valid IDs with signature upon claiming your check/s.");
                                    sb.Append("<br/>");
                                    sb.Append("<br/>");
                                    sb.Append("Below are the transaction details for your reference.");

                                    _EmailSubject = _qryAdviseEmail.TypeOfPayout + " " + "Application " + _qryAdviseEmail.ROPNo + " " + "Payout Status - CHEQUE FOR MAILING";
                                    break;
                                case "CAB/ECAB/ADB":
                                case "USB":
                                    if (IsSpecialClaim(PaymentNo))
                                    {
                                        _qryAdviseEmail.TypeOfPayout = "SPECIAL CLAIM";
                                    }
                                    //sb.Append("We would like to inform you that your " + _qryAdviseEmail.TypeOfPayout + " will be transmitted to your preferred branch.  Please wait for our call for the schedule of release and bring two valid IDs upon claiming your check/s.  Below are the details of payment:");
                                    sb.Append("Your insurance claim cheque will now be transmitted to " + _qryAdviseEmail.BranchDesc + " Please wait for our call on when you can claim your cheque. Kindly bring the complete death claim requirements and two valid IDs with signature upon claiming your check/s.");
                                    sb.Append("<br/>");
                                    sb.Append("<br/>");
                                    sb.Append("Below are the transaction details for your reference.");
                                    break;
                                default:
                                    sb.Append("We would like to inform you that your " + _qryAdviseEmail.TypeOfPayout + " will be transmitted to your preferred branch.  Please wait for our call for the schedule of release and bring two valid IDs upon claiming your check/s.  Below are the details of payment:");
                                    sb.Append("<br/>");
                                    sb.Append("<br/>");
                                    sb.Append("Below are the transaction details for your reference.");
                                    break;
                            }

                            sb.Append("</p>");

                            //sb.Append("<br>");

                            sb.Append("<table " + _TbStyle + ">");


                            if (_ClassID == "EROP")
                            {
                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">LPANo: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.LPANo + "  </td>");
                                sb.Append("</tr> ");

                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">ROP Form No: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.ROPNo + "  </td>");
                                sb.Append("</tr> ");
                            }

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Reference Number: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.RefNo + "  </td>");
                            sb.Append("</tr> ");

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Check Voucher No.: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + PaymentNo + "  </td>");
                            sb.Append("</tr> ");

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Payee: " + "</td>"); ;
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Payee + "  </td>");
                            sb.Append("</tr> ");

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Amount: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + Math.Round(_qryAdviseEmail.Amount, 2).ToString("N") + "  </td>");
                            sb.Append("</tr> ");

                            //sb.Append("<tr> ");
                            //sb.Append("<td " + _TdStyle + ">Payment Channel: " + "</td>");
                            //sb.Append("<td " + _TdStyle + "> CHECK </td>");
                            //sb.Append("</tr> ");

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Transaction Date: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TrxDate + "  </td>");
                            sb.Append("</tr> ");

                            if (_ClassID.ToUpper().Contains("EROP") && !string.IsNullOrEmpty(_ROPSchedule))
                            {
                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">Type of Payout: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TypeOfPayout + "  </td>");
                                sb.Append("</tr> ");
                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">ROP Inst.: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " ROP </td>");
                                sb.Append("</tr> ");
                            }

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Branch Address: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.BranchAddress + " </td>");
                            sb.Append("</tr> ");

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Branch Contact No.: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.BranchContactNo + "  </td>");
                            sb.Append("</tr> ");


                            sb.Append("</table> ");

                            break;

                        case 2:
                            //Bank Transfer
                            switch (IsSuccess)
                            {
                                case true:
                                    //if (_ClassID.ToUpper().Contains("ROP"))
                                    //{
                                    sb.Append("We have successfully transferred your " + _qryAdviseEmail.TypeOfPayout + " to your " + _qryAdviseEmail.Bank + " account ending in " + _qryAdviseEmail.AccountNo.Substring(_qryAdviseEmail.AccountNo.Length - 4) + ".");
                                    sb.Append("<br/>");
                                    sb.Append("<br/>");
                                    sb.Append("Below are the transaction details for your reference.");

                                    if (_ClassID == "EROP")
                                    {
                                        _EmailSubject = _qryAdviseEmail.TypeOfPayout + " " + "Application " + _qryAdviseEmail.ROPNo + " " + "Payout Status - SUCCESSFUL";
                                    }

                                    break;
                                //}
                                //sb.Append("We would like to inform you that the payment was successfully credited to your account. Below are the details of payment:");
                                //break;

                                case false:
                                    //switch (_qryAdviseEmail.Bank)
                                    //{
                                    //    case "GCASH": 
                                    sb.Append("Please be informed that the transfer to your " + _qryAdviseEmail.Bank.ToUpper() + " account ending in " + _qryAdviseEmail.AccountNo.Substring(_qryAdviseEmail.AccountNo.Length - 4) + " was ");
                                    sb.Append("unsuccessful. We reprocessed the payout thru cheque and this will be transmitted to your preferred branch - " + _qryAdviseEmail.BranchDesc + ".");

                                    if (_ClassID == "EROP")
                                    {
                                        _EmailSubject = _qryAdviseEmail.TypeOfPayout + " " + "Application " + _qryAdviseEmail.ROPNo + " " + "Payout Status - UNSUCCESSFUL";
                                    }
                                    break;

                                //    default:
                                //        sb.Append("Please be informed that the transfer to your " + _qryAdviseEmail.Bank.ToUpper() + " account with account number ending in " + _qryAdviseEmail.AccountNo.Substring(_qryAdviseEmail.AccountNo.Length - 4) + " was ");
                                //        sb.Append("unsuccessful. We reprocessed the payout thru cheque and this will be transmitted to your preferred branch - " + _BranchName);
                                //        break;
                                //}
                                //break;
                            }
                            sb.Append("</p>");

                            //sb.Append("<br>");
                            sb.Append("<table " + _TbStyle + ">");

                            if (_ClassID == "EROP")
                            {
                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">LPANo: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.LPANo + "  </td>");
                                sb.Append("</tr> ");

                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">ROP Form No: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.ROPNo + "  </td>");
                                sb.Append("</tr> ");
                            }

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Reference Number: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.RefNo + "  </td>");
                            sb.Append("</tr> ");

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Payee: " + "</td>"); ;
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Payee + "  </td>");
                            sb.Append("</tr> ");

                            //if (IsSuccess)
                            //{
                            //    sb.Append("<tr> ");
                            //    sb.Append("<td " + _TdStyle + ">Account Number: " + "</td>");
                            //    if (_qryAdviseEmail.Bank == "GCASH")
                            //    {
                            //        _qryAdviseEmail.AccountNo = Utilities.Utility.MaskString(_qryAdviseEmail.AccountNo);
                            //    }
                            //    sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.AccountNo + "  </td>");
                            //    sb.Append("</tr> ");
                            //}

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Amount: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + Math.Round(_qryAdviseEmail.Amount, 2).ToString("N") + "  </td>");
                            sb.Append("</tr> ");

                            //if (IsSuccess)
                            //{
                            //    sb.Append("<tr> ");
                            //    sb.Append("<td " + _TdStyle + ">Bank: " + "</td>");
                            //    sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Bank + "  </td>");
                            //    sb.Append("</tr> ");
                            //}

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Transaction Date: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TrxDate + "  </td>");
                            sb.Append("</tr> ");

                            sb.Append("<tr> ");
                            sb.Append("<td " + _TdStyle + ">Type of Payout: " + "</td>");
                            sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TypeOfPayout + "  </td>");
                            sb.Append("</tr> ");

                            if (_ClassID.ToUpper().Contains("EROP") && !string.IsNullOrEmpty(_ROPSchedule))
                            {
                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">ROP Inst.: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " ROP </td>");
                                sb.Append("</tr> ");
                            }

                            if (!IsSuccess)
                            {
                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">Branch Address: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.BranchAddress + " </td>");
                                sb.Append("</tr> ");

                                sb.Append("<tr> ");
                                sb.Append("<td " + _TdStyle + ">Branch Contact No.: " + "</td>");
                                sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.BranchContactNo + "  </td>");
                                sb.Append("</tr> ");
                            }

                            sb.Append("</table> ");

                            break;
                    }

                    //if (!IsSuccess)
                    //{
                    //sb.Append("<br>");
                    sb.Append("<br>");
                    sb.Append("For any inquiries, please coordinate with the branch on or after (<font style=" + (char)34 + "color:black;" + (char)34 + ">5 working days from date of email notification</font>).");
                    sb.Append("<br>");
                    sb.Append("<br>");
                    //} 

                    if (_ClassID.Contains("EROP") && !string.IsNullOrEmpty(_ROPSchedule))
                    {
                        if (Convert.ToInt32(_ROPSchedule.Substring(0, 1)) == 5)
                        {
                            sb.Append("Please note that this is your 5th and last Return of Premium benefit. With this, as stated in the article on Return of Premium Life Plan Contract, the plan can only be used for your memorial service only and can no longer be transferred nor assigned.");
                        }
                        else
                        {
                            sb.Append("Your " + Utilities.Utility.ToOrdinal(Convert.ToInt32(_ROPSchedule.Substring(0, 1)) + 1) + " Return of Premium schedule will be on " + _RepositoryUnit.TblROPNoRepository.GetReleaseDateByRefNo(_ReferenceNo).AddYears(Convert.ToInt32(_ROPSchedule.Substring(0, 1))).ToString("MMMM dd, yyyy") + ".");
                        }
                    }

                    sb.Append("<br/>");
                    sb.Append("<br/>");

                    sb.Append("Thank You.");
                    sb.Append("<br/>");
                    sb.Append("St. Peter Life Plan, Inc.");

                    sb.Append("</body> ");
                    sb.Append("</html> ");
                }
                else
                {
                    sb = new StringBuilder();
                    sb = CreateInventoryEmail(PaymentNo);
                    _EmailSubject = "Payment Details for Payment No: " + PaymentNo;
                    _CC = _RepositoryUnit.TblCarboncopyemailRepository.GetCreditAdvice_CC();
                }

                SendEmailNew(_To, _EmailSubject, sb.ToString(), _AttachmentsList, _CC, _BCC, true, "");
            }
            catch (Exception _error)
            {
                _ErrorString = _error.Message;
            }
            finally
            {
                string ReplacementString2 = " ";
                string bodyForm_replace = Regex.Replace(sb.ToString(), @"<[^>]+>|&nbsp;", ReplacementString2);

                if (string.IsNullOrEmpty(_ErrorString))
                {
                    if (_To.Count > 0)
                    {
                        CreateAdviseHistory(PaymentNo, "SUCCESS", IsSuccess, "PH EMAIL", bodyForm_replace, string.Join(",", _To.ToList()) + "," + string.Join(",", _CC.ToList()) + "," + string.Join(",", _BCC.ToList()), EmpCode, "");
                    }
                }
                else
                {
                    CreateAdviseHistory(PaymentNo, "FAILED", IsSuccess, "PH EMAIL", bodyForm_replace, string.Join(",", _To.ToList()) + "," + string.Join(",", _CC.ToList()) + "," + string.Join(",", _BCC.ToList()), EmpCode, _ErrorString);
                    //throw new Exception("Error at sending email: " + _ErrorString);
                }
            }
        }

        private StringBuilder CreateInventoryEmail(string PaymentNo)
        {
            StringBuilder sb = new StringBuilder();
            List<qryInventoryEmail> qryInventoryEmail = new List<qryInventoryEmail>();
            qryInventoryEmail = _RepositoryUnit.TblPaymentHdrRepository.GetInventoryEmailDetails(PaymentNo);

            string _TbStyle = "style=" + (char)34 + "" + (char)34;
            string _ThStyle = "style=" + (char)34 + "background-color:LightGray;color:black" + (char)34;
            string _TdStyle = "style=" + (char)34 + "" + (char)34;
            string _Pstyle = "style=" + (char)34 + "color:black;" + (char)34;
            string _FRed = "<font " + (char)34 + "color=red" + (char)34;

            sb.Append("<!DOCTYPE>");
            sb.Append("<html> ");
            sb.Append("<body> ");

            sb.Append("<p " + _Pstyle + " > ");


            sb.Append("Dear Sir/Ma’am: ");
            sb.Append("<br/>");
            sb.Append("<br/>");
            sb.Append("<br/>");

           
            switch (_RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNo))
            {
                case 2:
                    sb.Append("The following payment to your company has been credited to your nominated online account.");
                    break;

                default:
                    sb.Append("You may now collect the following payment to your company at the Head Office. Please present a valid government ID for verification.");
                    break;
            }

            sb.Append("</p>");
            sb.Append("<br/>");
            //sb.Append("<br>");
            sb.Append("<table cellpadding =" + (char)34 + "8" + (char)34 + ">");
            sb.Append("<tr> ");
            sb.Append("<th " + _ThStyle + ">PAYMENT NUMBER" + " </th>");
            sb.Append("<th " + _ThStyle + ">AMOUNT" + " </th>");
            sb.Append("<th " + _ThStyle + ">DATE" + " </th>");
            sb.Append("<th " + _ThStyle + ">PARTICULARS" + " </th>");
            sb.Append("</tr> ");


            //foreach (var item in qryInventoryEmail)
            //{
            //    sb.Append("<tr> ");

            //    sb.Append("<td " + _TdStyle + "; width:20%;> " + item.PaymentNumber + " </td>");
            //    sb.Append("<td " + _TdStyle + "; width:20%;> ₱ " + Math.Round(item.PaymentAmount, 2) + " </td>");
            //    sb.Append("<td " + _TdStyle + "; width:10%;> " + item.PaymentDate.ToString("MM/dd/yyyy") + " </td>");
            //    sb.Append("<td " + _TdStyle + "; width:50%;> " + item.Particulars + " </td>");
            //    sb.Append("</tr> ");
            //}

            sb.Append("<tr> ");

            sb.Append("<td " + _TdStyle + "; width:20%;> " + qryInventoryEmail.Select(a => a.PaymentNumber).FirstOrDefault() + " </td>");
            sb.Append("<td " + _TdStyle + "; width:20%;> ₱ " + qryInventoryEmail.Select(a => Math.Round(a.PaymentAmount, 2)).FirstOrDefault().ToString("N2") + " </td>");
            sb.Append("<td " + _TdStyle + "; width:10%;> " + qryInventoryEmail.Select(a => a.PaymentDate.ToString("MM/dd/yyyy")).FirstOrDefault() + " </td>");
            sb.Append("<td " + _TdStyle + "; width:50%;> " + string.Join("\n", qryInventoryEmail.Select(a => a.Particulars).ToList()) + " </td>");
            sb.Append("</tr> ");

            sb.Append("</table>");

            sb.Append("<br/>");

            switch (_RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNo))
            {
                case 2:
                    sb.Append("Kindly submit the original hard copies of the sales invoices and official receipts to the casket factory which you delivered to.");
                    sb.Append("<br/>");
                    sb.Append("<br/>");
                    sb.Append("Please confirm the receipt of payment through email.");
                    break;
                default:
                    sb.Append("If an authorized representative will be collecting on your behalf, please submit a written authorization and a photocopy of your valid government ID and your representative’s valid government ID for verification purposes.");
                    break;
            }

            sb.Append("<br/>");
            sb.Append("<br/>");

            sb.Append("Thank You,");
            sb.Append("<br/>");
            sb.Append("<br/>");
            sb.Append("ST. PETER CASKET – HEAD OFFICE");

            sb.Append("<br/>");
            sb.Append("<br/>");
            sb.Append("<br/>");
            sb.Append("<br/>");

            sb.Append("***This is a system generated email. Please do not reply. ***");

            sb.Append("</body> ");
            sb.Append("</html> ");

            return sb;
        }

        public void SendSMSNotificationToPH(string PaymentNo, bool IsSuccess, string EmpCode, string BranchCode, RefCompany RefCompany)
        {
            StringBuilder sb = new StringBuilder();
            qryAdviseSms _qryAdviseSms = new qryAdviseSms();
            string _VendorID = string.Empty;
            string _ClassID = string.Empty;
            string _VendorContactNo = string.Empty;
            //string _PayoutDesc = string.Empty;
            string _ReferenceNo = string.Empty;
            string _Note = string.Empty;
            string _InventorySMS = string.Empty;
            bool _IsInfoText = false;

            _VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(PaymentNo);
            _ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.
                        GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNo)));
            _VendorContactNo = _RepositoryUnit.TblVendorContactRepository.GetVendorContactNoByVendorID(_VendorID);
            _ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(PaymentNo);

            _qryAdviseSms.Bank = _RepositoryUnit.RefBankRepository.GetBankDescByBankCode(_RepositoryUnit.TblVendorBankAccountRepository.GetBankCodeByVendorID(_VendorID));
            _qryAdviseSms.BankAcctNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(_VendorID);
            _qryAdviseSms.Amount = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(PaymentNo);
            _qryAdviseSms.TypeOfPayout = _RepositoryUnit.RefClassIDDescRepository.GetDescByClassID(_ClassID);
            _qryAdviseSms.CheckNo = _RepositoryUnit.TblPaymentHdrRepository.GetCheckNo_ByPaymentNo(PaymentNo);
            _qryAdviseSms.BranchDesc = _RepositoryUnit.RefBranchRepository.GetBranchDescByBranchCode(BranchCode);

            switch (_ClassID.ToUpper())
            {
                case "ROP":
                case "EROP":
                    _qryAdviseSms.ROPSchedule = Convert.ToInt32(Utilities.Utility.ReplaceOrdinal(_RepositoryUnit.TblROPNoRepository.GetROPSchedByRefNo(_ReferenceNo).ToUpper()));//_qryAdviseSms.ROPSchedule = Utilities.Utility.ReplaceOrdinal(_RepositoryUnit.TblROPNoRepository.GetROPNoByReferenceNo(_ReferenceNo)); //
                    //_qryAdviseSms.ROPSchedule = Utilities.Utility.ToOrdinal(Convert.ToInt32(_qryAdviseSms.ROPSchedule));
                    _qryAdviseSms.ReleaseDate = _RepositoryUnit.TblROPNoRepository.GetReleaseDateByRefNo(_ReferenceNo);
                    break;
                case "INVENTORY":
                    _Note = _RepositoryUnit.TblInvoiceHdrRepository.GetNotesByAPVNo(_RepositoryUnit.TblPaymentHdrRepository.GetAPVNoByPaymentNo(PaymentNo));
                    //_InventorySMS = "Hello! The payment for St. Peter PO number/ Sales Invoice number " + _Note + " is now available. You may now collect the payment or check your online account. If payment is done. Please disregard this message. Thank you!";
                    _IsInfoText = false;
                    string Remarks = _RepositoryUnit.TblInvoiceHdrRepository.GetRemarksByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetAPVNoByPaymentNo(PaymentNo));
                    if (string.IsNullOrEmpty(_qryAdviseSms.BankAcctNo))
                    {
                        _InventorySMS = "Hello, you may now collect the check payment to your company " + _Note.Substring(_Note.LastIndexOf((" SI:"))).ToString().Replace("SI: ", "").TrimStart() + " at the Head Office. St. Peter";
                        break;
                    }
                    _InventorySMS = "Hello, the payment to your company " + _Note.Substring(_Note.LastIndexOf((" SI:"))).ToString().Replace("SI: ", "").TrimStart() + " was credited to your nominated online account. St. Peter";
                    break;
            }

            switch (IsSuccess)
            {
                case true:
                    switch (_RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNo))
                    {
                        case 1:
                            switch (_ClassID.ToUpper())
                            {
                                case "ROP":
                                case "EROP":
                                    sb.Append("Your " + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " ROP check is for mailing to St. Peter " + _qryAdviseSms.BranchDesc + ". We will call you to claim your check. Bring 2 valid IDs with signature.");
                                    break;

                                case "CSV":
                                case "CSV-SPFC":
                                    sb.Append("Your CSV check is for mailing to St. Peter " + _qryAdviseSms.BranchDesc + ". We will call you to claim your check. Bring 2 valid IDs with signature.");
                                    break;

                                case "CAB/ECAB/ADB":
                                case "USB":
                                    if (IsSpecialClaim(PaymentNo))
                                    {
                                        sb.Append("Your claims check is for mailing St. Peter " + _qryAdviseSms.BranchDesc + ". We will call you to claim your check. Bring 2 valid IDs with signature & the complete claims documents.");
                                        break;
                                    }
                                    sb.Append("Your claims check is for mailing St. Peter " + _qryAdviseSms.BranchDesc + ". We will call you to claim your check. Bring 2 valid IDs with signature.");
                                    break;

                                case "INVENTORY":
                                    sb.Append(_InventorySMS);
                                    break;

                                //default:

                                //    break;
                            }
                            break;

                        case 2:
                            switch (_ClassID.ToUpper())
                            {
                                case "CAB/ECAB/ADB":
                                case "USB":
                                    _qryAdviseSms.TypeOfPayout = "Insurance Claims";
                                    break;
                            }
                            switch (_qryAdviseSms.Bank.ToUpper())
                            {
                                case "GCASH":
                                    switch (_ClassID)
                                    {
                                        case "ROP":
                                        case "EROP":
                                            if (_qryAdviseSms.ROPSchedule <= 4)
                                            {
                                                sb.Append("We have credited P" + _qryAdviseSms.Amount.ToString("N2") + " to your GCash no. " + Utilities.Utility.MaskString(_qryAdviseSms.BankAcctNo) + " for your " + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " ROP payout. Ref. # " + _qryAdviseSms.CheckNo + ". ");
                                                sb.Append("Your " + Utilities.Utility.ToOrdinal(_qryAdviseSms.ROPSchedule + 1) + " ROP payout will be on " + _qryAdviseSms.ReleaseDate.AddYears(_qryAdviseSms.ROPSchedule).ToString("MMMM dd, yyyy") + ".");
                                                break;
                                            }
                                            //5th ROP
                                            sb.Append("We have credited P" + _qryAdviseSms.Amount.ToString("N2") + " to your GCash no. " + Utilities.Utility.MaskString(_qryAdviseSms.BankAcctNo) + " for your " + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " and last ROP payout. Ref. # " + _qryAdviseSms.CheckNo + ". ");
                                            break;

                                        case "INVENTORY":
                                            sb.Append(_InventorySMS);
                                            break;
                                        default:
                                            sb.Append("We have credited P" + _qryAdviseSms.Amount.ToString("N2") + " to your GCash no. " + Utilities.Utility.MaskString(_qryAdviseSms.BankAcctNo) + " for your " + _qryAdviseSms.TypeOfPayout + " payout. Ref. # " + _qryAdviseSms.CheckNo + ". ");

                                            break;
                                    }
                                    break;

                                default:
                                    switch (_ClassID.ToUpper())
                                    {
                                        case "ROP":
                                        case "EROP":
                                            if (Convert.ToInt32(_qryAdviseSms.ROPSchedule) <= 4)
                                            {
                                                sb.Append("We have credited P" + _qryAdviseSms.Amount.ToString("N2") + " to your account ending in " + _qryAdviseSms.BankAcctNo.Substring(_qryAdviseSms.BankAcctNo.Length - 4) + " for your " + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " ROP payout. Ref. # " + _qryAdviseSms.CheckNo + ". ");
                                                sb.Append("Your " + Utilities.Utility.ToOrdinal(Convert.ToInt32(_qryAdviseSms.ROPSchedule + 1)) + " ROP payout will be on " + _qryAdviseSms.ReleaseDate.AddYears(Convert.ToInt32(_qryAdviseSms.ROPSchedule)).ToString("MMMM dd, yyyy") + ".");
                                                break;
                                            }
                                            sb.Append("We have credited P" + _qryAdviseSms.Amount.ToString("N2") + " to your account ending in " + _qryAdviseSms.BankAcctNo.Substring(_qryAdviseSms.BankAcctNo.Length - 4) + " for your " + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " and last ROP payout. Ref. # " + _qryAdviseSms.CheckNo + ". ");
                                            break;

                                        case "INVENTORY":
                                            sb.Append(_InventorySMS);
                                            break;

                                        default:
                                            sb.Append("We have credited P" + _qryAdviseSms.Amount.ToString("N2") + " to your account ending in " + _qryAdviseSms.BankAcctNo.Substring(_qryAdviseSms.BankAcctNo.Length - 4) + " for your " + _qryAdviseSms.TypeOfPayout + " payout. Ref. # " + _qryAdviseSms.CheckNo + ". ");

                                            break;
                                    }
                                    break;
                            }
                            break;
                    }
                    break;

                case false:
                    //sb.Append("Crediting of your " + _qryAdviseSms.TypeOfPayout + " Payout was unsuccessful. Check will be processed and will be sent to your preferred branch.");
                    switch (_qryAdviseSms.Bank.ToUpper())
                    {
                        case "GCASH":
                            {
                                switch (_ClassID)
                                {
                                    case "ROP":
                                    case "EROP":
                                        sb.Append("Crediting of your " + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " ROP Payout to your GCash no " + Utilities.Utility.MaskString(_qryAdviseSms.BankAcctNo) + " was unsuccessful. A check will be processed & mailed to your preferred branch-St. Peter " + _qryAdviseSms.BranchDesc + ".");
                                        break;

                                    case "CAB/ECAB/ADB":
                                    case "USB":
                                        sb.Append("Crediting of your Insurance Claim Payout to your GCash no. " + Utilities.Utility.MaskString(_qryAdviseSms.BankAcctNo) + " was unsuccessful. A check will be processed & mailed to your preferred branch - St. Peter  " + _qryAdviseSms.BranchDesc + ".");
                                        break;

                                    default:
                                        sb.Append("Crediting of your " + _ClassID.ToUpper() + " Payout to your GCash no. " + Utilities.Utility.MaskString(_qryAdviseSms.BankAcctNo) + " was unsuccessful. A check will be processed & mailed to your preferred branch - St. Peter  " + _qryAdviseSms.BranchDesc + ".");
                                        break;
                                }
                            }
                            break;

                        default:
                            switch (_ClassID.ToUpper())
                            {
                                case "ROP":
                                case "EROP":
                                    sb.Append("Crediting of your " + Utilities.Utility.GetScheduleInReferenceNo(_ReferenceNo) + " ROP Payout to your account ending in " + _qryAdviseSms.BankAcctNo.Substring(_qryAdviseSms.BankAcctNo.Length - 4) + " was unsuccessful. A check will be processed & mailed to your preferred branch " + _qryAdviseSms.BranchDesc + ".");
                                    break;

                                case "CAB/ECAB/ADB":
                                case "USB":
                                    sb.Append("Crediting of your Insurance Claim Payout to your account ending in " + _qryAdviseSms.BankAcctNo.Substring(_qryAdviseSms.BankAcctNo.Length - 4) + " was unsuccessful. A check will be processed & mailed to your preferred branch " + _qryAdviseSms.BranchDesc + ".");
                                    break;

                                default:
                                    sb.Append("Crediting your " + _ClassID.ToUpper() + " Payout to your account ending in " + _qryAdviseSms.BankAcctNo.Substring(_qryAdviseSms.BankAcctNo.Length - 4) + " was unsuccessful. A check will be processed and mailed to your preferred branch  " + _qryAdviseSms.BranchDesc + ".");
                                    break;
                            }
                            break;
                    }
                    break;
            }


            //sb.Append("Thank You.");

            string _ErrorString = string.Empty;
            try
            {
                SendSMSNew(_VendorContactNo, sb.ToString(), _IsInfoText);
                UpdateSPASv2Stat(PaymentNo, RefCompany);
                //switch (_ClassID)
                //{
                //    case "EROP":
                //        EstoreNotif(PaymentNo);
                //        break;
                //}
            }
            catch (Exception _error)
            {
                _ErrorString = _error.Message;
            }
            finally
            {
                if (string.IsNullOrEmpty(_ErrorString))
                {
                    CreateAdviseHistory(PaymentNo, "SUCCESS", IsSuccess, "PH SMS", sb.ToString(), _VendorContactNo, EmpCode, "");
                }
                else
                {
                    CreateAdviseHistory(PaymentNo, "FAILED", IsSuccess, "PH SMS", sb.ToString(), _VendorContactNo, EmpCode, _ErrorString);
                    throw new Exception("Error in Sending SMS: " + _ErrorString);
                }
            }
            //TriggerSMS(_VendorContactNo,sb,PaymentNo,IsSuccess,EmpCode);
        }

        //private void TriggerSMS(string _VendorContactNo, StringBuilder sb, string PaymentNo, bool IsSuccess, string EmpCode)
        //{
        //    string _ErrorString = string.Empty;
        //    try
        //    {
        //        SendSMSNew(_VendorContactNo, sb.ToString());
        //    }
        //    catch (Exception _error)
        //    {
        //        _ErrorString = _error.Message;
        //    }
        //    finally
        //    {
        //        if (string.IsNullOrEmpty(_ErrorString))
        //        {
        //            CreateAdviseHistory(PaymentNo, "SUCCESS", IsSuccess, "PH SMS", sb.ToString(), _VendorContactNo, EmpCode, "");
        //        }
        //        else
        //        {
        //            CreateAdviseHistory(PaymentNo, "FAILED", IsSuccess, "PH SMS", sb.ToString(), _VendorContactNo, EmpCode, _ErrorString);
        //        }
        //    }
        //}

        public void SendSMSNew(string Receiver, string Message, bool IsInfoTxt)
        {
            bool _IsSuccess = false;

            if (IsInfoTxt)
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;

                InfoTextParams _InfoTextParams = new InfoTextParams();
                _InfoTextParams.BodyMessage = Message;
                _InfoTextParams.MobileNo = Receiver;
                _InfoTextParams.ComNum = 5;
                _InfoTextParams.UserID = "SPASv1";

                ////down JsonConvert dll via Nuget NewtonSoft.Json

                var stringPayload = JsonConvert.SerializeObject(_InfoTextParams);
                HttpWebRequest vBranchAPIRequest = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings.Get("InfoTextSMS_SPASv2")); //Dapat naka App.config ang URL

                vBranchAPIRequest.Method = "POST";
                vBranchAPIRequest.ContentType = "application/json";

                ////bool _EstoreNotifSuccess = false;

                //vBranchAPIRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("sa:$PGG3T1CeP@202150_70")); //Pati ito nasa App.Config
                vBranchAPIRequest.ContentLength = stringPayload.ToString().Length;
                vBranchAPIRequest.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                using (var streamWriter = new StreamWriter(vBranchAPIRequest.GetRequestStream()))
                {
                    streamWriter.Write(stringPayload);
                    streamWriter.Close();

                    using (HttpWebResponse response = (HttpWebResponse)vBranchAPIRequest.GetResponse())
                    {
                        ////Your Code here
                    }
                }
                return;
            }

            UseYonduSMS(Receiver, Message, ref _IsSuccess);
            if (!_IsSuccess)
            {
                UsePLDTSMS(Receiver, Message);
            }
        }

        private void UseYonduSMS(String Receiver, String Message, ref bool _IsSuccess)
        {
            try
            {
                string broadcast = "https://api.m360.com.ph/v3/api/broadcast";
                string username = "stpeter";
                string password = "ZY758QNT";

                //Receiver = "09168777787";

                ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                //try
                //{
                SMSApi _SMSApi = new SMSApi()
                {
                    username = username,
                    password = password,
                    msisdn = Receiver,
                    content = Message,
                    shortcode_mask = "STPETER",
                    rcvd_transid = Receiver,
                    is_intl = false
                };

                var stringPayload = JsonConvert.SerializeObject(_SMSApi);

                WebClient client = new WebClient();

                client.Headers["Content-type"] = "application/json";
                client.Headers["Media-type"] = "application/json";
                client.Headers["Accept"] = "application/json";
                client.Encoding = Encoding.UTF8;
                //the official URL

                var json = client.UploadString(broadcast, stringPayload);

                YonduResponse _YonduResponse = new YonduResponse();

                _YonduResponse = JsonConvert.DeserializeObject<YonduResponse>(json);

                _IsSuccess = true;

                //HttpWebResponse response = (HttpWebResponse)requestyondu.GetResponse();
                //string returnStr;
                //using (var streamReader = new StreamReader(response.GetResponseStream()))
                //{
                //    returnStr = streamReader.ReadToEnd();
                //} // AS PER SIR RON -> 001 result of HttpWebResponse

            }
            catch (Exception e)
            {
                //throw new Exception("Sending SMS error: " + e.Message);
                _IsSuccess = false;
            }
        }

        private void UsePLDTSMS(String mobilenumber, String message)
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)192 | (SecurityProtocolType)768 | (SecurityProtocolType)3072;
            try
            {
                var smsRequest = (HttpWebRequest)WebRequest.Create("https://messagingsuite.smart.com.ph/cgphttp/servlet/sendmsg");

                smsRequest.Method = "POST";

                smsRequest.ContentType = "application/x-www-form-urlencoded";

                //smsRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("davidga@stpeter.com.ph:$M@R1_@p1"));

                //smsRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("davidga@stpeter.com.ph:tN@857Yz"));
                smsRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes("davidga@stpeter.com.ph:$m@3TSw3"));

                string postData = "destination=" + mobilenumber + "&text=" + message + "&source=STPETER";

                ASCIIEncoding encoding = new ASCIIEncoding();

                byte[] byte1 = encoding.GetBytes(postData);

                smsRequest.ContentLength = byte1.Length;

                using (var newStream = smsRequest.GetRequestStream())
                {
                    newStream.Write(byte1, 0, byte1.Length);
                    newStream.Close();

                    using (HttpWebResponse response = (HttpWebResponse)smsRequest.GetResponse())
                    {
                        //MessageBox.Show("Post transaction completed!");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public void SendEmailNew(List<string> To, string Subject, string Body, List<string> AttachmentPath,
                               List<string> EmailCC, List<string> EmailBCC, bool IsPH, string _EROPEmail) //, string Email_User, string Email_Pw)
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate(object s, X509Certificate certificate,
                X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
            SmtpClient mailClient = new SmtpClient();
            mailClient.Host = "smtp-relay.gmail.com";//124.106.103.116
            mailClient.Port = 587;
            mailClient.EnableSsl = true;
            mailClient.UseDefaultCredentials = false;
            //mailClient.Credentials = new NetworkCredential("accounting-notification@stpeter.com.ph", "");

            //MailMessage email = new MailMessage();
            MailMessage email = new MailMessage();
            //notifications@stpeter.com.ph pag PH // accounting-notification@stpeter.com.ph pag branch

            if (string.IsNullOrEmpty(_EROPEmail))
            {
                switch (IsPH)
                {
                    case true:
                        email.From = new MailAddress("notifications@stpeter.com.ph");
                        break;
                    default:
                        email.From = new MailAddress("accounting-notification@stpeter.com.ph");
                        break;
                }
            }
            else
            {
                email.From = new MailAddress(_EROPEmail);
            }

            email.Subject = Subject;
            email.Body = Body;

            foreach (string EmailAdd in To)
            {
                if (!string.IsNullOrEmpty(EmailAdd))
                {
                    email.To.Add(EmailAdd);
                }
            }

            foreach (string CC_mail in EmailCC)
            {
                if (!string.IsNullOrEmpty(CC_mail))
                {
                    email.CC.Add(CC_mail);
                }
            }

            foreach (string BCC_Email in EmailBCC)
            {
                if (!string.IsNullOrEmpty(BCC_Email))
                {
                    email.Bcc.Add(BCC_Email);
                }
            }

            foreach (string item in AttachmentPath)
            {
                if (!string.IsNullOrEmpty(item))
                {
                    email.Attachments.Add(new System.Net.Mail.Attachment(item));
                }
            }

            email.IsBodyHtml = true;


            //email.To.Clear();
            //email.CC.Clear();
            //email.Bcc.Clear();

            //email.To.Add("rudyab@stpeter.com.ph");

            mailClient.Send(email);

            mailClient.Dispose();
            mailClient = null;
            email.Dispose();
        }

        //public StringBuilder CreatePHContent(string PaymentNo)
        //{
        //    try
        //    {
        //        StringBuilder sb = new StringBuilder();
        //        qryAdviseEmail _qryAdviseEmail = new qryAdviseEmail();
        //        string _ClassID = string.Empty;
        //        string _TdStyle = "style=" + (char)34 + "color:black;" + (char)34;
        //        string _VendorID = string.Empty;
        //        _VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(PaymentNo);

        //        _qryAdviseEmail.LPANo = _RepositoryUnit.TblPaymentHdrRepository.GetLPANoInRemarksByPaymentNo(PaymentNo);
        //        _qryAdviseEmail.Payee = _RepositoryUnit.TblVendorRepository.GetVendorName_ByVendorID(_VendorID);
        //        _qryAdviseEmail.Email = _RepositoryUnit.TblVendorContactRepository.GetDefaultEmailByVendorID(_VendorID);
        //        _qryAdviseEmail.MobileNo = _RepositoryUnit.TblVendorContactRepository.GetVendorContactNoByVendorID(_VendorID);

        //        _ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.
        //                       GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNo)));
        //        switch (_ClassID)
        //        {
        //            case "ROP":
        //            case "EROP":

        //                sb.Append("<tr> ");
        //                sb.Append("<td " + _TdStyle + "> " + _qryAdviseEmail.LPANo + " </td>");
        //                sb.Append("<td " + _TdStyle + "> " + _qryAdviseEmail.Payee + " </td>");
        //                sb.Append("<td " + _TdStyle + "> " + _qryAdviseEmail.Email + " </td>");
        //                sb.Append("<td " + _TdStyle + "> " + _qryAdviseEmail.MobileNo + " </td>");
        //                sb.Append("</tr>");

        //                break;

        //            default:
        //                break;
        //        }


        //        return sb;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error in creating branch 2nd content:" + ex.ToString());
        //    }
        //}

        public StringBuilder CreateEmailContent(string PaymentNo)
        {
            try
            {

                StringBuilder sb = new StringBuilder();
                qryAdviseEmail _qryAdviseEmail = new qryAdviseEmail();
                string _VendorID = string.Empty;
                string _VendorEmail = string.Empty;
                string _ClassID = string.Empty;
                string _BankCode = string.Empty;

                _VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(PaymentNo);
                //_VendorEmail = _RepositoryUnit.TblVendorContactRepository.GetVendorEmailByVendorID(_VendorID);
                _ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.
                                GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNo)));
                _BankCode = _RepositoryUnit.TblVendorBankAccountRepository.GetBankCodeByVendorID(_VendorID);

                _qryAdviseEmail.RefNo = _RepositoryUnit.TblPaymentHdrRepository.GetCheckNo_ByPaymentNo(PaymentNo);
                _qryAdviseEmail.Payee = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_VendorID);
                _qryAdviseEmail.AccountNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(_VendorID);
                _qryAdviseEmail.Amount = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(PaymentNo);
                _qryAdviseEmail.Bank = _RepositoryUnit.RefBankRepository.GetBankDescByBankCode(_BankCode);
                _qryAdviseEmail.TrxDate = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(PaymentNo).ToString("MM/dd/yyyy");
                _qryAdviseEmail.TypeOfPayout = _RepositoryUnit.RefClassIDDescRepository.GetDescByClassID(_ClassID);
                _qryAdviseEmail.LPANo = _RepositoryUnit.TblPaymentHdrRepository.GetLPANoInRemarksByPaymentNo(PaymentNo);

                //
                string _TdStyle = "style=" + (char)34 + "color:black;" + (char)34;

                sb.Append("<tr> ");
                //sb.Append("<td " + _TdStyle + ">Reference Number: " + "</td>");
                switch (_RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNo))
                {
                    case 1:
                        if (string.IsNullOrEmpty(_BankCode))
                        {
                            _BankCode = _RepositoryUnit.RefBankAccountRepository.GetBankCodeByAcctNo(_RepositoryUnit.TblPaymentHdrRepository.GetAcctNoByPaymentNo(PaymentNo));
                            _qryAdviseEmail.Bank = _RepositoryUnit.RefBankRepository.GetBankDescByBankCode(_BankCode);
                        }
                        sb.Append("<td " + _TdStyle + ">" + _RepositoryUnit.TblPaymentHdrRepository.GetCheckNo_ByPaymentNo(PaymentNo) + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Payee.ToUpper() + "  </td>");
                        sb.Append("<td " + _TdStyle + "> CHEQUE </td>");
                        sb.Append("<td " + _TdStyle + ">PHP " + Math.Round(_qryAdviseEmail.Amount, 2).ToString("N") + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Bank.ToUpper() + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TrxDate + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TypeOfPayout.ToUpper() + "  </td>");
                        break;

                    case 2:
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.RefNo + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Payee.ToUpper() + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.AccountNo + "  </td>");
                        sb.Append("<td " + _TdStyle + ">PHP " + Math.Round(_qryAdviseEmail.Amount, 2).ToString("N") + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Bank.ToUpper() + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TrxDate + "  </td>");
                        sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TypeOfPayout.ToUpper() + "  </td>");
                        break;
                }
                sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.LPANo.ToUpper() + "  </td>");
                sb.Append("</tr> ");

                //sb.Append("<tr> ");
                //sb.Append("<td " + _TdStyle + ">Payee: " + "</td>"); ;
                //sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Payee.ToUpper() + "  </td>");
                //sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Bank.ToUpper() + "  </td>");
                //sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TypeOfPayout.ToUpper() + "  </td>");
                //sb.Append("</tr> ");

                //sb.Append("<tr> ");
                //sb.Append("<td " + _TdStyle + ">Account Number: " + "</td>");
                //sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.AccountNo + "  </td>");
                //sb.Append("</tr> ");

                //sb.Append("<tr> ");
                //sb.Append("<td " + _TdStyle + ">Amount: " + "</td>");
                //sb.Append("<td " + _TdStyle + ">PHP" + Math.Round(_qryAdviseEmail.Amount, 2).ToString("N") + "  </td>");
                //sb.Append("</tr> ");

                //sb.Append("<tr> ");
                //sb.Append("<td " + _TdStyle + ">Bank: " + "</td>");
                //sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.Bank.ToUpper() + "  </td>");
                //sb.Append("</tr> ");

                //sb.Append("<tr> ");
                //sb.Append("<td " + _TdStyle + ">Transaction Date: " + "</td>");
                //sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TrxDate + "  </td>");
                //sb.Append("</tr> ");

                //sb.Append("<tr> ");
                //sb.Append("<td " + _TdStyle + ">Type of Payout: " + "</td>");
                //sb.Append("<td " + _TdStyle + ">" + _qryAdviseEmail.TypeOfPayout.ToUpper() + "  </td>");
                //sb.Append("</tr> ");

                sb.Append("<br>");

                return sb;
            }
            catch (Exception ex)
            {
                throw new Exception("Error in creating email content:" + ex.ToString());
            }
        }

        public void SendEmailNotificationToBranch(string PaymentNumber, bool IsSuccessAdvise, string BranchCode, StringBuilder EmailContent, string EmpCode)
        {
            string _ErrorString = string.Empty;
            string _ClassID = string.Empty;
            string _EROP_OrigBranch = string.Empty;
            List<string> _To = new List<string>();
            List<string> _CC = new List<string>();
            List<string> _BCC = new List<string>();
            List<string> _AttachmentsList = new List<string>();

            string _TbStyle = "style=" + (char)34 + "" + (char)34;
            string _ThStyle = "style=" + (char)34 + "background-color:LightGray;color:black;" + (char)34;
            string _TdStyle = "style=" + (char)34 + "" + (char)34;
            string _Pstyle = "style=" + (char)34 + "color:black;" + (char)34;
            string _FRed = "<font " + (char)34 + "color=red" + (char)34;

            _ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNumber)));

            if (_ClassID == "EROP")
            {
                _EROP_OrigBranch = _RepositoryUnit.TblDataSourceHdrRepository.GetDeptCodeByRefNo(_RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(PaymentNumber));

                //if (IsSuccessAdvise)
                //{
                //    BranchCode = _EROP_OrigBranch;
                //}
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE>");
            sb.Append("<html> ");
            sb.Append("<body> ");
            if (_ClassID == "EROP")
            {
                if (_EROP_OrigBranch.TrimStart().TrimEnd() != BranchCode.TrimStart().TrimEnd())
                {
                    sb.Append("<p " + _Pstyle + " > Dear " + _RepositoryUnit.RefBranchRepository.GetBranchDescByBranchCode(BranchCode) + " & " + _RepositoryUnit.RefBranchRepository.GetBranchDescByBranchCode(_EROP_OrigBranch) + " Branch,");
                }
                else
                {
                    sb.Append("<p " + _Pstyle + " > Dear " + _RepositoryUnit.RefBranchRepository.GetBranchDescByBranchCode(BranchCode) + " Branch,");
                }
            }
            else
            {
                sb.Append("<p " + _Pstyle + " > Dear " + _RepositoryUnit.RefBranchRepository.GetBranchDescByBranchCode(BranchCode) + " Branch,");
            }

            sb.Append("</p> <br>");
            //sb.Append("<br>");
            switch (IsSuccessAdvise)
            {
                case true:
                    sb.Append("<p " + _Pstyle + " > We would like to inform you that the payment was successfully credited to this account(s).  Below are the details of payment(s):");
                    break;

                case false:
                    sb.Append("<p " + _Pstyle + " > We would like to inform you that the payment was un-successfully credited to this account(s) and for check process.  Below are the details of payment(s):");
                    break;
            }

            sb.Append("</p> ");
            sb.Append("<table cellpadding =" + (char)34 + "8" + (char)34 + ">"); //+_TbStyle + ">");
            sb.Append("<tr> ");
            //switch (_RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNumber))
            //{
            //    case 1:
            //        sb.Append("<th " + _ThStyle + ">Cheque Number: " + "</td>");
            //        sb.Append("<th " + _ThStyle + ">Payee: " + "</td>");
            //        sb.Append("<th " + _ThStyle + ">Cheque Amount: " + "</td>");
            //        sb.Append("<th " + _ThStyle + ">Bank: " + "</td>");
            //        sb.Append("<th " + _ThStyle + ">Cheque Date: " + "</td>");
            //        sb.Append("<th " + _ThStyle + ">Type of Payout: " + "</td>");
            //        break;

            //    case 2:

            sb.Append("<th " + _ThStyle + ">Reference Number: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Payee: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Account Number: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Amount: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Bank: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Transaction Date: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Type of Payout: " + "</td>");
            sb.Append("<th " + _ThStyle + ">LPA Number: " + "</td>");

            //        break;
            //}
            sb.Append("</tr> ");

            sb.Append(EmailContent);

            //sb.Append("</tr> ");
            //sb.Append("</tr> ");
            sb.Append("</table>");

            //if (!string.IsNullOrEmpty(PHBodyContent.ToString()))
            //{
            //    sb.Append("</hr>");
            //    string _BMName = string.Empty;
            //    bool _IsNCT = false;
            //    if (_RepositoryUnit.RefBranchRepository.GetTerritoryByBranchCode(BranchCode).Contains("NCT"))
            //    {
            //        _IsNCT = true;
            //    }
            //    _BMName = _RepositoryUnit.RefBranchEmailRepository.GetBMNameByBranchCode(BranchCode);
            //    if (string.IsNullOrEmpty(_BMName))
            //    {
            //        _BMName = "BM";
            //    }

            //    sb.Append("<br>");
            //    sb.Append("<br>");
            //    sb.Append("<br>");
            //    sb.Append("<p " + _Pstyle + " > Dear " + _BMName + ", </p>");
            //    sb.Append("<br>");
            //    sb.Append("<p " + _Pstyle + " > We would like to inform you that (Planholder’s name) has applied for RETURN OF PREMIUM in our eStore with reference number (Reference Number) and has opted to claim the pay-out via bank check at your branch. </p>");
            //    sb.Append("<br>");
            //    switch (_IsNCT)
            //    {
            //        case true:
            //            sb.Append("Please pick-up the ROP check from Ryan Abella, Manager - Treasury Department at St. Peter Corporate Center within 24 hours. ");
            //            break;
            //        default:
            //            sb.Append("We have mailed the check to your branch today. You may coordinate with the Admin Dept at (02) 8371-7757 loc. ___ if you have not received the check within 2 days. ");
            //            break;
            //    }
            //    sb.Append("<br>");
            //    sb.Append("<br>");
            //    sb.Append("Upon receipt of the ROP check, kindly set an appointment with the planholder to claim the ROP check via his/her contact details below.");
            //    sb.Append("<br>");
            //    sb.Append("<table cellpadding =" + (char)34 + "8" + (char)34 + ">");
            //    sb.Append("<tr> ");
            //    sb.Append("<th " + _ThStyle + ">LPA number: " + "</td>");
            //    sb.Append("<th " + _ThStyle + ">Planholder's Name: " + "</td>");
            //    sb.Append("<th " + _ThStyle + ">Planholder's Email Address: " + "</td>");
            //    sb.Append("<th " + _ThStyle + ">Planholder's Mobile Number: " + "</td>");
            //    sb.Append("</tr> ");

            //    sb.Append(PHBodyContent);
            //    sb.Append("</table>");
            //    sb.Append("<br>");
            //    sb.Append("<p " + _Pstyle + " >If the Planholder does not claim the ROP check or the Planholder cannot be contacted and located, you should formally inform the Treasury Department. </p>");
            //    sb.Append("<br>");
            //    sb.Append("<br>");

            //    sb.Append("Thank You.");

            //    sb.Append("<br>");
            //    sb.Append("<br>");

            //    sb.Append("Accounts Management Dept.");
            //    sb.Append("</p>");
            //}

            sb.Append("</body> ");
            sb.Append("</html> ");


            _To.Add(_RepositoryUnit.RefBranchEmailRepository.GetEmailByBranchCode(BranchCode));
            if (!IsSuccessAdvise)
            {
                _CC.AddRange(_RepositoryUnit.RefUnsuccessfulCCRepository.GetEmailList());
            }
            if (_ClassID == "EROP")
            {
                //_To.Clear();
                _To.Add(_RepositoryUnit.RefBranchEmailRepository.GetEmailByBranchCode(_EROP_OrigBranch));
            }
            try
            {
                SendEmailNew(_To, "Credit Advice", sb.ToString(), _AttachmentsList, _CC, _BCC, false, "");
            }
            catch (Exception error)
            {
                _ErrorString = error.Message;
            }
            finally
            {
                string ReplacementString2 = " ";
                string bodyForm_replace = Regex.Replace(sb.ToString(), @"<[^>]+>|&nbsp;", ReplacementString2);
                if (string.IsNullOrEmpty(_ErrorString))
                {
                    CreateAdviseHistory(PaymentNumber, "SUCCESS", IsSuccessAdvise, "BRANCH EMAIL", bodyForm_replace, string.Join(",", _To.ToList()) + "," + string.Join(",", _CC.ToList()) + "," + string.Join(",", _BCC.ToList()), EmpCode, "");
                }
                else
                {
                    CreateAdviseHistory(PaymentNumber, "FAILED", IsSuccessAdvise, "BRANCH EMAIL", bodyForm_replace, string.Join(",", _To.ToList()) + "," + string.Join(",", _CC.ToList()) + "," + string.Join(",", _BCC.ToList()), EmpCode, _ErrorString);
                    throw new Exception("Error in Sending Email to Branch: " + _ErrorString);
                }
            }
        }

        public void CreateAdviseHistory(string PaymentNumber, string Status, bool AdviseType, string NotificationType,
                                        string BodyContent, string Recipient, string EmpCode, string ErrorMsg)
        {
            string _Status = string.Empty;
            switch (AdviseType)
            {
                case true:
                    _Status = "VALID ACCOUNTS";
                    break;

                case false:
                    _Status = "INVALID ACCOUNTS";
                    break;
            }

            BodyContent = BodyContent.Substring(0, Math.Min(BodyContent.Length, 1000));

            TblAdviseHistory _TblAdviseHistory = new TblAdviseHistory();
            _TblAdviseHistory.PaymentNo = PaymentNumber;
            _TblAdviseHistory.Status = Status;
            _TblAdviseHistory.AdviseType = _Status;
            _TblAdviseHistory.NotificationType = NotificationType;
            _TblAdviseHistory.BodyContent = BodyContent.TrimStart().TrimEnd();
            _TblAdviseHistory.ErrorMsg = ErrorMsg.Substring(0, Math.Min(ErrorMsg.Length, 150));
            _TblAdviseHistory.Recipient = Recipient.TrimStart().TrimEnd().TrimStart(',').TrimEnd(',');
            _TblAdviseHistory.AuditUser = EmpCode;
            _TblAdviseHistory.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            _RepositoryUnit.TblAdviseHistoryRepository.Create(_TblAdviseHistory);
        }

        public List<string> GetSplitRemarksByPVNo(string PaymentNumber)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetRemarksByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNumber)).Split(' ').ToList();
        }

        public string GetRemarksByPVNo(string PaymentNumber)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetRemarksByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNumber));
        }

        public string CheckDeptCode(string DeptCOde)
        {
            return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(DeptCOde);
        }

        public string GetChequeBranchOnPYRemarks(string PaymentNumber)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetChkBranchByPaymentNo(PaymentNumber);
        }

        private bool IsSpecialClaim(string PaymentNo)
        {
            bool _IsRT = false;
            string _Remarks = string.Empty;
            _Remarks = _RepositoryUnit.TblPaymentHdrRepository.GetRemarksByPaymentNo(PaymentNo);

            if (_Remarks.ToUpper().Substring(0, 3) == "RT ")
            {
                _IsRT = true;
            }

            return _IsRT;
        }

        public string GetClassIDByPaymentNo(string PaymentNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetClassIDDescByPaymentNo(PaymentNo);
        }

        public int GetPaymentTypeByPaymentNo(string PaymentNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentTypeByPaymentNo(PaymentNo);
        }

        public void SendEROPBranchAdvise(qryAdvisePaymentList _qryAdvisePaymentList, bool IsSuccessAdvise, string EmpCode)
        {
            string _ClassID = string.Empty;

            _ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc
                                                                                    (_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo
                                                                                    (_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_qryAdvisePaymentList.PaymentNumber)));
            if (_ClassID == "EROP" && IsSuccessAdvise)
            {
                qryAdviseEmail _qryAdviseEmail = new qryAdviseEmail();
                string _VendorID = string.Empty;
                string _VendorEmail = string.Empty;
                string _BankCode = string.Empty;
                string _ReferenceNo = string.Empty;

                string _OriginatingBranch = string.Empty;
                string _RequestingBranch = string.Empty;
                string _EmailSubject = string.Empty;
                string _ErrorString = string.Empty;

                StringBuilder _sb = new StringBuilder();

                List<string> _To = new List<string>();
                List<string> _CC = new List<string>();
                List<string> _BCC = new List<string>();
                List<string> _AttachmentsList = new List<string>();

                try
                {
                    _OriginatingBranch = _RepositoryUnit.TblDataSourceHdrRepository.GetDeptCodeByRefNo(_RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(_qryAdvisePaymentList.PaymentNumber));
                    _RequestingBranch = _qryAdvisePaymentList.DeptCode;

                    _ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(_qryAdvisePaymentList.PaymentNumber);
                    _VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(_qryAdvisePaymentList.PaymentNumber);
                    _ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.
                                    GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_qryAdvisePaymentList.PaymentNumber)));
                    _BankCode = _RepositoryUnit.TblVendorBankAccountRepository.GetBankCodeByVendorID(_VendorID);

                    _qryAdviseEmail.RefNo = _RepositoryUnit.TblPaymentHdrRepository.GetCheckNo_ByPaymentNo(_qryAdvisePaymentList.PaymentNumber);
                    _qryAdviseEmail.Payee = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_VendorID);
                    _qryAdviseEmail.AccountNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(_VendorID);
                    _qryAdviseEmail.Amount = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(_qryAdvisePaymentList.PaymentNumber);
                    _qryAdviseEmail.Email = _RepositoryUnit.TblVendorContactRepository.GetDefaultEmailByVendorID(_VendorID);
                    _qryAdviseEmail.MobileNo = _RepositoryUnit.TblVendorContactRepository.GetVendorContactNoByVendorID(_VendorID);
                    _qryAdviseEmail.Bank = _RepositoryUnit.RefBankRepository.GetBankDescByBankCode(_RepositoryUnit.TblVendorBankAccountRepository.GetBankCodeByVendorID(_VendorID));
                    _qryAdviseEmail.TypeOfPayout = "RETURN OF PREMIUM";
                    _qryAdviseEmail.LPANo = _RepositoryUnit.TblPaymentHdrRepository.GetLPANoInRemarksByPaymentNo(_qryAdvisePaymentList.PaymentNumber);
                    _qryAdviseEmail.ROPNo = _RepositoryUnit.TblROPNoRepository.GetROPNoByReferenceNo(_ReferenceNo);

                    _EmailSubject = "Status Update for Return of Premium Application (" + _qryAdviseEmail.ROPNo + ") (" + _qryAdviseEmail.Payee + ") - PAID";

                    if (string.IsNullOrEmpty(_qryAdviseEmail.Bank))
                    {
                        _qryAdviseEmail.Bank = "CHEQUE";
                    }

                    if (_qryAdvisePaymentList.PaymentType.Contains("CIB"))
                    {
                        _qryAdviseEmail.BranchManager = _RepositoryUnit.RefBranchEmailRepository.GetBMNameByBranchCode(_OriginatingBranch);
                        _sb = CreateEROPOrigBranchAdvise(_qryAdviseEmail);
                        _To.Add(_RepositoryUnit.RefBranchEmailRepository.GetEmailByBranchCode(_OriginatingBranch));
                        SendEmailNew(_To, _EmailSubject, _sb.ToString(), _AttachmentsList, _CC, _BCC, false, "eROP-notification@stpeter.com.ph");
                        CreateAdviseHistory(_qryAdvisePaymentList.PaymentNumber, "SUCCESS", IsSuccessAdvise, "BRANCH EMAIL", _sb.ToString(), _qryAdviseEmail.MobileNo, EmpCode, "");
                        return;
                    }

                    if (_OriginatingBranch.ToUpper().TrimStart().TrimEnd() == _RequestingBranch.ToUpper().TrimStart().TrimEnd())
                    {
                        _qryAdviseEmail.BranchManager = _RepositoryUnit.RefBranchEmailRepository.GetBMNameByBranchCode(_RequestingBranch);
                        _sb = CreateEROPRequestingBranchAdvise(_qryAdviseEmail, _qryAdvisePaymentList.DeptCode);
                        _To.Add(_RepositoryUnit.RefBranchEmailRepository.GetEmailByBranchCode(_RequestingBranch));
                        SendEmailNew(_To, _EmailSubject, _sb.ToString(), _AttachmentsList, _CC, _BCC, false, "eROP-notification@stpeter.com.ph");
                        CreateAdviseHistory(_qryAdvisePaymentList.PaymentNumber, "SUCCESS", IsSuccessAdvise, "BRANCH EMAIL", _sb.ToString(), _qryAdviseEmail.MobileNo, EmpCode, "");
                    }
                    else
                    {
                        _qryAdviseEmail.BranchManager = _RepositoryUnit.RefBranchEmailRepository.GetBMNameByBranchCode(_OriginatingBranch);
                        _sb = CreateEROPOrigBranchAdvise(_qryAdviseEmail);
                        _To.Add(_RepositoryUnit.RefBranchEmailRepository.GetEmailByBranchCode(_OriginatingBranch));
                        SendEmailNew(_To, _EmailSubject, _sb.ToString(), _AttachmentsList, _CC, _BCC, false, "eROP-notification@stpeter.com.ph");
                        CreateAdviseHistory(_qryAdvisePaymentList.PaymentNumber, "SUCCESS", IsSuccessAdvise, "BRANCH EMAIL", _sb.ToString(), _qryAdviseEmail.MobileNo, EmpCode, "");

                        _sb = new StringBuilder();
                        _To.Clear();
                        _qryAdviseEmail.BranchManager = _RepositoryUnit.RefBranchEmailRepository.GetBMNameByBranchCode(_RequestingBranch);
                        _sb = CreateEROPRequestingBranchAdvise(_qryAdviseEmail, _qryAdvisePaymentList.DeptCode);
                        _To.Add(_RepositoryUnit.RefBranchEmailRepository.GetEmailByBranchCode(_RequestingBranch));
                        SendEmailNew(_To, _EmailSubject, _sb.ToString(), _AttachmentsList, _CC, _BCC, false, "eROP-notification@stpeter.com.ph");
                        CreateAdviseHistory(_qryAdvisePaymentList.PaymentNumber, "SUCCESS", IsSuccessAdvise, "BRANCH EMAIL", _sb.ToString(), _qryAdviseEmail.MobileNo, EmpCode, "");
                    }
                }
                catch (Exception _error)
                {
                    _ErrorString = _error.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(_ErrorString))
                    {
                        CreateAdviseHistory(_qryAdvisePaymentList.PaymentNumber, "FAILED", IsSuccessAdvise, "BRANCH EMAIL", _sb.ToString(), _qryAdviseEmail.MobileNo, EmpCode, _ErrorString);
                        throw new Exception("Error in Sending SMS: " + _ErrorString);
                    }
                }
            }
        }

        private StringBuilder CreateEROPOrigBranchAdvise(qryAdviseEmail qryAdviseEmail)
        {
            StringBuilder sb = new StringBuilder();

            string _TbStyle = "style=" + (char)34 + "" + (char)34;
            string _ThStyle = "";
            string _TdStyle = "style=" + (char)34 + "color:black;" + (char)34;
            string _Pstyle = "style=" + (char)34 + "color:black;" + (char)34;
            string _FRed = "<font " + (char)34 + "color=red" + (char)34;

            sb.Append("<!DOCTYPE>");
            sb.Append("<html> ");
            sb.Append("<body> ");

            sb.Append("<p " + _Pstyle + " > ");

            sb.Append("Dear BM " + qryAdviseEmail.BranchManager + ",");
            sb.Append("<br/>");
            sb.Append("<br/>");

            sb.Append("We would like to inform you that <b>" + qryAdviseEmail.Payee + "</b> has applied for ");
            sb.Append("<b>" + qryAdviseEmail.TypeOfPayout.ToUpper() + "</b> in our eStore with reference number <b>" + qryAdviseEmail.ROPNo + "</b> and has been APPROVED.");
            sb.Append("<br/>");
            sb.Append("<br/>");
            sb.Append("Please see the details below:");
            sb.Append("<br/>");
            sb.Append("<br/>");
            sb.Append("<b> LPA Number: " + qryAdviseEmail.LPANo + "</b><br/>");
            sb.Append("<b> Planholder's Name: " + qryAdviseEmail.Payee + "</b><br/>");
            sb.Append("<b> Planholder's Email Address: " + qryAdviseEmail.Email + "</b><br/>");
            sb.Append("<b> Planholder's Mobile Number: " + qryAdviseEmail.MobileNo + "</b><br/>");

            sb.Append("<br/>");
            sb.Append("Type of Payout:");
            sb.Append("<br/>");
            sb.Append("<br/>");

            sb.Append("<b> Payout Channel: " + qryAdviseEmail.Bank + "</b><br/>");
            sb.Append("<b> Amount: " + qryAdviseEmail.Amount.ToString("N2") + "</b><br/>");

            sb.Append("<br/>");
            sb.Append("<br/>");

            sb.Append("Thank You.");

            //sb.Append("<br/>");
            //sb.Append("<br/>");

            //sb.Append("Accounts Management Dept.");
            sb.Append("</p>");


            sb.Append("</body> ");
            sb.Append("</html> ");

            return sb;
        }

        private StringBuilder CreateEROPRequestingBranchAdvise(qryAdviseEmail qryAdviseEmail, string BranchCode)
        {
            StringBuilder sb = new StringBuilder();

            string _TbStyle = "style=" + (char)34 + "" + (char)34;
            string _ThStyle = "";
            string _TdStyle = "style=" + (char)34 + "color:black;" + (char)34;
            string _Pstyle = "style=" + (char)34 + "color:black;" + (char)34;
            string _FRed = "<font " + (char)34 + "color=red" + (char)34;

            bool _IsNCT = false;
            if (_RepositoryUnit.RefBranchRepository.GetTerritoryByBranchCode(BranchCode).Contains("NCT") ||
                !string.IsNullOrEmpty(_RepositoryUnit.RefOutsideServerRepository.CheckBranchInPickUpBranches(BranchCode)))
            {
                _IsNCT = true;
            }

            sb.Append("<!DOCTYPE>");
            sb.Append("<html> ");
            sb.Append("<body> ");

            //sb.Append("<p " + _Pstyle + " > ");

            sb.Append("Dear BM " + qryAdviseEmail.BranchManager + ",");
            sb.Append("<br/>");
            sb.Append("<br/>");

            sb.Append("We would like to inform you that <b>" + qryAdviseEmail.Payee + "</b> has applied for ");
            sb.Append("<b>" + qryAdviseEmail.TypeOfPayout.ToUpper() + "</b> in our eStore with reference number <b>" + qryAdviseEmail.ROPNo + "</b> and has opted to claim the pay-out via bank check at your branch.");
            sb.Append("<br/>");
            sb.Append("<br/>");

            switch (_IsNCT)
            {
                case true:
                    sb.Append("Please pick-up the ROP check from Ryan Abella, Manager - Treasury Department at St. Peter Corporate Center within 24 hours. ");
                    break;
                default:
                    sb.Append("We have mailed the check to your branch today. You may coordinate with the Logistics Department at (02) 8371-7757, if you have not received the check within 2 days. ");
                    break;
            }

            sb.Append("<br/>");
            sb.Append("<br/>");
            sb.Append("Upon receipt of the ROP check, kindly set an appointment with the planholder to claim the ROP check via his/her contact details below.");
            sb.Append("<br/>");
            sb.Append("<br/>");
            sb.Append("<b> LPA Number: " + qryAdviseEmail.LPANo + "</b><br/>");
            sb.Append("<b> Planholder's Name: " + qryAdviseEmail.Payee + "</b><br/>");
            sb.Append("<b> Planholder's Email Address: " + qryAdviseEmail.Email + "</b><br/>");
            sb.Append("<b> Planholder's Mobile Number: " + qryAdviseEmail.MobileNo + "</b><br/>");

            sb.Append("<br/>");

            sb.Append("If the Planholder does not claim the ROP check or the Planholder cannot be contacted and located, you should formally inform the Treasury Department. ");
            sb.Append("<br/>");
            sb.Append("<br/>");

            sb.Append("Thank You.");

            //sb.Append("<br/>");
            //sb.Append("<br/>");

            //sb.Append("Accounts Management Dept.");
            //sb.Append("</p>");


            sb.Append("</body> ");
            sb.Append("</html> ");

            return sb;
        }

        public DateTime GetServerDate()
        {
            return _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
        }

        public void CreateCollectionReport(TblUploadedCollectionReport _TblUploadedCollectionReport)
        {
            _RepositoryUnit.TblUploadedCollectionReportRepository.Create(_TblUploadedCollectionReport);
        }

        public void UpdateSPASv2Stat(string PaymentNumber, RefCompany RefCompany)
        {
            if (RefCompany.CompanyClass.Equals("CH"))
            {
                string _systemcode = string.Empty;
                _systemcode = _RepositoryUnit.TblDataSourceHdrRepository.GetSystemCodeByRefNo(_RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(PaymentNumber));
                qryUpdateStatusAuth _qryUpdateStatusAuth = new qryUpdateStatusAuth();
                _qryUpdateStatusAuth.PRRefNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(PaymentNumber);
                _qryUpdateStatusAuth.PersonID = "TREAS-CRE";
                _qryUpdateStatusAuth.StatusType = "AP";

                Utilities.Utility.UpdateSPASv2PRStatus(_qryUpdateStatusAuth, _systemcode);
            }
        }

        #region Marketing Expense Collection

        public void CreateMktgCollection(List<string> _PaymentList, string _EmpCode, RefCompany RefCompany)
        {
            List<qryMktgCollection> _qryMktgCollection_List = new List<qryMktgCollection>();
            string _CurrentPaymentNo = string.Empty;
            string _CurrentCompanyCode = RefCompany.CompanyCode;

            for (int i = 0; i < _PaymentList.Count; i++)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName((_RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(_PaymentList[i]))))))
                {
                    PostPaymentByPaymentNo(_PaymentList[i], _EmpCode, RefCompany);
                    continue;
                }

                switch (_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_PaymentList[i])))
                {
                    case 18:

                        qryMktgCollection _qryMktgCollection = new qryMktgCollection();
                        //string _BillingNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(_PaymentList[i]);
                        _qryMktgCollection.CompanyCode = _RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName(_RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(_PaymentList[i]))).ToUpper();
                        _qryMktgCollection.PaymentDate = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(_PaymentList[i]);
                        _qryMktgCollection.PaymentNo = _PaymentList[i];

                        _qryMktgCollection_List.Add(_qryMktgCollection);

                        break;
                    default:
                        continue;
                }
                //if (_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_PaymentList[i])) != 2)
                //{
                //    continue;
                //}
            }

            if (_qryMktgCollection_List.Count <= 0)
            {
                return;
            }

            _qryMktgCollection_List = _qryMktgCollection_List.OrderBy(x => x.PaymentDate).ToList();
            _qryMktgCollection_List = _qryMktgCollection_List.OrderBy(x => x.CompanyCode).ToList();


            string _CompanyCode = string.Empty;
            string _PaymentDate = string.Empty;
            decimal _TotalAmount = 0.00m;
            List<TblProdCollectionDtl> _TblProdCollectionDtlList = new List<TblProdCollectionDtl>();
            string _BatchNo = string.Empty;
            int _CountRows = 0;
            decimal _TotalCIB = 0.00M;
            decimal _CWT = 0.00M;
            bool _CreateBatch = false;
            List<string> _PaymentToBePosted = new List<string>();

            try
            {
                for (int i = 0; i < _qryMktgCollection_List.Count; i++)
                {
                    _CurrentPaymentNo = _qryMktgCollection_List[i].PaymentNo;
                    if (string.IsNullOrEmpty(_BatchNo))
                    {
                        _BatchNo = _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryMktgCollection_List[i].PaymentNo);
                    }

                    if (string.IsNullOrEmpty(_CompanyCode))
                    {
                        _CompanyCode = _qryMktgCollection_List[i].CompanyCode;
                        _PaymentDate = _qryMktgCollection_List[i].PaymentDate.ToString("MM/dd/yyyy");
                        //_CollProdAmount = _qryMktgCollection_List[i].CSPAmount;
                    }

                    _CountRows++;
                    _TotalAmount += _RepositoryUnit.TblInvoiceHdrRepository.GetAmountDueByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_qryMktgCollection_List[i].PaymentNo));
                    _TblProdCollectionDtlList.AddRange(CreateMktgCollctionEntries(_qryMktgCollection_List[i], _EmpCode, _CurrentCompanyCode));
                    _TotalCIB += _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(_qryMktgCollection_List[i].PaymentNo);
                    _CWT += GetCWTAmountByBillingNo(_qryMktgCollection_List[i].PaymentNo, "MARKETING SERVICE EXPENSE");

                    _PaymentToBePosted.Add(_qryMktgCollection_List[i].PaymentNo);

                    if (_qryMktgCollection_List.Count != i + 1)
                    {
                        if (_qryMktgCollection_List[i + 1].CompanyCode.ToUpper() != _CompanyCode ||
                            _qryMktgCollection_List[i + 1].PaymentDate.ToString("MM/dd/yyyy") != _PaymentDate ||
                            _BatchNo != _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryMktgCollection_List[i + 1].PaymentNo))
                        {
                            string _IntegrationID = string.Empty;
                            CreateMktgCollHdr(_qryMktgCollection_List[i], ref _IntegrationID, _TotalAmount, _EmpCode, _CurrentCompanyCode);
                            CreateMktgCollDtl(_IntegrationID, _TblProdCollectionDtlList, _EmpCode, _qryMktgCollection_List[i], _CurrentCompanyCode, _TotalCIB, _CWT);

                            if (_BatchNo != _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryMktgCollection_List[i + 1].PaymentNo) || _qryMktgCollection_List[i + 1].CompanyCode.ToUpper() != _CompanyCode)
                            {
                                CreateProdBatchTotal(_qryMktgCollection_List[i].CompanyCode, "MKTG-" + _BatchNo, _CountRows, _EmpCode, _CurrentCompanyCode);
                                _BatchNo = string.Empty;
                            }

                            _CompanyCode = string.Empty;
                            _TotalAmount = 0.00m;
                            _CountRows = 0;
                            _TotalCIB = 0;
                            _CWT = 0;
                            _TblProdCollectionDtlList = new List<TblProdCollectionDtl>();
                            Utilities.Utility.updateConfigFile(_CurrentCompanyCode);

                            foreach (string PaymentNo in _PaymentToBePosted)
                            {
                                PostPaymentByPaymentNo(PaymentNo, _EmpCode, RefCompany);
                            }
                            _PaymentToBePosted = new List<string>();
                        }
                    }
                    else
                    {
                        //Create TblProdCollection Hdr & Dtl
                        string _IntegrationID = string.Empty;
                        CreateMktgCollHdr(_qryMktgCollection_List[i], ref _IntegrationID, _TotalAmount, _EmpCode, _CurrentCompanyCode);
                        CreateMktgCollDtl(_IntegrationID, _TblProdCollectionDtlList, _EmpCode, _qryMktgCollection_List[i], _CurrentCompanyCode, _TotalCIB, _CWT);

                        CreateProdBatchTotal(_qryMktgCollection_List[i].CompanyCode, "MKTG-" + _BatchNo, _CountRows, _EmpCode, _CurrentCompanyCode);
                        _CompanyCode = string.Empty;
                        _BatchNo = string.Empty;
                        _TotalAmount = 0.00m;
                        _CountRows = 0;
                        _TotalCIB = 0;
                        _CWT = 0;
                        _TblProdCollectionDtlList = new List<TblProdCollectionDtl>();
                        Utilities.Utility.updateConfigFile(_CurrentCompanyCode);

                        foreach (string PaymentNo in _PaymentToBePosted)
                        {
                            PostPaymentByPaymentNo(PaymentNo, _EmpCode, RefCompany);
                        }
                        _PaymentToBePosted = new List<string>();
                        //}
                        //else
                        //{
                        //    string _IntegrationID = string.Empty;
                        //    CreateCSPCollHdr(_qryMktgCollection_List[i], _CollProdAmount, ref _IntegrationID, _EmpCode);
                        //    CreateCSPCollDtl(_IntegrationID, _TblProdCollectionDtlList, _EmpCode, _qryMktgCollection_List[i], _CurrentCompanyCode);
                        //    CreateProdBatchTotal(_BatchNo, _CountCSP, _EmpCode);
                        //    //Insert TblProdCollectionHdr and Dtl

                        //    //then Create new header for new company
                        //    _CompanyCode = string.Empty;

                        //}
                    }
                }
            }
            catch (Exception e)
            {
                Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                throw new Exception("Creating Mktg Expense Error at Payment no: " + _CurrentPaymentNo + " Error: " + e.Message);
            }
        }

        public List<TblProdCollectionDtl> CreateMktgCollctionEntries(qryMktgCollection qryMktgCollection, string EmpCode, string CurrentCompanyCode)
        {
            List<TblProdCollectionDtl> _TblProdCollectionDtl_List = new List<TblProdCollectionDtl>();
            List<RefCOAPayment> _RefProdCollAcctList = new List<RefCOAPayment>();

            _RefProdCollAcctList = _RepositoryUnit.RefCOAPaymentRepository.GetAccountList().Where(x => x.ClassID == 18).ToList();

            for (int i = 0; i < _RefProdCollAcctList.Count; i++)
            {
                TblProdCollectionDtl _TblProdCollectionDtl = new TblProdCollectionDtl();
                //_TblProdCollectionDtl.IntegrationID = _IntegrationID; 

                switch (_RefProdCollAcctList[i].Hierarchy)
                {
                    case 1:
                    case 2:

                        continue;

                    case 3:
                        _TblProdCollectionDtl.AccountCode = _RefProdCollAcctList[i].EqualAcctCode;
                        _TblProdCollectionDtl.AccountDesc = _RefProdCollAcctList[i].EqualAcctDesc;
                        _TblProdCollectionDtl.DepartmentCode = "000000";
                        _TblProdCollectionDtl.RegionCode = "000000";
                        _TblProdCollectionDtl.TerritoryCode = "000000";
                        _TblProdCollectionDtl.Note = "";
                        _TblProdCollectionDtl.AuditUser = EmpCode;
                        _TblProdCollectionDtl.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                        _TblProdCollectionDtl.EditUser = EmpCode;
                        _TblProdCollectionDtl.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                        _TblProdCollectionDtl.Debit = 0.00m;
                        _TblProdCollectionDtl.Credit = _RepositoryUnit.TblInvoiceHdrRepository.GetAmountDueByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(qryMktgCollection.PaymentNo));
                        break;
                }

                _TblProdCollectionDtl_List.Add(_TblProdCollectionDtl);
            }

            return _TblProdCollectionDtl_List.ToList();
        }

        private void CreateMktgCollHdr(qryMktgCollection qryMktgCollection, ref string integrationID, decimal TotalAmount, string EmpCode, string CurrentCompanyCode)
        {
            TblProdCollectionHdr _TblProdCollectionHdr = new TblProdCollectionHdr();

            _TblProdCollectionHdr.BatchID = "MKTG-" + _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(qryMktgCollection.PaymentNo);
            _TblProdCollectionHdr.TransactionDate = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(qryMktgCollection.PaymentNo);
            _TblProdCollectionHdr.Description = _RepositoryUnit.TblPaymentHdrRepository.GetRemarksByPaymentNo(qryMktgCollection.PaymentNo); //"MKTG EXP COL " + _RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString("MMMM").Substring(0, 3).ToUpper() +
            //_RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString("yy"); //+ " CV DATE: " + _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(qryMktgCollection.PaymentNo).ToString("MM/dd/yyyy"); //_RepositoryUnit.TblPaymentHdrRepository.GetRemarksByPaymentNo(_qryCSPCollection.PaymentNo);
            _TblProdCollectionHdr.CustomerID = "SPLPI";//_CompanyCode
            _TblProdCollectionHdr.CheckBookID = _RepositoryUnit.TblUploadedCollectionReportRepository.GetCheckBookIDByPaymentNo(qryMktgCollection.PaymentNo);
            _TblProdCollectionHdr.Amount = TotalAmount;//_RepositoryUnit.TblInvoiceHdrRepository.GetAmountDueByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(qryMktgCollection.PaymentNo));
            _TblProdCollectionHdr.Status = "PENDING";

            _TblProdCollectionHdr.AuditUser = EmpCode;
            _TblProdCollectionHdr.EditUser = EmpCode;

            Utilities.Utility.updateConfigFile(qryMktgCollection.CompanyCode);
            //Utilities.Utility.updateConfigFile("TSPG");
            int _Count = 0;
            _Count = _RepositoryUnit.TblProdCollectionHdrRepository.CountRows();
            _Count = _Count + Convert.ToInt32(DateTime.Now.ToString("ff"));
            integrationID = GenerateIntegrationID(qryMktgCollection.CompanyCode, _Count.ToString());

            _TblProdCollectionHdr.IntegrationID = integrationID;


            _RepositoryUnit.TblProdCollectionHdrRepository.Create(_TblProdCollectionHdr);
            Utilities.Utility.updateConfigFile(CurrentCompanyCode);
        }

        private void CreateMktgCollDtl(string IntegrationID, List<TblProdCollectionDtl> TblProdCollDtl_List, string EmpCode,
                                        qryMktgCollection qryMktgCollection, string CurrentCompanyCode, decimal TotalCIB, decimal TotalCWT)
        {
            List<RefCOAPayment> _RefProdCollAcctList = new List<RefCOAPayment>();
            _RefProdCollAcctList = _RepositoryUnit.RefCOAPaymentRepository.GetAccountList().Where(x => x.ClassID == 18).ToList();
            TblProdCollectionDtl _TblProdCollectionDtl = new TblProdCollectionDtl();

            string _CheckBookIDAcctCode = string.Empty;
            _CheckBookIDAcctCode = _RepositoryUnit.TblUploadedCollectionReportRepository.GetAccountCodeByPaymentNo(qryMktgCollection.PaymentNo);


            Utilities.Utility.updateConfigFile(qryMktgCollection.CompanyCode);  //_qryCSPCollection.CompanyCode
            for (int i = 0; i < _RefProdCollAcctList.Count; i++)
            {
                _TblProdCollectionDtl = new TblProdCollectionDtl();

                switch (_RefProdCollAcctList[i].Hierarchy)
                {
                    case 1:
                        //_TblProdCollectionDtl = new TblProdCollectionDtl();
                        _TblProdCollectionDtl.AccountCode = _CheckBookIDAcctCode;
                        _TblProdCollectionDtl.AccountDesc = _RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(_CheckBookIDAcctCode);
                        _TblProdCollectionDtl.IntegrationID = IntegrationID;
                        _TblProdCollectionDtl.Note = "";
                        _TblProdCollectionDtl.DepartmentCode = "000000";
                        _TblProdCollectionDtl.RegionCode = "000000";
                        _TblProdCollectionDtl.TerritoryCode = "000000";
                        _TblProdCollectionDtl.Debit = Math.Round(TotalCIB, 4);
                        _TblProdCollectionDtl.Credit = 0.00M;
                        TblProdCollDtl_List.Add(_TblProdCollectionDtl);
                        break;

                    case 2:
                        _TblProdCollectionDtl.AccountCode = _RefProdCollAcctList[i].EqualAcctCode;
                        _TblProdCollectionDtl.AccountDesc = _RefProdCollAcctList[i].EqualAcctDesc;
                        _TblProdCollectionDtl.IntegrationID = IntegrationID;
                        _TblProdCollectionDtl.Note = "";
                        _TblProdCollectionDtl.DepartmentCode = "000000";
                        _TblProdCollectionDtl.RegionCode = "000000";
                        _TblProdCollectionDtl.TerritoryCode = "000000";
                        _TblProdCollectionDtl.Debit = Math.Round(TotalCWT, 4);
                        _TblProdCollectionDtl.Credit = 0.00M;

                        decimal totalDebit = Math.Round(TblProdCollDtl_List.Sum(a => a.Debit) + _TblProdCollectionDtl.Debit, 4);
                        decimal totalCredit = Math.Round(TblProdCollDtl_List.Sum(a => a.Credit), 4);
                        //Auto adjust of CWT amount
                        if (totalDebit != totalCredit)
                        {
                            decimal Adjuster = 0.00m;
                            Adjuster = totalCredit - totalDebit;
                            //Adjuster = _TblProdCollectionDtl.Credit + totalDebit;
                            _TblProdCollectionDtl.Debit = _TblProdCollectionDtl.Debit + Adjuster;
                        }

                        TblProdCollDtl_List.Add(_TblProdCollectionDtl);
                        break;
                }
            }

            for (int i = 0; i < TblProdCollDtl_List.Count; i++)
            {
                TblProdCollDtl_List[i].IntegrationID = IntegrationID;
                TblProdCollDtl_List[i].AuditUser = EmpCode;
                TblProdCollDtl_List[i].AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                TblProdCollDtl_List[i].EditUser = EmpCode;
                TblProdCollDtl_List[i].EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                if (TblProdCollDtl_List[i].Debit <= 0 && TblProdCollDtl_List[i].Credit <= 0)
                {
                    continue;
                }
                _RepositoryUnit.TblProdCollectionDtlRepository.Create(TblProdCollDtl_List[i]);
            }

            Utilities.Utility.updateConfigFile(CurrentCompanyCode);
        }

        #endregion

        #region Create CSP
        public void CreateCSPCollection(List<string> _PaymentList, string _EmpCode, RefCompany RefCompany)
        {
            List<qryCSPCollection> _qryCSPCollection_List = new List<qryCSPCollection>();
            string _CurrentPaymentNo = string.Empty;
            string _CurrentCompanyCode = RefCompany.CompanyCode;

            for (int i = 0; i < _PaymentList.Count; i++)
            {

                string _BillingNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByPaymentNo(_PaymentList[i]);

                if (string.IsNullOrEmpty(_RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName((_RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(_PaymentList[i])))))
                    || string.IsNullOrEmpty(_RepositoryUnit.TblCSPHdrRepository.CheckEndorsedDateByBillNo(_BillingNo)))
                {
                    PostPaymentByPaymentNo(_PaymentList[i], _EmpCode, RefCompany);
                    continue;
                }

                switch (_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_PaymentList[i])))
                {
                    case 2:

                        qryCSPCollection _qryCSPCollection = new qryCSPCollection();

                        _qryCSPCollection.CompanyCode = _RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName(_RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(_PaymentList[i]))).ToUpper();
                        _qryCSPCollection.CSPAmount = _RepositoryUnit.TblInvoiceHdrRepository.GetAmountDueByInvoiceNo(_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceNo(_BillingNo));//_RepositoryUnit.TblCSPHdrRepository.GetCSPAmountByBillingNo(_BillingNo);
                        _qryCSPCollection.PaymentDate = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(_PaymentList[i]);
                        _qryCSPCollection.BillingNo = _BillingNo;
                        _qryCSPCollection.PaymentNo = _PaymentList[i];

                        _qryCSPCollection_List.Add(_qryCSPCollection);

                        break;
                    default:
                        continue;
                }
                //if (_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_PaymentList[i])) != 2)
                //{
                //    continue;
                //}
            }

            if (_qryCSPCollection_List.Count <= 0)
            {
                return;
            }

            _qryCSPCollection_List = _qryCSPCollection_List.OrderBy(x => x.PaymentDate).ToList();
            _qryCSPCollection_List = _qryCSPCollection_List.OrderBy(x => x.CompanyCode).ToList();

            string _CompanyCode = string.Empty;
            string _PaymentDate = string.Empty;
            decimal _CollProdAmount = 0.00m;
            string _BatchNo = string.Empty;
            int _CountCSP = 0;
            List<TblProdCollectionDtl> _TblProdCollectionDtlList = new List<TblProdCollectionDtl>();
            List<string> _PaymentToBePosted = new List<string>();
            decimal _TotalCIB = 0.00M;
            decimal _CWT = 0.00M;

            try
            {
                for (int i = 0; i < _qryCSPCollection_List.Count; i++)
                {
                    _CurrentPaymentNo = _qryCSPCollection_List[i].PaymentNo;
                    if (string.IsNullOrEmpty(_BatchNo))
                    {
                        _BatchNo = _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryCSPCollection_List[i].PaymentNo);
                    }

                    if (string.IsNullOrEmpty(_CompanyCode))
                    {
                        _CompanyCode = _qryCSPCollection_List[i].CompanyCode;
                        _PaymentDate = _qryCSPCollection_List[i].PaymentDate.ToString("MM/dd/yyyy");
                        //_CollProdAmount = _qryCSPCollection_List[i].CSPAmount;
                    }

                    _CountCSP++;
                    _CollProdAmount += _qryCSPCollection_List[i].CSPAmount;
                    _TblProdCollectionDtlList.AddRange(GetCreditCSPEntries(_qryCSPCollection_List[i], _EmpCode, _CurrentCompanyCode));
                    _TotalCIB += _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceNo(_qryCSPCollection_List[i].BillingNo));//_RepositoryUnit.TblCSPHdrRepository.GetDisbursementAmountByBillingNo(_qryCSPCollection_List[i].BillingNo);
                    _CWT += GetCWTAmountByBillingNo(_qryCSPCollection_List[i].BillingNo, "CSP");

                    _PaymentToBePosted.Add(_qryCSPCollection_List[i].PaymentNo);
                    if (_qryCSPCollection_List.Count != i + 1)
                    {
                        if (_qryCSPCollection_List[i + 1].CompanyCode.ToUpper() != _CompanyCode ||
                            _qryCSPCollection_List[i + 1].PaymentDate.ToString("MM/dd/yyyy") != _PaymentDate ||
                            _BatchNo != _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryCSPCollection_List[i + 1].PaymentNo))
                        {
                            string _IntegrationID = string.Empty;
                            CreateCSPCollHdr(_qryCSPCollection_List[i], _CollProdAmount, ref _IntegrationID, _EmpCode, _CurrentCompanyCode);
                            CreateCSPCollDtl(_IntegrationID, _TblProdCollectionDtlList, _EmpCode, _qryCSPCollection_List[i], _CurrentCompanyCode, _TotalCIB, _CWT);

                            if (_BatchNo != _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryCSPCollection_List[i + 1].PaymentNo) || _qryCSPCollection_List[i + 1].CompanyCode.ToUpper() != _CompanyCode)
                            {
                                CreateProdBatchTotal(_qryCSPCollection_List[i].CompanyCode, _BatchNo, _CountCSP, _EmpCode, _CurrentCompanyCode);
                                _BatchNo = string.Empty;
                            }
                            Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                            _CompanyCode = string.Empty;
                            _CollProdAmount = 0.00m;
                            _CountCSP = 0;
                            _TotalCIB = 0;
                            _CWT = 0;
                            _TblProdCollectionDtlList = new List<TblProdCollectionDtl>();
                            foreach (string PaymentNo in _PaymentToBePosted)
                            {
                                PostPaymentByPaymentNo(PaymentNo, _EmpCode, RefCompany);
                            }
                            _PaymentToBePosted = new List<string>();
                            //
                            //if (_qryCSPCollection_List[i].PaymentDate.ToString("MM/dd/yyyy") != _PaymentDate)
                            //{
                            //    //Generate Integration ID
                            //}

                            //Create TblProdCollectionDtl and add to list for insert
                        }
                        //else
                        //{

                        //    //Insert TblProdCollectionHdr and Dtl

                        //    //then Create new header for new company

                        //}
                    }
                    else
                    {
                        //if (_qryCSPCollection_List[i].CompanyCode.ToUpper() != _CompanyCode &&
                        //    _qryCSPCollection_List[i].PaymentDate.ToString("MM/dd/yyyy") != _PaymentDate &&
                        //    _BatchNo != _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryCSPCollection_List[i].PaymentNo))
                        //{
                        //if (_qryCSPCollection_List[i].PaymentDate.ToString("MM/dd/yyyy") != _PaymentDate)
                        //{
                        //    //Generate Integration ID
                        //}
                        //_CountCSP++;
                        //_CollProdAmount += _qryCSPCollection_List[i].CSPAmount;
                        //_TblProdCollectionDtlList.AddRange(CreateCSPEntries(_qryCSPCollection_List[i], _EmpCode, _CurrentCompanyCode));
                        //Create TblProdCollection Hdr & Dtl
                        string _IntegrationID = string.Empty;
                        CreateCSPCollHdr(_qryCSPCollection_List[i], _CollProdAmount, ref _IntegrationID, _EmpCode, _CurrentCompanyCode);
                        CreateCSPCollDtl(_IntegrationID, _TblProdCollectionDtlList, _EmpCode, _qryCSPCollection_List[i], _CurrentCompanyCode, _TotalCIB, _CWT);

                        CreateProdBatchTotal(_qryCSPCollection_List[i].CompanyCode, _BatchNo, _CountCSP, _EmpCode, _CurrentCompanyCode);

                        Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                        _BatchNo = string.Empty;
                        _CompanyCode = string.Empty;
                        _CollProdAmount = 0.00m;
                        _CountCSP = 0;
                        _TotalCIB = 0;
                        _CWT = 0;
                        _TblProdCollectionDtlList = new List<TblProdCollectionDtl>();
                        foreach (string PaymentNo in _PaymentToBePosted)
                        {
                            PostPaymentByPaymentNo(PaymentNo, _EmpCode, RefCompany);
                        }
                        _PaymentToBePosted = new List<string>();
                        //PostPaymentByPaymentNo(_qryCSPCollection_List[i].PaymentNo, _EmpCode, _CurrentCompanyCode);
                        //}
                        //else
                        //{
                        //    string _IntegrationID = string.Empty;
                        //    CreateCSPCollHdr(_qryCSPCollection_List[i], _CollProdAmount, ref _IntegrationID, _EmpCode);
                        //    CreateCSPCollDtl(_IntegrationID, _TblProdCollectionDtlList, _EmpCode, _qryCSPCollection_List[i], _CurrentCompanyCode);
                        //    CreateProdBatchTotal(_BatchNo, _CountCSP, _EmpCode);
                        //    //Insert TblProdCollectionHdr and Dtl

                        //    //then Create new header for new company
                        //    _CompanyCode = string.Empty;

                        //}
                    }
                }
            }
            catch (Exception e)
            {
                Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                throw new Exception("Creating CSP Error at Payment no: " + _CurrentPaymentNo + " Error: " + e.Message);
            }
        }

        //private decimal GetCWTAmountByBillingNo(string _BillingNo)
        //{
        //    decimal _CSPDisbAmount = 0.00m;

        //    _CSPDisbAmount = _RepositoryUnit.TblCSPHdrRepository.GetDisbursementAmountByBillingNo(_BillingNo);
        //    return Math.Round((_CSPDisbAmount / 1.11M) * 0.01M, 4);
        //}

        private decimal GetCWTAmountByBillingNo(string ReferenceNo, string ClassID)
        {
            decimal _CWtAmount = 0.00m;

            switch (ClassID.ToUpper())
            {
                case "CSP":
                    _CWtAmount = _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceNo(ReferenceNo));//_RepositoryUnit.TblCSPHdrRepository.GetDisbursementAmountByBillingNo(ReferenceNo);
                    break;

                case "MARKETING SERVICE EXPENSE":
                    _CWtAmount = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentAmountByPaymentNo(ReferenceNo);
                    break;
            }


            return Math.Round((_CWtAmount / 1.11M) * 0.01M, 4);
        }

        private List<TblProdCollectionDtl> GetCreditCSPEntries(qryCSPCollection _qryCSPCollection, string _EmpCode, string _CurrentCompanyCode)
        {
            List<TblProdCollectionDtl> _TblProdCollectionDtl_List = new List<TblProdCollectionDtl>();
            List<RefCOAPayment> _RefProdCollAcctList = new List<RefCOAPayment>();
            TblCSPHdr _TblCSPHdr = new TblCSPHdr();
            //IList<TblCSPDtl> _TblCSPDtlList = new List<TblCSPDtl>();

            _TblCSPHdr = _RepositoryUnit.TblCSPHdrRepository.Read(_qryCSPCollection.BillingNo);
            //_TblCSPDtlList = _RepositoryUnit.TblCSPDtlRepository.GetCSPDtlListByBillingNo(_qryCSPCollection.BillingNo);
            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();
            _TblInvoiceHdr = _RepositoryUnit.TblInvoiceHdrRepository.Read(_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceNo(_qryCSPCollection.BillingNo));

            _RefProdCollAcctList = _RepositoryUnit.RefCOAPaymentRepository.GetAccountList().Where(x => x.ClassID == 2).ToList();

            for (int i = 0; i < _RefProdCollAcctList.Count; i++)
            {
                TblProdCollectionDtl _TblProdCollectionDtl = new TblProdCollectionDtl();
                //_TblProdCollectionDtl.IntegrationID = _IntegrationID;

                _TblProdCollectionDtl.AccountCode = _RefProdCollAcctList[i].EqualAcctCode;
                _TblProdCollectionDtl.AccountDesc = _RefProdCollAcctList[i].EqualAcctDesc;
                _TblProdCollectionDtl.DepartmentCode = "000000";
                _TblProdCollectionDtl.RegionCode = "000000";
                _TblProdCollectionDtl.TerritoryCode = "000000";
                _TblProdCollectionDtl.Note = _qryCSPCollection.BillingNo;
                _TblProdCollectionDtl.AuditUser = _EmpCode;
                _TblProdCollectionDtl.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblProdCollectionDtl.EditUser = _EmpCode;
                _TblProdCollectionDtl.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblProdCollectionDtl.Debit = 0.00m;
                _TblProdCollectionDtl.Credit = 0.00m;

                switch (_RefProdCollAcctList[i].Hierarchy)
                {
                    case 1:
                    case 2:

                        continue;

                    case 3:
                        if (_TblCSPHdr != null)
                        {
                            _TblProdCollectionDtl.Credit = _TblCSPHdr.AmountDue - _TblCSPHdr.WreathAmount;
                            break;
                        }
                        _TblProdCollectionDtl.Credit = _TblInvoiceHdr.AmountDue; //_TblCSPHdr.AmountDue - _TblCSPHdr.WreathAmount;
                        break;

                    case 4:
                        if (_TblCSPHdr != null)
                        {
                            _TblProdCollectionDtl.Credit = _TblCSPHdr.WreathAmount;
                            break;
                        }
                        // _TblProdCollectionDtl.Credit = 0.00m;//_TblCSPHdr.WreathAmount;
                        break;
                }

                _TblProdCollectionDtl_List.Add(_TblProdCollectionDtl);
            }

            string _DeptCode = string.Empty;
            qryAccountCodesByAccountDept _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();

            Utilities.Utility.updateConfigFile(_qryCSPCollection.CompanyCode);//TSPG//_CompanyCode
            _DeptCode = _RepositoryUnit.TblCSPHdrRepository.GetDeptCodeByBillingNo(_TblCSPHdr.Remarks, _qryCSPCollection.BillingNo);
            //Edit DeptCode connected to Chapel COA
            for (int i = 0; i < _RefProdCollAcctList.Count; i++)
            {
                switch (_RefProdCollAcctList[i].NormalBalance)
                {
                    case "CREDIT":
                        for (int row = 0; row < _TblProdCollectionDtl_List.Count; row++)
                        {
                            if (_TblProdCollectionDtl_List[row].AccountCode == _RefProdCollAcctList[i].EqualAcctCode)
                            {
                                _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();
                                _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(_DeptCode);
                                _TblProdCollectionDtl_List[row].DepartmentCode = _qryAccountCodesByAccountDept.DeptAccountCode;
                                _TblProdCollectionDtl_List[row].RegionCode = _qryAccountCodesByAccountDept.DivAccountCode;
                                _TblProdCollectionDtl_List[row].TerritoryCode = _qryAccountCodesByAccountDept.TerAccountCode;
                                break;
                            }
                        }
                        break;
                }
            }

            Utilities.Utility.updateConfigFile(_CurrentCompanyCode);

            return _TblProdCollectionDtl_List.ToList();
        }

        private void CreateCSPCollHdr(qryCSPCollection _qryCSPCollection, decimal TotalAmount, ref string _integrationID, string _EmpCode, string _CurrentCompanyCode)
        {
            TblProdCollectionHdr _TblProdCollectionHdr = new TblProdCollectionHdr();
            string _BatchID = _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryCSPCollection.PaymentNo);


            if (_CurrentCompanyCode.ToUpper().Contains("TSP"))
            {
                _qryCSPCollection.CompanyCode = "TSPG";
            }

            Utilities.Utility.updateConfigFile(_qryCSPCollection.CompanyCode);

            //var _CheckBatchID = _RepositoryUnit.TblProdCollectionHdrRepository.GetCollectionModelByBatchID(_BatchID);
            //if (_CheckBatchID != null)
            //{
            //    //please comment except return
            //    _CheckBatchID.Amount = _CheckBatchID.Amount + TotalAmount;
            //    _CheckBatchID.EditUser = _EmpCode;
            //    _CheckBatchID.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            //    _RepositoryUnit.TblProdCollectionHdrRepository.CombineCollectionByIntegrationID(_CheckBatchID);
            //    _integrationID = _CheckBatchID.IntegrationID;
            //    Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
            //    return;
            //}

            Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
            _TblProdCollectionHdr.BatchID = _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(_qryCSPCollection.PaymentNo);
            _TblProdCollectionHdr.TransactionDate = _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(_qryCSPCollection.PaymentNo);
            _TblProdCollectionHdr.Description = "CSP " + _RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString("MMMM").Substring(0, 3).ToUpper() + " " +
                                                _RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString("yyyy") + " CV DATE: " + _RepositoryUnit.TblPaymentHdrRepository.GetPaymentDateByPaymentNo(_qryCSPCollection.PaymentNo).ToString("MM/dd/yyyy"); //_RepositoryUnit.TblPaymentHdrRepository.GetRemarksByPaymentNo(_qryCSPCollection.PaymentNo);
            _TblProdCollectionHdr.CustomerID = "SPLPI";//_CompanyCode
            _TblProdCollectionHdr.CheckBookID = _RepositoryUnit.TblUploadedCollectionReportRepository.GetCheckBookIDByPaymentNo(_qryCSPCollection.PaymentNo);
            _TblProdCollectionHdr.Amount = TotalAmount;
            _TblProdCollectionHdr.Status = "PENDING";

            _TblProdCollectionHdr.AuditUser = _EmpCode;
            _TblProdCollectionHdr.EditUser = _EmpCode;

            Utilities.Utility.updateConfigFile(_qryCSPCollection.CompanyCode);
            int _Count = 0;
            _Count = _RepositoryUnit.TblProdCollectionHdrRepository.CountRows();
            _Count = _Count + Convert.ToInt32(DateTime.Now.ToString("ff"));
            _integrationID = GenerateIntegrationID(_qryCSPCollection.CompanyCode, _Count.ToString());
            _TblProdCollectionHdr.IntegrationID = _integrationID;

            _RepositoryUnit.TblProdCollectionHdrRepository.Create(_TblProdCollectionHdr);
            Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
        }

        private void CreateCSPCollDtl(string _IntegrationID, List<TblProdCollectionDtl> _TblProdCollDtl_List, string _EmpCode,
                                      qryCSPCollection _qryCSPCollection, string _CurrentCompanyCode, decimal _TotalCIB, decimal _TotalCWT)
        {
            List<RefCOAPayment> _RefProdCollAcctList = new List<RefCOAPayment>();
            _RefProdCollAcctList = _RepositoryUnit.RefCOAPaymentRepository.GetAccountList().Where(x => x.ClassID == 2).ToList();
            TblProdCollectionDtl _TblProdCollectionDtl = new TblProdCollectionDtl();
            List<TblProdCollectionDtl> _TblProdCollectionDtl_Debit = new List<TblProdCollectionDtl>();

            string _CheckBookIDAcctCode = string.Empty;
            _CheckBookIDAcctCode = _RepositoryUnit.TblUploadedCollectionReportRepository.GetAccountCodeByPaymentNo(_qryCSPCollection.PaymentNo);

            if (_CurrentCompanyCode.ToUpper().Contains("TSP"))
            {
                _qryCSPCollection.CompanyCode = "TSPG";
            }
            Utilities.Utility.updateConfigFile(_qryCSPCollection.CompanyCode);
            //TSPG
            for (int i = 0; i < _RefProdCollAcctList.Count; i++)
            {
                switch (_RefProdCollAcctList[i].Hierarchy)
                {
                    case 1:
                        _TblProdCollectionDtl = new TblProdCollectionDtl();

                        //Utilities.Utility.updateConfigFile(_qryCSPCollection.CompanyCode);
                        //var _CheckCIB = _RepositoryUnit.TblProdCollectionDtlRepository.CheckDebit(_IntegrationID, _CheckBookIDAcctCode);
                        //if (_CheckCIB != null)
                        //{
                        //    //please comment except return
                        //    _CheckCIB.Debit = _CheckCIB.Debit + _TotalCIB;
                        //    _CheckCIB.EditUser = _EmpCode;
                        //    _CheckCIB.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                        //    _RepositoryUnit.TblProdCollectionDtlRepository.UpdateDebitCollection(_CheckCIB);
                        //    Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                        //    break;
                        //}

                        //Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                        _TblProdCollectionDtl.AccountCode = _CheckBookIDAcctCode;
                        _TblProdCollectionDtl.AccountDesc = _RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(_CheckBookIDAcctCode);
                        _TblProdCollectionDtl.IntegrationID = _IntegrationID;
                        _TblProdCollectionDtl.Note = _qryCSPCollection.BillingNo;
                        _TblProdCollectionDtl.DepartmentCode = "000000";
                        _TblProdCollectionDtl.RegionCode = "000000";
                        _TblProdCollectionDtl.TerritoryCode = "000000";
                        _TblProdCollectionDtl.Debit = _TotalCIB;
                        _TblProdCollectionDtl_Debit.Add(_TblProdCollectionDtl);
                        break;

                    case 2:
                        _TblProdCollectionDtl = new TblProdCollectionDtl();

                        //Utilities.Utility.updateConfigFile(_qryCSPCollection.CompanyCode);
                        //var _CheckCWT = _RepositoryUnit.TblProdCollectionDtlRepository.CheckDebit(_IntegrationID, _CheckBookIDAcctCode);
                        //if (_CheckCWT != null)
                        //{
                        //    //please comment except return
                        //    _CheckCWT.Debit = _CheckCWT.Debit + _TotalCWT;
                        //    _CheckCWT.EditUser = _EmpCode;
                        //    _CheckCWT.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                        //    _RepositoryUnit.TblProdCollectionDtlRepository.UpdateDebitCollection(_CheckCWT);
                        //    Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                        //    break;
                        //}

                        //Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                        _TblProdCollectionDtl.AccountCode = _RefProdCollAcctList[i].EqualAcctCode;
                        _TblProdCollectionDtl.AccountDesc = _RefProdCollAcctList[i].EqualAcctDesc;
                        _TblProdCollectionDtl.IntegrationID = _IntegrationID;
                        _TblProdCollectionDtl.Note = _qryCSPCollection.BillingNo;
                        _TblProdCollectionDtl.DepartmentCode = "000000";
                        _TblProdCollectionDtl.RegionCode = "000000";
                        _TblProdCollectionDtl.TerritoryCode = "000000";
                        _TblProdCollectionDtl.Debit = _TotalCWT;
                        _TblProdCollectionDtl_Debit.Add(_TblProdCollectionDtl);
                        break;
                }
            }

            _TblProdCollDtl_List.AddRange(_TblProdCollectionDtl_Debit);
            //Utilities.Utility.updateConfigFile(_qryCSPCollection.CompanyCode);
            for (int i = 0; i < _TblProdCollDtl_List.Count; i++)
            {
                _TblProdCollDtl_List[i].IntegrationID = _IntegrationID;
                _TblProdCollDtl_List[i].AuditUser = _EmpCode;
                _TblProdCollDtl_List[i].EditUser = _EmpCode;
                _TblProdCollDtl_List[i].AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblProdCollDtl_List[i].EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                if (_TblProdCollDtl_List[i].Debit <= 0 && _TblProdCollDtl_List[i].Credit <= 0)
                {
                    continue;
                }

                _RepositoryUnit.TblProdCollectionDtlRepository.Create(_TblProdCollDtl_List[i]);
            }

            Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
        }

        private void CreateProdBatchTotal(string CompanyCode, string BatchID, int TotalRows, string EmpCode, string CurrentCompanyCode)
        {
            if (CurrentCompanyCode.Contains("TSP"))
            {
                CompanyCode = "TSPG";
            }
            Utilities.Utility.updateConfigFile(CompanyCode);

            TblProductionBatch _TblProductionBatch = new TblProductionBatch();

            var _CheckBatch = _RepositoryUnit.TblProductionBatchRepository.Read(BatchID);

            if (_CheckBatch == null)
            {
                //if (_CheckBatch.Count <= 0)
                //{
                _TblProductionBatch.BatchID = BatchID;
                _TblProductionBatch.GroupType = "COLLECTION";
                _TblProductionBatch.TotalRows = TotalRows;
                _TblProductionBatch.TotalSales = 0.00m;
                _TblProductionBatch.TotalTrade = 0.00m;
                _TblProductionBatch.GrandTotal = 0.00m;
                _TblProductionBatch.Status = "PENDING";
                _TblProductionBatch.AuditUser = EmpCode;
                _TblProductionBatch.EditUser = EmpCode;
                _TblProductionBatch.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblProductionBatch.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                _RepositoryUnit.TblProductionBatchRepository.Create(_TblProductionBatch);
                //}
            }

            _RepositoryUnit.TblProductionBatchRepository.UpdateTotal(BatchID, "COLLECTION", EmpCode);
            Utilities.Utility.updateConfigFile(CurrentCompanyCode);
        }

        #endregion

        private string GenerateIntegrationID(string CompanyCode, string count)
        {
            string _IntegrationID = string.Empty;

            _IntegrationID = CompanyCode + "-" + DateTime.Now.ToString("M" + "dd" + "yy" + "-" + count + "mmssff");

            return _IntegrationID;
        }

        public bool CheckClassIDByPyNo(string _PaymentNo, int ClassIDResult)
        {
            //bool _Result = true;

            //if (_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_PaymentNo)) != 2)
            //{
            //    _Result = false;
            //}

            //return _Result;
            bool _Result = true;

            if (_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_PaymentNo)) != ClassIDResult)
            {
                _Result = false;
            }

            return _Result;
        }

        public string GetInvoiceNoByPaymentNo(string _PaymentNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(_PaymentNo);
        }

        public string GetVendorIDByInvoiceNo(string _InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(_InvoiceNo);
        }

        public string GetCompanyCodeByByName(string _VendorID)
        {
            return _RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName(_RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_VendorID));
        }

        public void DelUploadedColByPayNo(List<string> PaymentNo)
        {
            for (int i = 0; i < PaymentNo.Count; i++)
            {
                _RepositoryUnit.TblUploadedCollectionReportRepository.Delete(PaymentNo[i]);
            }
        }

        public string GetBankAcctCode(string _CompanyCode, string _DepositedFOP, string _CurrentCompanyCode)
        {
            //string _AcctCode = string.Empty;
            //string _BankCode = _DepositedFOP;
            //string _AcctNo = _DepositedFOP;

            //_BankCode = _BankCode.Substring(_BankCode.LastIndexOf("-") + 1);
            //_BankCode = _BankCode.Substring(0, _BankCode.IndexOf(":"));

            //_AcctNo = _AcctNo.Substring(_AcctNo.LastIndexOf("-") + 1);
            //_AcctNo = _AcctNo.Replace(_AcctNo.Substring(0, _AcctNo.IndexOf(":") + 1), "");
            //_AcctNo = _AcctNo.Substring(0, _AcctNo.IndexOf(":"));
            string _AcctCode = string.Empty;
            try
            {

                string _AcctNo = string.Empty;
                string _PaymentType = string.Empty;

                _PaymentType = _DepositedFOP.Substring(0, _DepositedFOP.IndexOf("-")).Trim();
                _AcctNo = _DepositedFOP.Substring(_DepositedFOP.LastIndexOf("-") + 1).Trim();

                Utilities.Utility.updateConfigFile(_CompanyCode);

                _AcctCode = _RepositoryUnit.RefBankAccountRepository.GetAccountCodeByCode_AcctNo(_PaymentType, _AcctNo);

                if (string.IsNullOrEmpty(_AcctCode))
                {
                    throw new Exception("Bank account: " + _AcctNo + " in " + _CompanyCode + " is not found.");
                }

                Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
            }
            catch (Exception)
            {
                Utilities.Utility.updateConfigFile(_CurrentCompanyCode);
                throw;
            }


            return _AcctCode;
        }

        public string GetFOP(string CompanyCode, string DepoCheckBookID, string CurrentCompanyCode)
        {
            string _FOP = string.Empty;
            try
            {
                string _AcctNo = string.Empty;

                _AcctNo = DepoCheckBookID.Substring(DepoCheckBookID.LastIndexOf("-") + 1).Trim();

                Utilities.Utility.updateConfigFile(CompanyCode);

                _FOP = _RepositoryUnit.RefBankAccountRepository.GetFOPByAcctNoPayType(_AcctNo, 2);

                if (string.IsNullOrEmpty(_FOP))
                {
                    throw new Exception("Bank account: " + _AcctNo + " in " + CompanyCode + " is not found.");
                }

                Utilities.Utility.updateConfigFile(CurrentCompanyCode);
            }
            catch (Exception)
            {
                Utilities.Utility.updateConfigFile(CurrentCompanyCode);
                throw;
            }
            return _FOP;
        }


        public string CheckPaymentNo(string PaymentNo)
        {
            return _RepositoryUnit.TblUploadedCollectionReportRepository.CheckPaymentNo(PaymentNo);
        }

        public string CheckChapelCompanyCode(string CompanyCode)
        {
            return _RepositoryUnit.RefCompanyRepository.CheckChapelCompany(CompanyCode);
        }

        //public string GetAPAcctDeptByPaymentNo(string APVNo)
        //{
        //    string _AccountDeptCode = string.Empty;

        //    try
        //    {
        //        _AccountDeptCode = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(
        //     _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetDeptCodeByAcctCode(_RepositoryUnit.TblInvoiceDtlRepository.GetExpDeptCode(APVNo))).DeptAccountCode;

        //    }
        //    catch (Exception)
        //    {
        //        _AccountDeptCode = "";
        //    }

        //    return _AccountDeptCode;
        //}

        public string GetBatchNoByPaymentNo(string PaymentNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetBatchNoBypaymentNo(PaymentNo);
        }

        public List<string> GetIncompletePaymentNoList(List<string> PaymentNoList)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetIncompletePaymentNoList(PaymentNoList);
        }

        public bool CanUploadICR(qryICRCheckNoList qryICRCheckNoList)
        {
            PaymentRules _PaymentRules = new PaymentRules();
            PaymentParams _PaymentParams = new PaymentParams();

            _PaymentParams.HasDoublePayment = false;

            string _InvoiceNo = string.Empty;
            _InvoiceNo = _RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(qryICRCheckNoList.PaymentNo);
            _PaymentParams.SelectedPaymentNo = qryICRCheckNoList.PaymentNo;

            if (_RepositoryUnit.TblPaymentHdrRepository.GetActivePaymentAmount(_InvoiceNo) > _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(_InvoiceNo))
            {
                _PaymentParams.HasDoublePayment = true;
            }

            return _PaymentRules.CanUploadICR(_PaymentParams);
        }
    }
}
