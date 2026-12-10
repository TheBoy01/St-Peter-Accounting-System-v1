using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Views;
using System.IO;

using Excel = Microsoft.Office.Interop.Excel;
using ClosedXML.Excel;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Models;
using System.Runtime.InteropServices;

namespace SPASv1.Presentation.Presenters
{
   public class PaymentRequestPresenter
    {
       IPaymentRequestView _IPaymentRequestView;
       private ServiceUnit _ServiceUnit;

       private Excel.Application xlApp;
       private Excel.Workbook xlWorkBook;
       private Excel.Worksheet xlWorkSheet;
       private Excel.Range xlRange;

       public PaymentRequestPresenter(IPaymentRequestView IPaymentRequestView)
       {
           this._IPaymentRequestView = IPaymentRequestView;
           _ServiceUnit = new ServiceUnit();
           Change += IPaymentRequestView.GetMessage;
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

       public void readRefRequestType()
       {
          _IPaymentRequestView.RefPaymentRequestType = _ServiceUnit.PaymentRequestService.readRefRequestType();
       }

       public void readRefRequestStatus()
       {
           _IPaymentRequestView.RefPaymentRequestStatus = _ServiceUnit.PaymentRequestService.readRequestStat();
       }

       public void readRefDepartments()
       {
           _IPaymentRequestView.RefDepartment = _ServiceUnit.PaymentRequestService.readRefDept();
       }

       public void LookUpVendor()
       {
           _IPaymentRequestView.LookUp_LoadingValue = 0;
           _IPaymentRequestView.LookUp_LoadingMessage = "Fetching Data";
           _IPaymentRequestView.LookUpVendor = _ServiceUnit.PaymentRequestService.LookUpVendor(_IPaymentRequestView.SearchString);
       }

       public void LookUpDeptSegment()
       {
           //_IPaymentRequestView.LookUp_LoadingValue = 0;
           //_IPaymentRequestView.LookUp_LoadingMessage = "Fetching Data";
           _IPaymentRequestView.LookUpLocations = _ServiceUnit.PaymentRequestService.LookUpDeptSegment(_IPaymentRequestView.SearchString);
       }

       public void CanInsertToGrid()
       {
           try
           {
               _IPaymentRequestView.CanInsertToGrid = _ServiceUnit.PaymentRequestService.CanInsertCharge(_IPaymentRequestView.qryChargeInfo,
                                                                                                         _IPaymentRequestView.qryRequestForm,
                                                                                                         _IPaymentRequestView.IsDuplicated_Reference,
                                                                                                         _IPaymentRequestView.TblPaymentRequestDtl);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IPaymentRequestView.CanInsertToGrid = false;
           }
       }

       public void CanCreate()
       {
           try
           {
               _IPaymentRequestView.CanCreate = _ServiceUnit.PaymentRequestService.CanCreate(_IPaymentRequestView.qryChargeInfo, 
                                                                                             _IPaymentRequestView.qryRequestForm,
                                                                                             _IPaymentRequestView.TblPaymentRequestDtl,
                                                                                             _IPaymentRequestView.DueDate,
                                                                                             _IPaymentRequestView.IsDuplicated_Reference,
                                                                                             _IPaymentRequestView.FileSize);
           }
           catch (Exception e)
           {
                this.NotifyInterface(e.Message, false);
               _IPaymentRequestView.CanCreate = false;
           }
       }

       public void Create()
       {
               _IPaymentRequestView.GeneratedRequestNo = _ServiceUnit.PaymentRequestService.CreatePaymentReqHdrReqDtl(_IPaymentRequestView.TblPaymentRequestHdr,
                                                                            _IPaymentRequestView.TblPaymentRequestDtl);
       }

       public void LookUpPaymentRequestHdr_ByVendorID()
       {
           _IPaymentRequestView.LookUp_LoadingValue = 0;
           _IPaymentRequestView.LookUp_LoadingMessage = "Fetching Data";
           _IPaymentRequestView.TblPaymentRequestHdr = _ServiceUnit.PaymentRequestService.LookUpPaymentRequestHdr("VendorID", _IPaymentRequestView.SearchString,_IPaymentRequestView.DeptCode);
           
       }

       public void LookUpPaymentRequestHdr_ByReqNo()
       {
           _IPaymentRequestView.LookUp_LoadingValue = 0;
           _IPaymentRequestView.LookUp_LoadingMessage = "Fetching Data";
           _IPaymentRequestView.TblPaymentRequestHdr = _ServiceUnit.PaymentRequestService.LookUpPaymentRequestHdr("RequestNo", _IPaymentRequestView.SearchString, _IPaymentRequestView.DeptCode);

       }

       public void LookUpPaymentRequestHdr_ByReference()
       {
           _IPaymentRequestView.LookUp_LoadingValue = 0;
           _IPaymentRequestView.LookUp_LoadingMessage = "Fetching Data";
           _IPaymentRequestView.TblPaymentRequestHdr = _ServiceUnit.PaymentRequestService.LookUpPaymentRequestHdr("Reference", _IPaymentRequestView.SearchString, _IPaymentRequestView.DeptCode);

       }

       public void LookUpPaymentRequestDtl()
       {
           _IPaymentRequestView.TblPaymentRequestDtl = _ServiceUnit.PaymentRequestService.LookUpPaymentRequestDtl(_IPaymentRequestView.TblPaymentRequestHdr);
       }

       public void UpdatePaymentRequestHdr()
       {
           _ServiceUnit.PaymentRequestService.UpdatePaymentRequestHdr(_IPaymentRequestView.TblPaymentRequestHdr);
       }

       public void UpdatePaymentRequestDtl()
       {
           _ServiceUnit.PaymentRequestService.UpdatepaymentRequestDtl(_IPaymentRequestView.TblPaymentRequestDtl,_IPaymentRequestView.TblPaymentRequestHdr);
       }

       public void CanDelete()
       {
           try
           {
               _IPaymentRequestView.CanDelete = _ServiceUnit.PaymentRequestService.CanDeleteRequest(_IPaymentRequestView.PRStatus);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IPaymentRequestView.CanDelete = false;
           }
           
       }

       public void CanUpdateChargeGrid()
       {
           try
           {
               _IPaymentRequestView.CanUpdateChargeInGrid = _ServiceUnit.PaymentRequestService.CanUpdateChargeInGrid(_IPaymentRequestView.qryChargeInfo,_IPaymentRequestView.SelectedChargeAmount);
           }
           catch (Exception e)
           {
                this.NotifyInterface(e.Message, false);
               _IPaymentRequestView.CanUpdateChargeInGrid = false;
           }
       }

       public void Delete()
       {
           _ServiceUnit.PaymentRequestService.DeletePaymentRequest(_IPaymentRequestView.TblPaymentRequestHdr,_IPaymentRequestView.TblPaymentRequestDtl, _IPaymentRequestView.EmpCode);
       }

       public void CanUpload()
       {
           try
           {
               _IPaymentRequestView.BGUpload_Percentage = 0;
               _IPaymentRequestView.BGUpload_Report_Message = "Checking Details";
               _IPaymentRequestView.CanInsertToGrid = _ServiceUnit.PaymentRequestService.CanUploadCharge(_IPaymentRequestView.qryRequestUpload);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IPaymentRequestView.CanUpdateChargeInGrid = false;
           }
       }

       public void readRequestList()
       {
           _IPaymentRequestView.LookUp_LoadingValue = 0;
           _IPaymentRequestView.LookUp_LoadingMessage = "Fetching Data";
           _IPaymentRequestView.qryRequestList = _ServiceUnit.PaymentRequestService.readRequest(_IPaymentRequestView.EmpCode);
       }

       public void Approve()
       {
           //_ServiceUnit.PaymentRequestService.ApproveRequest(_IPaymentRequestView.SelectedRequestNo, _IPaymentRequestView.TblAuthorizationHdr);
       }

       public void Deny()
       {
           //_ServiceUnit.PaymentRequestService.DenyRequest(_IPaymentRequestView.SelectedRequestNo, _IPaymentRequestView.TblAuthorizationHdr);
       }

       public void readPaymentRequestHdrByRequestNo()
       {
           _IPaymentRequestView.TblPaymentRequestHdr = _ServiceUnit.PaymentRequestService.ReadPaymentRequestHdrByReqNo(_IPaymentRequestView.SelectedRequestNo);
       }

       public void readpaymentRequestDtlByRequestNo()
       {
           _IPaymentRequestView.TblPaymentRequestDtl = _ServiceUnit.PaymentRequestService.ReadPaymentRequestDtlByReqNo(_IPaymentRequestView.SelectedRequestNo);
       }

       public void readUserDept()
       {
           _IPaymentRequestView.DeptCode = _ServiceUnit.PaymentRequestService.GetDeptCodeByEmpCode(_IPaymentRequestView.EmpCode);
       }

       public void GetInvoiceNo()
       {
           _IPaymentRequestView.InvoiceNo = _ServiceUnit.PaymentRequestService.GetInvoiceNo(_IPaymentRequestView.RequestNo);
       }

       public void GetPaymentNo()
       {
           _IPaymentRequestView.PaymentNo = _ServiceUnit.PaymentRequestService.GetPaymentNo(_IPaymentRequestView.RequestNo);
       }

       public void New_CheckPRReference()
       {
           _IPaymentRequestView.IsDuplicated_Reference = _ServiceUnit.PaymentRequestService.New_CheckPRReference(_IPaymentRequestView.Reference,_IPaymentRequestView.VendorID);
       }

       public void Update_CheckPRReference()
       {
           _IPaymentRequestView.IsDuplicated_Reference = _ServiceUnit.PaymentRequestService.Update_CheckPRReference(_IPaymentRequestView.Reference, _IPaymentRequestView.VendorID, _IPaymentRequestView.RequestNo);
       }

       public void readPRListEncodedByUser()
       {
           _IPaymentRequestView.qryEncodedRequestList = _ServiceUnit.PaymentRequestService.ReadPRListEncodedByUser(_IPaymentRequestView.EmpCode, _IPaymentRequestView.qryRequestListCriteria);
       }

       //public void readPRListUploadedByUser()
       //{
       //    _IPaymentRequestView.qryBatchPaymentRequestList = _ServiceUnit.PaymentRequestService.readPRListUploadedByUser(_IPaymentRequestView.EmpCode);
       //}

       public void CanUpdate()
       {
           try
           {
               _IPaymentRequestView.CanUpdate = _ServiceUnit.PaymentRequestService.CanUpdate(_IPaymentRequestView.qryChargeInfo,
                                                                                             _IPaymentRequestView.qryRequestForm,
                                                                                             _IPaymentRequestView.TblPaymentRequestDtl,
                                                                                             _IPaymentRequestView.DueDate,
                                                                                             _IPaymentRequestView.IsDuplicated_Reference,
                                                                                             _IPaymentRequestView.FileSize);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IPaymentRequestView.CanUpdate = false;
           }
       }

       public void ReadRefPurpose()
       {
           // REFERENCE PURPOSE NG PAYMENT. 
           _IPaymentRequestView.RefPaymentRequestPurpose = _ServiceUnit.PaymentRequestService.readRefPurpose();
       }

       public void readDtlUpload_ExcelFileContents()
       {
           _IPaymentRequestView.BGUpload_Percentage = 0;
           _IPaymentRequestView.BGUpload_Report_Message = "Reading & Extracting File";
           _IPaymentRequestView.Dt = _ServiceUnit.PaymentRequestService.readExcelFileContents(_IPaymentRequestView.SourceFile);
       }

       public void readBatchUploadExcel()
       {
           _IPaymentRequestView.BGUpload_Percentage = 0;
           _IPaymentRequestView.BGUpload_Report_Message = "Reading & Extracting File";
           _IPaymentRequestView.Dt = _ServiceUnit.PaymentRequestService.readBatchUploadExcel(_IPaymentRequestView.SourceFile);
       }

       public void CanUpload_BatchUpload()
       {
           IList<qryPRBatchUpload> _qryPRBatchUpload_List = new List<qryPRBatchUpload>();
           qryPRBatchUpload _qryPRBatchUpload = new qryPRBatchUpload();
           bool _CheckEror = false;
           string _RefNo = string.Empty;
           string _CurrentClassID = string.Empty;

           for (int i = 0; i < _IPaymentRequestView.qryExcelFileContent_PRBatchUpload.Count; i++)
           {
               try
               {   
                   int row = i + 1;
                   _qryPRBatchUpload = new qryPRBatchUpload();
                   decimal Percentage = row / Convert.ToDecimal(_IPaymentRequestView.qryExcelFileContent_PRBatchUpload.Count);
                   _IPaymentRequestView.BGUpload_Percentage = Convert.ToInt32(Percentage * 100);
                   _IPaymentRequestView.BGUpload_Report_Message = "Checking Details";
                   _qryPRBatchUpload = _IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i];
                   bool _IsRefnoRepeated = false;
                   if (string.IsNullOrEmpty(_RefNo))
                   {
                       _RefNo = _IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i].ReferenceNo;
                   }
                   else
                   {
                       if (_RefNo == _IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i].ReferenceNo)
                       {
                           _IsRefnoRepeated = true;
                       }
                       _RefNo = _IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i].ReferenceNo;
                   }
                   _CurrentClassID = _IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i].ClassID;
                   _CheckEror = _ServiceUnit.PaymentRequestService.CheckBatchUpload(_IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i],
                       i, _IsRefnoRepeated, _CurrentClassID, _IPaymentRequestView.PR_ScannedDocsPath,_IPaymentRequestView.CharList);
                   //_IPaymentRequestView.CanUpdateChargeInGrid = true;
               }
               catch (Exception e)
               {
                   _qryPRBatchUpload.Error = e.Message;
                   //this.NotifyInterface(e.Message, false);
                   //_IPaymentRequestView.CanInsertToGrid = false;
                   //break;
               }
               _qryPRBatchUpload_List.Add(_qryPRBatchUpload);
           }
           _IPaymentRequestView.qryExcelFileContent_PRBatchUpload = _qryPRBatchUpload_List;
        }

       public void PR_CreateBatch()
       {
           //Check for Vendor, Create if not exists
           string _VendorID = string.Empty;
           for (int i = 0; i < _IPaymentRequestView.qryExcelFileContent_PRBatchUpload.Count; i++)
           {
               int row = i + 1;
               decimal Percentage = row / Convert.ToDecimal(_IPaymentRequestView.qryExcelFileContent_PRBatchUpload.Count);
               _IPaymentRequestView.BGUpload_Percentage = 0;
               _IPaymentRequestView.BGUpload_Report_Message = "Checking/Creating Vendors " + Convert.ToInt32(Percentage * 100);

               _VendorID = _IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i].VendorID;
               if (string.IsNullOrEmpty(_VendorID))
               {
                   //Generate Temp Vendor
                   _VendorID = _ServiceUnit.PaymentRequestService.GenerateVendorID();
                   _IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i].VendorID = _VendorID;
               }

               _ServiceUnit.PaymentRequestService.CheckVendor_BatchUpload
                   (_VendorID, _IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i].CompanyName,
                    _IPaymentRequestView.EmpCode);
           }

           for (int i = 0; i < _IPaymentRequestView.qryExcelFileContent_PRBatchUpload.Count; i++)
           {
               int row = i + 1;
               decimal Percentage = row / Convert.ToDecimal(_IPaymentRequestView.qryExcelFileContent_PRBatchUpload.Count);
               _IPaymentRequestView.BGUpload_Percentage = 0;//Convert.ToInt32(Percentage * 100); 
               _IPaymentRequestView.BGUpload_Report_Message = "Inserting Request " + Convert.ToInt32(Percentage * 100);
               _ServiceUnit.PaymentRequestService.CreatePR(_IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i], 
                                                           _IPaymentRequestView.EmpCode, _IPaymentRequestView.SourceFile,
                                                           _IPaymentRequestView.PR_ScannedDocsPath,_IPaymentRequestView.PR_Docs_ServerPath);
           }
       }

       public void PR_CanBatchUpload()
       {
           for (int i = 0; i < _IPaymentRequestView.qryExcelFileContent_PRBatchUpload.Count; i++)
           {
               try
               {
                   int row = i + 1;
                   decimal Percentage = row / Convert.ToDecimal(_IPaymentRequestView.qryExcelFileContent_PRBatchUpload.Count);
                   _IPaymentRequestView.BGUpload_Percentage = 0 ;
                   _IPaymentRequestView.BGUpload_Report_Message = "Checking Details " + Convert.ToInt32(Percentage * 100);
                   _ServiceUnit.PaymentRequestService.CanBatchUpload(_IPaymentRequestView.qryExcelFileContent_PRBatchUpload[i], i, _IPaymentRequestView.FileSize);
                   _IPaymentRequestView.CanCreate = true;
               }
               catch (Exception e)
               {
                   this.NotifyInterface(e.Message, false);
                   _IPaymentRequestView.CanCreate = false;
                   break;
               }    
           }
       }


       public void GetDeptDescByDeptCode()
       {
           _IPaymentRequestView.Search_Dtl_DeptDesc = _ServiceUnit.PaymentRequestService.CheckDept(_IPaymentRequestView.SearchString);
       }

       public void Check_UniqueFileName()
       {
           try
           {
               _IPaymentRequestView.BGUpload_Percentage = 0;
               _IPaymentRequestView.BGUpload_Report_Message = "Checking Details";
               _IPaymentRequestView.CanUpload = _ServiceUnit.PaymentRequestService.Check_UniqueFileName(_IPaymentRequestView.SourceFile);
               _IPaymentRequestView.CanUpload = true;
           }
           catch (Exception e)
           {
               _IPaymentRequestView.BGUpload_Report_Message = "Checking Finish";
               this.NotifyInterface(e.Message, false);
               _IPaymentRequestView.CanUpload = false;
           }
           
       }

       public void GetUploadedRequestList()
       {
           _IPaymentRequestView.LookUp_LoadingValue = 0;
           _IPaymentRequestView.LookUp_LoadingMessage = "Fetching Data";
           _IPaymentRequestView.qryUploadedRequestList = _ServiceUnit.PaymentRequestService.GetUploadedRequestList(_IPaymentRequestView.EmpCode);
       }

       public void Approve_Print_EncodedRequest()
       {
           try
           {
               _IPaymentRequestView.LookUp_LoadingMessage = "Sending Email Notification - Please Wait";
               bool IsEmailSent = false;
               SendEmail(_IPaymentRequestView.SelectedRequestToApproveList, ref IsEmailSent);

               if (!IsEmailSent)
               {
                    _IPaymentRequestView.LookUp_LoadingValue = 100; 
                    this.NotifyInterface("Unable to Send Email Endorsement. Please check your internet connection or contact your administrator.", false);
                    _IPaymentRequestView.CanCreate = false;
                    return;
               }

               for (int i = 0; i < _IPaymentRequestView.SelectedRequestToApproveList.Count; i++)
               {
                   int row = i + 1;
                   //decimal Percentage = (row * 100) / Convert.ToDecimal(_IPaymentRequestView.SelectedRequestToApproveList.Count);
                   _IPaymentRequestView.LookUp_LoadingValue = 0;
                   _IPaymentRequestView.LookUp_LoadingMessage = "Approving Request - Please Wait" + ((row * 100) / _IPaymentRequestView.SelectedRequestToApproveList.Count) + " %";
                   _ServiceUnit.PaymentRequestService.ApproveRequest(_IPaymentRequestView.SelectedRequestToApproveList[i], _IPaymentRequestView.EmpCode);
               }
               
               _IPaymentRequestView.RequestNoList_ForPrinting = string.Join(",", _IPaymentRequestView.SelectedRequestToApproveList);
               Do_PrintAuthorizedPaymentRequest();
               _IPaymentRequestView.CanCreate = true;
           }
           catch (Exception e)
           {
               _IPaymentRequestView.LookUp_LoadingValue = 100;
               _IPaymentRequestView.LookUp_LoadingMessage = "Error: " + e.Message;
               this.NotifyInterface(e.Message, false);
               _IPaymentRequestView.CanCreate = false; 
           } 
       }

       public void DenyEncodedRequest()
       {
           for (int i = 0; i < _IPaymentRequestView.SelectedRequestToApproveList.Count; i++)
           {
               int row = i + 1;
               //decimal Percentage = row / Convert.ToDecimal(_IPaymentRequestView.SelectedRequestToApproveList.Count);
               _IPaymentRequestView.LookUp_LoadingValue = 0;
               _IPaymentRequestView.LookUp_LoadingMessage = "Denying Request " + ((row * 100) / _IPaymentRequestView.SelectedRequestToApproveList.Count) + " %";
               _ServiceUnit.PaymentRequestService.DenyRequest(_IPaymentRequestView.SelectedRequestToApproveList[i], _IPaymentRequestView.EmpCode);
           }
       }

       public void Approve_Print_UploadedRequest()
       {
           try
           {
               for (int i = 0; i < _IPaymentRequestView.SelectedRequestToApproveList.Count; i++)
               {
                   int row = i + 1;
                   //decimal Percentage = row / Convert.ToDecimal(_IPaymentRequestView.SelectedRequestToApproveList.Count);
                   _IPaymentRequestView.LookUp_LoadingValue = 0;
                   _IPaymentRequestView.LookUp_LoadingMessage = "Getting requests - Please Wait";
                   List<string> RequestNoList = new List<string>();
                   RequestNoList = _ServiceUnit.PaymentRequestService.GetRequestListByUploadedBatchFileName(_IPaymentRequestView.SelectedRequestToApproveList[i]);

                   _IPaymentRequestView.LookUp_LoadingMessage = "Sending Email Notification - Please Wait";
                   bool IsEmailSent = false;
                   SendEmail(RequestNoList, ref IsEmailSent);

                   if (!IsEmailSent)
                   {
                       _IPaymentRequestView.LookUp_LoadingValue = 100;
                       this.NotifyInterface("Unable to Send Email Endorsement. Please check your internet connection or contact your administrator.", false);
                       _IPaymentRequestView.CanCreate = false;
                       return;
                   }

                   for (int reqno = 0; reqno < RequestNoList.Count; reqno++)
                   {
                       row = reqno + 1;
                       //Percentage = row / Convert.ToDecimal(RequestNoList.Count);
                       _IPaymentRequestView.LookUp_LoadingMessage = "Approving Request - Please Wait" + ((row * 100) / RequestNoList.Count) + " %";
                       _ServiceUnit.PaymentRequestService.ApproveRequest(RequestNoList[reqno], _IPaymentRequestView.EmpCode);
                   }
               }
               _IPaymentRequestView.CanCreate = true; 
           }
           catch (Exception e)
           {
               _IPaymentRequestView.LookUp_LoadingValue = 100;
               _IPaymentRequestView.LookUp_LoadingMessage = "Authorization Error: " + e.Message;
               _IPaymentRequestView.CanCreate = false; 
               this.NotifyInterface(e.Message, false);
           }
       }

       public void DenyUploadedRequest()
       {
           for (int i = 0; i < _IPaymentRequestView.SelectedRequestToApproveList.Count; i++)
           {
               int row = i + 1;
               //decimal Percentage = row / Convert.ToDecimal(_IPaymentRequestView.SelectedRequestToApproveList.Count);
               _IPaymentRequestView.LookUp_LoadingValue = 0;
               _IPaymentRequestView.LookUp_LoadingMessage = "Getting requests of requests ";
               List<string> RequestNoList = new List<string>();
               RequestNoList = _ServiceUnit.PaymentRequestService.GetRequestListByUploadedBatchFileName(_IPaymentRequestView.SelectedRequestToApproveList[i]);

               for (int ReqNo = 0; ReqNo < RequestNoList.Count; ReqNo++)
               {
                   row = ReqNo + 1;
                   _IPaymentRequestView.LookUp_LoadingMessage = "Denying Request " + ((row * 100) / RequestNoList.Count) + " %";
                   _ServiceUnit.PaymentRequestService.DenyRequest(RequestNoList[ReqNo], _IPaymentRequestView.EmpCode);
               }
               //foreach (string item in RequestNoList)
               //{
               //    //Percentage = row / Convert.ToDecimal(RequestNoList.Count);
               //    _IPaymentRequestView.LookUp_LoadingMessage = "Denying Request " + ((row * 100) / RequestNoList.Count) + " %";
               //    _ServiceUnit.PaymentRequestService.DenyRequest(item, _IPaymentRequestView.EmpCode);
               //} 
           }
       }


       public void GetListRequestByBatchName()
       {
           _IPaymentRequestView.LookUp_LoadingValue = 50;
           _IPaymentRequestView.LookUp_LoadingMessage = "Fetching Data";
           _IPaymentRequestView.qryPopupRequestList = _ServiceUnit.PaymentRequestService.GetListRequestByBatchName(_IPaymentRequestView.SelectedPRBatchFileName);
           _IPaymentRequestView.LookUp_LoadingMessage = "Fetching Finish";
       }

       public void PrintAuthorizedPaymentRequests()
       {
           try
           {
               _IPaymentRequestView.LookUp_LoadingValue = 50;
               _IPaymentRequestView.LookUp_LoadingMessage = "Loading Details";

               Do_PrintAuthorizedPaymentRequest();

               _IPaymentRequestView.LookUp_LoadingMessage = "Authorized Requests Report Finish";
           }
           catch (Exception e)
           {
               _IPaymentRequestView.LookUp_LoadingValue = 100;
               _IPaymentRequestView.BGUpload_Report_Message = "Printing Error";
               this.NotifyInterface(e.Message, false); 
           } 
       }

       public void Do_PrintAuthorizedPaymentRequest()
       {
           Report _Report = new Report();
           _Report = _ServiceUnit.PaymentRequestService.PrintAuthorizedPaymentRequests(_IPaymentRequestView.RequestNoList_ForPrinting, _IPaymentRequestView.EmpCode, _IPaymentRequestView.RefCompany.CompanyName);
           _IPaymentRequestView.ReportName = _Report.ReportName;
           _IPaymentRequestView.WindowName = _Report.WindowName;
           _IPaymentRequestView.SelectionFormula = _Report.SelectionFormula;
           _IPaymentRequestView.FormulaFields = _Report.FormulaFields;
           _IPaymentRequestView.ParameterFields = _Report.ParameterFields;
       }


       public void GetRequestNoListByBatchName()
       { 
           _IPaymentRequestView.RequestNoList_ForPrinting = _ServiceUnit.PaymentRequestService.GetRequestNoListByBatchName(_IPaymentRequestView.SelectedPRBatchFileName);
       }

       public void GetReprintPRList_Encoded()
       {
           _IPaymentRequestView.qryEncodedRequestList_Reprint = _ServiceUnit.PaymentRequestService.
                                                      GetReprintPaymentRequestList_Encoded(_IPaymentRequestView.qryReprintCriteria, _IPaymentRequestView.EmpCode);
       }

       public void GetReprintPRList_Uploaded()
       {
           _IPaymentRequestView.qryBatchPaymentRequestList_Reprint = _ServiceUnit.PaymentRequestService.
                                                                             GetReprintPaymentRequestList_Uploaded(_IPaymentRequestView.qryReprintCriteria, _IPaymentRequestView.EmpCode);
       }

       public void RePrintSelectedBatch()
       {
           List<string> RequestNos = new List<string>();
           RequestNos = _ServiceUnit.PaymentMaintenanceService.GetRequestNoListByBatchNo(_IPaymentRequestView.UploadedFileName);

           _IPaymentRequestView.RequestNoList_ForPrinting = string.Join(",", RequestNos);
           Do_PrintAuthorizedPaymentRequest();
       }

       public void GetVendorATCByVendorID()
       {
           _IPaymentRequestView.VendorATC = _ServiceUnit.PaymentMaintenanceService.GetVendorATCByVendorID(_IPaymentRequestView.VendorID);
       }

       public void CanAuthorize()
       {
           try
           {
               _IPaymentRequestView.CanAuthorize = _ServiceUnit.PaymentRequestService.CanAuthorize(_IPaymentRequestView.EmpCode, _IPaymentRequestView.UserDeptCode);
           }
           catch (Exception e)
           {
               _IPaymentRequestView.CanAuthorize = false;
               this.NotifyInterface(e.Message, false); 
           }
       }

       public void SendEmail(List<string> _requestNoList, ref bool IsEmailSent)
       { 
           //switch (_IPaymentRequestView.UserDeptCode)
           //{
               //case "MRDEV":
               //case "MRWB":
               //case "AUDIT":
                 
           //        break;
           //}

            if (!string.IsNullOrEmpty(_ServiceUnit.PaymentRequestService.CheckPREmailNotifByEmpCode(_IPaymentRequestView.EmpCode)))
            {
                List<string> _AttachmentList = new List<string>();
                StringBuilder _EmailTableBody = new StringBuilder();
                string _RequestAuditUser = string.Empty; 
                foreach (string _requestNo in _requestNoList)
                {
                    //if (_IPaymentRequestView.TblEmployee.DeptCode.Equals("HRA"))
                    //{
                    //    if (!_ServiceUnit.PaymentRequestService.IsValidToSendNotif(_requestNo))
                    //    {
                    //        continue;
                    //    }
                    //}
                    StringBuilder _sb = new StringBuilder();
                    _AttachmentList.AddRange(GetAttachmentsList(_requestNo, _IPaymentRequestView.PR_Docs_ServerPath));
                    _sb = _ServiceUnit.PaymentRequestService.CreateEmailTableBody(_requestNo);
                    _EmailTableBody.Append(_sb.ToString());
                    _RequestAuditUser = _ServiceUnit.PaymentRequestService.GetAuditUserByReqNo(_requestNo);
                }

                int _FilesSize = Convert.ToInt32(GetFileSizeUploadedDocs(_AttachmentList));
                if (_FilesSize >= 8)
                {
                    throw new Exception("Unable to approve. Selected requests has more than 8mb attachments. Please try to approve 1 request at a time.");
                }

                if (string.IsNullOrEmpty(_EmailTableBody.ToString()) || _EmailTableBody.Length <= 0)
                {
                    return;
                }

                _ServiceUnit.PaymentRequestService.SendEmailPRNotif(_IPaymentRequestView.UserDeptCode, _IPaymentRequestView.EmpCode,
                                                                   _EmailTableBody, _AttachmentList, _RequestAuditUser, _IPaymentRequestView.RefCompany.CompanyCode, ref IsEmailSent, _requestNoList);
            }
            else
            {
                IsEmailSent = true;
            }
       }


       public string GetFileSizeUploadedDocs(List<string> _AttachmentList)
       {
           long length = 0;

           for (int i = 0; i < _AttachmentList.Count; i++)
           {
               length += new System.IO.FileInfo(_AttachmentList[i].ToString()).Length;

           }
           length = length / (1024 * 1024);

           return length.ToString();
       }

       public List<string> GetAttachmentsList(string ReferenceNo, string ServerPath)
       {
           List<string> _AttachmentsList = new List<string>();
           if (!string.IsNullOrEmpty(ReferenceNo))
           {
               DirectoryInfo directory = new DirectoryInfo(ServerPath);
               List<FileInfo> FileList = new List<FileInfo>();
               FileList = directory.GetFiles("*" + ReferenceNo.Replace(@"-", string.Empty).TrimStart().TrimEnd().ToUpper() + "*.*",
                                                           SearchOption.AllDirectories).ToList();
               foreach (FileInfo FileInfo in FileList)
               {
                   _AttachmentsList.Add(FileInfo.FullName);
               }
           }

           return _AttachmentsList;
       }

       public void UpdateLoder()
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
               List<RefATC> _RefATCList = new List<RefATC>();
               _qryCoaList = _ServiceUnit.InvoiceService.GetActiveCOAList();
               _TblChartOfAccountsDepartmentList = _ServiceUnit.InvoiceService.GetCOADeptList();//_ServiceUnit.InvoiceService.GetCOA().ToList();
               _RefPaymentRequestTypeList = _ServiceUnit.InvoiceService.readClassID().ToList();
               _RefATCList = _ServiceUnit.PaymentRequestService.GetATCList();

               foreach (var item in _IPaymentRequestView.LoaderArray)
               {
                   int _CurrentRow = 1;
                   switch (item.ToUpper())
                   {
                       case "PAYMENT REQUEST LOADER -BATCH":
                           FileName = Path.Combine(_IPaymentRequestView.LoaderTemplate_Path, "Payment request loader -batch.xls");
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
                           _CurrentRow = 1;
                           for (int i = 0; i < _RefATCList.Count; i++)
                           {
                               _CurrentRow++;
                               xlWorkSheet.Cells[_CurrentRow, 4] = _RefATCList[i].ATC;
                           }

                           xlWorkBook.SaveAs(FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal,
                                 Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
                                 Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                           CloseExcelGarbage();
                           break;

                       case "PAYMENT REQUEST LOADER- SINGLE":
                           FileName = Path.Combine(_IPaymentRequestView.LoaderTemplate_Path, "Payment request loader- single.xls");
                           xlWorkBook = xlApp.Workbooks.Add(FileName);
                           xlWorkSheet = xlWorkBook.Worksheets.get_Item("Sheet2");
                           xlWorkSheet.Unprotect(MisValue);
                           xlRange = xlWorkSheet.UsedRange;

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
                   }
               }
           }
           catch (Exception ex)
           {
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

    }
}
