using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using Microsoft.VisualBasic;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Runtime.InteropServices;
using ClosedXML.Excel;
using SPASv1.Service.Utilities;

namespace SPASv1.Presentation.Presenters
{
    public class PaymentPresenter
    {
        IPaymentView _IPaymentView;
        private ServiceUnit _ServiceUnit;

        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;
        private Excel.Range xlRange;

        public PaymentPresenter(IPaymentView IPaymentView)
        {
            this._IPaymentView = IPaymentView;
            _ServiceUnit = new ServiceUnit();
            Change += IPaymentView.GetMessage;
        }

        private event EventHandler<ChangeEventArgs> Change;

        private void OnChange(ChangeEventArgs e)
        {
            if (Change != null)
            {
                Change(this, e);
            }
        }

        private void NotifyInterface(string message, bool success)
        {
            OnChange(new ChangeEventArgs { Message = message, Success = success });
        }

        public void readCompanyPaymentsBankAccounts()
        {
            _IPaymentView.qryPaymentTypeBankAccounts = _ServiceUnit.PaymentService.readCompanyPaymentsBankAccounts();
        }

        public void readClassIDs()
        {
            _IPaymentView.RefPaymentRequestType = _ServiceUnit.PaymentService.readClassID();
        }

        public void GetPaymentListingList()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            _IPaymentView.qryPaymentListingList = _ServiceUnit.PaymentService.GetPaymentListingList(_IPaymentView.qryListing);
            _IPaymentView.LookUp_LoadingMessage = "Search Complete";
        }

        public void readPaymentType()
        {
            _IPaymentView.RefPaymentType = _ServiceUnit.PaymentService.GetRefPaymentType();
        }

        public void CanUpdate()
        {
            try
            {
                _IPaymentView.CanUpdate = _ServiceUnit.PaymentService.CanUpdateInvoiceTOP(_IPaymentView.ListingInvoiceNo, _IPaymentView.Listing_AccountNumber, _IPaymentView.Listing_PaymentTypeID);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IPaymentView.CanUpdate = false;
            }
        }

        public void UpdatePaymentListing()
        {
            _ServiceUnit.PaymentService.UpdatePaymentListing(_IPaymentView.Listing_AccountNumber,
                                                             _IPaymentView.Listing_PaymentTypeID,
                                                             _IPaymentView.ListingInvoiceNo,
                                                             _IPaymentView.EmpCode);
        }

        public void readCVFOP()
        {
            _IPaymentView.qryCVFOP = _ServiceUnit.PaymentService.readCVFOP();
        }

        public void GetCVInvoiceList()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            //_IPaymentView.qryVendorInfo = _ServiceUnit.PaymentService.GetVendorInfo(); 
            _IPaymentView.qryCVInvoiceList = _ServiceUnit.PaymentService.GetCVInvoiceList(_IPaymentView.qryPaymentsTransactionCriteria);
            _IPaymentView.LookUp_LoadingMessage = "Search Complete";
        }

        public void CanPost_CV()
        {
            try
            {
                _IPaymentView.CanPost = _ServiceUnit.PaymentService.CanPost_CV(_IPaymentView.SelectedInvoiceNo);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IPaymentView.CanPost = false;
            }

        }

        //public void PostCV()
        //{
        //    _ServiceUnit.PaymentService.PostCV(_IPaymentView.SelectedCVInvoiceNo);
        //}

        public void CreateBatch()
        {
            _IPaymentView.BatchNo = _ServiceUnit.PaymentService.CreateBatch();
        }

        public void CreatePaymentNo()
        {
            _IPaymentView.PaymentNo = _ServiceUnit.PaymentService.GeneratePaymentNo();
        }

        //public void CreatePaymentHdr()
        //{
        //    try
        //    {
        //        _ServiceUnit.PaymentService.CreatePaymentHdr(_IPaymentView.BatchNo, _IPaymentView.PaymentNo, _IPaymentView.SelectedInvoiceNo, _IPaymentView.EmpCode);
        //    }
        //    catch (Exception e)
        //    {
        //        this.NotifyInterface(e.Message, false);
        //    }
        //}

        //public void CreatePaymentDtl()
        //{
        //    try
        //    {
        //        _ServiceUnit.PaymentService.CreatePaymentDtl(_IPaymentView.PaymentNo, _IPaymentView.SelectedInvoiceNo, _IPaymentView.EmpCode);
        //    }
        //    catch (Exception e)
        //    {
        //        this.NotifyInterface(e.Message, false);
        //    }
        //}

        public void GetPaymentList()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            _IPaymentView.qryPaymentPrintingList = _ServiceUnit.PaymentService.GetPaymentList(_IPaymentView.IsMISPSelected, _IPaymentView.qryPaymentPrinting, _IPaymentView.Printing_PaymentDate);
            _IPaymentView.LookUp_LoadingMessage = "Search Complete";

        }

        public void GetVoucherReport()
        {
            Report _Report = new Report();
            _Report = _ServiceUnit.PaymentService.ReadVoucherReport(_IPaymentView.SelectedPaymentNo,
                                                                _IPaymentView._TblEmployee, _IPaymentView._RefCompany);
            //_IWitholdingTaxReportView.RptDoc = _ServiceUnit.WitholdingTaxReportService.GetWitholdingTaxReport(_IWitholdingTaxReportView.qryTaxListingReport,
            //_IWitholdingTaxReportView.SelectedInvoiceTax,
            //_IWitholdingTaxReportView.RptDoc);
            _IPaymentView.ReportName = _Report.ReportName;
            _IPaymentView.WindowName = _Report.WindowName;
            _IPaymentView.SelectionFormula = _Report.SelectionFormula;
            _IPaymentView.FormulaFields = _Report.FormulaFields;
            _IPaymentView.ParameterFields = _Report.ParameterFields;
        }

        public void GetTransmittalVoucherReport()
        {
            Report _Report = new Report();
            _Report = _ServiceUnit.PaymentService.ReadTransmittalVoucherReport(_IPaymentView.SelectedPaymentNo,
                                                                _IPaymentView._TblEmployee, _IPaymentView._RefCompany);
            //_IWitholdingTaxReportView.RptDoc = _ServiceUnit.WitholdingTaxReportService.GetWitholdingTaxReport(_IWitholdingTaxReportView.qryTaxListingReport,
            //_IWitholdingTaxReportView.SelectedInvoiceTax,
            //_IWitholdingTaxReportView.RptDoc);
            _IPaymentView.ReportName = _Report.ReportName;
            _IPaymentView.WindowName = _Report.WindowName;
            _IPaymentView.SelectionFormula = _Report.SelectionFormula;
            _IPaymentView.FormulaFields = _Report.FormulaFields;
            _IPaymentView.ParameterFields = _Report.ParameterFields;
        }

        public void GetCheckReport()
        {
            Report _Report = new Report();
            _Report = _ServiceUnit.PaymentService.ReadCheckReport(_IPaymentView.SelectedPaymentNo,
                                                                _IPaymentView._TblEmployee, _IPaymentView._RefCompany);
            //_IWitholdingTaxReportView.RptDoc = _ServiceUnit.WitholdingTaxReportService.GetWitholdingTaxReport(_IWitholdingTaxReportView.qryTaxListingReport,
            //_IWitholdingTaxReportView.SelectedInvoiceTax,
            //_IWitholdingTaxReportView.RptDoc);
            _IPaymentView.ReportName = _Report.ReportName;
            _IPaymentView.WindowName = _Report.WindowName;
            _IPaymentView.SelectionFormula = _Report.SelectionFormula;
            _IPaymentView.FormulaFields = _Report.FormulaFields;
            _IPaymentView.ParameterFields = _Report.ParameterFields;
        }

        public void UpdateIsPrinted()
        {
            foreach (string PaymentNumber in _IPaymentView.SelectedPaymentList)
            {
                _ServiceUnit.PaymentService.UpdateIsPrinted(PaymentNumber);
            }
        }

        public void readPaymentListByBatch()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            _IPaymentView.PaymentsListByBatch = _ServiceUnit.PaymentService.readPaymentListByBatch();
            _IPaymentView.LookUp_LoadingMessage = "Search Complete";
        }

        public void readPaymentsList()
        {
            _IPaymentView.qryPaymentsList = _ServiceUnit.PaymentService.readPaymentsList(_IPaymentView.Posting_IsMISPSelected);
        }

        //public void PostPaymentByPaymentNo()
        //{
        //    _ServiceUnit.PaymentService.PostPaymentByPaymentNo(_IPaymentView.SelectedPaymentNo, _IPaymentView.EmpCode, _IPaymentView.RequestStat);
        //}

        public void GetTransmittalList()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            //_IPaymentView.qryVendorInfo = _ServiceUnit.PaymentService.GetVendorInfo();
            _IPaymentView.qryCVInvoiceList = _ServiceUnit.PaymentService.GetTransmittal_InvoiceList(_IPaymentView.qryPaymentsTransactionCriteria);
            _IPaymentView.LookUp_LoadingMessage = "Search Complete";

        }

        public void CanPost_Transmittal()
        {
            try
            {
                _IPaymentView.CanPost = _ServiceUnit.PaymentService.CanPost_Transmittal(_IPaymentView.TransmittalFOP,
                                                                       _IPaymentView.SelectedInvoiceNo);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IPaymentView.CanPost = false;
            }
        }


        public void GetCWSList()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            //_IPaymentView.qryVendorInfo = _ServiceUnit.PaymentService.GetVendorInfo();
            _IPaymentView.qryCVInvoiceList = _ServiceUnit.PaymentService.GetCWS_InvoiceList(_IPaymentView.qryPaymentsTransactionCriteria);
            _IPaymentView.LookUp_LoadingMessage = "Search Complete";
        }

        public void CanPost_CWS()
        {
            try
            {
                _IPaymentView.CanPost = _ServiceUnit.PaymentService.CanPost_CWS(_IPaymentView.CWSTOP,
                                                                       _IPaymentView.SelectedInvoiceNo);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IPaymentView.CanPost = false;
            }
        }

        public void Print_TextFile()
        {
            try
            {
                //_ServiceUnit.PaymentService.CreateTextFile();
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }

        public void GetPrintingBankCode()
        {
            _IPaymentView.PrintingBankCode = _ServiceUnit.PaymentService.GetPrintingBankCode(_IPaymentView.Printing_selected_TOP_CompanyBankAccount, _IPaymentView.Printing_TOP);
        }

        public void GetPaymentDtlByPaymentNoList()
        {
            _IPaymentView.qryPaymentDtl_UBP = _ServiceUnit.PaymentService.GetPaymentDtlByPaymentNoList(_IPaymentView.PaymentNo);
        }

        //public void PostPaymentByBatchNo()
        //{
        //    _ServiceUnit.PaymentService.PostPaymentByBatchNo(_IPaymentView.SelectedBatchNo, _IPaymentView.EmpCode, _IPaymentView.RequestStat);
        //}

        //public void GetICList()
        //{
        //    _IPaymentView.qryIssuedChequeList = _ServiceUnit.PaymentService.GetICList();
        //} 

        public void UpdateRequestStatByInvoiceNo()
        {
            try
            {
                _ServiceUnit.PaymentService.UpdateRequestStatusByInvoiceNo(_IPaymentView.SelectedInvoiceNo, _IPaymentView.RequestStat, _IPaymentView._TblEmployee.EmpCode);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }

        public void UpdateRequestStatByPaymentList()
        {
            try
            {
                _ServiceUnit.PaymentService.UpdateRequestStatByPaymentList(_IPaymentView.SelectedPaymentList, _IPaymentView._TblEmployee.EmpCode, _IPaymentView.RequestStat);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }


        public void GetPrintingTOP_ByDate()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            _IPaymentView.qryPaymentPrint_ByDate = _ServiceUnit.PaymentService.GetPrintingTOP_ByDate(_IPaymentView.IsMISPSelected, _IPaymentView.Printing_PaymentDate);
            //_IPaymentView.LookUp_LoadingValue = 100;
            _IPaymentView.LookUp_LoadingMessage = "Search Complete";
        }

        public void GetTransmittalReport()
        {
            Report _Report = new Report();
            _Report = _ServiceUnit.PaymentService.ReadTransmittalReport(_IPaymentView.SelectedBatchNo_ForTransmittalRpt,
                                                                _IPaymentView._TblEmployee, _IPaymentView._RefCompany, _IPaymentView.PrintingBankCode);
            //_IWitholdingTaxReportView.RptDoc = _ServiceUnit.WitholdingTaxReportService.GetWitholdingTaxReport(_IWitholdingTaxReportView.qryTaxListingReport,
            //_IWitholdingTaxReportView.SelectedInvoiceTax,
            //_IWitholdingTaxReportView.RptDoc);
            _IPaymentView.ReportName = _Report.ReportName;
            _IPaymentView.WindowName = _Report.WindowName;
            _IPaymentView.SelectionFormula = _Report.SelectionFormula;
            _IPaymentView.FormulaFields = _Report.FormulaFields;
            _IPaymentView.ParameterFields = _Report.ParameterFields;
        }

        public void GetPaymentInquiry()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            _IPaymentView.qryPaymentInquiry_List = _ServiceUnit.PaymentService.GetPaymentInquiry(_IPaymentView.IsMISPSelected, _IPaymentView.qryPaymentInquiryCriteria);
            //_IPaymentView.LookUp_LoadingValue = 100;
            _IPaymentView.LookUp_LoadingMessage = "Search Complete";
        }

        public void GetVendorInfo()
        {
            _IPaymentView.qryVendorInfo = _ServiceUnit.PaymentService.GetVendorInfo();
        }

        public void CanCreate_SAMP()
        {
            try
            {
                _IPaymentView.Upload_LoadingMessage = "Generating Batch No";

                for (int i = 0; i < _IPaymentView.qrySIMP_VendorList.Count; i++)
                {
                    int row = i + 1;
                    _IPaymentView.Upload_LoadingMessage = "Checking Payment " + ((row * 100) / _IPaymentView.qrySIMP_VendorList.Count) + " %";
                    _IPaymentView.CanCreate = _ServiceUnit.PaymentService.CanCreate_SIMP_PaymentHDR(_IPaymentView.SelectedInvoiceNo, _IPaymentView.qrySIMP_VendorList.Count);
                }
            }
            catch (Exception e)
            {
                _IPaymentView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CreateSAMP()
        {
            try
            {
                _IPaymentView.Upload_LoadingMessage = "Generating Batch No";
                string GeneratedBatchNo = string.Empty;
                GeneratedBatchNo = _IPaymentView.Selected_BatchNo_SAMP;
                //string CheckName = string.Empty;
                //CheckName = _ServiceUnit.PaymentService.GetCheckNameByInvoiceNo(_IPaymentView.SelectedInvoiceNo);
                if (GeneratedBatchNo == "NEW")
                {
                    GeneratedBatchNo = _ServiceUnit.PaymentService.CreateBatch();
                }
                for (int i = 0; i < _IPaymentView.qrySIMP_VendorList.Count; i++)
                {
                    _IPaymentView.Upload_LoadingMessage = "Generating Batch No";
                    int row = i + 1;
                    _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.qrySIMP_VendorList.Count);
                    _IPaymentView.Upload_LoadingMessage = "Creating Payment " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                    string _GeneratedPaymentNo = string.Empty;
                    //_GeneratedPaymentNo = _ServiceUnit.PaymentService.GeneratePaymentNo();
                    _GeneratedPaymentNo = _ServiceUnit.PaymentService.Create_SIMP_PaymentHDR(GeneratedBatchNo, _IPaymentView.SelectedInvoiceNo,
                                                            _IPaymentView.EmpCode, _IPaymentView.qrySIMP_VendorList[i].CheckName, _IPaymentView.qrySIMP_VendorList[i].PaymentDate, _IPaymentView.SIMPVendorID,
                                                            _IPaymentView.qrySIMP_VendorList[i].Amount);
                    _ServiceUnit.PaymentService.Create_SIMP_PaymentDtl(_GeneratedPaymentNo, _IPaymentView.SelectedInvoiceNo, _IPaymentView.EmpCode, _IPaymentView.qrySIMP_VendorList[i].Amount);
                    _ServiceUnit.PaymentService.UpdateRequestStatusByInvoiceNo(_IPaymentView.SelectedInvoiceNo, "NPMT",
                                                                               _IPaymentView._TblEmployee.EmpCode);
                }
                _IPaymentView.Upload_LoadingValue = 100;
                _IPaymentView.Upload_LoadingMessage = "SIMP Complete";
                this.NotifyInterface("Payment Created with Batch Number of " + GeneratedBatchNo, true);
                _IPaymentView.BatchNo = GeneratedBatchNo;
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }

        public void Create_Payment_HDR_Dtl()
        {
            try
            {
                _IPaymentView.Upload_LoadingMessage = "Generating Payment Batch No.";
                string PaymentBatchNo = string.Empty;
                string CIBCheckNo = string.Empty;
                //string PaymentNo = string.Empty;
                PaymentBatchNo = _ServiceUnit.PaymentService.CreateBatch();
                _IPaymentView.BatchNo = PaymentBatchNo;
                if (string.IsNullOrEmpty(_IPaymentView.CIBCheckNo))
                {
                    CIBCheckNo = PaymentBatchNo;
                }
                else
                {
                    CIBCheckNo = _IPaymentView.CIBCheckNo;
                }
                //for (int i = 0; i < CV_dgvCVInvoiceList.Rows.Cast<DataGridViewRow>().Where
                //       (a => Convert.ToBoolean(a.Cells[0].Value) == true && a.Visible == true).Count(); i++)
                for (int i = 0; i < _IPaymentView.SelectedInvoiceInGrid.Count; i++)
                {
                    //try
                    //{
                    int row = i + 1;
                    //_IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count);
                    _IPaymentView.Upload_LoadingValue = 0;
                    _IPaymentView.Upload_LoadingMessage = "Generating Payment No. " + ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count) + " %";
                    //PaymentNo = string.Empty;
                    //PaymentNo = _ServiceUnit.PaymentService.GeneratePaymentNo();
                    _IPaymentView.Upload_LoadingMessage = "Creating Payment " + ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count) + " %";
                    _ServiceUnit.PaymentService.CreatePaymentHdrAndDtl(_IPaymentView.PaymentDate, PaymentBatchNo, _IPaymentView.SelectedInvoiceInGrid[i], _IPaymentView.EmpCode, CIBCheckNo, _IPaymentView._RefCompany);
                    //_ServiceUnit.PaymentService.CreatePaymentDtl(_IPaymentView.SelectedInvoiceInGrid[i], _IPaymentView.EmpCode); ;
                    _ServiceUnit.PaymentService.UpdateRequestStatusByInvoiceNo(_IPaymentView.SelectedInvoiceInGrid[i], "NPMT",
                                                                                _IPaymentView._TblEmployee.EmpCode);
                    //}
                    //catch (Exception ex)
                    //{
                    //    throw new Exception("Invoice No: " + _IPaymentView.SelectedInvoiceInGrid[i] + "\nand Payment Number: " + PaymentNo + "\n" + ex.ToString()); 
                    //}
                }
            }
            catch (Exception e)
            {
                string _Error = string.Empty;
                _Error = e.Message;
                if (string.IsNullOrEmpty(e.Message))
                {
                    _Error = "Unknown error - "  + e.InnerException.Data.ToString();
                }
                _IPaymentView.CanCreate = false;
                this.NotifyInterface("Creating Payment Error: " + _Error, false);
            }
        }

        public void CanCreate_MISP()
        {
            try
            {
                _IPaymentView.Upload_LoadingMessage = "Checking Selected Invoice(s)";
                _IPaymentView.CanCreate = _ServiceUnit.PaymentService.CanCreate_MISP(_IPaymentView.SelectedInvoiceInGrid);
            }
            catch (Exception e)
            {
                _IPaymentView.Upload_LoadingValue = 100;
                _IPaymentView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void Create_MISP()
        {
            //for (int i = 0; i < CV_dgvCVInvoiceList.Rows.Cast<DataGridViewRow>().Where
            //       (a => Convert.ToBoolean(a.Cells[0].Value) == true && a.Visible == true).Count(); i++)
            try
            {
                decimal TotalAmount = 0.0000m;
                string VendorID = string.Empty;
                string AccountNo = " ";
                string CheckNo = " ";
                List<string> RemarksList = new List<string>();
                string Generated_MasterInvoice = string.Empty;
                string Generated_PaymentNumber = string.Empty;
                Generated_MasterInvoice = _ServiceUnit.PaymentService.GenerateMasterInvoice();
                for (int i = 0; i < _IPaymentView.SelectedInvoiceInGrid.Count; i++)
                {
                    int row = i + 1;
                    string _Remarks = string.Empty;
                    _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count);
                    _IPaymentView.Upload_LoadingMessage = "Computing Total Amount " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                    TotalAmount += _ServiceUnit.PaymentService.GetInvDisbursementAmountByInvoiceNo(_IPaymentView.SelectedInvoiceInGrid[i]);
                    VendorID = _ServiceUnit.PaymentService.GetVendorIDByInvoiceNo(_IPaymentView.SelectedInvoiceInGrid[i]);
                    _Remarks = _ServiceUnit.PaymentService.GetRemarksByInvoiceNo(_IPaymentView.SelectedInvoiceInGrid[i]);
                    if (!string.IsNullOrWhiteSpace(_Remarks))
                    {
                        RemarksList.Add(_Remarks);
                    }
                    if (string.IsNullOrWhiteSpace(AccountNo))
                    {
                        AccountNo = _ServiceUnit.PaymentService.GetAccountNoByInvoiceNo(_IPaymentView.SelectedInvoiceInGrid[i]);
                    }
                    if (string.IsNullOrWhiteSpace(CheckNo))
                    {
                        CheckNo = _ServiceUnit.PaymentService.GetCheckNoByInvoiceNo(_IPaymentView.SelectedInvoiceInGrid[i]);
                    }
                    _ServiceUnit.PaymentService.Create_MISP_Record(Generated_MasterInvoice, _IPaymentView.SelectedInvoiceInGrid[i]);
                }
                _IPaymentView.Upload_LoadingMessage = "Creating Payment";
                Generated_PaymentNumber = _ServiceUnit.PaymentService.CreatePaymentHdr_MISP(TotalAmount, RemarksList, VendorID,
                                                                                            AccountNo, CheckNo, Generated_MasterInvoice,
                                                                                            _IPaymentView.EmpCode, _IPaymentView.PaymentDate);
                _ServiceUnit.PaymentService.CreatePaymentDtl_MISP(Generated_MasterInvoice, TotalAmount, _IPaymentView.EmpCode, Generated_PaymentNumber);

                for (int i = 0; i < _IPaymentView.SelectedInvoiceInGrid.Count; i++)
                {
                    int row = i + 1;
                    _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count);
                    _IPaymentView.Upload_LoadingMessage = "Payment Created! Now Updating Invoice " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                    _ServiceUnit.PaymentService.Update_MISP_PaymentInfo(Generated_MasterInvoice, _IPaymentView.SelectedInvoiceInGrid[i],
                                                                      Generated_PaymentNumber);
                    _ServiceUnit.PaymentService.UpdateRequestStatusByInvoiceNo(_IPaymentView.SelectedInvoiceInGrid[i], "NPMT",
                                                                               _IPaymentView._TblEmployee.EmpCode);
                }
            }
            catch (Exception ex)
            {
                _IPaymentView.CanCreate = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CanPrint_CWS_TextFile()
        {
            foreach (qryPaymentPrintingList item in _IPaymentView.SelectedPaymentList_ForPrinting)
            {
                try
                {
                    _IPaymentView.Upload_LoadingMessage = "Checking CWS Selected Payments";
                    _IPaymentView.CanPrint = _ServiceUnit.PaymentService.CanPrint_TextFile(_IPaymentView.PrintingBankCode, item);
                    _IPaymentView.CanPrint = true;
                }
                catch (Exception e)
                {
                    _IPaymentView.CanPrint = false;
                    this.NotifyInterface(e.Message, false);
                    _IPaymentView.Upload_LoadingMessage = "CWS Reports Cancelled!" + 100 + " %";
                    break;
                }
            }
        }

        public string ChangeCVNoCountCharToTen(string PaymentNumber)
        {
            string _ReturnCvNo = string.Empty;

            if (PaymentNumber.Count() == 10)
            {
                _ReturnCvNo = PaymentNumber.Replace(@"PV", "20");
            }

            if (PaymentNumber.Count() > 10)
            {
                _ReturnCvNo = PaymentNumber.Replace(PaymentNumber.Substring(0, 4), string.Empty);
                _ReturnCvNo = _ReturnCvNo.Remove(0, 1);
                _ReturnCvNo = "2" + _ReturnCvNo;
            }

            return _ReturnCvNo;
        }

        public void CreateTextFile_CWS_BDO()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("H|" + _IPaymentView.SelectedPaymentList_ForPrinting.Count +
                       "|" +
                       Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting.Sum(t => Convert.ToDecimal(t.PaymentAmount)), 2));
            sb.Append(Environment.NewLine);
            for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
            {
                int row = i + 1;
                string _PaymentNumber = string.Empty;
                //_PaymentNumber = _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber;
                //Temporarily change the paymentnumber to 10 chars and replace PV to 00
                _PaymentNumber = ChangeCVNoCountCharToTen(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
                //End
                _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
                _IPaymentView.Upload_LoadingMessage = "Creating BDO TextFile " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                sb.Append("D|" + _PaymentNumber.Replace(@"-", string.Empty)
                    + "|"
                    + Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2)
                    + "|"
                    + _IPaymentView.Printing_selected_TOP_CompanyBankAccount.PadLeft(12, '0')
                    + "|"
                    + _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentDate.ToString("MM/dd/yyy")
                    + "|"
                    + _IPaymentView.SelectedPaymentList_ForPrinting[i].CheckName
                    + "||"
                    + "0"
                    + "|"
                    + _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks
                    + "|||||||1||0||||||||");
                //+ "1"
                //+ "||"
                //+ "0"
                //+ "||||||||");
                sb.Append(Environment.NewLine);
                sb.Append("I|" + _PaymentNumber.Replace(@"-", string.Empty)
                    + "|"
                    + _IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo.Replace(@"-", string.Empty)
                    + "|"
                    //+ Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 0)
                    + decimal.Parse(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount.ToString()).ToString("G29")
                    + "|0|"
                    + Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2)
                    + "|"
                    + _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks.ToString()
                    );
                sb.Append(Environment.NewLine);
            }
            _IPaymentView.TextFile_Content = sb;
            _IPaymentView.Upload_LoadingValue = 100;
            _IPaymentView.Upload_LoadingMessage = "BDO Textfile Complete";
        }

        public void CreateTextFile_CWS_PNB()
        {
            StringBuilder sb = new StringBuilder();

            Decimal total = _IPaymentView.SelectedPaymentList_ForPrinting
                .Sum(t => Convert.ToDecimal(t.PaymentAmount));

            string HF_Zero = string.Empty;
            int _Total_CheckedPayment = 0;
            _Total_CheckedPayment = _IPaymentView.SelectedPaymentList_ForPrinting.Count();
            string Header_TotalCHeckedROws = _Total_CheckedPayment.ToString().PadLeft(4, '0');

            sb.Append("H" + DateTime.Now.ToString("MM/dd/yyyy") + Header_TotalCHeckedROws
                          + HF_Zero.PadLeft(11 - Convert.ToInt32(total).ToString().ToCharArray().Count(), '0')
                          + Math.Round(total, 2));
            sb.Append(Environment.NewLine);
            for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
            {
                int row = i + 1;
                _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
                _IPaymentView.Upload_LoadingMessage = "Creating PNB TextFile " + _IPaymentView.Upload_LoadingValue.ToString() + " %";

                string _PaymentNumber = string.Empty;
                //_PaymentNumber = _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber;
                //Temporarily change the paymentnumber to 10 chars and replace PV to 00
                _PaymentNumber = _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber; //ChangeCVNoCountCharToTen(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
                //End

                IList<qryPaymentDtl_UBP> _qryPaymentDtl_UBP = new List<qryPaymentDtl_UBP>();
                int DebitLackZeros = 0;
                int CreditLackZeros = 0;
                string CreditAcctCode = string.Empty;
                string CreditAcctDesc = string.Empty;
                decimal CreditAmount = 0;
                string DebitAcctCode = string.Empty;
                string DebitAcctDesc = string.Empty;
                decimal DebitAmount = 0;
                string PutZero = string.Empty;
                int LackZeros = 11 - Convert.ToInt32(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount).ToString().ToCharArray().Count();

                _qryPaymentDtl_UBP = _ServiceUnit.PaymentService.GetPaymentDtlByPaymentNoList((_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber));
                foreach (qryPaymentDtl_UBP item in _qryPaymentDtl_UBP)
                {
                    if (item.Credit <= 0)
                    {
                        DebitAcctCode = item.AccountCode;
                        DebitAcctDesc = item.AccountDesc;
                        DebitAmount = item.Debit;
                        DebitLackZeros = 11 - Convert.ToInt32(item.Debit).ToString().ToCharArray().Count();
                    }
                    else
                    {
                        CreditAcctCode = item.AccountCode;
                        CreditAcctDesc = item.AccountDesc;
                        CreditAmount = item.Credit;
                        CreditLackZeros = 11 - Convert.ToInt32(item.Credit).ToString().ToCharArray().Count();
                    }
                }

                sb.Append("V" + _PaymentNumber.Replace(@"-", string.Empty).PadLeft(10, '0') +
                            Convert.ToDateTime(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentDate).ToString("MM/dd/yyy")
                            + PutZero.PadLeft(LackZeros, '0') +
                                Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2)
                                + "NOTCROSSED" + Convert.ToDateTime(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentDate).ToString("MM/dd/yyy")
                                + _IPaymentView.SelectedPaymentList_ForPrinting[i].CheckName.PadRight(150)
                                + _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks);
                sb.Append(Environment.NewLine);
                sb.Append("D" + _PaymentNumber.Replace(@"-", string.Empty).PadLeft(10, '0')
                                + "     " + _PaymentNumber.Replace(@"-", string.Empty).PadLeft(10, '0')
                                + Convert.ToDateTime(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentDate).ToString("MM/dd/yyy")
                                + PutZero.PadLeft(LackZeros, '0') +
                                Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2)
                                + "0" + "              " + DateTime.Now.ToString("MM/dd/yyyy") + "00000000000.00");
                sb.Append(Environment.NewLine);
                sb.Append("J" + CreditAcctDesc.PadRight(50) + "C"
                                + PutZero.PadLeft(CreditLackZeros, '0') +
                                Math.Round(Convert.ToDecimal(CreditAmount.ToString()), 2)
                                + ".                                                 GL");
                sb.Append(Environment.NewLine);
                sb.Append("J" + DebitAcctDesc.PadRight(50) + "D"
                                + PutZero.PadLeft(DebitLackZeros, '0') +
                                Math.Round(Convert.ToDecimal(DebitAmount.ToString()), 2)
                                + ".                                                 GL");
                sb.Append(Environment.NewLine);

            }
            sb.Append("F" + Header_TotalCHeckedROws + HF_Zero.PadLeft(11 - Convert.ToInt32(total).ToString().ToCharArray().Count(), '0') + Math.Round(total, 2));
            _IPaymentView.TextFile_Content = sb;
            _IPaymentView.Upload_LoadingValue = 100;
            _IPaymentView.Upload_LoadingMessage = "PNB Textfile Complete";
        }

        public void CreateTextFile_CWS_UBP()
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
            {
                int row = i + 1;

                string _PaymentNumber = string.Empty;
                //_PaymentNumber = _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber;
                //Temporarily change the paymentnumber to 10 chars and replace PV to 00
                _PaymentNumber = ChangeCVNoCountCharToTen(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
                //End

                _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
                _IPaymentView.Upload_LoadingMessage = "Creating UBP TextFile " + _IPaymentView.Upload_LoadingValue.ToString() + " %";

                IList<qryPaymentDtl_UBP> _qryPaymentDtl_UBP = new List<qryPaymentDtl_UBP>();
                string Remarks = _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks;
                int TotalAmount = Convert.ToInt32(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount);
                int LackZeros = 14 - TotalAmount.ToString().ToCharArray().Count();

                int DebitLackZeros = 0;
                int CreditLackZeros = 0;
                string PutZero = string.Empty;
                string CreditAcctCode = string.Empty;
                string CreditAcctDesc = string.Empty;
                decimal CreditAmount = 0;
                string DebitAcctCode = string.Empty;
                string DebitAcctDesc = string.Empty;
                decimal DebitAmount = 0;

                if (Remarks.ToCharArray().Count() < 10)
                {
                    Remarks = Remarks.PadRight(10);
                }
                else
                {
                    Remarks = _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks.Substring(0, 10);
                }

                _qryPaymentDtl_UBP = _ServiceUnit.PaymentService.GetPaymentDtlByPaymentNoList((_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber));
                foreach (qryPaymentDtl_UBP item in _qryPaymentDtl_UBP)
                {
                    if (item.Credit <= 0)
                    {
                        DebitAcctCode = item.AccountCode;
                        DebitAcctDesc = item.AccountDesc;
                        DebitAmount = item.Debit;
                        DebitLackZeros = 12 - Convert.ToInt32(item.Debit).ToString().ToCharArray().Count();
                    }
                    else
                    {
                        CreditAcctCode = item.AccountCode;
                        CreditAcctDesc = item.AccountDesc;
                        CreditAmount = item.Credit;
                        CreditLackZeros = 12 - Convert.ToInt32(item.Credit).ToString().ToCharArray().Count();
                    }
                }
                sb.Append(_PaymentNumber.Replace(@"-", string.Empty).PadLeft(17, '0')
                                + "    " + _IPaymentView.SelectedPaymentList_ForPrinting[i].CheckName.PadRight(51) + Remarks + "           " +
                                Convert.ToDateTime(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentDate).ToString("MM/dd/yyy") + PutZero.PadLeft(LackZeros, '0')
                                + Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2));
                sb.Append(Environment.NewLine);
                sb.Append("          " + CreditAcctCode.PadRight(39) + CreditAcctDesc.PadRight(51) + "C" + PutZero.PadLeft(CreditLackZeros, '0')
                            + Math.Round(CreditAmount, 2));
                sb.Append(Environment.NewLine);
                sb.Append("          " + DebitAcctCode.PadRight(39) + DebitAcctDesc.PadRight(51) + "D" + PutZero.PadLeft(DebitLackZeros, '0')
                            + Math.Round(DebitAmount, 2));
                sb.Append(Environment.NewLine);
                sb.Append("               " + _PaymentNumber.Replace(@"-", string.Empty).PadLeft(10, '0') +
                                "           " + _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentDate.ToString("MM/dd/yyy") +
                                PutZero.PadLeft(LackZeros, '0') + Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2) +
                                _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks);
                sb.Append(Environment.NewLine);

            }
            _IPaymentView.TextFile_Content = sb;
            _IPaymentView.Upload_LoadingValue = 100;
            _IPaymentView.Upload_LoadingMessage = "UBP Textfile Complete";
        }

        public void CreateTextFile_CWS_MBTC()
        {
            StringBuilder sb = new StringBuilder();
            Decimal _total = _IPaymentView.SelectedPaymentList_ForPrinting
               .Sum(t => Convert.ToDecimal(t.PaymentAmount));

            sb.Append("CC|" + _IPaymentView.SelectedPaymentList_ForPrinting.Count + "|" + Math.Round(_total, 2));

            for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
            {
                sb.Append(Environment.NewLine);
                List<qryPaymentDtl_MBTC> _qryPaymentDtl_MBTC = new List<qryPaymentDtl_MBTC>();
                _qryPaymentDtl_MBTC = _ServiceUnit.PaymentService.GetMBTCPaymentDtl(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
                sb.Append("D|" + _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber + "|"
                                + _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber + "|"
                                + _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentDate.ToString("MM/dd/yyyy") + "|"
                                + Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2) + "|"
                                + 1 + "|"
                                + _ServiceUnit.PaymentService.GetVendorIDByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo) + "|"
                                + 1 + "|"
                                + _IPaymentView.SelectedPaymentList_ForPrinting[i].Payee + "|"
                                + "|"
                                + "|"
                                + "|"
                                + 1 + "|"
                                + "" + "|"
                                + 1 + "|"
                                + "ST. PETER" + "|"
                                + _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks);
                //sb.Append(Environment.NewLine);
                //sb.Append("C||||||||||||");
                //sb.Append(Environment.NewLine);
                //sb.Append("W||||||");
                //sb.Append(Environment.NewLine);
                //sb.Append("V|||||||||");
                //sb.Append("C|" + "Tax Period From" + "|" + "Tax Period To" + "|" + _IPaymentView.SelectedPaymentList_ForPrinting[i].Payee + "|" + _PayeeTIN + "|" + _PayeeAddress + "|" + _PayeeZipCode + "|" + " "+ "|" + " " + "|" + " " + "|" + " " + "|" + " " + "|" + " " );
                //sb.Append("W|Tax Code|1st Month of the Quarter Income|2nd Month of the Quarter Income|3rd Month of the Quarter Income|Total|Tax Witheld");
                //sb.Append(Environment.NewLine);
                for (int row = 0; row < _qryPaymentDtl_MBTC.Count; row++)
                {
                    sb.Append(Environment.NewLine);
                    string _Debit = Math.Round(_qryPaymentDtl_MBTC[row].Debit, 2).ToString();
                    string _Credit = Math.Round(_qryPaymentDtl_MBTC[row].Credit, 2).ToString();
                    if (_qryPaymentDtl_MBTC[row].Debit <= 0)
                    {
                        _Debit = "";
                    }
                    if (_qryPaymentDtl_MBTC[row].Credit <= 0)
                    {
                        _Credit = "";
                    }
                    sb.Append("A|" + _qryPaymentDtl_MBTC[row].AccountCode + "|" + _qryPaymentDtl_MBTC[row].AccountDesc + "|" + _Debit + "|" + _Credit);
                }
                _IPaymentView.TextFile_Content = sb;
                _IPaymentView.Upload_LoadingValue = 100;
                _IPaymentView.Upload_LoadingMessage = "PNB Textfile Complete";
            }
        }

        public void CanPrint_CIB_Report()
        {
            foreach (qryPaymentPrintingList item in _IPaymentView.SelectedPaymentList_ForPrinting)
            {
                try
                {
                    _IPaymentView.Upload_LoadingMessage = "Checking CIB Selected Payments";
                    _IPaymentView.CanPrint = _ServiceUnit.PaymentService.CanPrint_CIB_Report(_IPaymentView.PrintingBankCode, item);
                    _IPaymentView.CanPrint = true;
                }
                catch (Exception e)
                {
                    _IPaymentView.CanPrint = false;
                    this.NotifyInterface(e.Message, false);
                    _IPaymentView.Upload_LoadingMessage = "CIB Reports Cancelled!" + 100 + " %";
                    break;
                }
            }
        }

        //public void Create_CIB_PNBInstaPay()
        //{
        //    if (_IPaymentView.PrintingBankCode != "PNB")
        //    {
        //        return;
        //    }

        //    try
        //    {
        //        string FileName = string.Empty;
        //        object MisValue = System.Reflection.Missing.Value;
        //        decimal TotalAmount = 0.00m;
        //        //string _SelectedBatchNo_ForTransmittalRpt = string.Empty;
        //        //_SelectedBatchNo_ForTransmittalRpt = string.Join(",", _IPaymentView.SelectedPaymentList_ForPrinting.Select(r => r.BatchNo)
        //        //    .Distinct().ToList());

        //        string BankCode = string.Empty;
        //        string Path = string.Empty;
        //        TotalAmount = _IPaymentView.SelectedPaymentList_ForPrinting.Sum(t => t.PaymentAmount);

        //        BankCode = _IPaymentView.PrintingBankCode;
        //        Path = _IPaymentView._Transmittal_ReportPath;

        //        string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;

        //        Path = Path + Date;
        //        if (!File.Exists(Path))
        //        {
        //            //File.Delete(BankCode);
        //            Directory.CreateDirectory(Path);
        //        }

        //        Path = Path + @"\" + BankCode;

        //        if (!File.Exists(Path))
        //        {
        //            Directory.CreateDirectory(Path);
        //        }

        //        FileName = Path + @"\" + BankCode + "_" + _IPaymentView._RefCompany.CompanyCode + "_PNB_InstaPay_" + Math.Round(TotalAmount, 2).ToString("N").Replace(".", "").Replace(",", "");

        //        int Count = 0;
        //        string Orig_FileName = FileName;
        //        while (File.Exists(FileName + ".xls"))
        //        {
        //            Count = Count + 1;
        //            FileName = Orig_FileName + " - " + Count;
        //        }
        //        FileName = FileName + ".xls";

        //        File.Copy(_IPaymentView._PNBInstaPay_Template_ReportPath, FileName);

        //        xlApp = new Excel.Application();
        //        //xlApp.DisplayAlerts = false;
        //        xlWorkBook = xlApp.Workbooks.Open(FileName);
        //        //xlWorkBook = xlApp.Workbooks.Open(@"\\rudy_itd\SPAS_excel_template\Transmittal Template.xls",
        //        //false, false, MisValue, MisValue, MisValue, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
        //        xlWorkSheet = xlWorkBook.Worksheets.get_Item("InstaPay XLS FileWriter"); //(Excel.Worksheet)xlApp.ActiveSheet; //xlWorkbook.Sheets[1];
        //        //xlWorkSheet.Unprotect(MisValue);
        //        xlRange = xlWorkSheet.UsedRange;

        //        int _CurrentRow = 2;
        //        for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
        //        {
        //            int row = i + 1;
        //            _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
        //            _IPaymentView.Upload_LoadingMessage = "Creating PNB instaPay " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
        //            //_SelectedPaymentList.Add(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString());

        //            qryPNBInstapay _qryPNBInstapay = new qryPNBInstapay();
        //            _qryPNBInstapay.SourceAccount = _ServiceUnit.PaymentService.GetAccountNoByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);
        //            _qryPNBInstapay.Amount = _ServiceUnit.PaymentService.GetAmountByPaymentNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
        //            _qryPNBInstapay.PayeeAccount = _IPaymentView.SelectedPaymentList_ForPrinting[i].PayeeAccountNumber;
        //            _qryPNBInstapay.BankCode = _ServiceUnit.PaymentService.GetROPBankCodeByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);
        //            _qryPNBInstapay.PayeeName = _ServiceUnit.PaymentService.GetVendorNameByPaymentNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
        //            _qryPNBInstapay.PayeeAddress = _ServiceUnit.PaymentService.GetVendorAddressByInvNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);
        //            _qryPNBInstapay.PayeeEmailAddress = _ServiceUnit.PaymentService.GetVendorEmailByVendorID(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
        //            _qryPNBInstapay.Purpose = _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks;

        //            _CurrentRow = _CurrentRow + i;

        //            xlWorkSheet.Cells[_CurrentRow, 1] = _qryPNBInstapay.SourceAccount;
        //            xlWorkSheet.Cells[_CurrentRow, 2] = Convert.ToDecimal(string.Format("{0:F2}", _qryPNBInstapay.Amount));
        //            //xlWorkSheet.Cells[_CurrentRow, 2].NumberFormat = "#,###,###.00;(#,###,###.00)";
        //            xlWorkSheet.Cells[_CurrentRow, 3] = _qryPNBInstapay.PayeeAccount;
        //            xlWorkSheet.Cells[_CurrentRow, 4] = _qryPNBInstapay.BankCode;
        //            xlWorkSheet.Cells[_CurrentRow, 5] = _qryPNBInstapay.PayeeName;
        //            xlWorkSheet.Cells[_CurrentRow, 6] = _qryPNBInstapay.PayeeAddress;
        //            xlWorkSheet.Cells[_CurrentRow, 7] = _qryPNBInstapay.PayeeEmailAddress;
        //            xlWorkSheet.Cells[_CurrentRow, 8] = _qryPNBInstapay.Purpose;
        //        }

        //        xlWorkBook.Save();
        //        //xlWorkBook.SaveAs(FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
        //        //                    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
        //        //                    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

        //        System.Diagnostics.Process.Start(Path);
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet);
        //        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlRange);
        //        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkBook);
        //        System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);
        //        this.NotifyInterface(ex.Message, false);
        //    }
        //    finally
        //    {
        //        xlWorkBook.Close(false);
        //        xlApp.Quit();
        //        Marshal.FinalReleaseComObject(xlWorkSheet);
        //        Marshal.FinalReleaseComObject(xlWorkBook);
        //        Marshal.FinalReleaseComObject(xlRange);
        //        Marshal.FinalReleaseComObject(xlApp);
        //        GC.Collect();
        //    }
        //}

        public void Create_CIB_ExcelReport()
        {
            try
            {
                string FileName = string.Empty;
                object MisValue = System.Reflection.Missing.Value;
                decimal TotalAmount = 0.00m;
                //string _SelectedBatchNo_ForTransmittalRpt = string.Empty;
                //_SelectedBatchNo_ForTransmittalRpt = string.Join(",", _IPaymentView.SelectedPaymentList_ForPrinting.Select(r => r.BatchNo)
                //    .Distinct().ToList());

                xlApp = new Excel.Application();
                xlApp.DisplayAlerts = false;
                xlWorkBook = xlApp.Workbooks.Add(_IPaymentView._Transmittal_ReportPath_Template);
                //xlWorkBook = xlApp.Workbooks.Open(@"\\rudy_itd\SPAS_excel_template\Transmittal Template.xls",
                //false, false, MisValue, MisValue, MisValue, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //xlWorkbook.Sheets[1];
                xlRange = xlWorkSheet.UsedRange;

                int _CurrentRow = 0;
                for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
                {
                    int row = i + 1;
                    _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
                    _IPaymentView.Upload_LoadingMessage = "Creating CIB Excel " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                    //_SelectedPaymentList.Add(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString());

                    _CurrentRow = 8 + i; //8 is kung saan maguumpisa yung row

                    xlWorkSheet.Cells[_CurrentRow, 1] = _IPaymentView.SelectedPaymentList_ForPrinting[i].PayeeAccountNumber;
                    xlWorkSheet.Cells[_CurrentRow, 2] = Convert.ToDecimal(string.Format("{0:F2}", _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount));
                    xlWorkSheet.Cells[_CurrentRow, 2].NumberFormat = "#,###,###.00;(#,###,###.00)";
                    xlWorkSheet.Cells[_CurrentRow, 3] = _IPaymentView.SelectedPaymentList_ForPrinting[i].CheckName;
                    xlWorkSheet.Cells[_CurrentRow, 4] = "OK";
                    xlWorkSheet.Cells[_CurrentRow, 5] = _IPaymentView.SelectedPaymentList_ForPrinting[i].BatchNo;
                    xlWorkSheet.Cells[_CurrentRow, 6] = "'" + _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber;
                    xlWorkSheet.Cells[_CurrentRow, 7] = _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks;
                }
                xlWorkSheet.Cells[1, 1] = _IPaymentView._RefCompany.CompanyName;
                xlWorkSheet.Cells[2, 1] = _IPaymentView.Printing_selected_TOP_CompanyBankAccount;
                xlWorkSheet.Cells[3, 1] = DateTime.Today.Month + "/" + DateTime.Today.Day + "/" + DateTime.Today.Year;

                TotalAmount = _IPaymentView.SelectedPaymentList_ForPrinting.Sum(t => t.PaymentAmount);
                xlWorkSheet.Cells[_CurrentRow + 4, 1] = "TOTAL";
                xlWorkSheet.Cells[_CurrentRow + 4, 2] = TotalAmount.ToString("N2");
                xlWorkSheet.Cells[_CurrentRow + 4, 2].NumberFormat = "#,###,###.00;(#,###,###.00)";
                xlWorkSheet.Cells[_CurrentRow + 5, 1] = _IPaymentView._TblEmployee.FirstName + " "
                                       + _IPaymentView._TblEmployee.MiddleName.Substring(0, 1) + ". "
                                       + _IPaymentView._TblEmployee.LastName;
                xlWorkSheet.Cells[_CurrentRow + 6, 1] = "Prepared by";
                xlWorkSheet.Cells[_CurrentRow + 5, 3] = "Jocelyn Allauigan   MCSC";
                xlWorkSheet.Cells[_CurrentRow + 6, 3] = " Verified by                Recommended by";
                xlWorkSheet.Cells[_CurrentRow + 5, 5] = "YBV   FBV   ORB";
                xlWorkSheet.Cells[_CurrentRow + 6, 5] = "Approved by";

                string BankCode = string.Empty;
                string Path = string.Empty;
                TotalAmount = _IPaymentView.SelectedPaymentList_ForPrinting.Sum(t => t.PaymentAmount);

                BankCode = _IPaymentView.PrintingBankCode;
                Path = _IPaymentView._Transmittal_ReportPath;

                string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;

                Path = Path + Date;
                if (!File.Exists(Path))
                {
                    //File.Delete(BankCode);
                    Directory.CreateDirectory(Path);
                }

                Path = Path + @"\" + BankCode;

                if (!File.Exists(Path))
                {
                    Directory.CreateDirectory(Path);
                }

                FileName = Path + @"\" + BankCode + "_" + _IPaymentView._RefCompany.CompanyCode + "_CIB_" + Math.Round(TotalAmount, 2).ToString("N").Replace(".", "").Replace(",", "");

                int Count = 0;
                string Orig_FileName = FileName;
                while (File.Exists(FileName + ".xls"))
                {
                    Count = Count + 1;
                    FileName = Orig_FileName + " - " + Count;
                }

                FileName = FileName + ".xls";
                xlWorkBook.SaveAs(FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                                    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
                                    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                System.Diagnostics.Process.Start(Path);
            }
            catch (Exception ex)
            {
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlRange);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkBook);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);
                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                xlWorkBook.Close(false);
                xlApp.Quit();
                Marshal.FinalReleaseComObject(xlWorkSheet);
                Marshal.FinalReleaseComObject(xlWorkBook);
                Marshal.FinalReleaseComObject(xlRange);
                Marshal.FinalReleaseComObject(xlApp);
                GC.Collect();
            }
        }

        public void Create_CIB_BDO_TextFile()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
            {
                int row = i + 1;
                _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
                _IPaymentView.Upload_LoadingMessage = "Creating CIB BDO TextFile " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                if (_IPaymentView._RefCompany.CompanyCode.Equals("FCMCI"))
                {
                    sb.Append(_IPaymentView.SelectedPaymentList_ForPrinting[i].PayeeAccountNumber.PadLeft(12,'0') + "\t" + Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2));
                }
                else
                {
                    sb.Append(_IPaymentView.SelectedPaymentList_ForPrinting[i].PayeeAccountNumber + "      " + Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2));
                }

                sb.Append(Environment.NewLine);
            }
            _IPaymentView.TextFile_Content = sb;
            _IPaymentView.Upload_LoadingValue = 100;
            _IPaymentView.Upload_LoadingMessage = "BDO CIB Textfile Complete";
        }

        public void Create_CIB_UBP_TextFile()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("H|" + _IPaymentView._RefCompany.CompanyName.Replace(@" ", "").Replace(@".", "").Substring(0, 10) + "-ECRE|"
                           + DateTime.Now.Date.ToString("MMddyyyy") + "|1");
            sb.Append(Environment.NewLine);
            for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
            {
                int row = i + 1;
                _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
                _IPaymentView.Upload_LoadingMessage = "Creating CIB UBP TextFile " + _IPaymentView.Upload_LoadingValue.ToString() + " %";

                string _PaymentAmount = Math.Round(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentAmount, 2).ToString();
                _PaymentAmount = _PaymentAmount.Replace(@".", "").PadLeft(12, '0');
                sb.Append("D|" + _IPaymentView.SelectedPaymentList_ForPrinting[i].PayeeAccountNumber
                        + "|" + row
                        + "|" + _PaymentAmount + "|PAYROLL CREDITS for " + DateTime.Now.Date.ToString("MM-dd-yyyy"));
                sb.Append(Environment.NewLine);
            }
            _IPaymentView.TextFile_Content = sb;
            _IPaymentView.Upload_LoadingValue = 100;
            _IPaymentView.Upload_LoadingMessage = "UBP CIB Textfile Complete";
        }

        public void CanCreate_Transmittal()
        {
            for (int i = 0; i < _IPaymentView.SelectedInvoiceInGrid.Count; i++)
            {
                int row = i + 1;
                //_IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count);
                _IPaymentView.Upload_LoadingMessage = "Checking Invoice " + ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count) + " %";
                try
                {
                    _IPaymentView.CanCreate = _ServiceUnit.PaymentService.CanCreate_Transmittal(_IPaymentView.SelectedInvoiceInGrid[i]);
                }
                catch (Exception e)
                {
                    _IPaymentView.Upload_LoadingValue = 100;
                    _IPaymentView.Upload_LoadingMessage = "Checking Invoice Done";
                    _IPaymentView.CanCreate = false;
                    this.NotifyInterface(e.Message, false);
                    break;
                }
            }
        }

        public void CanCreate_Payment_CV()
        {
            for (int i = 0; i < _IPaymentView.SelectedInvoiceInGrid.Count; i++)
            {
                int row = i + 1;
                _IPaymentView.Upload_LoadingValue = 0;
                _IPaymentView.Upload_LoadingMessage = "Checking Invoice " + ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count) + " %";
                try
                {
                    _IPaymentView.CanCreate = _ServiceUnit.PaymentService.CanCreate_Payment_CV(_IPaymentView.SelectedInvoiceInGrid[i], _IPaymentView.SelectedInvoiceInGrid.Count);
                }
                catch (Exception e)
                {
                    _IPaymentView.Upload_LoadingValue = 100;
                    _IPaymentView.Upload_LoadingMessage = "Checking Invoice Done";
                    _IPaymentView.CanCreate = false;
                    this.NotifyInterface(e.Message, false);
                    break;
                }
            }
        }

        public void CanCreate_Payment_CWS()
        {
            for (int i = 0; i < _IPaymentView.SelectedInvoiceInGrid.Count; i++)
            {
                int row = i + 1;
                _IPaymentView.Upload_LoadingValue = 0;
                _IPaymentView.Upload_LoadingMessage = "Checking Invoice " + ((row * 100) / _IPaymentView.SelectedInvoiceInGrid.Count) + " %";
                try
                {
                    _IPaymentView.CanCreate = _ServiceUnit.PaymentService.CanCreate_Payment_CWS(_IPaymentView.SelectedInvoiceInGrid[i], _IPaymentView.SelectedInvoiceInGrid.Count);
                }
                catch (Exception e)
                {
                    _IPaymentView.Upload_LoadingValue = 100;
                    _IPaymentView.Upload_LoadingMessage = "Checking Invoice Done";
                    _IPaymentView.CanCreate = false;
                    this.NotifyInterface("Checking Invoice Error: " + _IPaymentView.SelectedInvoiceInGrid[i] + " - " + e.Message, false);
                    break;
                }
            }
        }

        public void Can_SendEmail()
        {
            for (int i = 0; i < _IPaymentView.SelectedPaymentList.Count; i++)
            {
                int row = i + 1;
                _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList.Count);
                _IPaymentView.Upload_LoadingMessage = "Checking Payment " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                try
                {
                    _IPaymentView.CanSend_Email = _ServiceUnit.PaymentService.CanSendEmail(_IPaymentView.SelectedPaymentList[i]);
                }
                catch (Exception e)
                {
                    _IPaymentView.Upload_LoadingValue = 100;
                    _IPaymentView.Upload_LoadingMessage = "Sending Email Encountered an Error";
                    _IPaymentView.CanSend_Email = false;
                    this.NotifyInterface(e.Message, false);
                    break;
                }
            }
        }

        //public void Send_CreditAdvice_Email()
        //{
        //    for (int i = 0; i < _IPaymentView.SelectedPaymentList.Count; i++)
        //    {
        //        int row = i + 1;
        //        _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList.Count);
        //        _IPaymentView.Upload_LoadingMessage = "Sending Email " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
        //        try
        //        {
        //            _ServiceUnit.PaymentService.Send_CreditAdvice_Email(_IPaymentView.SelectedPaymentList[i]);
        //        }
        //        catch (Exception e)
        //        {
        //            _IPaymentView.Upload_LoadingValue = 100;
        //            _IPaymentView.Upload_LoadingMessage = "Sending Email Error";
        //            _IPaymentView.CanSend_Email = false;
        //            this.NotifyInterface(e.Message, false);
        //            break;
        //        }
        //    }
        //}

        public void GetBatchList_ForPrinting()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            _IPaymentView.BatchNo_List = _ServiceUnit.PaymentService.GetBatchList_ForPrinting(_IPaymentView.qryPaymentPrinting);
            //_IPaymentView.LookUp_LoadingValue = 100;
            _IPaymentView.LookUp_LoadingMessage = "Fetching Finish";
        }

        public void GetDailySummaryICR()
        {
            _IPaymentView.Upload_LoadingMessage = "Fetching Data";
            _IPaymentView.qryICR_DailySummary = _ServiceUnit.PaymentService.GetDailySummaryICR(_IPaymentView.qryICR_DailySummaryCriteria);
        }

        public void CanPrint_Summary()
        {
            try
            {
                _IPaymentView.Upload_LoadingMessage = "Checking Data";
                _IPaymentView.CanPrint = _ServiceUnit.PaymentService.CanPrint_Summary(_IPaymentView.qryICR_DailySummary);
            }
            catch (Exception e)
            {
                _IPaymentView.Upload_LoadingValue = 100;
                _IPaymentView.Upload_LoadingMessage = "Fetching Finish";
                _IPaymentView.CanPrint = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CreateDailySummaryICR_ExcelFile()
        {
            try
            {
                _IPaymentView.Upload_LoadingValue = 0;
                _IPaymentView.Upload_LoadingMessage = "Generating Excel ...";

                XLWorkbook wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("APV List");

                ws.Cell("A1").Value = " ";
                ws.Cell("B1").Value = "Remarks";
                ws.Cell("C1").Value = "Payment Date";
                ws.Cell("D1").Value = "Payee Name";
                ws.Cell("E1").Value = "Payment No";
                ws.Cell("F1").Value = "Check No/Batch No.";
                ws.Cell("G1").Value = "Check Amount";
                ws.Cell("H1").Value = "APV No.";
                ws.Cell("I1").Value = "Department Account Code";
                ws.Cell("J1").Value = "Form of Payment";
                ws.Cell("K1").Value = "Status";
                ws.Cell("L1").Value = "Additional CV Name";
                ws.Cell("M1").Value = "Bank Account";
                ws.Cell("N1").Value = "Total Amount Per Batch";

                var wsRange = ws.Range(2, 7, _IPaymentView.qryICR_DailySummary.Count, 7);
                wsRange.Style.NumberFormat.Format = "#,###,###.00";

                var wsRange2 = ws.Range(2, 14, _IPaymentView.qryICR_DailySummary.Count, 14);
                wsRange2.Style.NumberFormat.Format = "#,###,###.00";

                _IPaymentView.Upload_LoadingMessage = "Inserting Data 50%";

                //DataView _dtview = new System.Data.DataView(_view.DtAccomplishment);
                //DataTable _dtExport = _dtview.ToTable("Selected", false, "InChargeName", "Division", "Department", "BranchCode", "ConcernDesc", "DateReported", "DateAccomplished", "Status", "Solution", "RequestThru", "CategoryDesc", "Duration", "Problem");

                //ws.Cell(2, 1).InsertData(_dtExport);
                ws.Cell(2, 1).InsertData(Utility.ToDataTable(_IPaymentView.qryICR_DailySummary));

                ws.Columns().AdjustToContents();

                _IPaymentView.Upload_LoadingMessage = "Exporting to Excel 80%";

                wb.SaveAs(_IPaymentView.ExcelFile);

                this.NotifyInterface("Export to excel success!", true);
                System.Diagnostics.Process.Start(_IPaymentView.ExcelFile);

                _IPaymentView.Upload_LoadingMessage = "Loading Invoice For Printing 100%";

            }
            catch (Exception ex)
            {
                _IPaymentView.Upload_LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            //string FileName = string.Empty;
            //string ErrorMessage = string.Empty;
            //try
            //{

            //    object MisValue = System.Reflection.Missing.Value;
            //    //string _SelectedBatchNo_ForTransmittalRpt = string.Empty;
            //    //_SelectedBatchNo_ForTransmittalRpt = string.Join(",", _IPaymentView.SelectedPaymentList_ForPrinting.Select(r => r.BatchNo)
            //    //    .Distinct().ToList());

            //    xlApp = new Excel.Application();
            //    xlApp.DisplayAlerts = false;
            //    xlWorkBook = xlApp.Workbooks.Add(_IPaymentView.DailyICRSummary_Template_Report_Path);
            //    //xlWorkBook = xlApp.Workbooks.Open(@"\\rudy_itd\SPAS_excel_template\Transmittal Template.xls",
            //    //false, false, MisValue, MisValue, MisValue, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
            //    xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //xlWorkbook.Sheets[1];
            //    xlRange = xlWorkSheet.UsedRange;

            //    for (int i = 0; i < _IPaymentView.qryICR_DailySummary.Count; i++)
            //    {
            //        int row = i + 1;
            //        int _CurrentRow = 2 + i;
            //        _IPaymentView.Upload_LoadingValue = 0;
            //        _IPaymentView.Upload_LoadingMessage = "Creating Daily ICR Summary " + ((row * 100) / _IPaymentView.qryICR_DailySummary.Count) + " %";
            //        //_SelectedPaymentList.Add(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString());

            //        if (_IPaymentView.qryICR_DailySummary[i].Status.ToUpper().Equals("VOID"))
            //        {
            //            if (_ServiceUnit.PaymentService.CheckVoidedEntryByPaymentNo(_IPaymentView.qryICR_DailySummary[i].PaymentNumber) <= 0)
            //            {
            //                _IPaymentView.qryICR_DailySummary[i].Status = "DELETED";
            //            }
            //            else
            //            {
            //                _IPaymentView.qryICR_DailySummary[i].Status = "VOIDED";
            //            }
            //        }

            //        xlWorkSheet.Cells[_CurrentRow, 1] = row;
            //        xlWorkSheet.Cells[_CurrentRow, 2] = _IPaymentView.qryICR_DailySummary[i].Remarks;
            //        xlWorkSheet.Cells[_CurrentRow, 3] = _IPaymentView.qryICR_DailySummary[i].PaymentDate.ToString("MM/dd/yyyy");
            //        xlWorkSheet.Cells[_CurrentRow, 4] = _IPaymentView.qryICR_DailySummary[i].PayeeName;
            //        xlWorkSheet.Cells[_CurrentRow, 5] = _IPaymentView.qryICR_DailySummary[i].PaymentNumber;
            //        xlWorkSheet.Cells[_CurrentRow, 6] = _IPaymentView.qryICR_DailySummary[i].CheckNo;
            //        xlWorkSheet.Cells[_CurrentRow, 7] = Math.Round(_IPaymentView.qryICR_DailySummary[i].PaymentAmount, 2).ToString("N");
            //        xlWorkSheet.Cells[_CurrentRow, 8] = _IPaymentView.qryICR_DailySummary[i].AccountDeptCode;//_ServiceUnit.PaymentMaintenanceService.GetAPAcctDeptByPaymentNo(_IPaymentView.qryICR_DailySummary[i].APVNo);
            //        xlWorkSheet.Cells[_CurrentRow, 9] = _IPaymentView.qryICR_DailySummary[i].APVNo;
            //        xlWorkSheet.Cells[_CurrentRow, 10] = _IPaymentView.qryICR_DailySummary[i].FormOfPayment;
            //        xlWorkSheet.Cells[_CurrentRow, 11] = _IPaymentView.qryICR_DailySummary[i].Status;
            //        xlWorkSheet.Cells[_CurrentRow, 12] = _IPaymentView.qryICR_DailySummary[i].CheckName;
            //        xlWorkSheet.Cells[_CurrentRow, 13] = _IPaymentView.qryICR_DailySummary[i].BankAccount; 
            //    }

            //    string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;
            //    if (!File.Exists(_IPaymentView.DailyICRSummary_SavePath + @"\" + Date))
            //    {
            //        Directory.CreateDirectory(_IPaymentView.DailyICRSummary_SavePath + @"\" + Date);
            //    }

            //    FileName = _IPaymentView.DailyICRSummary_SavePath + @"\" + Date + @"\" + "Daily ICR Summary - " + DateTime.Now.ToString("MMMM, dd yyyy");
            //    int Count = 0;
            //    string Orig_FileName = FileName;
            //    while (File.Exists(FileName + ".xls"))
            //    {
            //        Count = Count + 1;
            //        FileName = Orig_FileName + " - " + Count;
            //    }

            //    FileName = FileName + ".xls";

            //    xlWorkBook.SaveAs(FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
            //                        Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
            //                        Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
            //}
            //catch (Exception ex)
            //{
            //    ErrorMessage = ex.ToString();
            //    System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet);
            //    System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlRange);
            //    System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkBook);
            //    System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);
            //    this.NotifyInterface(ex.Message, false);
            //}
            //finally
            //{
            //    xlWorkBook.Close(false);
            //    xlApp.Quit();
            //    Marshal.FinalReleaseComObject(xlWorkSheet);
            //    Marshal.FinalReleaseComObject(xlWorkBook);
            //    Marshal.FinalReleaseComObject(xlRange);
            //    Marshal.FinalReleaseComObject(xlApp);
            //    GC.Collect();
            //}
            //if (string.IsNullOrEmpty(ErrorMessage))
            //{
            //    System.Diagnostics.Process.Start(FileName);
            //}
        }

        public void GetPaymentList_PaymentCancellation()
        {
            _IPaymentView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentView.LookUp_LoadingValue = 0;
            _IPaymentView.qryPaymentCancellation = _ServiceUnit.PaymentService.GetPaymentList_PaymentCancellation(_IPaymentView.qryPaymentCancelationCriteria);
            //_IPaymentView.LookUp_LoadingValue = 100;
            _IPaymentView.LookUp_LoadingMessage = "Fetching Finish";
        }

        public void CanVoid()
        {
            for (int i = 0; i < _IPaymentView.SelectedPaymentList.Count; i++)
            {
                int row = i + 1;
                _IPaymentView.Upload_LoadingMessage = "Checking Payment " + ((row * 100) / _IPaymentView.SelectedPaymentList.Count) + " %";
                try
                { 
                    _IPaymentView.CanVoid = _ServiceUnit.PaymentService.CanVoidPayment(_IPaymentView.SelectedPaymentList[i], _IPaymentView.EmpCode, _IPaymentView._RefCompany.CompanyCode, _IPaymentView.RemarksCancellation);
                }
                catch (Exception e)
                {
                    _IPaymentView.Upload_LoadingValue = 100;
                    _IPaymentView.Upload_LoadingMessage = "Voiding Encountered an Error";
                    _IPaymentView.CanVoid = false;
                    this.NotifyInterface(e.Message, false);
                    break;
                }
                _IPaymentView.Upload_LoadingMessage = "Checking Finish";
            }
        }

        public void VoidPayment()
        {
            for (int i = 0; i < _IPaymentView.SelectedPaymentList.Count; i++)
            {
                int row = i + 1;
                _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList.Count);
                _IPaymentView.Upload_LoadingMessage = "Voiding Payment " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                try
                {
                    _ServiceUnit.PaymentService.VoidPayment(_IPaymentView.SelectedPaymentList[i], _IPaymentView.EmpCode, _IPaymentView.RemarksCancellation);
                }
                catch (Exception e)
                {
                    _IPaymentView.Upload_LoadingValue = 100;
                    _IPaymentView.Upload_LoadingMessage = "Voiding Encountered an Error";
                    _IPaymentView.CanVoid = false;
                    this.NotifyInterface(e.Message, false);
                    break;
                }
                _IPaymentView.Upload_LoadingMessage = "Voiding Finish";
            }
        }


        public void CreatePrintedPayment()
        {
            for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
            {
                int row = i + 1;
                //string _PaymentNumber = string.Empty;
                //_PaymentNumber = _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber;
                //Temporarily change the paymentnumber to 10 chars and replace PV to 00
                //_PaymentNumber = ChangeCVNoCountCharToTen(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
                //End
                _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
                _IPaymentView.Upload_LoadingMessage = "Creating Printed Payment " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                _ServiceUnit.PaymentService.CreatePrintedPayment(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber, _IPaymentView.EmpCode);
            }
        }

        public void CreateExcelPesoNet()
        {
            if (_IPaymentView.PrintingBankCode != "PNB")
            {
                return;
            }

            try
            {
                string FileName = string.Empty;
                object MisValue = System.Reflection.Missing.Value;
                decimal TotalAmount = 0.00m;
                //string _SelectedBatchNo_ForTransmittalRpt = string.Empty;
                //_SelectedBatchNo_ForTransmittalRpt = string.Join(",", _IPaymentView.SelectedPaymentList_ForPrinting.Select(r => r.BatchNo)
                //    .Distinct().ToList());

                string BankCode = string.Empty;
                string Path = string.Empty;
                TotalAmount = _IPaymentView.SelectedPaymentList_ForPrinting.Sum(t => t.PaymentAmount);

                BankCode = _IPaymentView.PrintingBankCode;
                Path = _IPaymentView._Transmittal_ReportPath;

                string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;

                Path = Path + Date;
                if (!File.Exists(Path))
                {
                    //File.Delete(BankCode);
                    Directory.CreateDirectory(Path);
                }

                Path = Path + @"\" + BankCode;

                if (!File.Exists(Path))
                {
                    Directory.CreateDirectory(Path);
                }

                FileName = Path + @"\" + BankCode + "_" + _IPaymentView._RefCompany.CompanyCode + "_PNB_PesoNet_" + Math.Round(TotalAmount, 2).ToString("N").Replace(".", "").Replace(",", "") + "_" + DateTime.Now.ToString("MMddyy_mmss");

                int Count = 0;
                string Orig_FileName = FileName;
                while (File.Exists(FileName + ".xls"))
                {
                    Count = Count + 1;
                    FileName = Orig_FileName + " - " + Count;
                }
                FileName = FileName + ".xls";

                xlApp = new Excel.Application();
                //xlApp.DisplayAlerts = false;
                xlWorkBook = xlApp.Workbooks.Add(MisValue);
                //xlWorkBook = xlApp.Workbooks.Open(@"\\rudy_itd\SPAS_excel_template\Transmittal Template.xls",
                //false, false, MisValue, MisValue, MisValue, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1); //(Excel.Worksheet)xlApp.ActiveSheet; //xlWorkbook.Sheets[1];
                //xlWorkSheet.Unprotect(MisValue);
                xlRange = xlWorkSheet.UsedRange;


                xlWorkSheet.Cells[1, 1] = "REMITTANCE TYPE";
                xlWorkSheet.Cells[1, 2] = "AMOUNT";
                xlWorkSheet.Cells[1, 3] = "SOURCE ACCOUNT";
                xlWorkSheet.Cells[1, 4] = "BENEFICIARY NAME";
                xlWorkSheet.Cells[1, 5] = "BENEFICIARY BANK CODE";
                xlWorkSheet.Cells[1, 6] = "BENEFICIARY ADDRESS";
                xlWorkSheet.Cells[1, 7] = "BENEFICIARY ACCOUNT NUMBER";
                xlWorkSheet.Cells[1, 8] = "BENEFICIARY BANK ADDRESS";
                xlWorkSheet.Cells[1, 9] = "BENEFICIARY INFORMATION";
                xlWorkSheet.Cells[1, 10] = "BANK TO BANK INFORMATION";

                int _CurrentRow = 1;

                for (int i = 0; i < _IPaymentView.SelectedPaymentList_ForPrinting.Count; i++)
                {
                    int row = i + 1;

                    _IPaymentView.Upload_LoadingValue = ((row * 100) / _IPaymentView.SelectedPaymentList_ForPrinting.Count);
                    _IPaymentView.Upload_LoadingMessage = "Creating PNB Pesonet " + _IPaymentView.Upload_LoadingValue.ToString() + " %";
                    //_SelectedPaymentList.Add(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString());

                    string _ChannelCode = string.Empty;
                    string _BenefeciaryAddress = string.Empty;
                    _ChannelCode = _ServiceUnit.PaymentService.GetROPChannelCodeByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);

                    if (string.IsNullOrEmpty(_ChannelCode))
                    {
                        continue;
                    }
                    _BenefeciaryAddress = _ServiceUnit.PaymentService.GetDeptCodeByReferenceNo(_ServiceUnit.PaymentService.GetReferenceNoByInvNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo));

                    qryPNBPesonet _qryPNBPesonet = new qryPNBPesonet();
                    _qryPNBPesonet.RemittanceType = 2;
                    _qryPNBPesonet.Amount = _ServiceUnit.PaymentService.GetAmountByPaymentNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);

                    if (_ChannelCode.Length <= 2)
                    {
                        _ChannelCode = _ChannelCode.PadLeft(3, '0');
                    }
                    _qryPNBPesonet.SourceAccount = _ServiceUnit.PaymentService.GetAccountNoByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);
                    _qryPNBPesonet.BeneficiaryName = _ServiceUnit.PaymentService.GetCheckNameByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);
                    _qryPNBPesonet.BeneficiaryBankCode = _ChannelCode;
                    _qryPNBPesonet.BeneficiaryAddress = _BenefeciaryAddress;
                    _qryPNBPesonet.BeneficiaryAccount = _IPaymentView.SelectedPaymentList_ForPrinting[i].PayeeAccountNumber;
                    _qryPNBPesonet.BeneficiaryBankAddress = _BenefeciaryAddress;
                    _qryPNBPesonet.BeneficiaryInformation = "'" + _IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber;
                    _qryPNBPesonet.BankInformation = _ServiceUnit.PaymentService.GetBankDescByBankCode(_ServiceUnit.PaymentService.GetROPChannelCodeByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo));

                    //qryPNBInstapay _qryPNBInstapay = new qryPNBInstapay();
                    //_qryPNBInstapay.SourceAccount = _ServiceUnit.PaymentService.GetAccountNoByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);
                    //_qryPNBInstapay.Amount = _ServiceUnit.PaymentService.GetAmountByPaymentNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
                    //_qryPNBInstapay.PayeeAccount = _IPaymentView.SelectedPaymentList_ForPrinting[i].PayeeAccountNumber;
                    //_qryPNBInstapay.BankCode = _ServiceUnit.PaymentService.GetROPBankCodeByInvoiceNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);
                    //_qryPNBInstapay.PayeeName = _ServiceUnit.PaymentService.GetVendorNameByPaymentNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
                    //_qryPNBInstapay.PayeeAddress = _ServiceUnit.PaymentService.GetVendorAddressByInvNo(_IPaymentView.SelectedPaymentList_ForPrinting[i].InvoiceNo);
                    //_qryPNBInstapay.PayeeEmailAddress = _ServiceUnit.PaymentService.GetVendorEmailByVendorID(_IPaymentView.SelectedPaymentList_ForPrinting[i].PaymentNumber);
                    //_qryPNBInstapay.Purpose = _IPaymentView.SelectedPaymentList_ForPrinting[i].Remarks;

                    _CurrentRow = _CurrentRow + 1;

                    xlWorkSheet.Cells[_CurrentRow, 1] = _qryPNBPesonet.RemittanceType;
                    //xlWorkSheet.Cells[_CurrentRow, 2].NumberFormat = "#,###,###.00;(#,###,###.00)";
                    xlWorkSheet.Cells[_CurrentRow, 2] = _qryPNBPesonet.Amount;
                    xlWorkSheet.Cells[_CurrentRow, 3].NumberFormat = "@";
                    xlWorkSheet.Cells[_CurrentRow, 3] = _qryPNBPesonet.SourceAccount;
                    xlWorkSheet.Cells[_CurrentRow, 4].NumberFormat = "@";
                    xlWorkSheet.Cells[_CurrentRow, 4] = _qryPNBPesonet.BeneficiaryName;
                    xlWorkSheet.Cells[_CurrentRow, 5].NumberFormat = "@";
                    xlWorkSheet.Cells[_CurrentRow, 5] = _qryPNBPesonet.BeneficiaryBankCode;
                    xlWorkSheet.Cells[_CurrentRow, 6] = _qryPNBPesonet.BeneficiaryAddress;
                    xlWorkSheet.Cells[_CurrentRow, 7].NumberFormat = "@";
                    xlWorkSheet.Cells[_CurrentRow, 7] = _qryPNBPesonet.BeneficiaryAccount;
                    xlWorkSheet.Cells[_CurrentRow, 8] = _qryPNBPesonet.BeneficiaryBankAddress;
                    xlWorkSheet.Cells[_CurrentRow, 9] = _qryPNBPesonet.BeneficiaryInformation;
                    xlWorkSheet.Cells[_CurrentRow, 10] = _qryPNBPesonet.BankInformation;
                }

                xlWorkSheet.Columns.AutoFit();

                xlWorkBook.SaveAs(FileName, Excel.XlFileFormat.xlWorkbookNormal, MisValue, MisValue, MisValue, MisValue, Excel.XlSaveAsAccessMode.xlExclusive, MisValue, MisValue, MisValue, MisValue, MisValue);
                xlWorkBook.Close(true, MisValue, MisValue);
                xlApp.Quit();
                //xlWorkBook.Save();
                //xlWorkBook.SaveAs(FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                //                    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
                //                    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                //File.Copy(_IPaymentView._PNBInstaPay_Template_ReportPath, FileName,true);
                System.Diagnostics.Process.Start(Path);
            }
            catch (Exception ex)
            {
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlRange);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkBook);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);
                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                Marshal.FinalReleaseComObject(xlWorkSheet);
                Marshal.FinalReleaseComObject(xlWorkBook);
                Marshal.FinalReleaseComObject(xlRange);
                Marshal.FinalReleaseComObject(xlApp);
                GC.Collect();
            }
        }

    }
}
