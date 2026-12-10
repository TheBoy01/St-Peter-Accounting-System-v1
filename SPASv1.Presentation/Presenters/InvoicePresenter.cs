using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.IO;
using ClosedXML.Excel;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Presenters
{
    public class InvoicePresenter
    {
        IInvoiceView _IInvoiceView;
        IfrmPopPrepayment _IfrmPopPrepaymentView;
        private ServiceUnit _ServiceUnit;

        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;
        private Excel.Range xlRange;

        public InvoicePresenter(IInvoiceView IInvoiceView)
        {
            this._IInvoiceView = IInvoiceView;
            _ServiceUnit = new ServiceUnit();
            Change += IInvoiceView.GetMessage;
        }

        public InvoicePresenter(IfrmPopPrepayment IfrmPopPrepaymentView)
        {
            this._IfrmPopPrepaymentView = IfrmPopPrepaymentView;
            _ServiceUnit = new ServiceUnit();
            Change += IfrmPopPrepaymentView.GetMessage;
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

        public void readInvoiceTypes()
        {
            _IInvoiceView.RefInvoiceType = _ServiceUnit.InvoiceService.readInvoiceType();
        }

        public void readClassIDs()
        {
            _IInvoiceView.RefPaymentRequestType = _ServiceUnit.InvoiceService.readClassID();
            _IInvoiceView.RefModulePayType = _ServiceUnit.InvoiceService.readPayTypeModule();
        }

        public void readCompanyPaymentsBankAccounts()
        {
            _IInvoiceView.qryPaymentTypeBankAccounts = _ServiceUnit.InvoiceService.readCompanyPaymentsBankAccounts();
        }

        public void GetPaymentInfoByRefNo()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            try
            {
                switch (_IInvoiceView.SelectedClassID.ToUpper())
                {
                    case "PAYROLL":
                        _IInvoiceView.CanReadPayroll = _ServiceUnit.InvoiceService.CanReadPayroll(_IInvoiceView.SearchString);
                        if (_IInvoiceView.CanReadPayroll)
                        {
                            _IInvoiceView.qryPayrollInfo = _ServiceUnit.InvoiceService.GetPayrollList(_IInvoiceView.SearchString);

                        }
                        //if (_IInvoiceView.qryPayrollInfo == null)
                        //{

                        //}
                        break;
                    default:
                        _IInvoiceView.qryRequestListByRefNo = _ServiceUnit.InvoiceService.readRef(_IInvoiceView.qryGetRequestInfoCriteria);
                        break;
                }
            }
            catch (Exception e)
            {
                _IInvoiceView.CanReadPayroll = false;
                this.NotifyInterface(e.Message, false);
            }

            _IInvoiceView.LookUp_LoadingValue = 100;
            _IInvoiceView.LookUp_LoadingMessage = "Search Complete";
        }

        public void GetInvoiceInfoByCreated_InvoiceNo()
        {
            _IInvoiceView.qryGetInvoiceInfoByRef = _ServiceUnit.InvoiceService.GetInvoiceInfoByCreated_InvoiceNo(_IInvoiceView.Created_InvoiceNo);
            //GetVendorName();
        }

        public void GetInvoiceInfoByRefNo()
        {
            _IInvoiceView.qryGetInvoiceInfoByRef = _ServiceUnit.InvoiceService.GetInvoiceInfoByRefNo(_IInvoiceView.PaymentRequestNo);
            //GetVendorName();
        }

        public void GetVendorList()
        {
            _IInvoiceView.LookUpVendor = _ServiceUnit.InvoiceService.LookUpVendor();
        }

        public void readUserDepts()
        {
            _IInvoiceView.ExcelDeptCode = _ServiceUnit.InvoiceService.GetDeptCodeByEmpCode(_IInvoiceView.EmpCode);
        }

        public void GetInvoiceVendorBankList()
        {
            _IInvoiceView.qryInvoiceVendorBankList = _ServiceUnit.InvoiceService.GetInvoiceVendorBankList(_IInvoiceView.VendorID);
        }

        public void GetInvoiceDtlByRefNo()
        {
            _IInvoiceView.TblInvoiceDtl = _ServiceUnit.InvoiceService.GetInvoiceDtlByClassID(_IInvoiceView.ClassID,
                                                                                                 _IInvoiceView.qryInvoiceCOADtl,
                                                                                                 _IInvoiceView.PaymentRequestNo,
                                                                                                 _IInvoiceView.VendorATC,
                                                                                                 _IInvoiceView.VendorID,
                                                                                                 _IInvoiceView.RefCompany.CompanyCode);
        }

        public void GetAccountCodes_ManualEncoding_ByDeptCode()
        {
            _IInvoiceView.qryInvoiceCOADtl = _ServiceUnit.InvoiceService.GetAccountCodes_ManualEncoding_ByDeptCode(_IInvoiceView.InvoiceType, _IInvoiceView.PaymentRequestNo, _IInvoiceView._InvoiceNo);
        }

        public void GetAccountCodes_SingleLoader_ByDeptCode()
        {
            _IInvoiceView.qryInvoiceCOADtl = _ServiceUnit.InvoiceService.GetAccountCodes_SingleLoader_ByDeptCode(_IInvoiceView.ExcelDeptCode);
        }

        public void GetWithholdingTax()
        {
            _IInvoiceView.qryWithHoldingTax = _ServiceUnit.InvoiceService.GetWithHoldingTax(_IInvoiceView.VendorID,
                                                                                            _IInvoiceView.ClassID,
                                                                                            _IInvoiceView.PaymentRequestNo,
                                                                                            _IInvoiceView.VendorATC
                                                                                            );
        }

        public void GetPayablesAccounts()
        {
            _IInvoiceView.qryPayablesAccounts = _ServiceUnit.InvoiceService.GetpayablesAccounts();
        }

        public void readAccountsCodes()
        {
            _IInvoiceView.TblChartOfAccounts = _ServiceUnit.InvoiceService.GetCOA();
        }

        public void readRefCOADepartments()
        {
            _IInvoiceView.qryGetInvoiceRefCOA = _ServiceUnit.InvoiceService.readRefCOADepartments();
        }

        public void CanInsertToGrid()
        {
            try
            {
                _IInvoiceView.CanInsertToGrid = _ServiceUnit.InvoiceService.CanInsertToGridInvoice(_IInvoiceView.qryGridInvoiceDetails);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanInsertToGrid = false;
            }
        }

        public void CanCreate()
        {
            try
            {
                _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreate(_IInvoiceView.TblInvoiceHdr, _IInvoiceView.qryTotalInvoiceDebitCredit,
                    _IInvoiceView.TblInvoiceDtl, _IInvoiceView.PaymentRequestNo, _IInvoiceView.SelectedClassID,
                    _IInvoiceView.RefCompany.CompanyCode, _IInvoiceView.TblPrepaymentExpense);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanCreate = false;
            }
        }

        public void CreateInvoice()
        {
            try
            {
                //_IInvoiceView.Upload_LoadingMessage = "Creating APV"; 
                _IInvoiceView.Created_InvoiceNo = _ServiceUnit.InvoiceService.CreateInvoice(_IInvoiceView.TblInvoiceHdr, _IInvoiceView.TblInvoiceDtl,
                    _IInvoiceView.TblPrepaymentExpense);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }

        public void UpdateRequestStat()
        {
            try
            {
                _ServiceUnit.InvoiceService.UpdateRequestStatus(_IInvoiceView.TblInvoiceHdr.ReferenceNo, _IInvoiceView.TblInvoiceHdr.InvoiceType, _IInvoiceView.PaymentStat, _IInvoiceView.EmpCode, _IInvoiceView.TblInvoiceHdr.VendorID);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }

        //public void UpdateRequestStatByInvoiceNo()
        //{
        //    try
        //    {
        //        _ServiceUnit.InvoiceService.UpdateRequestStatByInvoiceNo(_IInvoiceView.SelectedInvoiceParameter, _IInvoiceView.PaymentStat, _IInvoiceView.EmpCode);
        //    }
        //    catch (Exception e)
        //    {
        //        this.NotifyInterface(e.Message, false);
        //    }
        //}

        public void canRead()
        {
            try
            {
                _IInvoiceView.CanRead = _ServiceUnit.InvoiceService.CanRead(_IInvoiceView.PaymentRequestNo);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanRead = false;
            }
        }

        public void GetInvoiceList()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            _IInvoiceView.LookUp_LoadingValue = 50;
            _IInvoiceView.qryInvoiceLookUp = _ServiceUnit.InvoiceService.GetSelectedInvoiceList(_IInvoiceView.SearchBy, _IInvoiceView.SearchString);
            //_IInvoiceView.LookUp_LoadingValue = 100;
            _IInvoiceView.LookUp_LoadingMessage = "Search Complete";
        }

        public void readInvoiceHdr()
        {
            _IInvoiceView.TblInvoiceHdr = _ServiceUnit.InvoiceService.readInvoiceHdr(_IInvoiceView._InvoiceNo);
        }

        public void GetInvoiceVendorATC()
        {
            _IInvoiceView.qryInvoiceVendorATC = _ServiceUnit.InvoiceService.GetInvoiceVendorATCList(_IInvoiceView.VendorID);
        }

        public void GetVendorName()
        {
            _IInvoiceView.VendorName = _ServiceUnit.InvoiceService.GetInvoiceVendorName(_IInvoiceView.VendorID);
        }

        public void GetDisbursementAmount()
        {
            _IInvoiceView.Disbursement = _ServiceUnit.InvoiceService.GetDisbursement(_IInvoiceView.ClassID, _IInvoiceView.PaymentRequestNo, _IInvoiceView.VendorATC, _IInvoiceView.VendorID);
        }

        public void GetDisbursementAmount_BU()
        {
            _IInvoiceView.Disbursement = _ServiceUnit.InvoiceService.GetDisbursement_BU(_IInvoiceView.ClassID, _IInvoiceView.AmountDue, _IInvoiceView.VendorATC, _IInvoiceView.VendorID);
        }

        public void CanDelete()
        {
            try
            {
                _IInvoiceView.CanDelete = _ServiceUnit.InvoiceService.CanDelete(_IInvoiceView.TblInvoiceHdr);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanDelete = false;
            }
        }

        public void Void()
        {
            _ServiceUnit.InvoiceService.VoidNewAPV(_IInvoiceView.TblInvoiceHdr, _IInvoiceView.EmpCode);
        }

        public void CanUpdate()
        {
            try
            {
                _IInvoiceView.CanUpdate = _ServiceUnit.InvoiceService.CanUpdate(_IInvoiceView.TblInvoiceHdr, _IInvoiceView.TblInvoiceDtl,
                                                                            _IInvoiceView.qryTotalInvoiceDebitCredit, _IInvoiceView.SelectedClassID,
                                                                            _IInvoiceView.RefCompany.CompanyCode, _IInvoiceView.TblPrepaymentExpense);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanUpdate = false;
            }
        }

        public void Update()
        {
            //_IInvoiceView.Upload_LoadingMessage = "Updating APV";
            _ServiceUnit.InvoiceService.UpdateInvoice(_IInvoiceView.TblInvoiceHdr, _IInvoiceView.TblInvoiceDtl, _IInvoiceView.TblPrepaymentExpense);
        }

        public void GetListInvoiceDtlByInvoiceNo()
        {
            _IInvoiceView.TblInvoiceDtl = _ServiceUnit.InvoiceService.GetListInvoiceDtlByInvoiceNo(_IInvoiceView._InvoiceNo);
        }

        public void readExcelFileContents()
        {
            _IInvoiceView.Dt = _ServiceUnit.InvoiceService.readExcelFileContents(_IInvoiceView.SourceFile);
        }

        //public void CheckExcelContents()
        //{
        //    try
        //    {
        //        _IInvoiceView.CanInsertToGrid = _ServiceUnit.InvoiceService.CheckSingleLoader(_IInvoiceView.qrySingleLoaderContents);
        //    }
        //    catch (Exception ex)
        //    {
        //        this.NotifyInterface(ex.Message, false);
        //        _IInvoiceView.CanInsertToGrid = false;
        //    }
        //}

        public void readInvoiceList()
        {
            _IInvoiceView.qryInvoiceList = _ServiceUnit.InvoiceService.GetInvoiceList();
        }

        public void readSelectedInvoiceHdr()
        {
            _IInvoiceView.TblInvoiceHdr = _ServiceUnit.InvoiceService.readInvoiceHdr(_IInvoiceView.SelectedInvoiceParameter);
        }

        public void readSelectedInvoiceDtl()
        {
            _IInvoiceView.TblInvoiceDtl = _ServiceUnit.InvoiceService.GetListInvoiceDtlByInvoiceNo(_IInvoiceView.SelectedInvoiceParameter);
        }

        public void PostSelectedInvoice()
        {
            //_IInvoiceView.LookUp_LoadingValue = 1;
            //_IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            //_ServiceUnit.InvoiceService.PostInvoice(_IInvoiceView.SelectedInvoiceParameter,_IInvoiceView.EmpCode);
        }

        public void readRefFormOfPayment()
        {
            _IInvoiceView.RefPaymentType = _ServiceUnit.InvoiceService.readRefFormOfPaymentList();
        }

        //public void CheckUploadingDetails()
        //{
        //    try
        //    {
        //        for (int i = 0; i < _IInvoiceView.qryInvoiceBU_ExcelDetails.Count; i++)
        //        {
        //            int row = i + 1;
        //            decimal Percentage = row / Convert.ToDecimal(_IInvoiceView.Dt.Rows.Count);
        //            _IInvoiceView.BGUpload_Percentage = Convert.ToInt32(Percentage * 100);
        //            _IInvoiceView.BGUpload_Report_Message = "Checking Details";
        //            //_IInvoiceView.CanUpload = _ServiceUnit.InvoiceService.CheckUploadingDetails(_IInvoiceView.qryInvoiceBU_ExcelDetails, _IInvoiceView.qryInvoiceBU_ExcelDetails[i], i);  qryInvoiceBU_ExcelDetails
        //            _IInvoiceView.CanUpload = _ServiceUnit.InvoiceService.Invoice_BatchUpload_CheckUploadingDetails(_IInvoiceView.qryInvoiceBU_ExcelDetails, _IInvoiceView.qryInvoiceBU_ExcelDetails[i], i);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        this.NotifyInterface(ex.Message, false);
        //        _IInvoiceView.CanUpload = false;
        //    }
        //}

        public void GenerateBUDtl()
        {
            try
            {
                _IInvoiceView.TblInvoiceDtl = _ServiceUnit.InvoiceService.GenerateBUDtl(_IInvoiceView.TblInvoiceHdr, _IInvoiceView.RefCompany.CompanyCode);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanUpload = false;
            }
        }

        public void GetInvoiceDtlForBatchUpload()
        {
            try
            {
                //_IInvoiceView.qryInvoiceBUDtls = _ServiceUnit.InvoiceService.GetInvoiceDtlForBatchUpload(_IInvoiceView.qryInvoiceBU_ExcelDetails);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanUpload = false;
            }

        }

        public void readSelectedBUHdr()
        {
            //_IInvoiceView.TblInvoiceHdr = _ServiceUnit.InvoiceService.readSelectedBUHdrByRef(_IInvoiceView.qryInvoiceBU_ExcelDetails,
            //                                                                                 _IInvoiceView.ClickedBURefNo);
        }

        public void readSelectedBUDtl()
        {
            _IInvoiceView.TblInvoiceDtl = _ServiceUnit.InvoiceService.readSelectedBUDtlByRef(_IInvoiceView.qryInvoiceBUDtls,
                                                                                             _IInvoiceView.ClickedBURefNo);
        }

        public void GetBUWithholdTax()
        {
            _IInvoiceView.qryWithHoldingTax = _ServiceUnit.InvoiceService.GetWithHoldingTax_BU(_IInvoiceView.VendorID,
                                                                                               _IInvoiceView.ClassID,
                                                                                               _IInvoiceView._InvoiceNo,
                                                                                               _IInvoiceView.ClickedBURefNo,
                                                                                               _IInvoiceView.VendorATC);
        }

        //public void ChangeBUClassID()
        //{
        //    _IInvoiceView.TblInvoiceDtl = _ServiceUnit.InvoiceService.ChangeSelectedBUDtl(_IInvoiceView.ClassID,_IInvoiceView.AmountDue,_IInvoiceView.VendorATC,_IInvoiceView.SelectedBatchUpload_DeptCode);
        //}

        //public void ExtractBatchUploadToList()
        //{ 
        //    for (int i = 0; i < _IInvoiceView.Dt.Rows.Count; i++)
        //    {
        //        double Percentage = (double)i / _IInvoiceView.Dt.Rows.Count;
        //        //_IInvoiceView.BGUpload_Percentage = Convert.ToInt32(Percentage * 100 + 5);
        //        //_IInvoiceView.BGUpload_Report_Message = "Extracting Files"; 
        //        _IInvoiceView.qryInvoiceBU_ExcelDetails = (from DataRow dr in _IInvoiceView.Dt.Rows
        //                                          select new qryInvoiceBUHdr()
        //                                          {
        //                                              ReferenceNo = dr[0].ToString(),
        //                                              ClassID = Convert.ToInt32(dr[1].ToString()),
        //                                              VendorID = dr[2].ToString(),
        //                                              AccountNumber = _IInvoiceView.FormOfPymntSelectedVal,
        //                                              PaymentType = _IInvoiceView.FormOfPymntID,
        //                                              VendorATC = dr[3].ToString(),
        //                                              VendorBankAcctNo = dr[4].ToString(),
        //                                              AccountsDeptCode = dr[5].ToString(),
        //                                              AmountDue = Convert.ToDecimal(dr[6].ToString()),
        //                                              CheckName = dr[7].ToString(),
        //                                              Remarks = dr[8].ToString()
        //                                          }).ToList();  
        //    }

        //    //foreach (DataRow row in _IInvoiceView.Dt.Rows)
        //    //{  
        //    //    //_TotalRows = dt.Rows.Count;
        //    //    _IInvoiceView.qryInvoiceBUHdrs = (from DataRow dr in _IInvoiceView.Dt.Rows
        //    //                         select new qryInvoiceBUHdr()
        //    //                         {
        //    //                             ReferenceNo = dr[0].ToString(),
        //    //                             ClassID = Convert.ToInt32(dr[1].ToString()),
        //    //                             VendorID = dr[2].ToString(),
        //    //                             AccountNumber = _IInvoiceView.FormOfPymntSelectedVal,
        //    //                             PaymentType = _IInvoiceView.FormOfPymntID,
        //    //                             VendorATC = dr[3].ToString(),
        //    //                             VendorBankAcctNo = dr[4].ToString(),
        //    //                             AccountsDeptCode = dr[5].ToString(),
        //    //                             AmountDue = Convert.ToDecimal(dr[6].ToString()),
        //    //                             CheckName = dr[7].ToString(),
        //    //                             Remarks = dr[8].ToString()
        //    //                         }).ToList();
        //    //    break;
        //    //}
        //}

        public void CanDelete_BU()
        {
            //_IInvoiceView.CanDelete = _ServiceUnit.InvoiceService.CanDelete(_IInvoiceView.qryTotalInvoiceDebitCredit, _IInvoiceView.AmountDue);
        }

        public void DeleteSelectedBU()
        {
            //_IInvoiceView.qryInvoiceBU_ExcelDetails =  _ServiceUnit.InvoiceService.DeleteHdrSelectedBU(_IInvoiceView.RefNo,_IInvoiceView.qryInvoiceBU_ExcelDetails);
            //_IInvoiceView.qryInvoiceBUDtls = _ServiceUnit.InvoiceService.DeleteDtlBySelectedBU(_IInvoiceView.RefNo, _IInvoiceView.qryInvoiceBUDtls);
        }

        public void CanUpdate_BU()
        {
            try
            {
                _IInvoiceView.CanUpdate = _ServiceUnit.InvoiceService.CanUpdate_BU(_IInvoiceView.AmountDue, _IInvoiceView.qryTotalInvoiceDebitCredit);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanUpdate = false;
            }
        }

        public void Update_BU()
        {
            //_IInvoiceView.qryInvoiceBU_ExcelDetails = _ServiceUnit.InvoiceService.UpdateHdrSelectedBU(_IInvoiceView.RefNo, _IInvoiceView.qryInvoiceBU_ExcelDetails,_IInvoiceView.TblInvoiceHdr);
            //_IInvoiceView.qryInvoiceBUDtls = _ServiceUnit.InvoiceService.UpdateDtlBySelectedBU(_IInvoiceView.RefNo, _IInvoiceView.qryInvoiceBUDtls, _IInvoiceView.TblInvoiceDtl);
        }

        public void CanCreateBU()
        {
            try
            {
                //_IInvoiceView.Upload_LoadingMessage = "Checking Details";
                _IInvoiceView.Upload_LoadingValue = 0;
                _IInvoiceView.Upload_LoadingMessage = "Checking Details...";
                _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateBU(_IInvoiceView.qryInvoiceBUHdr);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanCreate = false;
            }
        }

        public void CreateBU()
        {
            //New update BATCH October 9 2020
            try
            {
                string GeneratedBatchNo = string.Empty;

                string _VendorID = string.Empty;

                for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
                {
                    int row = i + 1;
                    decimal Percentage = row / Convert.ToDecimal(_IInvoiceView.qryBatchLoaderList.Count);
                    //_IInvoiceView.PBar_BatchUpload = Convert.ToInt32(Percentage * 100);
                    //_IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors";
                    _IInvoiceView.Upload_LoadingValue = 0;
                    _IInvoiceView.Upload_LoadingMessage = "Checking/Creating Vendors " + Convert.ToInt32(Percentage * 100) + "%";

                    _VendorID = _IInvoiceView.qryBatchLoaderList[i].Vendor_ID;
                    if (string.IsNullOrEmpty(_VendorID))
                    {
                        //Generate Temp Vendor
                        _VendorID = _ServiceUnit.InvoiceService.GenerateVendorID();
                        _IInvoiceView.qryBatchLoaderList[i].Vendor_ID = _VendorID;
                    }

                    _ServiceUnit.InvoiceService.CheckVendor_BatchUpload
                        (_VendorID, _IInvoiceView.qryBatchLoaderList[i].Vendor_CompanyName,
                         _IInvoiceView.EmpCode);

                }

                GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
                _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;

                for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
                {
                    int row = i + 1;
                    decimal Percentage = row / Convert.ToDecimal(_IInvoiceView.qryBatchLoaderList.Count);
                    _IInvoiceView.BGUpload_Percentage = Convert.ToInt32(Percentage);
                    //_IInvoiceView.PBar_BatchUpload = Convert.ToInt32(Percentage * 100);
                    //_IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls";
                    _IInvoiceView.Upload_LoadingValue = 0;
                    _IInvoiceView.Upload_LoadingMessage = "Creating Invoice Hdrs & Dtls " + Convert.ToInt32(Percentage * 100) + "%";

                    _ServiceUnit.InvoiceService.CreateBatchUpload(_IInvoiceView.qryBatchLoaderList[i], _IInvoiceView.EmpCode, GeneratedBatchNo, _IInvoiceView.RefCompany.CompanyCode, _IInvoiceView.TblEmployee.DeptCode);
                }

                _IInvoiceView.Upload_LoadingValue = 100;
                _IInvoiceView.Upload_LoadingMessage = "Finish";
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanCreate = false;
            }
        }

        public void GenerateBatchNo()
        {
            _IInvoiceView.GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
        }

        //public void CreateBatch()
        //{
        //    _ServiceUnit.InvoiceService.CreateBatch(_IInvoiceView.SelectedInvoiceParameter, _IInvoiceView.GeneratedBatchNo, _IInvoiceView.EmpCode);
        //    //_ServiceUnit.InvoiceService.CreateBatchUpload(_IInvoiceView.qryInvoiceBU_ExcelDetails,_IInvoiceView.EmpCode);
        //}

        public void UpdateInvoiceAsPosted()
        {
            _ServiceUnit.InvoiceService.UpdateInvoiceAsPosted(_IInvoiceView.SelectedInvoiceParameter, _IInvoiceView.EmpCode);
        }

        public void readBatchInvoiceList()
        {
            _IInvoiceView.BatchInvoiceList = _ServiceUnit.InvoiceService.readBatchInvoiceList();
        }

        public void readBatchNumbers()
        {
            _IInvoiceView.BatchNoList = _ServiceUnit.InvoiceService.readBatchNumbers();
        }

        public void readInvoiceListByBatchNo()
        {
            _IInvoiceView.qryInvoiceList = _ServiceUnit.InvoiceService.GetInvoiceListByBatchNo(_IInvoiceView.SelectedInvoiceParameter);
        }

        public void readInvoiceListForPosting()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            _IInvoiceView.LookUp_LoadingValue = 0;
            _IInvoiceView.qryInvoiceList = _ServiceUnit.InvoiceService.GetInvoiceListForPosting(_IInvoiceView.qryInvoicePosting);
            //_IInvoiceView.LookUp_LoadingValue = 100;
            _IInvoiceView.LookUp_LoadingMessage = "Search Complete";
        }

        public void readInvoiceListByBatch()
        {
            _IInvoiceView.qryPaymentsListByBatch = _ServiceUnit.InvoiceService.readInvoiceListByBatch(_IInvoiceView.BatchNoList);
        }

        //public void PostSelectedBatchNo()
        //{
        //    _ServiceUnit.InvoiceService.PostSelectedBatchNo(_IInvoiceView.SelectedPostingBatchNo,_IInvoiceView.EmpCode);
        //}

        public void AuthorizeCheckName()
        {
            try
            {
                _IInvoiceView.IsAuthorized = _ServiceUnit.InvoiceService.AuthorizeCheckName(_IInvoiceView.qryCNAuthorizationAccount, _IInvoiceView.EmpID);

            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.IsAuthorized = false;
            }
        }

        public void InsertAuthorization()
        {
            _ServiceUnit.InvoiceService.InsertAuthorization(_IInvoiceView.TblInvoiceHdr.InvoiceNo, _IInvoiceView.OldCheckName, _IInvoiceView.TblInvoiceHdr.CheckName, _IInvoiceView.EmpID);
        }

        public void readRefUsernames()
        {
            _IInvoiceView.AccountingUsernameList = _ServiceUnit.InvoiceService.readRefUsernames(_IInvoiceView.RefCompany);
        }

        public void CanUpdateDtlToGrid()
        {
            try
            {
                _IInvoiceView.CanUpdateDtlToGrid = _ServiceUnit.InvoiceService.CanUpdateDtlToGrid(_IInvoiceView.qryGridInvoiceDetails, _IInvoiceView.TblInvoiceHdr.Disbursement);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanUpdateDtlToGrid = false;
            }
        }


        public void GetInvoiceTransStat_List_Invoice()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            _IInvoiceView.LookUp_LoadingValue = 0;
            _IInvoiceView.qryInvoice_TransStat = _ServiceUnit.InvoiceService.GetInvoiceTransStat_List_Invoice(_IInvoiceView.qryInvoiceTransaction);

            IList<rptAPVStatExcel> _rptAPVStatExcel_List = new List<rptAPVStatExcel>();

            for (int _row = 0; _row < _IInvoiceView.qryInvoice_TransStat.Count; _row++)
            {
                string _BankAcctDetails = string.Empty;
                _BankAcctDetails = _ServiceUnit.InvoiceService.GetBankDetailsByInvNo(_IInvoiceView.qryInvoice_TransStat[_row].InvoiceNo);

                rptAPVStatExcel _rptAPVStatExcel = new rptAPVStatExcel()
                {
                    InvoiceNo = "'" + _IInvoiceView.qryInvoice_TransStat[_row].InvoiceNo,
                    Reference = _IInvoiceView.qryInvoice_TransStat[_row].Reference,
                    InvoiceDate = _IInvoiceView.qryInvoice_TransStat[_row].InvoiceDate,
                    CVNo = "'" + _IInvoiceView.qryInvoice_TransStat[_row].CVNo,
                    CVDate = _IInvoiceView.qryInvoice_TransStat[_row].CVDate,
                    InvoiceType = _IInvoiceView.qryInvoice_TransStat[_row].InvoiceType,
                    ClassID = _IInvoiceView.qryInvoice_TransStat[_row].ClassID,
                    InvoiceStat = _IInvoiceView.qryInvoice_TransStat[_row].InvoiceStat,
                    VendorName = _IInvoiceView.qryInvoice_TransStat[_row].VendorName,
                    AmountDue = Math.Round(_IInvoiceView.qryInvoice_TransStat[_row].AmountDue, 2),
                    //GrossAmount = 
                    UserName = _IInvoiceView.qryInvoice_TransStat[_row].UserName,
                    Remarks = _IInvoiceView.qryInvoice_TransStat[_row].Remarks,
                    CheckName = _IInvoiceView.qryInvoice_TransStat[_row].CheckName,
                    Reason = _IInvoiceView.qryInvoice_TransStat[_row].Reason,
                    BankDetails = _BankAcctDetails
                };
                _rptAPVStatExcel_List.Add(_rptAPVStatExcel);
                //_IInvoiceView.Upload_LoadingValue = ((_row * 100) / _IInvoiceView.qryInvoice_TransStat.Count);
                _IInvoiceView.LookUp_LoadingMessage = "Fetching Report Data " + ((_row * 100) / _IInvoiceView.qryInvoice_TransStat.Count) + " %";
            }

            _IInvoiceView.rptAPVStatExcel = _rptAPVStatExcel_List.ToList();
            //_IInvoiceView.LookUp_LoadingValue = 100;
            _IInvoiceView.LookUp_LoadingMessage = "Search Completed";
        }

        //public void InvoiceTransStat_GetVendorList()
        //{
        //    _IInvoiceView.InvoiceTrans_VendorList = _ServiceUnit.InvoiceService.InvoiceTransStat_GetVendorList();
        //}

        public void ComputeDisbursement()
        {
            _IInvoiceView.Disbursement = _ServiceUnit.InvoiceService.ComputeDisbursement(_IInvoiceView.TblInvoiceDtl, _IInvoiceView.SelectedClassID, _IInvoiceView.RefCompany.CompanyCode);
        }

        public void GetInvoiceTransStat_List_Payment()
        {
            _IInvoiceView.qryInvoice_TransStat = _ServiceUnit.InvoiceService.GetInvoiceTransStat_List_Payment();
        }

        public void readInvoiceTransStat_UserList()
        {
            _IInvoiceView.qryTransStat_UserList = _ServiceUnit.InvoiceService.readInvoiceTransStat_UserList();
        }

        public void Print_InvoiceStat_Excel()
        {
            try
            {
                _IInvoiceView.Upload_LoadingValue = 0;
                _IInvoiceView.Upload_LoadingMessage = "Generating Excel ...";


                XLWorkbook wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("APV List");

                ws.Cell("A1").Value = "INVOICE REPORT";
                ws.Cell("A2").Value = "Company" + _IInvoiceView.RefCompany.CompanyName.ToUpper();
                ws.Cell("A3").Value = "Requested Date" + DateTime.Now.ToString("MM/dd/yyyy");
                ws.Cell("A4").Value = "Printed By" + _IInvoiceView.TblEmployee.FirstName.ToUpper() + " " + _IInvoiceView.TblEmployee.LastName.ToUpper();
                ws.Cell("A5").Value = "Total Count" + _IInvoiceView.qryInvoice_TransStat.Count;

                ws.Cell("A6").Value = "Invoice No";
                ws.Cell("B6").Value = "Reference No";
                ws.Cell("C6").Value = "Invoice Date";
                ws.Cell("D6").Value = "CV No";
                ws.Cell("E6").Value = "CV Date";
                ws.Cell("F6").Value = "Invoice Type";
                ws.Cell("G6").Value = "Sub Class";
                ws.Cell("H6").Value = "Invoice Status";
                ws.Cell("I6").Value = "Vendor Name";
                ws.Cell("J6").Value = "Amount Due";
                //ws.Cell("K6").Value = "Gross Amount";
                ws.Cell("K6").Value = "User Name";
                ws.Cell("L6").Value = "Remarks";
                ws.Cell("M6").Value = "Check Name";
                ws.Cell("N6").Value = "Reason";
                ws.Cell("O6").Value = "Bank Account Details";

                var wsRange = ws.Range(7, 10, _IInvoiceView.DtExcelRpt.Rows.Count + 7, 10);
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                _IInvoiceView.Upload_LoadingValue = 30;
                _IInvoiceView.Upload_LoadingMessage = "Exporting to Excel " + _IInvoiceView.Upload_LoadingValue + " %";

                //DataView _dtview = new System.Data.DataView(_view.DtAccomplishment);
                //DataTable _dtExport = _dtview.ToTable("Selected", false, "InChargeName", "Division", "Department", "BranchCode", "ConcernDesc", "DateReported", "DateAccomplished", "Status", "Solution", "RequestThru", "CategoryDesc", "Duration", "Problem");

                //ws.Cell(2, 1).InsertData(_dtExport);
                ws.Cell(7, 1).InsertData(_IInvoiceView.DtExcelRpt);

                ws.Columns().AdjustToContents();

                _IInvoiceView.Upload_LoadingValue = 85;
                _IInvoiceView.Upload_LoadingMessage = "Exporting to Excel " + _IInvoiceView.Upload_LoadingValue + " %";

                wb.SaveAs(_IInvoiceView.ExcelFile);

                this.NotifyInterface("Export to excel success!", true);
                System.Diagnostics.Process.Start(_IInvoiceView.ExcelFile);

                //object misValue = System.Reflection.Missing.Value;

                //xlApp = new Microsoft.Office.Interop.Excel.Application();
                //xlWorkBook = xlApp.Workbooks.Add(misValue);
                //xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
                //xlWorkSheet.Name = "Invoice Excel Report";
                //xlApp.DisplayAlerts = false;

                //xlWorkSheet.Cells[1, 1] = "INVOICE REPORT";
                //xlWorkSheet.Cells[2, 1] = "Company : " + _IInvoiceView.RefCompany.CompanyName.ToUpper();
                //xlWorkSheet.Cells[3, 1] = "Requested Date: " + DateTime.Now.ToString("MM/dd/yyyy");
                //xlWorkSheet.Cells[4, 1] = "Printed By: " + _IInvoiceView.EmpCode.ToUpper();
                //xlWorkSheet.Cells[5, 1] = "Total Count: " + _IInvoiceView.qryInvoice_TransStat.Count;

                //xlWorkSheet.Cells[7, 1] = "Invoice No: ";
                //xlWorkSheet.Cells[7, 2] = "Reference No: ";
                //xlWorkSheet.Cells[7, 3] = "Invoice Date: ";
                //xlWorkSheet.Cells[7, 4] = "CV No: ";
                //xlWorkSheet.Cells[7, 5] = "CV Date: ";
                //xlWorkSheet.Cells[7, 6] = "Invoice Type: ";
                //xlWorkSheet.Cells[7, 7] = "Sub Class: ";
                //xlWorkSheet.Cells[7, 8] = "Invoice Status: ";
                //xlWorkSheet.Cells[7, 9] = "Vendor Name: ";
                //xlWorkSheet.Cells[7, 10] = "Amount Due: ";
                //xlWorkSheet.Cells[7, 11] = "User Name: ";
                //xlWorkSheet.Cells[7, 12] = "Remarks: ";
                //xlWorkSheet.Cells[7, 13] = "Check Name: ";
                //xlWorkSheet.Cells[7, 14] = "Reason: ";
                //xlWorkSheet.Cells[7, 15] = "Bank Account Details: ";

                //for (int _row = 0; _row < _IInvoiceView.qryInvoice_TransStat.Count; _row++)
                //{
                //    string _BankAcctDetails = string.Empty;
                //    _BankAcctDetails = _ServiceUnit.InvoiceService.GetBankDetailsByInvNo(_IInvoiceView.qryInvoice_TransStat[_row].InvoiceNo);

                //    xlWorkSheet.Cells[_row + 8, 1] = "'" + _IInvoiceView.qryInvoice_TransStat[_row].InvoiceNo;
                //    xlWorkSheet.Cells[_row + 8, 2] = _IInvoiceView.qryInvoice_TransStat[_row].Reference;
                //    xlWorkSheet.Cells[_row + 8, 3] = _IInvoiceView.qryInvoice_TransStat[_row].InvoiceDate;
                //    xlWorkSheet.Cells[_row + 8, 4] = "'" + _IInvoiceView.qryInvoice_TransStat[_row].CVNo;
                //    xlWorkSheet.Cells[_row + 8, 5] = _IInvoiceView.qryInvoice_TransStat[_row].CVDate;
                //    xlWorkSheet.Cells[_row + 8, 6] = _IInvoiceView.qryInvoice_TransStat[_row].InvoiceType;
                //    xlWorkSheet.Cells[_row + 8, 7] = _IInvoiceView.qryInvoice_TransStat[_row].ClassID;
                //    xlWorkSheet.Cells[_row + 8, 8] = _IInvoiceView.qryInvoice_TransStat[_row].InvoiceStat;
                //    xlWorkSheet.Cells[_row + 8, 9] = _IInvoiceView.qryInvoice_TransStat[_row].VendorName;
                //    xlWorkSheet.Cells[_row + 8, 10] = _IInvoiceView.qryInvoice_TransStat[_row].AmountDue.ToString("N2");
                //    xlWorkSheet.Cells[_row + 8, 11] = _IInvoiceView.qryInvoice_TransStat[_row].UserName;
                //    xlWorkSheet.Cells[_row + 8, 12] = _IInvoiceView.qryInvoice_TransStat[_row].Remarks;
                //    xlWorkSheet.Cells[_row + 8, 13] = _IInvoiceView.qryInvoice_TransStat[_row].CheckName;
                //    xlWorkSheet.Cells[_row + 8, 14] = _IInvoiceView.qryInvoice_TransStat[_row].Reason;
                //    xlWorkSheet.Cells[_row + 8, 15] = _BankAcctDetails;
                //    _IInvoiceView.Upload_LoadingValue = ((_row * 100) / _IInvoiceView.qryInvoice_TransStat.Count);
                //    _IInvoiceView.Upload_LoadingMessage = "Loading Invoice For Printing " + _IInvoiceView.Upload_LoadingValue.ToString() + " %";
                //}

                //xlWorkSheet.Cells[1, 1].Font.Bold = true;

                //xlWorkSheet.Columns.AutoFit();
                //xlApp.Visible = true;

                _IInvoiceView.Upload_LoadingValue = 100;
                _IInvoiceView.Upload_LoadingMessage = "Loading Invoice For Printing " + _IInvoiceView.Upload_LoadingValue.ToString() + " %";

            }
            catch (Exception ex)
            {
                _IInvoiceView.Upload_LoadingValue = 100;
                _IInvoiceView.Upload_LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            //finally
            //{
            //    Marshal.ReleaseComObject(xlWorkSheet);
            //    Marshal.ReleaseComObject(xlWorkBook);
            //    Marshal.ReleaseComObject(xlApp);
            //}
        }

        public void GetCompany_MainDept()
        {
            _IInvoiceView.qryInvoice_CompanyMainCodes = _ServiceUnit.InvoiceService.GetCompany_MainDept(_IInvoiceView.RefCompany.CompanyCode);
        }

        //public void CheckClassIDIfRF()
        //{
        //    _IInvoiceView.IsRF = _ServiceUnit.InvoiceService.CheckIfRF(_IInvoiceView.SourceFile);
        //}

        public void GetInvoiceTaxInfoList()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            _IInvoiceView.qryTaxListingReport = _ServiceUnit.InvoiceService.GetInvoiceTaxInfoList(_IInvoiceView.qryInvoiceWitholdingTax, _IInvoiceView.User.EmpCode);
            _IInvoiceView.LookUp_LoadingValue = 50;
            _IInvoiceView.LookUp_LoadingMessage = "Search Complete";
        }

        public void CheckInvoicePrinted()
        {
            try
            {
                _IInvoiceView.Upload_LoadingValue = 0;
                _IInvoiceView.Upload_LoadingMessage = "Collecting APV No(s)";
                _IInvoiceView.CanPrint = _ServiceUnit.InvoiceService.AuthorizeTaxForm(_IInvoiceView.PrintedInvoiceList, _IInvoiceView.User.EmpID);
                _IInvoiceView.Upload_LoadingValue = 100;
                _IInvoiceView.Upload_LoadingMessage = "Generating and saving report to local storage";
            }
            catch (Exception e)
            {
                //if (e.Message == "Only authorize user can re-print all selected invoice.")
                //{
                //    _IInvoiceView.CanPrint = false;
                //}
                //if (e.Message.Contains("Only authorize user can re-print this"))
                //{
                //    _IInvoiceView.CanPrint = true;
                //}
                //else
                //{
                _IInvoiceView.CanPrint = false;
                //}
                this.NotifyInterface(e.Message, false);
            }
        }

        public void GetInvoiceToPrint()
        {
            _IInvoiceView.SelectedInvoiceTax = _ServiceUnit.InvoiceService.GetInvoiceList(_IInvoiceView.PrintedInvoiceList, _IInvoiceView.User.EmpID);
        }

        public void GetWitholdingTaxReport()
        {
            Report _Report = new Report();
            _Report = _ServiceUnit.WitholdingTaxReportService.ReadTaxReport(_IInvoiceView.SelectedInvoiceTax,
                                                                            _IInvoiceView.User.EmpCode, _IInvoiceView.qryInvoiceWitholdingTax,
                                                                            _IInvoiceView.RefCompany);
            //_IWitholdingTaxReportView.RptDoc = _ServiceUnit.WitholdingTaxReportService.GetWitholdingTaxReport(_IWitholdingTaxReportView.qryTaxListingReport,
            //_IWitholdingTaxReportView.SelectedInvoiceTax,
            //_IWitholdingTaxReportView.RptDoc);
            _IInvoiceView.ReportName = _Report.ReportName;
            _IInvoiceView.WindowName = _Report.WindowName;
            _IInvoiceView.SelectionFormula = _Report.SelectionFormula;
            _IInvoiceView.FormulaFields = _Report.FormulaFields;
            _IInvoiceView.ParameterFields = _Report.ParameterFields;
        }

        public void InsertPrintedInvoice()
        {
            _ServiceUnit.WitholdingTaxReportService.InsertPrintedInvoice(_IInvoiceView.SelectedInvoiceTax, _IInvoiceView.User.EmpCode);
        }

        public void SearchPayee()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            _IInvoiceView.PayeeList = _ServiceUnit.InvoiceService.SearchPayee(_IInvoiceView.SearchString);
            _IInvoiceView.LookUp_LoadingValue = 100;
            _IInvoiceView.LookUp_LoadingMessage = "Search Complete";
        }

        public void PostSelectedInvoiceList()
        {
            try
            {
                _IInvoiceView.Upload_LoadingValue = 0;
                for (int i = 0; i < _IInvoiceView.InvoiceList_ForPosting.Count; i++)
                {
                    int row = i + 1;
                    //_IInvoiceView.Posting_LoadingMessage = "Preparing To Post";

                    _IInvoiceView.Posting_LoadingMessage = "Now Posting " + ((row * 100) / _IInvoiceView.InvoiceList_ForPosting.Count) + " %";
                    _ServiceUnit.InvoiceService.PostInvoice(_IInvoiceView.InvoiceList_ForPosting[i], _IInvoiceView.EmpCode, _IInvoiceView.RefCompany);
                    _ServiceUnit.InvoiceService.UpdateRequestStatByInvoiceNo(_IInvoiceView.InvoiceList_ForPosting[i], "PINV", _IInvoiceView.EmpCode);
                    //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.InvoiceList_ForPosting.Count);
                }
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
                _IInvoiceView.CanPost = false;
            }
        }

        public void GetPayrollHdrByPayrollNo()
        {
            _IInvoiceView.qryGetInvoiceInfoByRef = _ServiceUnit.InvoiceService.GetPayrollHdrByPayrollNo(_IInvoiceView.SelectedPayrollNo);
            GetVendorName();
        }

        public void GetPayrollDtlByPayrollNo()
        {
            _IInvoiceView.TblInvoiceDtl = _ServiceUnit.InvoiceService.GetPayrollDtlByPayrollNo(_IInvoiceView.SelectedPayrollNo);
        }

        public void GetVendorIDByPayrollNo()
        {
            _IInvoiceView.VendorID = _ServiceUnit.InvoiceService.GetVendorIDByPayrollNo(_IInvoiceView.SelectedPayrollNo);
        }

        public void GetPayrollDisbursementAmountByPayrollNo()
        {
            _IInvoiceView.Disbursement = _ServiceUnit.InvoiceService.GetPayrollDisbursementAmountByPayrollNo(_IInvoiceView.SelectedPayrollNo);
        }

        public void CanPostInvoice()
        {
            try
            {
                _ServiceUnit.InvoiceService.ClearOnPosting();
                //List<string> _Duplicated = new List<string>();
                //_Duplicated = _ServiceUnit.InvoiceService.GetDuplicatedRefNo(_IInvoiceView.InvoiceList_ForPosting);
                for (int i = 0; i < _IInvoiceView.InvoiceList_ForPosting.Count; i++)
                {
                    int row = i + 1;
                    _IInvoiceView.Upload_LoadingValue = 0;
                    _IInvoiceView.Posting_LoadingMessage = "Checking Invoice " + ((row * 100) / _IInvoiceView.InvoiceList_ForPosting.Count) + " %";
                    //_IInvoiceView.Posting_LoadingMessage = "Preparing To Post";
                    _IInvoiceView.CanPost = _ServiceUnit.InvoiceService.CanPostInvoice(_IInvoiceView.PostingDate, _IInvoiceView.InvoiceList_ForPosting[i], _IInvoiceView.EmpCode, _IInvoiceView.RefCompany.CompanyCode);
                    _ServiceUnit.InvoiceService.CreateOnPosting(_IInvoiceView.InvoiceList_ForPosting[i], _IInvoiceView.EmpCode);
                }
            }
            catch (Exception ex)
            {
                _ServiceUnit.InvoiceService.ClearOnPosting();
                this.NotifyInterface(ex.Message, false);
                _IInvoiceView.CanPost = false;
            }
        }

        public void GetReferenceByPRNo()
        {
            _IInvoiceView.PRRefNo = _ServiceUnit.InvoiceService.GetReferenceByPRNo(_IInvoiceView.PaymentRequestNo);
        }

        public void GetAPVListForVoid()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            _IInvoiceView.qryVoidAPV = _ServiceUnit.InvoiceService.GetAPVListForVoid(_IInvoiceView.qryVoidAPVCriteria);
            _IInvoiceView.LookUp_LoadingValue = 50;
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Finish";
        }

        public void CanVoid()
        {
            try
            {
                for (int i = 0; i < _IInvoiceView.InvoiceList_ForVoid.Count; i++)
                {
                    int row = i + 1;
                    _IInvoiceView.Upload_LoadingMessage = "Checking Selected APV " + ((row * 100) / _IInvoiceView.InvoiceList_ForVoid.Count) + " %";
                    _IInvoiceView.CanVoid = _ServiceUnit.InvoiceService.CanVoid(_IInvoiceView.InvoiceList_ForVoid[i], _IInvoiceView.EmpCode,
                                                                                _IInvoiceView.RefCompany.CompanyCode, _IInvoiceView.qryVoidAPVCriteria);
                }
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanVoid = false;
            }

        }

        public void GetRequestNoBySelectedINVNo()
        {
            _IInvoiceView.PaymentRequestNo = _ServiceUnit.InvoiceService.GetRequestNoBySelectedINVNo(_IInvoiceView.SelectedInvoiceParameter);
        }

        public void GetUploadedPaymentRequest()
        {
            _IInvoiceView.TblUploadedPRBatch_List = _ServiceUnit.InvoiceService.GetUploadedPaymentRequest(_IInvoiceView.qryReadPRUploadedBatchCriteria);
        }

        public void GetPRDataForUploading()
        {
            try
            {
                _IInvoiceView.LookUp_LoadingMessage = "Creating Data";
                _IInvoiceView.qryBatchLoaderList = _ServiceUnit.InvoiceService.GetPRDataForUploading(_IInvoiceView.UploadedRequestFileName,
                                                    _IInvoiceView.BatchLoader_PaymentType, _IInvoiceView.BatchLoader_AccountNo, _IInvoiceView.RefCompany.CompanyCode);
                _IInvoiceView.CanUpload = true;
                //string _RefNo = string.Empty;
                //_IInvoiceView.CanUpload = true;
                //for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
                //{
                //    try
                //    {
                //        _IInvoiceView.LookUp_LoadingMessage = "Checking Data " + ((row * 100) / _IInvoiceView.qryBatchLoaderList.Count);;
                //        bool _IsRefnoRepeated = false;
                //        if (string.IsNullOrEmpty(_RefNo))
                //        {
                //            _RefNo = _IInvoiceView.qryBatchLoaderList[i].Reference_No;
                //        }
                //        else
                //        {
                //            if (_RefNo == _IInvoiceView.qryBatchLoaderList[i].Reference_No)
                //            {
                //                _IsRefnoRepeated = true;
                //            }
                //            _RefNo = _IInvoiceView.qryBatchLoaderList[i].Reference_No;
                //        }
                //        _IInvoiceView.CanUpload = _ServiceUnit.InvoiceService.Invoice_BatchUpload_CheckUploadingDetails(_IInvoiceView.qryBatchLoaderList,
                //                                                                                                        _IInvoiceView.qryBatchLoaderList[i],
                //                                                                                                        i, _IsRefnoRepeated, _IInvoiceView.RefCompany.CompanyCode);
                //    }
                //    catch (Exception ex)
                //    {
                //        _IInvoiceView.qryBatchLoaderList[i].Error = ex.Message;
                //        _IInvoiceView.CanUpload = false;
                //    }
                //}
                //_IInvoiceView.CanUpload = _ServiceUnit.InvoiceService.Invoice_BatchUpload_CheckUploadingDetails

            }
            catch (Exception ex)
            {
                _IInvoiceView.CanUpload = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void UpdateUploadStatUploadedPRBatch()
        {
            _ServiceUnit.InvoiceService.UpdatePRBatch_UploadStat_ByBatchFileName(_IInvoiceView.UploadedRequestFileName, _IInvoiceView.EmpCode);
        }

        public void readAndExtract_BatchUploadLoader()
        {
            try
            {
                _IInvoiceView.BGUpload_Percentage = 0;
                _IInvoiceView.BGUpload_Report_Message = "Reading and Extracting Excel Contents";
                _IInvoiceView.Dt = _ServiceUnit.InvoiceService.readBatchUploadExcelFile(_IInvoiceView.SourceFile);

                //Extracting
                IList<qryBatchLoaderContents> _qryBatchLoaderContents = new List<qryBatchLoaderContents>();
                _qryBatchLoaderContents = (from DataRow dr in _IInvoiceView.Dt.Rows
                                           select new qryBatchLoaderContents()
                                           {
                                               Index = dr[0].ToString(),
                                               Reference_No = dr[5].ToString().TrimStart('\''),
                                               Class_ID = dr[2].ToString(),
                                               Vendor_ID = dr[6].ToString().TrimStart('\''),
                                               //Vendor_LN = dr[4].ToString(),
                                               //Vendor_FN = dr[5].ToString(),
                                               //Vendor_MN = dr[6].ToString(),
                                               Vendor_CompanyName = dr[7].ToString().TrimStart('\''),
                                               Vendor_CheckName = dr[8].ToString().TrimStart('\''),
                                               //Vendor_ATC = dr[8].ToString(),
                                               //Vendor_BankAccountNo = dr[9].ToString(),
                                               Account_DeptCode = dr[9].ToString(),
                                               DEBIT_AMOUNT = string.IsNullOrEmpty(dr[10].ToString()) ? 0.00M : Convert.ToDecimal(dr[10].ToString()),
                                               DEBIT_INPUT = string.IsNullOrEmpty(dr[11].ToString()) ? 0.00M : Convert.ToDecimal(dr[11].ToString()),
                                               CREDIT_WTAX = string.IsNullOrEmpty(dr[12].ToString()) ? 0.00M : Convert.ToDecimal(dr[12].ToString()),
                                               CREDIT_MISC = string.IsNullOrEmpty(dr[13].ToString()) ? 0.00M : Convert.ToDecimal(dr[13].ToString()),
                                               CREDIT_AP = string.IsNullOrEmpty(dr[14].ToString()) ? 0.00M : Convert.ToDecimal(dr[14].ToString()),
                                               Reason = dr[4].ToString().TrimStart('\''),
                                               Purpose = dr[3].ToString().TrimStart('\''), //Purpose
                                               PaymentType = _IInvoiceView.BatchLoader_PaymentType,
                                               AccountNo = _IInvoiceView.BatchLoader_AccountNo.TrimStart('\''),
                                               InvoiceDate = string.IsNullOrEmpty(dr[1].ToString()) ? "" : dr[1].ToString(),
                                           }).ToList();

                _IInvoiceView.qryBatchLoaderList = _qryBatchLoaderContents.ToList();
                _IInvoiceView.CanUpload = true;
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
                _IInvoiceView.CanUpload = false;
            }
        }

        public void CreateBatchUpload_Hdr()
        {
            IList<qryInvoiceBUHdr> _qryInvoiceBUHdrs = new List<qryInvoiceBUHdr>();
            qryInvoiceBUHdr _qryInvoiceBUHdr = new qryInvoiceBUHdr();
            bool _CheckEror = false;
            string _RefNo = string.Empty;

            for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Where(a => !string.IsNullOrEmpty(a.Reference_No)).ToList().Count(); i++)
            {
                try
                {
                    int row = i + 1;
                    _IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.qryBatchLoaderList.Count);
                    _IInvoiceView.Upload_LoadingMessage = "Checking Details " + _IInvoiceView.Upload_LoadingValue.ToString() + " %";
                    _qryInvoiceBUHdr = new qryInvoiceBUHdr();
                    _qryInvoiceBUHdr.InvoiceType = "BU";
                    _qryInvoiceBUHdr.ReferenceNo = _IInvoiceView.qryBatchLoaderList[i].Reference_No;
                    //_qryInvoiceBUHdr.ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(item.Class_ID);
                    _qryInvoiceBUHdr.ClassIDDesc = _IInvoiceView.qryBatchLoaderList[i].Class_ID;
                    _qryInvoiceBUHdr.Status = "NEW";
                    _qryInvoiceBUHdr.VendorID = _IInvoiceView.qryBatchLoaderList[i].Vendor_ID;
                    _qryInvoiceBUHdr.VendorATC = _IInvoiceView.qryBatchLoaderList[i].Vendor_ATC;
                    //_qryInvoiceBUHdr.DeptCode = DeptCode;
                    _qryInvoiceBUHdr.AccountNumber = _IInvoiceView.qryBatchLoaderList[i].AccountNo;
                    _qryInvoiceBUHdr.PaymentType = _IInvoiceView.qryBatchLoaderList[i].PaymentType;
                    _qryInvoiceBUHdr.VendorBankAcctNo = _IInvoiceView.qryBatchLoaderList[i].Vendor_BankAccountNo;
                    _qryInvoiceBUHdr.AccountsDeptCode = _IInvoiceView.qryBatchLoaderList[i].Account_DeptCode;
                    _qryInvoiceBUHdr.CheckName = _IInvoiceView.qryBatchLoaderList[i].Vendor_CheckName;
                    _qryInvoiceBUHdr.Reason = _IInvoiceView.qryBatchLoaderList[i].Reason;
                    _qryInvoiceBUHdr.AmountDue = _IInvoiceView.qryBatchLoaderList[i].DEBIT_AMOUNT;
                    _qryInvoiceBUHdr.Disbursement = _IInvoiceView.qryBatchLoaderList[i].CREDIT_AP;
                    _qryInvoiceBUHdr.Purpose = _IInvoiceView.qryBatchLoaderList[i].Purpose; //Remarks is for Error

                    bool _IsRefnoRepeated = false;
                    if (string.IsNullOrEmpty(_RefNo))
                    {
                        _RefNo = _IInvoiceView.qryBatchLoaderList[i].Reference_No;
                    }
                    else
                    {
                        if (_RefNo == _IInvoiceView.qryBatchLoaderList[i].Reference_No)
                        {
                            _IsRefnoRepeated = true;
                        }
                        _RefNo = _IInvoiceView.qryBatchLoaderList[i].Reference_No;
                    }

                    _CheckEror = _ServiceUnit.InvoiceService.Invoice_BatchUpload_CheckUploadingDetails
                                    (_IInvoiceView.qryBatchLoaderList, _IInvoiceView.qryBatchLoaderList[i], i, _IsRefnoRepeated, _IInvoiceView.RefCompany.CompanyCode);

                }
                catch (Exception e)
                {
                    _qryInvoiceBUHdr.Remarks = e.Message;
                }
                _qryInvoiceBUHdrs.Add(_qryInvoiceBUHdr);
            }
            _IInvoiceView.qryInvoiceBUHdr = _qryInvoiceBUHdrs;

        }

        public void Read_APVSingleLoader()
        {
            try
            {
                _IInvoiceView.BGUpload_Percentage = 0;
                _IInvoiceView.BGUpload_Report_Message = "Reading and Extracting Excel Contents";
                _IInvoiceView.Dt = _ServiceUnit.InvoiceService.readExcelFileContents(_IInvoiceView.SourceFile);

                IList<qrySingleLoaderContents> _qrySingleLoaderContents = new List<qrySingleLoaderContents>();
                _qrySingleLoaderContents = (from DataRow dr in _IInvoiceView.Dt.Rows
                                            select new qrySingleLoaderContents()
                                            {
                                                AccountCode = dr[0].ToString(),
                                                AccountDesc = dr[1].ToString(),
                                                DepartmentCode = string.IsNullOrEmpty(dr[2].ToString()) ? "" : dr[2].ToString(),
                                                Debit = string.IsNullOrEmpty(dr[3].ToString()) ? 0.00M : Convert.ToDecimal(dr[3].ToString()),
                                                Credit = string.IsNullOrEmpty(dr[4].ToString()) ? 0.00M : Convert.ToDecimal(dr[4].ToString()),
                                                Note = string.IsNullOrEmpty(dr[5].ToString()) ? "" : dr[5].ToString()
                                            }).ToList();

                _IInvoiceView.BGUpload_Report_Message = "Correcting Account Descriptions";

                //Correcting Account desc
                IList<qrySingleLoaderContents> New_qrySingleLoaderContents_List = new List<qrySingleLoaderContents>();
                qrySingleLoaderContents New_qrySingleLoaderContents = new qrySingleLoaderContents();
                foreach (qrySingleLoaderContents item in _qrySingleLoaderContents)
                {
                    New_qrySingleLoaderContents = _ServiceUnit.InvoiceService.CheckAccountDescByAccountCode(item, _IInvoiceView.RefCompany.CompanyCode);
                }

                _IInvoiceView.qrySingleLoaderContents = _qrySingleLoaderContents.ToList();
                _IInvoiceView.CanUpload = true;
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanUpload = false;
            }
        }

        public void CanUpload_SingleLoader()
        {
            try
            {
                _IInvoiceView.BGUpload_Percentage = 0;
                _IInvoiceView.BGUpload_Report_Message = "Checking Single Loader Contents";

                for (int i = 0; i < _IInvoiceView.qrySingleLoaderContents.Count; i++)
                {
                    _IInvoiceView.CanUpload = _ServiceUnit.InvoiceService.CheckSingleLoader(_IInvoiceView.qrySingleLoaderContents[i]);
                }
                _IInvoiceView.BGUpload_Report_Message = "Uploading Loader";
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanUpload = false;
            }
        }

        public void GetInvoiceDateByInvoiceNo()
        {
            _IInvoiceView.NewTab_SelectedInvoiceDate = _ServiceUnit.InvoiceService.GetInvoiceDateByInvoiceNo(_IInvoiceView.NewTabSelected_InvoiceNo);
        }


        public void CanPrintAPV()
        {
            try
            {
                _IInvoiceView.CanPrint = _ServiceUnit.InvoiceService.CanPrintAPV(_IInvoiceView._InvoiceNo);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanPrint = false;
            }

        }

        public void GetAPVReport()
        {
            Report _Report = new Report();
            _Report = _ServiceUnit.InvoiceService.ReadAPVReport(_IInvoiceView._InvoiceNo, _IInvoiceView.User.EmpCode, _IInvoiceView.RefCompany);
            //_IWitholdingTaxReportView.RptDoc = _ServiceUnit.WitholdingTaxReportService.GetWitholdingTaxReport(_IWitholdingTaxReportView.qryTaxListingReport,
            //_IWitholdingTaxReportView.SelectedInvoiceTax,
            //_IWitholdingTaxReportView.RptDoc);
            _IInvoiceView.ReportName = _Report.ReportName;
            _IInvoiceView.WindowName = _Report.WindowName;
            _IInvoiceView.SelectionFormula = _Report.SelectionFormula;
            _IInvoiceView.FormulaFields = _Report.FormulaFields;
            _IInvoiceView.ParameterFields = _Report.ParameterFields;
        }

        public void CreateBUViaPR()
        {
            string GeneratedBatchNo = string.Empty;
            string _VendorID = string.Empty;

            for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
            {
                int row = i + 1;
                decimal Percentage = row / Convert.ToDecimal(_IInvoiceView.qryBatchLoaderList.Count);
                //_IInvoiceView.PBar_BatchUpload = Convert.ToInt32(Percentage * 100);
                //_IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors";

                _IInvoiceView.Upload_LoadingValue = Convert.ToInt32(Percentage * 100);
                _IInvoiceView.Upload_LoadingMessage = "Checking/Creating Vendors";

                _VendorID = _IInvoiceView.qryBatchLoaderList[i].Vendor_ID;
                if (string.IsNullOrEmpty(_VendorID))
                {
                    //Generate Temp Vendor
                    _VendorID = _ServiceUnit.InvoiceService.GenerateVendorID();
                    _IInvoiceView.qryBatchLoaderList[i].Vendor_ID = _VendorID;
                }

                _ServiceUnit.InvoiceService.CheckVendor_BatchUpload
                    (_VendorID, _IInvoiceView.qryBatchLoaderList[i].Vendor_CompanyName,
                     _IInvoiceView.EmpCode);
            }

            GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
            _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;

            for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
            {
                int row = i + 1;
                decimal Percentage = row / Convert.ToDecimal(_IInvoiceView.qryBatchLoaderList.Count);
                //_IInvoiceView.BGUpload_Percentage = Convert.ToInt32(Percentage);
                //_IInvoiceView.PBar_BatchUpload = Convert.ToInt32(Percentage * 100);
                //_IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls";
                _IInvoiceView.Upload_LoadingValue = Convert.ToInt32(Percentage * 100);
                _IInvoiceView.Upload_LoadingMessage = "Creating Invoice Hdrs & Dtls";

                _ServiceUnit.InvoiceService.CreateBatchUpload_ViaPR(_IInvoiceView.qryBatchLoaderList[i], _IInvoiceView.EmpCode,
                                                                    GeneratedBatchNo, _IInvoiceView.RefCompany.CompanyCode,
                                                                    _IInvoiceView.TblEmployee.DeptCode, _IInvoiceView.APV_FilesServerPath,
                                                                    _IInvoiceView.PR_FilesServerPath);
            }
        }

        public void MegaVoidSelectedAPV()
        {
            for (int i = 0; i < _IInvoiceView.InvoiceList_ForVoid.Count; i++)
            {
                int row = i + 1;
                _IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.InvoiceList_ForVoid.Count);
                _IInvoiceView.Upload_LoadingMessage = "Mega Voiding Selected APV " + _IInvoiceView.Upload_LoadingValue + " %";
                //_ServiceUnit.InvoiceService.VoidSelectedAPV(_IInvoiceView.InvoiceList_ForVoid[i]);
                List<string> PaymentNoList = new List<string>();
                PaymentNoList = _ServiceUnit.InvoiceService.GetPaymentListByInvoiceNo(_IInvoiceView.InvoiceList_ForVoid[i]);
                foreach (string PaymentNo in PaymentNoList)
                {
                    _ServiceUnit.InvoiceService.VoidPayment(PaymentNo, _IInvoiceView.EmpCode);
                }
                _ServiceUnit.InvoiceService.VoidInvoiceByInvoiceNo(_IInvoiceView.InvoiceList_ForVoid[i], _IInvoiceView.EmpCode, _IInvoiceView.qryVoidAPVCriteria.Status);
            }
        }

        public void CancelSelectedPostedAPV()
        {
            for (int i = 0; i < _IInvoiceView.InvoiceList_ForVoid.Count; i++)
            {
                int row = i + 1;
                _IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.InvoiceList_ForVoid.Count);
                _IInvoiceView.Upload_LoadingMessage = "Cancelling Selected APV " + _IInvoiceView.Upload_LoadingValue + " %";
                //_ServiceUnit.InvoiceService.VoidSelectedAPV(_IInvoiceView.InvoiceList_ForVoid[i]);
                string _PaymentNo = string.Empty;
                _ServiceUnit.InvoiceService.CancelPostedAPV(_IInvoiceView.InvoiceList_ForVoid[i], _IInvoiceView.EmpCode);
                //_PaymentNo = _ServiceUnit.InvoiceService.GetPaymentNoByInvoiceNo(_IInvoiceView.InvoiceList_ForVoid[i]);
                //_ServiceUnit.InvoiceService.VoidPayment(_PaymentNo, _IInvoiceView.EmpCode);
                //_ServiceUnit.InvoiceService.VoidInvoiceByInvoiceNo(_IInvoiceView.InvoiceList_ForVoid[i], _IInvoiceView.EmpCode, _IInvoiceView.qryVoidAPVCriteria.Status);
            }
        }

        public void VoidSelectedAPV()
        {
            for (int i = 0; i < _IInvoiceView.InvoiceList_ForVoid.Count; i++)
            {
                int row = i + 1;
                _IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.InvoiceList_ForVoid.Count);
                _IInvoiceView.Upload_LoadingMessage = "Voiding Selected APV " + _IInvoiceView.Upload_LoadingValue + " %";
                //_ServiceUnit.InvoiceService.VoidSelectedAPV(_IInvoiceView.InvoiceList_ForVoid[i]);
                string _PaymentNo = string.Empty;
                _ServiceUnit.InvoiceService.VoidSelectedNewAPVByAPVNo(_IInvoiceView.InvoiceList_ForVoid[i], _IInvoiceView.EmpCode);
                //_PaymentNo = _ServiceUnit.InvoiceService.GetPaymentNoByInvoiceNo(_IInvoiceView.InvoiceList_ForVoid[i]);
                //_ServiceUnit.InvoiceService.VoidPayment(_PaymentNo, _IInvoiceView.EmpCode);
                //_ServiceUnit.InvoiceService.VoidInvoiceByInvoiceNo(_IInvoiceView.InvoiceList_ForVoid[i], _IInvoiceView.EmpCode, _IInvoiceView.qryVoidAPVCriteria.Status);
            }
        }

        public void GetNewCSPList()
        {
            IList<qryCSPList> _qryCSPList = new List<qryCSPList>();
            _qryCSPList = _ServiceUnit.InvoiceService.GetNewCSPList(_IInvoiceView.qryReadPRUploadedBatchCriteria);

            if (_qryCSPList != null && _qryCSPList.Count > 0)
            {
                for (int i = 0; i < _qryCSPList.Count; i++)
                {
                    try
                    {
                        int row = i + 1;
                        //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                        _IInvoiceView.LookUp_LoadingMessage = "Checking Selected Billing no. " + ((row * 100) / _qryCSPList.Count) + " %";
                        _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateCSP(_qryCSPList[i].BillingNo, _qryCSPList[i].VendorID, _qryCSPList[i].AmountDue);

                    }
                    catch (Exception e)
                    {
                        _qryCSPList[i].Remarks = e.Message;
                    }
                }
            }
            _IInvoiceView.qryCSPList = _qryCSPList;
        }

        public void CreateCSP()
        {
            for (int i = 0; i < _IInvoiceView.SelectedTrxInAPVBatch.Count; i++)
            {
                int rows = i + 1;
                //_IInvoiceView.Upload_LoadingValue = ((rows * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                _IInvoiceView.Upload_LoadingMessage = "Saving Selected Billing no. " + ((rows * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count) + " %";
                _ServiceUnit.InvoiceService.CreateCSP(_IInvoiceView.SelectedTrxInAPVBatch[i], _IInvoiceView.TblEmployee,
                                                      _IInvoiceView.BatchLoader_PaymentType, _IInvoiceView.BatchLoader_AccountNo,
                                                      _IInvoiceView.EmpCode, _IInvoiceView.BU_APVDate);
                SaveTransmittalReportToServer(_IInvoiceView.CSPTransmittalRpt_Path, "CSP");
            }
        }

        public void CanCreateCSP()
        {
            try
            {

                for (int i = 0; i < _IInvoiceView.SelectedTrxInAPVBatch.Count; i++)
                {
                    if (_ServiceUnit.InvoiceService.CheckCSPBatch(_IInvoiceView.SelectedTrxInAPVBatch[i]))
                    {
                        throw new Exception("Unable to save. Batch is already uploaded!");
                    }

                    int rows = i + 1;
                    //_IInvoiceView.Upload_LoadingValue = ((rows * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                    _IInvoiceView.Upload_LoadingMessage = "Checking Selected Billing no. " + ((rows * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count) + " %";
                    //_IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateCSP(_IInvoiceView.SelectedTrxInAPVBatch[i]);
                    for (int row = 0; row < _IInvoiceView.qryCSPList.Count; row++)
                    {
                        if (_IInvoiceView.SelectedTrxInAPVBatch[i] == _IInvoiceView.qryCSPList[row].BillingNo)
                        {
                            if (!string.IsNullOrEmpty(_IInvoiceView.qryCSPList[row].Remarks) || (_IInvoiceView.IsNoTransmittalReport && _IInvoiceView.RefCompany.CompanyCode.Equals("TSPLP")))
                            {
                                throw new Exception("Unable to save. Selected Billing no has an error.");
                            }
                        }
                    }
                }
                _IInvoiceView.CanCreate = true;
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CanCreate_WithChkBox()
        {
            try
            {
                for (int i = 0; i < _IInvoiceView.SelectedTrxInAPVBatch.Count; i++)
                {
                    int rows = i + 1;
                    //_IInvoiceView.Upload_LoadingValue = ((rows * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                    _IInvoiceView.Upload_LoadingMessage = "Checking Other Payables Details " + ((rows * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count) + " %";
                    //_IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateCSP(_IInvoiceView.SelectedTrxInAPVBatch[i]);
                    for (int row = 0; row < _IInvoiceView.qryInvoiceBUHdr.Count; row++)
                    {
                        if (_IInvoiceView.SelectedTrxInAPVBatch[i] == _IInvoiceView.qryInvoiceBUHdr[row].ReferenceNo)
                        {
                            _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateOP(_IInvoiceView.qryInvoiceBUHdr[row]);
                            break;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanCreate = false;
            }
        }

        public void Create_WithChkBox()
        {
            string GeneratedBatchNo = string.Empty;
            string _VendorID = string.Empty;
            for (int x = 0; x < _IInvoiceView.SelectedTrxInAPVBatch.Count; x++)
            {
                for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
                {
                    if (_IInvoiceView.SelectedTrxInAPVBatch[x] == _IInvoiceView.qryBatchLoaderList[i].Reference_No)
                    {
                        int row = i + 1;
                        decimal Percentage = row / Convert.ToDecimal(_IInvoiceView.qryBatchLoaderList.Count);
                        _IInvoiceView.PBar_BatchUpload = Convert.ToInt32(Percentage * 100);
                        _IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors";

                        _VendorID = _IInvoiceView.qryBatchLoaderList[i].Vendor_ID;
                        if (string.IsNullOrEmpty(_VendorID))
                        {
                            //Generate Temp Vendor
                            _VendorID = _ServiceUnit.InvoiceService.GenerateVendorID();
                            _IInvoiceView.qryBatchLoaderList[i].Vendor_ID = _VendorID;
                        }

                        _ServiceUnit.InvoiceService.CheckVendor_BatchUpload
                            (_VendorID, _IInvoiceView.qryBatchLoaderList[i].Vendor_CompanyName,
                             _IInvoiceView.EmpCode);
                        break;
                    }
                }
            }

            GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
            _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;

            for (int x = 0; x < _IInvoiceView.SelectedTrxInAPVBatch.Count; x++)
            {
                for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
                {
                    if (_IInvoiceView.SelectedTrxInAPVBatch[x] == _IInvoiceView.qryBatchLoaderList[i].Reference_No)
                    {
                        int row = i + 1;
                        decimal Percentage = row / Convert.ToDecimal(_IInvoiceView.qryBatchLoaderList.Count);
                        _IInvoiceView.BGUpload_Percentage = Convert.ToInt32(Percentage);
                        _IInvoiceView.PBar_BatchUpload = Convert.ToInt32(Percentage * 100);
                        _IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls";

                        _ServiceUnit.InvoiceService.CreateBatchUpload_ViaPR(_IInvoiceView.qryBatchLoaderList[i], _IInvoiceView.EmpCode,
                                                                            GeneratedBatchNo, _IInvoiceView.RefCompany.CompanyCode,
                                                                            _IInvoiceView.TblEmployee.DeptCode, _IInvoiceView.APV_FilesServerPath,
                                                                            _IInvoiceView.PR_FilesServerPath);
                        break;
                    }
                }
            }
        }

        public void GetPaymentDetails()
        {
            _IInvoiceView.qryPaymentDetails = _ServiceUnit.InvoiceService.GetPaymentDetailsByAPVNo(_IInvoiceView.SelectedInvoiceParameter);
        }

        public void CreatePrepaymentExpense()
        {
            _ServiceUnit.InvoiceService.CreatePrepaymentExpense(_IInvoiceView.SelectedPrepaymentExpAcctCode, _IInvoiceView.SelectedInvoiceParameter);
        }

        public void GetNewROPList()
        {
            IList<qryROPList> _qryROPList = new List<qryROPList>();
            _qryROPList = _ServiceUnit.InvoiceService.GetNewROPList(_IInvoiceView.qryReadPRUploadedBatchCriteria);

            if (_qryROPList != null && _qryROPList.Count > 0)
            {
                for (int i = 0; i < _qryROPList.Count; i++)
                {
                    try
                    {
                        int row = i + 1;
                        //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                        _IInvoiceView.LookUp_LoadingMessage = "Checking ROP List " + ((row * 100) / _qryROPList.Count) + " %";
                        _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateROP(_qryROPList[i]);
                    }
                    catch (Exception e)
                    {
                        _qryROPList[i].Error = e.Message;
                    }
                }
            }
            _IInvoiceView.qryROPList = _qryROPList;
        }


        public void CanCreateROP()
        {
            try
            {
                //DirectoryInfo _ROPTransmittalRptDirectory = new DirectoryInfo(_IInvoiceView.ROPTransmittalRpt_Path);

                //var exts = new string[] { "*" + _IInvoiceView.SelectedBatchName + "*.*" };

                //List<FileInfo> FileList = new List<FileInfo>();
                //FileList = exts.SelectMany(ext => _ROPTransmittalRptDirectory.GetFiles(ext.ToUpper(), SearchOption.AllDirectories)).OrderBy(a => a.LastWriteTime).ToList();

                //if (FileList.Count <= 0 || string.IsNullOrEmpty(_IInvoiceView.SelectedBatchName))
                //{
                //    throw new Exception("Process Sheet/Transmittal Report Not Found.");
                //}

                //if (_IInvoiceView.IsNoTransmittalReport && _IInvoiceView.RefCompany.CompanyCode != "TSPLP")
                //{
                //    throw new Exception("Process Sheet/Transmittal Report Not Found.");
                //}

                IList<string> ROPReferenceListByBatchName = new List<string>();
                ROPReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "ROP");

                for (int i = 0; i < ROPReferenceListByBatchName.Count; i++)
                {
                    int rows = i + 1;
                    _IInvoiceView.Upload_LoadingMessage = "Checking Selected ROP " + ((rows * 100) / ROPReferenceListByBatchName.Count) + " %";
                    for (int row = 0; row < _IInvoiceView.qryROPList.Count; row++)
                    {
                        if (ROPReferenceListByBatchName[i] == _IInvoiceView.qryROPList[row].ReferenceNo)
                        {
                            if (!string.IsNullOrEmpty(_IInvoiceView.qryROPList[row].Error) || _IInvoiceView.IsNoTransmittalReport)
                            {
                                throw new Exception("Unable to save. Selected ROP has an error.");
                            }
                        }
                    }
                }
                _IInvoiceView.CanCreate = true;
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CreateROP()
        {
            string _BatchXRefNo = string.Empty;
            try
            {
                string GeneratedBatchNo = string.Empty;
                string _VendorID = string.Empty;
                //for (int RefNo = 0; RefNo < _IInvoiceView.SelectedTrxInAPVBatch.Count; RefNo++)
                //{
                IList<string> ROPReferenceListByBatchName = new List<string>();
                ROPReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "ROP");

                for (int RefNo = 0; RefNo < ROPReferenceListByBatchName.Count; RefNo++)
                {
                    for (int i = 0; i < _IInvoiceView.qryROPList.Count; i++)
                    {
                        if (ROPReferenceListByBatchName[RefNo] == _IInvoiceView.qryROPList[i].ReferenceNo)
                        {
                            int row = RefNo + 1;
                            decimal Percentage = row / Convert.ToDecimal(ROPReferenceListByBatchName.Count);
                            _IInvoiceView.PBar_BatchUpload = 0;
                            _IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors " + Convert.ToInt32(Percentage * 100);

                            _VendorID = _IInvoiceView.qryROPList[i].VendorID;

                            //if (string.IsNullOrEmpty(_VendorID))
                            //{
                            //    //Generate Temp Vendor
                            //    //_VendorID = _ServiceUnit.InvoiceService.GenerateVendorID();

                            //}
                            _ServiceUnit.InvoiceService.CheckVendor_TempVendor(ref _VendorID, _IInvoiceView.qryROPList[i].VendorName,
                          _IInvoiceView.EmpCode);
                            _IInvoiceView.qryROPList[i].VendorID = _VendorID;

                            if (!string.IsNullOrEmpty(_IInvoiceView.qryROPList[i].BankAccountNumber)
                                && !string.IsNullOrEmpty(_IInvoiceView.qryROPList[i].BankCode))
                            {
                                if (_IInvoiceView.qryROPList[i].BankCode != "104")
                                {
                                    _ServiceUnit.InvoiceService.CreateBankAccount(_IInvoiceView.qryROPList[i].VendorID, _IInvoiceView.qryROPList[i].BankCode,
                                                                              _IInvoiceView.qryROPList[i].BankAccountNumber, _IInvoiceView.EmpCode);
                                }
                            }

                            _IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls " + Convert.ToInt32(Percentage * 100);

                            qryBatchLoaderContents _qryBatchLoaderContents = new qryBatchLoaderContents();
                            _qryBatchLoaderContents.Vendor_ID = _IInvoiceView.qryROPList[i].VendorID;
                            _qryBatchLoaderContents.Reference_No = _IInvoiceView.qryROPList[i].ReferenceNo;
                            _qryBatchLoaderContents.Vendor_CompanyName = _IInvoiceView.qryROPList[i].VendorName;
                            _qryBatchLoaderContents.Class_ID = "ROP";
                            _qryBatchLoaderContents.Vendor_CheckName = _IInvoiceView.qryROPList[i].CheckName;
                            _qryBatchLoaderContents.Vendor_ATC = "";
                            _qryBatchLoaderContents.Vendor_BankAccountNo = _IInvoiceView.qryROPList[i].BankAccountNumber; // "";
                            _qryBatchLoaderContents.Account_DeptCode = _IInvoiceView.qryROPList[i].AccountDeptCode;
                            _qryBatchLoaderContents.DEBIT_AMOUNT = _IInvoiceView.qryROPList[i].DebitAmount;
                            _qryBatchLoaderContents.DEBIT_INPUT = _IInvoiceView.qryROPList[i].DebitInput;
                            _qryBatchLoaderContents.CREDIT_WTAX = _IInvoiceView.qryROPList[i].CreditWtax;
                            _qryBatchLoaderContents.CREDIT_MISC = _IInvoiceView.qryROPList[i].CreditMisc;
                            _qryBatchLoaderContents.CREDIT_AP = _IInvoiceView.qryROPList[i].CreditAP;
                            _qryBatchLoaderContents.Reason = _IInvoiceView.qryROPList[i].Reason;
                            _qryBatchLoaderContents.Purpose = _IInvoiceView.qryROPList[i].Remarks;
                            _qryBatchLoaderContents.AccountNo = "105270004162";
                            switch (_IInvoiceView.qryROPList[i].BankCode)
                            {
                                case "104":
                                    _qryBatchLoaderContents.PaymentType = 1;
                                    break;
                                default:
                                    _qryBatchLoaderContents.PaymentType = 2;
                                    break;
                            }

                            CreateVendorContact(_IInvoiceView.qryROPList[i].ReferenceNo, _VendorID);
                            //_qryBatchLoaderContents.PaymentType = _IInvoiceView.BatchLoader_PaymentType;
                            //_qryBatchLoaderContents.AccountNo = _IInvoiceView.BatchLoader_AccountNo;

                            if (string.IsNullOrEmpty(GeneratedBatchNo))
                            {
                                GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
                                _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;
                            }
                             
                            _BatchXRefNo = _IInvoiceView.qryROPList[i].BatchName + " - " + _IInvoiceView.qryROPList[i].ReferenceNo;

                            _ServiceUnit.InvoiceService.CreateBatchUpload(_qryBatchLoaderContents,
                                _IInvoiceView.EmpCode, GeneratedBatchNo,
                                _IInvoiceView.RefCompany.CompanyCode,
                                _IInvoiceView.TblEmployee.DeptCode);

                            break;
                        }
                    }
                }

                SaveTransmittalReportToServer(_IInvoiceView.ROPTransmittalRpt_Path, "ROP");
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(_BatchXRefNo + " - " + e.Message, false);
            }

        }

        public void GetCSVTransmittalReport()
        {
            DirectoryInfo _CSVTransmittalRptDirectory = new DirectoryInfo(_IInvoiceView.CSVTransmittalRpt_Path);

            var exts = new string[] { "*" + _IInvoiceView.SelectedBatchName + "*.*" };

            try
            {
                List<FileInfo> FileList = new List<FileInfo>();
                FileList = exts.SelectMany(ext => _CSVTransmittalRptDirectory.GetFiles(ext.ToUpper(), SearchOption.AllDirectories)).OrderBy(a => a.LastWriteTime).ToList();

                if (FileList.Count <= 0 || string.IsNullOrEmpty(_IInvoiceView.SelectedBatchName))
                {
                    throw new Exception("Process Sheet/Transmittal Report Not Found.");
                }
                foreach (FileInfo item in FileList)
                {
                    File.Copy(item.FullName, _IInvoiceView.CSVTransmittalRPT_Localpath + ' ' + item.Name, true);
                    System.Diagnostics.Process.Start(_IInvoiceView.CSVTransmittalRPT_Localpath + ' ' + item.Name);
                }
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CanEdit()
        {
            try
            {
                _IInvoiceView.CanEdit = _ServiceUnit.InvoiceService.CanEdit(_IInvoiceView.OnEditingAPVNo);
            }
            catch (Exception ex)
            {
                _IInvoiceView.CanEdit = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void ClearOnPosting()
        {
            _ServiceUnit.InvoiceService.ClearOnPosting();
        }

        public void InsertOnEditing()
        {
            _ServiceUnit.InvoiceService.InsertOnEditing(_IInvoiceView._InvoiceNo, _IInvoiceView.EmpCode);
        }

        public void RemoveAPVOnEditingByAPVNo()
        {
            _ServiceUnit.InvoiceService.RemoveAPVOnEditing(_IInvoiceView.OnEditingAPVNo);
        }

        public void RemoveAPVOnEditingByUser()
        {
            _ServiceUnit.InvoiceService.RemoveAPVOnEditingByUser(_IInvoiceView.EmpCode);
        }

        public void GetNewCSVList()
        {
            IList<qryCSVList> _qryCSVList = new List<qryCSVList>();
            _qryCSVList = _ServiceUnit.InvoiceService.GetNewCSVList(_IInvoiceView.qryReadPRUploadedBatchCriteria);

            if (_qryCSVList != null && _qryCSVList.Count > 0)
            {
                for (int i = 0; i < _qryCSVList.Count; i++)
                {
                    if (_qryCSVList[i].AmountDue <= 0)
                    {
                        this.NotifyInterface("Selected batch has 0 Amount. Please contact Claims to Re-endorse this batch.", false);
                        return;
                    }
                    try
                    {
                        int row = i + 1;
                        //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                        _IInvoiceView.LookUp_LoadingMessage = "Checking CSV List " + ((row * 100) / _qryCSVList.Count) + " %";
                        _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateCSV(_qryCSVList[i], _IInvoiceView.RefCompany);
                    }
                    catch (Exception e)
                    {
                        _qryCSVList[i].Error = e.Message;
                    }
                }
            }
            _IInvoiceView.qryCSVList = _qryCSVList;
        }

        public void GetNewCSVFinanceList()
        {
            IList<qryCSVList> _qryCSVList = new List<qryCSVList>();
            _qryCSVList = _ServiceUnit.InvoiceService.GetNewCSVFinanceList(_IInvoiceView.qryReadPRUploadedBatchCriteria);

            if (_qryCSVList != null && _qryCSVList.Count > 0)
            {
                for (int i = 0; i < _qryCSVList.Count; i++)
                {
                    if (_qryCSVList[i].AmountDue <= 0)
                    {
                        this.NotifyInterface("Selected batch has 0 Amount. Please contact Claims to Re-endorse this batch.", false);
                        return;
                    }
                    try
                    {
                        int row = i + 1;
                        //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                        _IInvoiceView.LookUp_LoadingMessage = "Checking CSV List " + ((row * 100) / _qryCSVList.Count) + " %";
                        _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateCSVFinance(_qryCSVList[i]);
                    }
                    catch (Exception e)
                    {
                        _qryCSVList[i].Error = e.Message;
                    }
                }
            }
            _IInvoiceView.qryCSVList = _qryCSVList;
        }

        public void CreateNewCSV()
        {
            string _BatchXRefNo = string.Empty;
            try
            {
                string GeneratedBatchNo = string.Empty;
                string _VendorID = string.Empty;
                //for (int RefNo = 0; RefNo < _IInvoiceView.SelectedTrxInAPVBatch.Count; RefNo++)
                //{
                IList<string> CSVReferenceListByBatchName = new List<string>();
                CSVReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "CSV");

                for (int RefNo = 0; RefNo < CSVReferenceListByBatchName.Count; RefNo++)
                {
                    for (int i = 0; i < _IInvoiceView.qryCSVList.Count; i++)
                    {
                        if (CSVReferenceListByBatchName[RefNo] == _IInvoiceView.qryCSVList[i].ReferenceNo)
                        {
                            int row = RefNo + 1;
                            decimal Percentage = row / Convert.ToDecimal(CSVReferenceListByBatchName.Count);
                            _IInvoiceView.PBar_BatchUpload = 0;
                            _IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors " + Convert.ToInt32(Percentage * 100);

                            _VendorID = _IInvoiceView.qryCSVList[i].VendorID;

                            _ServiceUnit.InvoiceService.CheckVendor_TempVendor(ref _VendorID, _IInvoiceView.qryCSVList[i].VendorName,
                          _IInvoiceView.EmpCode);
                            _IInvoiceView.qryCSVList[i].VendorID = _VendorID;

                            if (!string.IsNullOrEmpty(_IInvoiceView.qryCSVList[i].BankAccountNumber)
                                && !string.IsNullOrEmpty(_IInvoiceView.qryCSVList[i].BankCode))
                            {
                                _ServiceUnit.InvoiceService.CreateBankAccount(_IInvoiceView.qryCSVList[i].VendorID, _IInvoiceView.qryCSVList[i].BankCode,
                                                                              _IInvoiceView.qryCSVList[i].BankAccountNumber, _IInvoiceView.EmpCode);
                            }

                            _IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls " + Convert.ToInt32(Percentage * 100);

                            qryBatchLoaderContents _qryBatchLoaderContents = new qryBatchLoaderContents();
                            _qryBatchLoaderContents.Vendor_ID = _IInvoiceView.qryCSVList[i].VendorID;
                            _qryBatchLoaderContents.Reference_No = _IInvoiceView.qryCSVList[i].ReferenceNo;
                            _qryBatchLoaderContents.Vendor_CompanyName = _IInvoiceView.qryCSVList[i].VendorName;
                            _qryBatchLoaderContents.Class_ID = "CSV";
                            _qryBatchLoaderContents.Vendor_CheckName = _IInvoiceView.qryCSVList[i].CheckName;
                            _qryBatchLoaderContents.Vendor_ATC = "";
                            _qryBatchLoaderContents.Vendor_BankAccountNo = _IInvoiceView.qryCSVList[i].BankAccountNumber;
                            _qryBatchLoaderContents.Account_DeptCode = _IInvoiceView.qryCSVList[i].AccountDeptCode;
                            _qryBatchLoaderContents.DEBIT_AMOUNT = _IInvoiceView.qryCSVList[i].DebitAmount;
                            _qryBatchLoaderContents.DEBIT_INPUT = _IInvoiceView.qryCSVList[i].DebitInput;
                            _qryBatchLoaderContents.CREDIT_WTAX = _IInvoiceView.qryCSVList[i].CreditWtax;
                            _qryBatchLoaderContents.CREDIT_MISC = _IInvoiceView.qryCSVList[i].CreditMisc;
                            _qryBatchLoaderContents.CREDIT_AP = _IInvoiceView.qryCSVList[i].CreditAP;
                            _qryBatchLoaderContents.Reason = _IInvoiceView.qryCSVList[i].Reason;
                            _qryBatchLoaderContents.Purpose = _IInvoiceView.qryCSVList[i].Remarks;
                            _qryBatchLoaderContents.AccountNo = "105270004162";
                            switch (_IInvoiceView.qryCSVList[i].BankCode)
                            {
                                case "104":
                                    _qryBatchLoaderContents.PaymentType = 3;
                                    break;
                                default:
                                    _qryBatchLoaderContents.PaymentType = 2;
                                    break;
                            }
                            //_qryBatchLoaderContents.PaymentType = _IInvoiceView.BatchLoader_PaymentType;
                            //_qryBatchLoaderContents.AccountNo = _IInvoiceView.BatchLoader_AccountNo;

                            if (string.IsNullOrEmpty(GeneratedBatchNo))
                            {
                                GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
                                _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;
                            }
                            CreateVendorContact(_IInvoiceView.qryCSVList[i].ReferenceNo, _VendorID);

                            _BatchXRefNo = _IInvoiceView.qryCSVList[i].BatchName + " - " + _IInvoiceView.qryCSVList[i].ReferenceNo;

                            if (_IInvoiceView.RefCompany.CompanyCode.ToUpper().Equals("TSPLP"))
                            {
                                _ServiceUnit.InvoiceService.CreateCSVFinancebyBatch(_qryBatchLoaderContents,
                              _IInvoiceView.EmpCode, GeneratedBatchNo,
                              _IInvoiceView.TblEmployee.DeptCode);
                            }
                            else
                            {
                                _ServiceUnit.InvoiceService.CreateBatchUpload(_qryBatchLoaderContents,
                                _IInvoiceView.EmpCode, GeneratedBatchNo,
                                _IInvoiceView.RefCompany.CompanyCode,
                                _IInvoiceView.TblEmployee.DeptCode);
                            }

                            break;
                        }
                    }
                }

                SaveTransmittalReportToServer(_IInvoiceView.CSVTransmittalRpt_Path, "CSV");
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(_BatchXRefNo + " - " + e.Message, false);
            }
        }

        public void CreateNewCSVFinance()
        {
            string _BatchXRefNo = string.Empty;
            try
            {
                string GeneratedBatchNo = string.Empty;
                string _VendorID = string.Empty;
                //for (int RefNo = 0; RefNo < _IInvoiceView.SelectedTrxInAPVBatch.Count; RefNo++)
                //{
                IList<string> CSVReferenceListByBatchName = new List<string>();
                CSVReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "CSV2");

                for (int RefNo = 0; RefNo < CSVReferenceListByBatchName.Count; RefNo++)
                {
                    for (int i = 0; i < _IInvoiceView.qryCSVList.Count; i++)
                    {
                        if (CSVReferenceListByBatchName[RefNo] == _IInvoiceView.qryCSVList[i].ReferenceNo)
                        {
                            int row = RefNo + 1;
                            decimal Percentage = row / Convert.ToDecimal(CSVReferenceListByBatchName.Count);
                            _IInvoiceView.PBar_BatchUpload = 0;
                            _IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors " + Convert.ToInt32(Percentage * 100);

                            _VendorID = _IInvoiceView.qryCSVList[i].VendorID;

                            _ServiceUnit.InvoiceService.CheckVendor_TempVendor(ref _VendorID, _IInvoiceView.qryCSVList[i].VendorName,
                          _IInvoiceView.EmpCode);
                            _IInvoiceView.qryCSVList[i].VendorID = _VendorID;

                            CreateVendorContact(_IInvoiceView.qryCSVList[i].ReferenceNo, _VendorID);

                            if (!string.IsNullOrEmpty(_IInvoiceView.qryCSVList[i].BankAccountNumber)
                                && !string.IsNullOrEmpty(_IInvoiceView.qryCSVList[i].BankCode))
                            {
                                _ServiceUnit.InvoiceService.CreateBankAccount(_IInvoiceView.qryCSVList[i].VendorID, _IInvoiceView.qryCSVList[i].BankCode,
                                                                              _IInvoiceView.qryCSVList[i].BankAccountNumber, _IInvoiceView.EmpCode);
                            }

                            _IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls " + Convert.ToInt32(Percentage * 100);

                            qryBatchLoaderContents _qryBatchLoaderContents = new qryBatchLoaderContents();
                            _qryBatchLoaderContents.Vendor_ID = _IInvoiceView.qryCSVList[i].VendorID;
                            _qryBatchLoaderContents.Reference_No = _IInvoiceView.qryCSVList[i].ReferenceNo;
                            _qryBatchLoaderContents.Vendor_CompanyName = _IInvoiceView.qryCSVList[i].VendorName;
                            _qryBatchLoaderContents.Class_ID = "CSV2";
                            _qryBatchLoaderContents.Vendor_CheckName = _IInvoiceView.qryCSVList[i].CheckName;
                            _qryBatchLoaderContents.Vendor_ATC = "";
                            _qryBatchLoaderContents.Vendor_BankAccountNo = _IInvoiceView.qryCSVList[i].BankAccountNumber;
                            _qryBatchLoaderContents.Account_DeptCode = _IInvoiceView.qryCSVList[i].AccountDeptCode;
                            _qryBatchLoaderContents.DEBIT_AMOUNT = _IInvoiceView.qryCSVList[i].DebitAmount;
                            _qryBatchLoaderContents.DEBIT_INPUT = _IInvoiceView.qryCSVList[i].DebitInput;
                            _qryBatchLoaderContents.CREDIT_WTAX = _IInvoiceView.qryCSVList[i].CreditWtax;
                            _qryBatchLoaderContents.CREDIT_MISC = _IInvoiceView.qryCSVList[i].CreditMisc;
                            _qryBatchLoaderContents.CREDIT_AP = _IInvoiceView.qryCSVList[i].CreditAP;
                            _qryBatchLoaderContents.Reason = _IInvoiceView.qryCSVList[i].Reason;
                            _qryBatchLoaderContents.Purpose = _IInvoiceView.qryCSVList[i].Remarks;
                            _qryBatchLoaderContents.AccountNo = "105270004162";
                            switch (_IInvoiceView.qryCSVList[i].BankCode)
                            {
                                case "104":
                                    _qryBatchLoaderContents.PaymentType = 3;
                                    break;
                                default:
                                    _qryBatchLoaderContents.PaymentType = 2;
                                    break;
                            }
                            //_qryBatchLoaderContents.PaymentType = _IInvoiceView.BatchLoader_PaymentType;
                            //_qryBatchLoaderContents.AccountNo = _IInvoiceView.BatchLoader_AccountNo;

                            if (string.IsNullOrEmpty(GeneratedBatchNo))
                            {
                                GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
                                _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;
                            }

                            _BatchXRefNo = _IInvoiceView.qryCSVList[i].BatchName + " - " + _IInvoiceView.qryCSVList[i].ReferenceNo;

                            _ServiceUnit.InvoiceService.CreateCSVFinancebyBatch(_qryBatchLoaderContents,
                                _IInvoiceView.EmpCode, GeneratedBatchNo,
                                _IInvoiceView.TblEmployee.DeptCode);

                            break;
                        }
                    }
                }

                SaveTransmittalReportToServer(_IInvoiceView.CSVTransmittalRpt_Path, "CSV2");
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(_BatchXRefNo + " - " + e.Message, false);
            }
        }

        public void CanCreateCSV()
        {
            try
            {
                IList<string> SelectedReferenceListByBatchName = new List<string>();
                SelectedReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "CSV");

                if (_IInvoiceView.IsNoTransmittalReport)
                {
                    throw new Exception("Process Sheet/Transmittal Report Not Found.");
                }

                for (int i = 0; i < SelectedReferenceListByBatchName.Count; i++)
                {
                    int rows = i + 1;
                    _IInvoiceView.Upload_LoadingMessage = "Checking Selected CSV " + ((rows * 100) / SelectedReferenceListByBatchName.Count) + " %";
                    for (int row = 0; row < _IInvoiceView.qryCSVList.Count; row++)
                    {
                        if (SelectedReferenceListByBatchName[i] == _IInvoiceView.qryCSVList[row].ReferenceNo)
                        {
                            if (!string.IsNullOrEmpty(_IInvoiceView.qryCSVList[row].Error) || _IInvoiceView.IsNoTransmittalReport)
                            {
                                throw new Exception("Unable to save. Selected CSV has an error.");
                            }
                        }
                    }
                }
                _IInvoiceView.CanCreate = true;
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void GetNewCABList()
        {
            IList<qryCABList> _qryCABList = new List<qryCABList>();
            _qryCABList = _ServiceUnit.InvoiceService.GetNewCABList(_IInvoiceView.qryReadPRUploadedBatchCriteria);

            if (_qryCABList != null && _qryCABList.Count > 0)
            {
                for (int i = 0; i < _qryCABList.Count; i++)
                {
                    if (_qryCABList[i].AmountDue <= 0)
                    {
                        this.NotifyInterface("Selected batch has 0 Amount. Please contact Claims to Re-endorse this batch.", false);
                        return;
                    }

                    try
                    {
                        int row = i + 1;
                        //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                        _IInvoiceView.LookUp_LoadingMessage = "Checking CAB/ECAB/ADB List " + ((row * 100) / _qryCABList.Count) + " %";
                        _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateCAB(_qryCABList[i], _IInvoiceView.RefCompany);
                    }
                    catch (Exception e)
                    {
                        _qryCABList[i].Error = e.Message;
                    }
                }
            }

            _IInvoiceView.qryCABList = _qryCABList;
        }

        public void GetNewUSBList()
        {
            IList<qryUSBList> _qryUSBList = new List<qryUSBList>();
            _qryUSBList = _ServiceUnit.InvoiceService.GetNewUSBList(_IInvoiceView.qryReadPRUploadedBatchCriteria);

            if (_qryUSBList != null && _qryUSBList.Count > 0)
            {
                for (int i = 0; i < _qryUSBList.Count; i++)
                {
                    if (_qryUSBList[i].AmountDue <= 0)
                    {
                        this.NotifyInterface("Selected batch has 0 Amount. Please contact Claims to Re-endorse this batch.", false);
                        return;
                    }
                    try
                    {
                        int row = i + 1;
                        //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                        _IInvoiceView.LookUp_LoadingMessage = "Checking USB List " + ((row * 100) / _qryUSBList.Count) + " %";
                        _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateUSB(_qryUSBList[i], _IInvoiceView.RefCompany);
                    }
                    catch (Exception e)
                    {
                        _qryUSBList[i].Error = e.Message;
                    }
                }
            }

            _IInvoiceView.qryUSBList = _qryUSBList;
        }

        public void CanCreateCAB()
        {
            try
            {
                IList<string> SelectedReferenceListByBatchName = new List<string>();
                SelectedReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "CAB/ECAB/ADB");

                for (int i = 0; i < SelectedReferenceListByBatchName.Count; i++)
                {
                    int rows = i + 1;
                    _IInvoiceView.Upload_LoadingMessage = "Checking Selected CAB/ECAB " + ((rows * 100) / SelectedReferenceListByBatchName.Count) + " %";
                    for (int row = 0; row < _IInvoiceView.qryCABList.Count; row++)
                    {
                        if (SelectedReferenceListByBatchName[i] == _IInvoiceView.qryCABList[row].ReferenceNo)
                        {
                            if (!string.IsNullOrEmpty(_IInvoiceView.qryCABList[row].Error) || _IInvoiceView.IsNoTransmittalReport)
                            {
                                throw new Exception("Unable to save. Selected CAB/ECAB has an error.");
                            }
                        }
                    }
                }
                _IInvoiceView.CanCreate = true;
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CreateNewCABECAB()
        {
            string _BatchXRefNo = string.Empty;
            try
            {
                string GeneratedBatchNo = string.Empty;
                string _VendorID = string.Empty;
                //for (int RefNo = 0; RefNo < _IInvoiceView.SelectedTrxInAPVBatch.Count; RefNo++)
                //{
                IList<string> CABReferenceListByBatchName = new List<string>();
                CABReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "CAB/ECAB/ADB");

                for (int RefNo = 0; RefNo < CABReferenceListByBatchName.Count; RefNo++)
                {
                    for (int i = 0; i < _IInvoiceView.qryCABList.Count; i++)
                    {
                        if (CABReferenceListByBatchName[RefNo] == _IInvoiceView.qryCABList[i].ReferenceNo)
                        {
                            int row = RefNo + 1;
                            decimal Percentage = row / Convert.ToDecimal(CABReferenceListByBatchName.Count);
                            _IInvoiceView.PBar_BatchUpload = 0;
                            _IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors " + Convert.ToInt32(Percentage * 100);

                            _VendorID = _IInvoiceView.qryCABList[i].VendorID;

                            _ServiceUnit.InvoiceService.CheckVendor_TempVendor(ref _VendorID, _IInvoiceView.qryCABList[i].VendorName, _IInvoiceView.EmpCode);
                            _IInvoiceView.qryCABList[i].VendorID = _VendorID;

                            if (!string.IsNullOrEmpty(_IInvoiceView.qryCABList[i].BankAccountNumber)
                                && !string.IsNullOrEmpty(_IInvoiceView.qryCABList[i].BankCode))
                            {
                                _ServiceUnit.InvoiceService.CreateBankAccount(_IInvoiceView.qryCABList[i].VendorID, _IInvoiceView.qryCABList[i].BankCode,
                                                                              _IInvoiceView.qryCABList[i].BankAccountNumber, _IInvoiceView.EmpCode);
                            }

                            _IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls " + Convert.ToInt32(Percentage * 100);

                            qryBatchLoaderContents _qryBatchLoaderContents = new qryBatchLoaderContents();
                            qryFOP _qryFOP = new qryFOP();
                            _qryBatchLoaderContents.Vendor_ID = _IInvoiceView.qryCABList[i].VendorID;
                            _qryBatchLoaderContents.Reference_No = _IInvoiceView.qryCABList[i].ReferenceNo;
                            _qryBatchLoaderContents.Vendor_CompanyName = _IInvoiceView.qryCABList[i].VendorName;
                            _qryBatchLoaderContents.Class_ID = "CAB/ECAB/ADB";
                            _qryBatchLoaderContents.Vendor_CheckName = _IInvoiceView.qryCABList[i].CheckName;
                            _qryBatchLoaderContents.Vendor_ATC = "";
                            _qryBatchLoaderContents.Vendor_BankAccountNo = _IInvoiceView.qryCABList[i].BankAccountNumber;
                            _qryBatchLoaderContents.Account_DeptCode = _IInvoiceView.qryCABList[i].AccountDeptCode;
                            _qryBatchLoaderContents.DEBIT_AMOUNT = _IInvoiceView.qryCABList[i].DebitAmount;
                            _qryBatchLoaderContents.DEBIT_INPUT = _IInvoiceView.qryCABList[i].DebitInput;
                            _qryBatchLoaderContents.CREDIT_WTAX = _IInvoiceView.qryCABList[i].CreditWtax;
                            _qryBatchLoaderContents.CREDIT_MISC = _IInvoiceView.qryCABList[i].CreditMisc;
                            _qryBatchLoaderContents.CREDIT_AP = _IInvoiceView.qryCABList[i].CreditAP;
                            _qryBatchLoaderContents.Reason = _IInvoiceView.qryCABList[i].Reason;
                            _qryBatchLoaderContents.Purpose = _IInvoiceView.qryCABList[i].Remarks;
                            _qryBatchLoaderContents.AccountNo = "105270004162";
                            switch (_IInvoiceView.qryCABList[i].BankCode)
                            {
                                case "104":
                                    _qryBatchLoaderContents.PaymentType = 1;
                                    break;
                                default:
                                    _qryBatchLoaderContents.PaymentType = 2;
                                    break;
                            }
                            //if (_IInvoiceView.RefCompany.CompanyCode.Equals("TSPLP"))
                            //{
                            _qryFOP = _ServiceUnit.InvoiceService.GetFOPByRefNoDTSource(_IInvoiceView.qryCABList[i].ReferenceNo);
                            _qryBatchLoaderContents.AccountNo = _qryFOP.BankAccount;
                            _qryBatchLoaderContents.PaymentType = _qryFOP.PaymentType;
                            //}
                            //_qryFOP = _ServiceUnit.InvoiceService.GetFOPByRefNoDTSource(_IInvoiceView.qryCABList[i].ReferenceNo);


                            CreateVendorContact(_IInvoiceView.qryCABList[i].ReferenceNo, _VendorID);
                            //_qryBatchLoaderContents.PaymentType = _IInvoiceView.BatchLoader_PaymentType;
                            //_qryBatchLoaderContents.AccountNo = _IInvoiceView.BatchLoader_AccountNo;

                            if (string.IsNullOrEmpty(GeneratedBatchNo))
                            {
                                GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
                                _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;
                            }



                            _BatchXRefNo = _IInvoiceView.qryCABList[i].BatchName + " - " + _IInvoiceView.qryCABList[i].ReferenceNo;

                            _ServiceUnit.InvoiceService.CreateBatchUpload(_qryBatchLoaderContents,
                                _IInvoiceView.EmpCode, GeneratedBatchNo,
                                _IInvoiceView.RefCompany.CompanyCode,
                                _IInvoiceView.TblEmployee.DeptCode);

                            break;
                        }
                    }
                }

                SaveTransmittalReportToServer(_IInvoiceView.CABProcessSheetRpt_Path, "CAB");
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(_BatchXRefNo + " - " + e.Message, false);
            }
        }

        public void CanCreateUSB()
        {
            try
            {
                IList<string> SelectedReferenceListByBatchName = new List<string>();
                SelectedReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "USB");

                for (int i = 0; i < SelectedReferenceListByBatchName.Count; i++)
                {
                    int rows = i + 1;
                    _IInvoiceView.Upload_LoadingMessage = "Checking Selected USB " + ((rows * 100) / SelectedReferenceListByBatchName.Count) + " %";
                    for (int row = 0; row < _IInvoiceView.qryUSBList.Count; row++)
                    {
                        if (SelectedReferenceListByBatchName[i] == _IInvoiceView.qryUSBList[row].ReferenceNo)
                        {
                            if (!string.IsNullOrEmpty(_IInvoiceView.qryUSBList[row].Error) || _IInvoiceView.IsNoTransmittalReport)
                            {
                                throw new Exception("Unable to save. Selected USB has an error.");
                            }
                        }
                    }
                }
                _IInvoiceView.CanCreate = true;
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CreateNewUSB()
        {
            string _BatchXRefNo = string.Empty;
            try
            {
                string GeneratedBatchNo = string.Empty;
                string _VendorID = string.Empty;
                //for (int RefNo = 0; RefNo < _IInvoiceView.SelectedTrxInAPVBatch.Count; RefNo++)
                //{
                IList<string> USBReferenceListByBatchName = new List<string>();
                USBReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "USB");

                for (int RefNo = 0; RefNo < USBReferenceListByBatchName.Count; RefNo++)
                {
                    for (int i = 0; i < _IInvoiceView.qryUSBList.Count; i++)
                    {
                        if (USBReferenceListByBatchName[RefNo] == _IInvoiceView.qryUSBList[i].ReferenceNo)
                        {
                            int row = RefNo + 1;
                            decimal Percentage = row / Convert.ToDecimal(USBReferenceListByBatchName.Count);
                            _IInvoiceView.PBar_BatchUpload = 0;
                            _IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors " + Convert.ToInt32(Percentage * 100);

                            _VendorID = _IInvoiceView.qryUSBList[i].VendorID;

                            _ServiceUnit.InvoiceService.CheckVendor_TempVendor(ref _VendorID, _IInvoiceView.qryUSBList[i].VendorName,
                          _IInvoiceView.EmpCode);
                            _IInvoiceView.qryUSBList[i].VendorID = _VendorID;

                            if (!string.IsNullOrEmpty(_IInvoiceView.qryUSBList[i].BankAccountNumber)
                                && !string.IsNullOrEmpty(_IInvoiceView.qryUSBList[i].BankCode))
                            {
                                _ServiceUnit.InvoiceService.CreateBankAccount(_IInvoiceView.qryUSBList[i].VendorID, _IInvoiceView.qryUSBList[i].BankCode,
                                                                              _IInvoiceView.qryUSBList[i].BankAccountNumber, _IInvoiceView.EmpCode);
                            }

                            _IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls " + Convert.ToInt32(Percentage * 100);

                            qryBatchLoaderContents _qryBatchLoaderContents = new qryBatchLoaderContents();
                            qryFOP _qryFOP = new qryFOP();
                            _qryBatchLoaderContents.Vendor_ID = _IInvoiceView.qryUSBList[i].VendorID;
                            _qryBatchLoaderContents.Reference_No = _IInvoiceView.qryUSBList[i].ReferenceNo;
                            _qryBatchLoaderContents.Vendor_CompanyName = _IInvoiceView.qryUSBList[i].VendorName;
                            _qryBatchLoaderContents.Class_ID = "USB";
                            _qryBatchLoaderContents.Vendor_CheckName = _IInvoiceView.qryUSBList[i].CheckName;
                            _qryBatchLoaderContents.Vendor_ATC = "";
                            _qryBatchLoaderContents.Vendor_BankAccountNo = _IInvoiceView.qryUSBList[i].BankAccountNumber;
                            _qryBatchLoaderContents.Account_DeptCode = _IInvoiceView.qryUSBList[i].AccountDeptCode;
                            _qryBatchLoaderContents.DEBIT_AMOUNT = _IInvoiceView.qryUSBList[i].DebitAmount;
                            _qryBatchLoaderContents.DEBIT_INPUT = _IInvoiceView.qryUSBList[i].DebitInput;
                            _qryBatchLoaderContents.CREDIT_WTAX = _IInvoiceView.qryUSBList[i].CreditWtax;
                            _qryBatchLoaderContents.CREDIT_MISC = _IInvoiceView.qryUSBList[i].CreditMisc;
                            _qryBatchLoaderContents.CREDIT_AP = _IInvoiceView.qryUSBList[i].CreditAP;
                            _qryBatchLoaderContents.Reason = _IInvoiceView.qryUSBList[i].Reason;
                            _qryBatchLoaderContents.Purpose = _IInvoiceView.qryUSBList[i].Remarks;
                            _qryBatchLoaderContents.AccountNo = "105270004162";
                            switch (_IInvoiceView.qryUSBList[i].BankCode)
                            {
                                case "104":
                                    _qryBatchLoaderContents.PaymentType = 3;
                                    break;
                                default:
                                    _qryBatchLoaderContents.PaymentType = 2;
                                    break;
                            }
                            CreateVendorContact(_IInvoiceView.qryUSBList[i].ReferenceNo, _VendorID);
                            //if (_IInvoiceView.RefCompany.CompanyCode.Equals("TSPLP"))
                            //{
                            _qryFOP = _ServiceUnit.InvoiceService.GetFOPByRefNoDTSource(_IInvoiceView.qryUSBList[i].ReferenceNo);
                            //}
                            //_qryBatchLoaderContents.PaymentType = _IInvoiceView.BatchLoader_PaymentType;
                            //_qryBatchLoaderContents.AccountNo = _IInvoiceView.BatchLoader_AccountNo;

                            if (string.IsNullOrEmpty(GeneratedBatchNo))
                            {
                                GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
                                _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;
                            }

                            _BatchXRefNo = _IInvoiceView.qryUSBList[i].BatchName + " - " + _IInvoiceView.qryUSBList[i].ReferenceNo;

                            _ServiceUnit.InvoiceService.CreateBatchUpload(_qryBatchLoaderContents,
                                _IInvoiceView.EmpCode, GeneratedBatchNo,
                                _IInvoiceView.RefCompany.CompanyCode,
                                _IInvoiceView.TblEmployee.DeptCode);

                            break;
                        }
                    }
                }

                SaveTransmittalReportToServer(_IInvoiceView.USBProcessSheet_Path, "USB");
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(_BatchXRefNo + " - " + e.Message, false);
            }
        }

        private void CreateVendorContact(string ReferenceNo, string VendorID)
        {
            //if (_IInvoiceView.RefCompany.CompanyCode == "TSPLP")
            //{
            _ServiceUnit.InvoiceService.CreateVendorContactByRefNo(ReferenceNo, _IInvoiceView.EmpCode, VendorID);
            //}
        }

        private void ViewTransmittalReport(string _TransmittalPath, string _Localpath, string ClassID)
        {
            string _EndorsedDate = string.Empty;
            _EndorsedDate = _ServiceUnit.InvoiceService.GetEndorsedDateByBatchName(_IInvoiceView.SelectedBatchName, ClassID);
            DirectoryInfo _TransmittalRptDirectory = new DirectoryInfo(Path.Combine(_TransmittalPath, _EndorsedDate));
            //DirectoryInfo _TransmittalRptDirectory = new DirectoryInfo(_TransmittalPath);
            if (ClassID == "ROP" || ClassID == "EROP")
            {
                _TransmittalRptDirectory = new DirectoryInfo(_TransmittalPath);
            }
            //if (!Directory.Exists(Path.Combine(_TransmittalPath, _EndorsedDate)))
            //{
            //    _TransmittalRptDirectory = new DirectoryInfo(Path.Combine(_TransmittalPath));
            //}

            var exts = new string[] { };

            if (ClassID.ToUpper() != "CAB" && ClassID.ToUpper() != "USB")
            {
                exts = new string[] { "*" + _IInvoiceView.SelectedBatchName + "*.*" };
            }
            else
            {
                exts = _ServiceUnit.InvoiceService.GetRefNoArrayByBatchName(_IInvoiceView.SelectedBatchName, ClassID);
            }

            try
            {
                List<FileInfo> FileList = new List<FileInfo>();
                FileList = exts.SelectMany(ext => _TransmittalRptDirectory.GetFiles(ext.ToUpper(), SearchOption.AllDirectories)).OrderByDescending(a => a.LastWriteTime).ToList();

                _Localpath = Path.Combine(_Localpath, _ServiceUnit.InvoiceService.GetServerDate().ToString("MM-dd-yyyy"));
                if (!Directory.Exists(_Localpath))
                {
                    Directory.CreateDirectory(_Localpath);
                }

                if (FileList.Count <= 0 || string.IsNullOrEmpty(_IInvoiceView.SelectedBatchName))
                {
                    _IInvoiceView.IsNoTransmittalReport = true;
                    throw new Exception("Process Sheet/Transmittal Report Not Found");
                }
                foreach (FileInfo item in FileList)
                {
                    File.Copy(item.FullName, Path.Combine(_Localpath, item.Name), true);
                    if (ClassID.ToUpper() != "CAB" && ClassID.ToUpper() != "USB")
                    {
                        System.Diagnostics.Process.Start(Path.Combine(_Localpath, item.Name));
                    }
                    else
                    {
                        System.Diagnostics.Process.Start(_Localpath);
                    }

                    if (ClassID.Equals("ROP"))
                    {
                        break;
                    }
                }
                _IInvoiceView.IsNoTransmittalReport = false;
            }
            catch (Exception e)
            {
                _IInvoiceView.IsNoTransmittalReport = true;
                this.NotifyInterface(e.Message, false);
            }
        }

        private void SaveTransmittalReportToServer(string _path, string ClassID)
        {
            string _EndorsedDate = string.Empty;
            _EndorsedDate = _ServiceUnit.InvoiceService.GetEndorsedDateByBatchName(_IInvoiceView.SelectedBatchName, ClassID);
            DirectoryInfo _TransmittalRptDirectory = new DirectoryInfo(Path.Combine(_path, _EndorsedDate));
            if (ClassID == "ROP")
            {
                _TransmittalRptDirectory = new DirectoryInfo(_path);
            }

            var exts = new string[] { };

            if (ClassID.ToUpper() != "CAB" && ClassID.ToUpper() != "USB")
            {
                exts = new string[] { "*" + _IInvoiceView.SelectedBatchName + "*.*" };
            }
            else
            {
                exts = _ServiceUnit.InvoiceService.GetRefNoArrayByBatchName(_IInvoiceView.SelectedBatchName, ClassID);
            }

            try
            {
                List<FileInfo> FileList = new List<FileInfo>();
                FileList = exts.SelectMany(ext => _TransmittalRptDirectory.GetFiles(ext.ToUpper(), SearchOption.AllDirectories)).OrderByDescending(a => a.LastWriteTime).ToList();

                //if (FileList.Count <= 0 || string.IsNullOrEmpty(_IInvoiceView.SelectedBatchName))
                //{
                //    throw new Exception("Process Sheet/Transmittal Report Not Found.");
                //}
                foreach (FileInfo item in FileList)
                {
                    string _ServerTransmittal_Directory = _IInvoiceView.APV_TransmittalServerPath + ClassID.ToUpper() + "\\" + _ServiceUnit.InvoiceService.GetServerDate().ToString("MM-dd-yyyy") + "\\";
                    if (!Directory.Exists(_ServerTransmittal_Directory))
                    {
                        Directory.CreateDirectory(_ServerTransmittal_Directory);
                    }

                    File.Copy(item.FullName, _ServerTransmittal_Directory + item.Name, true);
                    if (ClassID == "ROP")
                    {
                        break;
                    }

                    //File.Copy(_ServerTransmittal_Directory + item.Name, _IInvoiceView.ROPTransmittalRPT_Localpath + ' ' + item.Name, true);
                    //System.Diagnostics.Process.Start(_IInvoiceView.ROPTransmittalRPT_Localpath + ' ' + item.Name);
                }
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }

        private void DownloadTransmittalReport(string _Localpath, string ClassID, string BatchName)
        {
            if (string.IsNullOrEmpty(BatchName))
            {
                throw new Exception("Empty BatchName. Please contact your administrator.");
            }

            if (!Directory.Exists(_Localpath))
            {
                Directory.CreateDirectory(_Localpath);
            }

            string _EndorsedDate = string.Empty;
            DirectoryInfo _TransmittalRptDirectory = new DirectoryInfo(Path.Combine(_IInvoiceView.APV_TransmittalServerPath, ClassID));

            var exts = new string[] { "*" + BatchName + "*.*" };

            //if (ClassID.ToUpper() != "CAB" && ClassID.ToUpper() != "USB")
            //{
            //    exts = new string[] { "*" + BatchName + "*.*" };
            //}
            //else
            //{
            //    exts = _ServiceUnit.InvoiceService.GetRefNoArrayByBatchName(BatchName, ClassID);
            //}

            try
            {
                List<FileInfo> FileList = new List<FileInfo>();
                FileList = exts.SelectMany(ext => _TransmittalRptDirectory.GetFiles(ext.ToUpper(), SearchOption.AllDirectories)).OrderBy(a => a.LastWriteTime).ToList();

                if (FileList.Count <= 0)
                {
                    throw new Exception("No PDF/Rpt exist. Please contact your administrator.");
                }
                foreach (FileInfo item in FileList)
                {

                    File.Copy(item.FullName, _Localpath + ' ' + item.Name, true);
                    System.Diagnostics.Process.Start(_Localpath + ' ' + item.Name);
                }
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }

        public void ViewROPTransmittalReport()
        {
            ViewTransmittalReport(_IInvoiceView.ROPTransmittalRpt_Path, _IInvoiceView.ROPTransmittalRPT_Localpath, "ROP");
        }

        public void ViewCSVTransmittalReport()
        {
            ViewTransmittalReport(_IInvoiceView.CSVTransmittalRpt_Path, _IInvoiceView.CSVTransmittalRPT_Localpath, "CSV");
        }

        public void ViewCSPTransmittalReport()
        {
            ViewTransmittalReport(_IInvoiceView.CSPTransmittalRpt_Path, _IInvoiceView.CSPTransmittalRPT_Localpath, "CSP");
        }

        public void DownloadROPTransmittalReport()
        {
            string _BatchName = string.Empty;
            _BatchName = _ServiceUnit.InvoiceService.GetBatchNameByInvNo(_IInvoiceView._InvoiceNo);
            DownloadTransmittalReport(_IInvoiceView.ROPTransmittalRPT_Localpath, "ROP", _BatchName);
        }

        public void DownloadCSVTransmittalReport()
        {
            string _BatchName = string.Empty;
            _BatchName = _ServiceUnit.InvoiceService.GetBatchNameByInvNo(_IInvoiceView._InvoiceNo);
            DownloadTransmittalReport(_IInvoiceView.CSVTransmittalRPT_Localpath, _IInvoiceView.SelectedClassID, _BatchName);
        }

        public void DownloadCABTransmittalReport()
        {
            string _BatchName = string.Empty;
            _BatchName = _ServiceUnit.InvoiceService.GetRefNoByInv(_IInvoiceView._InvoiceNo, "CAB");
            DownloadTransmittalReport(_IInvoiceView.CABProcessSheetRpt_Localpath, "CAB", _BatchName);
        }

        public void DownloadUSBTransmittalReport()
        {
            string _BatchName = string.Empty;
            _BatchName = _ServiceUnit.InvoiceService.GetRefNoByInv(_IInvoiceView._InvoiceNo, "CAB");
            DownloadTransmittalReport(_IInvoiceView.USBProcessSheet_Localpath, "USB", _BatchName);
        }

        public void DownloadPayrollGLRpt()
        {
            //string _referenceNo = string.Empty;
            //_referenceNo = _ServiceUnit.InvoiceService.GetRefNoByInv(_IInvoiceView.SelectedPayrollNo,"PAYROLL");
            DownloadTransmittalReport(_IInvoiceView.APVAttachmentSheet_LocalPath, "PAYROLL", _IInvoiceView.SelectedPayrollNo.Substring(_IInvoiceView.SelectedPayrollNo.Length - 7));
        }

        public void ViewTransmittalReport() //Pag ang attachment transmittal ay sinesave na rekta sa SPAS server. Generic.
        {
            DownloadTransmittalReport(_IInvoiceView.APVAttachmentSheet_LocalPath, _IInvoiceView.SelectedClassID, _IInvoiceView.SelectedBatchName);
        }

        public void CanPrintTransmittalReport()
        {
            try
            {
                _IInvoiceView.CanPrint = _ServiceUnit.InvoiceService.CanPrintTransmittal(_IInvoiceView._InvoiceNo);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IInvoiceView.CanPrint = false;
            }
        }

        public void ViewCABTransmittalReport()
        {
            ViewTransmittalReport(_IInvoiceView.CABProcessSheetRpt_Path, _IInvoiceView.CABProcessSheetRpt_Localpath, "CAB");
        }

        public void ViewUSBTransmittalReport()
        {
            ViewTransmittalReport(_IInvoiceView.USBProcessSheet_Path, _IInvoiceView.USBProcessSheet_Localpath, "USB");
        }

        public void GetNewEstoreROPList()
        {
            IList<qryROPList> _qryEROPList = new List<qryROPList>();
            _qryEROPList = _ServiceUnit.InvoiceService.GetNewEROPList(_IInvoiceView.qryReadPRUploadedBatchCriteria);

            if (_qryEROPList != null && _qryEROPList.Count > 0)
            {
                for (int i = 0; i < _qryEROPList.Count; i++)
                {
                    try
                    {
                        int row = i + 1;
                        //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                        _IInvoiceView.LookUp_LoadingMessage = "Checking Estore ROP List " + ((row * 100) / _qryEROPList.Count) + " %";
                        _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateEROP(_qryEROPList[i]);
                    }
                    catch (Exception e)
                    {
                        _qryEROPList[i].Error = e.Message;
                    }
                }
            }
            _IInvoiceView.qryEROPList = _qryEROPList;
        }


        public void CanCreateEROP()
        {
            try
            {
                IList<string> ROPReferenceListByBatchName = new List<string>();
                ROPReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "EROP");

                for (int i = 0; i < ROPReferenceListByBatchName.Count; i++)
                {
                    int rows = i + 1;
                    _IInvoiceView.Upload_LoadingMessage = "Checking Selected Estore ROP " + ((rows * 100) / ROPReferenceListByBatchName.Count) + " %";
                    for (int row = 0; row < _IInvoiceView.qryEROPList.Count; row++)
                    {
                        if (ROPReferenceListByBatchName[i] == _IInvoiceView.qryEROPList[row].ReferenceNo)
                        {
                            if (!string.IsNullOrEmpty(_IInvoiceView.qryEROPList[row].Error) || _IInvoiceView.IsNoTransmittalReport)
                            {
                                throw new Exception("Unable to save. Selected EROP has an error.");
                            }
                        }
                    }
                }
                _IInvoiceView.CanCreate = true;
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void CreateEROP()
        {
            string _BatchXRefNo = string.Empty;
            try
            {
                string GeneratedBatchNo = string.Empty;
                string _VendorID = string.Empty;
                //for (int RefNo = 0; RefNo < _IInvoiceView.SelectedTrxInAPVBatch.Count; RefNo++)
                //{
                IList<string> ROPReferenceListByBatchName = new List<string>();
                ROPReferenceListByBatchName = _ServiceUnit.InvoiceService.GetRefListByBatchName(_IInvoiceView.SelectedBatchName, "EROP");

                for (int RefNo = 0; RefNo < ROPReferenceListByBatchName.Count; RefNo++)
                {
                    for (int i = 0; i < _IInvoiceView.qryEROPList.Count; i++)
                    {
                        if (ROPReferenceListByBatchName[RefNo] == _IInvoiceView.qryEROPList[i].ReferenceNo)
                        {
                            int row = RefNo + 1;
                            decimal Percentage = row / Convert.ToDecimal(ROPReferenceListByBatchName.Count);
                            _IInvoiceView.PBar_BatchUpload = 0;
                            _IInvoiceView.BGUpload_Report_Message = "Checking/Creating Vendors " + Convert.ToInt32(Percentage * 100);

                            _VendorID = _IInvoiceView.qryEROPList[i].VendorID;

                            //if (string.IsNullOrEmpty(_VendorID))
                            //{
                            //    //Generate Temp Vendor
                            //    //_VendorID = _ServiceUnit.InvoiceService.GenerateVendorID();

                            //}
                            _ServiceUnit.InvoiceService.CheckVendor_TempVendor(ref _VendorID, _IInvoiceView.qryEROPList[i].VendorName,
                          _IInvoiceView.EmpCode);
                            _IInvoiceView.qryEROPList[i].VendorID = _VendorID;

                            CreateVendorContact(_IInvoiceView.qryEROPList[i].ReferenceNo, _VendorID);

                            if (!string.IsNullOrEmpty(_IInvoiceView.qryEROPList[i].BankAccountNumber)
                                && !string.IsNullOrEmpty(_IInvoiceView.qryEROPList[i].BankCode))
                            {
                                if (_IInvoiceView.qryEROPList[i].BankCode != "104")
                                {
                                    _ServiceUnit.InvoiceService.CreateBankAccount(_IInvoiceView.qryEROPList[i].VendorID, _IInvoiceView.qryEROPList[i].BankCode,
                                                                              _IInvoiceView.qryEROPList[i].BankAccountNumber, _IInvoiceView.EmpCode);
                                }
                            }

                            _IInvoiceView.BGUpload_Report_Message = "Creating Invoice Hdrs & Dtls " + Convert.ToInt32(Percentage * 100);

                            qryBatchLoaderContents _qryBatchLoaderContents = new qryBatchLoaderContents();
                            qryFOP _qryFOP = new qryFOP();
                            _qryBatchLoaderContents.Vendor_ID = _IInvoiceView.qryEROPList[i].VendorID;
                            _qryBatchLoaderContents.Reference_No = _IInvoiceView.qryEROPList[i].ReferenceNo;
                            _qryBatchLoaderContents.Vendor_CompanyName = _IInvoiceView.qryEROPList[i].VendorName;
                            _qryBatchLoaderContents.Class_ID = "EROP";
                            _qryBatchLoaderContents.Vendor_CheckName = _IInvoiceView.qryEROPList[i].CheckName;
                            _qryBatchLoaderContents.Vendor_ATC = "";
                            _qryBatchLoaderContents.Vendor_BankAccountNo = _IInvoiceView.qryEROPList[i].BankAccountNumber; // "";
                            _qryBatchLoaderContents.Account_DeptCode = _IInvoiceView.qryEROPList[i].AccountDeptCode;
                            _qryBatchLoaderContents.DEBIT_AMOUNT = _IInvoiceView.qryEROPList[i].DebitAmount;
                            _qryBatchLoaderContents.DEBIT_INPUT = _IInvoiceView.qryEROPList[i].DebitInput;
                            _qryBatchLoaderContents.CREDIT_WTAX = _IInvoiceView.qryEROPList[i].CreditWtax;
                            _qryBatchLoaderContents.CREDIT_MISC = _IInvoiceView.qryEROPList[i].CreditMisc;
                            _qryBatchLoaderContents.CREDIT_AP = _IInvoiceView.qryEROPList[i].CreditAP;
                            _qryBatchLoaderContents.Reason = _IInvoiceView.qryEROPList[i].Reason;
                            _qryBatchLoaderContents.Purpose = _IInvoiceView.qryEROPList[i].Remarks;
                            //_qryFOP = _ServiceUnit.InvoiceService.GetFOPByRefNoDTSource(_IInvoiceView.qryEROPList[i].ReferenceNo);
                            //_qryBatchLoaderContents.AccountNo = _qryFOP.BankAccount;
                            //_qryBatchLoaderContents.PaymentType = _qryFOP.PaymentType;
                            _qryBatchLoaderContents.AccountNo = "105270004162";
                            switch (_IInvoiceView.qryEROPList[i].BankCode)
                            {
                                case "104":
                                    _qryBatchLoaderContents.PaymentType = 1;
                                    break;
                                default:
                                    _qryBatchLoaderContents.PaymentType = 2;
                                    break;
                            }

                            //_qryBatchLoaderContents.PaymentType = _IInvoiceView.BatchLoader_PaymentType;
                            //_qryBatchLoaderContents.AccountNo = _IInvoiceView.BatchLoader_AccountNo;

                            if (string.IsNullOrEmpty(GeneratedBatchNo))
                            {
                                GeneratedBatchNo = _ServiceUnit.InvoiceService.GenerateBatchNo();
                                _IInvoiceView.GeneratedBatchNo = GeneratedBatchNo;
                            }



                            _BatchXRefNo = _IInvoiceView.qryEROPList[i].BatchName + " - " + _IInvoiceView.qryEROPList[i].ReferenceNo;

                            _ServiceUnit.InvoiceService.CreateBatchUpload(_qryBatchLoaderContents,
                                _IInvoiceView.EmpCode, GeneratedBatchNo,
                                _IInvoiceView.RefCompany.CompanyCode,
                                _IInvoiceView.TblEmployee.DeptCode);

                            break;
                        }
                    }
                }

                SaveTransmittalReportToServer(_IInvoiceView.ROPTransmittalRpt_Path, "ROP");
            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(_BatchXRefNo + " - " + e.Message, false);
            }
        }

        public void CheckDecimal()
        {
            _IInvoiceView.HasMoreDecimal = _ServiceUnit.InvoiceService.CheckDecimal(_IInvoiceView._InvoiceNo);
        }

        public void GetNewPaymentToSupplierList()
        {
            IList<qryROPList> _qryROPList = new List<qryROPList>();
            _qryROPList = _ServiceUnit.InvoiceService.GetNewROPList(_IInvoiceView.qryReadPRUploadedBatchCriteria);

            if (_qryROPList != null && _qryROPList.Count > 0)
            {
                for (int i = 0; i < _qryROPList.Count; i++)
                {
                    try
                    {
                        int row = i + 1;
                        //_IInvoiceView.Upload_LoadingValue = ((row * 100) / _IInvoiceView.SelectedTrxInAPVBatch.Count);
                        _IInvoiceView.LookUp_LoadingMessage = "Checking ROP List " + ((row * 100) / _qryROPList.Count) + " %";
                        _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateROP(_qryROPList[i]);
                    }
                    catch (Exception e)
                    {
                        _qryROPList[i].Error = e.Message;
                    }
                }
            }
            _IInvoiceView.qryROPList = _qryROPList;
        }

        public void GetEndorsedDate()
        {
            _IInvoiceView.EndorsedDate = _ServiceUnit.InvoiceService.GetEndorsedDate(_IInvoiceView.SelectedInvoiceParameter);
        }

        //public void Make4DecimalsOnAmount()
        //{
        //    _IInvoiceView.AmountDue = _ServiceUnit.InvoiceService.GetAmoountDueByAPVNo(_IInvoiceView._InvoiceNo);
        //}

        public void GetTopDataSource()
        {
            try
            {
                _IInvoiceView.qryDataSource = _ServiceUnit.InvoiceService.GetTopDataSource(_IInvoiceView.SelectedBatchName);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }

        }

        public void CreateInventory()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            _IInvoiceView.qryBatchLoaderList = _ServiceUnit.InvoiceService.CollectDatasourceByBatch(_IInvoiceView.SelectedBatchName);

            if (_IInvoiceView.qryBatchLoaderList.Count <= 0)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface("Empty data", false);
            }

            _IInvoiceView.LookUp_LoadingMessage = "Checking Details";
            _IInvoiceView.LookUp_LoadingValue = 0;
            for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
            {
                try
                {
                    int row = i + 1;
                    _IInvoiceView.LookUp_LoadingMessage = "Checking Details " + ((row * 100) / _IInvoiceView.qryBatchLoaderList.Count) + " %";
                    _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateSPASv2(_IInvoiceView.qryBatchLoaderList[i], _IInvoiceView.InvLOC_AttachmentsPath);
                }
                catch (Exception ex)
                {
                    _IInvoiceView.qryBatchLoaderList[i].Error = ex.Message.ToString();
                    _IInvoiceView.CanCreate = false;
                }
            }
        }

        public void CreateSPASv2Batch()
        {
            try
            {
                _IInvoiceView.Upload_LoadingValue = 0;
                if (_IInvoiceView.IsNoTransmittalReport)
                {
                    throw new Exception("Process Sheet/Transmittal Report Not Found.");
                }
                for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
                {
                    int row = i + 1;
                    _IInvoiceView.Upload_LoadingMessage = "Creating APV " + ((row * 100) / _IInvoiceView.qryBatchLoaderList.Count) + " %";
                    _ServiceUnit.InvoiceService.CreateSPASv2Batch(_IInvoiceView.qryBatchLoaderList[i], _IInvoiceView.EmpCode, _IInvoiceView.RefCompany,
                                                                  _IInvoiceView.BatchLoader_PaymentType, _IInvoiceView.BatchLoader_AccountNo.TrimStart('\''),
                                                                  _IInvoiceView.APV_FilesServerPath, _IInvoiceView.InvLOC_AttachmentsPath);
                }

                SaveTransmittalReportToServer(_IInvoiceView.InvLOC_ProcessSheetRpt_Path, "INVENTORY");

            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void ViewLocalOutsourcedCasketReport()
        {
            ViewTransmittalReport(_IInvoiceView.InvLOC_ProcessSheetRpt_Path, _IInvoiceView.InvLOC_ProcSheet_LocalPath, "INVENTORY");
        }

        public void DownloadInventoryTransmittalReport()
        {
            string _BatchName = string.Empty;
            _BatchName = _ServiceUnit.InvoiceService.GetRefNoByInv(_IInvoiceView._InvoiceNo, "");
            DownloadTransmittalReport(_IInvoiceView.InvLOC_ProcSheet_LocalPath, "", _BatchName);
        }

        public void DownloadTransmittalReport()
        {
            string _BatchName = string.Empty;
            _BatchName = _ServiceUnit.InvoiceService.GetBatchNameByInvNo(_IInvoiceView._InvoiceNo);
            DownloadTransmittalReport(_IInvoiceView.APVAttachmentSheet_LocalPath, "", _BatchName);
        }

        public void CollectEstorePayoutByBatch()
        {
            _IInvoiceView.LookUp_LoadingMessage = "Fetching Data";
            _IInvoiceView.qryBatchLoaderList = _ServiceUnit.InvoiceService.CollectEstorePayoutByBatch(_IInvoiceView.SelectedBatchName, _IInvoiceView.qryReadPRUploadedBatchCriteria.ClassID.ToUpper());

            if (_IInvoiceView.qryBatchLoaderList.Count <= 0)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface("Empty data", false);
            }

            _IInvoiceView.LookUp_LoadingMessage = "Checking Details";
            _IInvoiceView.LookUp_LoadingValue = 0;
            for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
            {
                try
                {
                    int row = i + 1;
                    _IInvoiceView.LookUp_LoadingMessage = "Checking Details " + ((row * 100) / _IInvoiceView.qryBatchLoaderList.Count) + " %";
                    _IInvoiceView.CanCreate = _ServiceUnit.InvoiceService.CanCreateEstorePayOut(_IInvoiceView.qryBatchLoaderList[i]);
                }
                catch (Exception ex)
                {
                    _IInvoiceView.qryBatchLoaderList[i].Error = ex.Message.ToString();
                    _IInvoiceView.CanCreate = false;
                }
            }
        }

        public void CreateEstorePayout()
        {
            try
            {
                _IInvoiceView.Upload_LoadingValue = 0;
                qryFOP _qryFOP = new qryFOP();
                for (int i = 0; i < _IInvoiceView.qryBatchLoaderList.Count; i++)
                {
                    int row = i + 1;
                    //if (_IInvoiceView.RefCompany.CompanyCode.Equals("TSPLP"))
                    //{
                    _qryFOP = new qryFOP();
                    _qryFOP = _ServiceUnit.InvoiceService.GetFOPByRefNoDTSource(_IInvoiceView.qryBatchLoaderList[i].Reference_No);
                    _IInvoiceView.qryBatchLoaderList[i].AccountNo = _qryFOP.BankAccount;
                    _IInvoiceView.qryBatchLoaderList[i].PaymentType = _qryFOP.PaymentType;
                    //}
                    _IInvoiceView.Upload_LoadingMessage = "Creating APV " + ((row * 100) / _IInvoiceView.qryBatchLoaderList.Count) + " %";
                    _ServiceUnit.InvoiceService.CreateEstorePayOutBatch(_IInvoiceView.qryBatchLoaderList[i], _IInvoiceView.EmpCode, _IInvoiceView.RefCompany,
                                                                  _IInvoiceView.BatchLoader_PaymentType, _IInvoiceView.BatchLoader_AccountNo.TrimStart('\''));
                }

                //SaveTransmittalReportToServer(_IInvoiceView.InvLOC_ProcessSheetRpt_Path, "INVENTORY");

            }
            catch (Exception e)
            {
                _IInvoiceView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void UpdateLoader()
        {
            try
            { 
                string FileName = string.Empty;
                object MisValue = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlApp.DisplayAlerts = false;
                //xlWorkBook.Sheets[1]; 

                //List<qryCoa> _qryCoaList = new List<qryCoa>();
                //List<TblChartOfAccounts> _TblChartOfAccountsList = new List<TblChartOfAccounts>();
                //List<RefPaymentRequestType> _RefPaymentRequestTypeList = new List<RefPaymentRequestType>();
                //xlApp.ActivateMicrosoftApp = Excel.XIS // = Microsoft.Office.Core.MsoAutomationSecurity.msoAutomationSecurityForceDisable;

                List<vwChartOfAccount> _qryCoaList = new List<vwChartOfAccount>();
                List<TblChartOfAccountsDepartment> _TblChartOfAccountsDepartmentList = new List<TblChartOfAccountsDepartment>();
                List<RefPaymentRequestType> _RefPaymentRequestTypeList = new List<RefPaymentRequestType>();
                _qryCoaList = _ServiceUnit.InvoiceService.GetActiveCOAList();
                _TblChartOfAccountsDepartmentList = _ServiceUnit.InvoiceService.GetCOADeptList();//_ServiceUnit.InvoiceService.GetCOA().ToList();
                _RefPaymentRequestTypeList = _ServiceUnit.InvoiceService.readClassID().ToList();

                foreach (var item in _IInvoiceView.LoaderArray)
                {
                    int _CurrentRow = 1;
                    switch (item.ToUpper())
                    {
                        case "APV BATCH":
                            FileName = Path.Combine(_IInvoiceView.LoaderTemplate_Path, "APV Batch loader.xls");
                            xlWorkBook = xlApp.Workbooks.Add(FileName);
                            xlWorkSheet = xlWorkBook.Worksheets.get_Item("Sheet2");
                            xlWorkSheet.Unprotect(MisValue);
                            xlRange = xlWorkSheet.UsedRange;
                            for (int i = 0; i < _RefPaymentRequestTypeList.Count; i++)
                            {
                                _CurrentRow++;
                                xlWorkSheet.Cells[_CurrentRow, 1] = _RefPaymentRequestTypeList[i].RequestDesc.ToUpper();
                            }
                            _CurrentRow = 1;
                            for (int i = 0; i < _TblChartOfAccountsDepartmentList.Count; i++)
                            {
                                _CurrentRow++;
                                xlWorkSheet.Cells[_CurrentRow, 2] = _TblChartOfAccountsDepartmentList[i].DeptDesc;
                                xlWorkSheet.Cells[_CurrentRow, 3] = _TblChartOfAccountsDepartmentList[i].DeptCode;
                            }

                            xlWorkBook.SaveAs(FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                                  Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
                                  Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                            CloseExcelGarbage();
                            break;
                        case "APV SINGLE":
                            FileName = Path.Combine(_IInvoiceView.LoaderTemplate_Path, "APV single loader.xls");
                            xlWorkBook = xlApp.Workbooks.Add(FileName);
                            xlWorkSheet = xlWorkBook.Worksheets.get_Item("Sheet2");
                            xlWorkSheet.Unprotect(MisValue);
                            xlRange = xlWorkSheet.UsedRange;
                            for (int i = 0; i < _TblChartOfAccountsDepartmentList.Count; i++)
                            {
                                _CurrentRow++;
                                xlWorkSheet.Cells[_CurrentRow, 1] = _TblChartOfAccountsDepartmentList[i].DeptCode;
                                xlWorkSheet.Cells[_CurrentRow, 2] = _TblChartOfAccountsDepartmentList[i].DeptDesc;
                            }
                            _CurrentRow = 1;
                            for (int i = 0; i < _qryCoaList.Count; i++)
                            {
                                _CurrentRow++;
                                xlWorkSheet.Cells[_CurrentRow, 4] = _qryCoaList[i].AccountDesc;
                                xlWorkSheet.Cells[_CurrentRow, 5] = _qryCoaList[i].AccountCode;
                            }

                            xlWorkBook.SaveAs(FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                                  Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
                                  Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                            CloseExcelGarbage();
                            break;
                    }
                }

                //xlWorkSheet.Cells[1, 1] = _IPaymentView._RefCompany.CompanyName;
                //xlWorkSheet.Cells[2, 1] = _IPaymentView.Printing_selected_TOP_CompanyBankAccount;
                //xlWorkSheet.Cells[3, 1] = DateTime.Today.Month + "/" + DateTime.Today.Day + "/" + DateTime.Today.Year;

                //TotalAmount = _IPaymentView.SelectedPaymentList_ForPrinting.Sum(t => t.PaymentAmount);
                //xlWorkSheet.Cells[_CurrentRow + 4, 1] = "TOTAL";
                //xlWorkSheet.Cells[_CurrentRow + 4, 2] = TotalAmount.ToString("N2");
                //xlWorkSheet.Cells[_CurrentRow + 4, 2].NumberFormat = "#,###,###.00;(#,###,###.00)";
                //xlWorkSheet.Cells[_CurrentRow + 5, 1] = _IPaymentView._TblEmployee.FirstName + " "
                //                       + _IPaymentView._TblEmployee.MiddleName.Substring(0, 1) + ". "
                //                       + _IPaymentView._TblEmployee.LastName;
                //xlWorkSheet.Cells[_CurrentRow + 6, 1] = "Prepared by";
                //xlWorkSheet.Cells[_CurrentRow + 5, 3] = "Jocelyn Allauigan   MCSC";
                //xlWorkSheet.Cells[_CurrentRow + 6, 3] = " Verified by                Recommended by";
                //xlWorkSheet.Cells[_CurrentRow + 5, 5] = "YBV   FBV   ORB";
                //xlWorkSheet.Cells[_CurrentRow + 6, 5] = "Approved by";

                //string BankCode = string.Empty;
                //string Path = string.Empty;
                //TotalAmount = _IPaymentView.SelectedPaymentList_ForPrinting.Sum(t => t.PaymentAmount);

                //BankCode = _IPaymentView.PrintingBankCode;
                //Path = _IPaymentView._Transmittal_ReportPath;

                //string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;

                //Path = Path + Date;
                //if (!File.Exists(Path))
                //{
                //    //File.Delete(BankCode);
                //    Directory.CreateDirectory(Path);
                //}

                //Path = Path + @"\" + BankCode;

                //if (!File.Exists(Path))
                //{
                //    Directory.CreateDirectory(Path);
                //}

                //FileName = Path + @"\" + BankCode + "_" + _IPaymentView._RefCompany.CompanyCode + "_CIB_" + Math.Round(TotalAmount, 2).ToString("N").Replace(".", "").Replace(",", "");

                //int Count = 0;
                //string Orig_FileName = FileName;
                //while (File.Exists(FileName + ".xls"))
                //{
                //    Count = Count + 1;
                //    FileName = Orig_FileName + " - " + Count;
                //}

                //FileName = FileName + ".xls";


                //System.Diagnostics.Process.Start(Path);
            }
            catch (Exception ex)
            {
                //System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet);
                //System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlRange);
                //System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkBook);
                //System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);
                this.NotifyInterface(ex.Message, false);
            }
        }

        private void CloseExcelGarbage()
        {
            xlWorkBook.Close(false);
            xlApp.Quit();
            Marshal.ReleaseComObject(xlWorkSheet);
            Marshal.ReleaseComObject(xlWorkBook);
            Marshal.ReleaseComObject(xlRange);
            Marshal.ReleaseComObject(xlApp);
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }


        public void LoadPrepaymentReferences()
        {
            _IfrmPopPrepaymentView.qryCOALookUpList = _ServiceUnit.InvoiceService.LoadPrepaymentCOA();
            _IfrmPopPrepaymentView.qryDepartmentCOALookUpList = _ServiceUnit.InvoiceService.LoadPrepaymentDepartments();
        }

        public void GetSelectedAccount()
        {
            _IfrmPopPrepaymentView.TblPrepaymentExpense = _ServiceUnit.InvoiceService.GetSelectedAccount(_IfrmPopPrepaymentView.SelectedAPVNo);
        }


    }
}
