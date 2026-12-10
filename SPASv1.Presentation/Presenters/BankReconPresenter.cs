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
using SPASv1.Domain.Models;

namespace SPASv1.Presentation.Presenters
{
    public class BankReconPresenter
    {
        IBankReconView _IBankReconView;
        private ServiceUnit _ServiceUnit;

        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;
        private Excel.Range xlRange;

        public BankReconPresenter(IBankReconView IBankReconView)
        {
            this._IBankReconView = IBankReconView;
            _ServiceUnit = new ServiceUnit();
            Change += IBankReconView.GetMessage;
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

        public void LoadBankList()
        {
            _IBankReconView.qryBankList = _ServiceUnit.BankReconService.GetBankList();
        }

        public void CheckFileName()
        {
            try
            {
                _IBankReconView.CanCreate = _ServiceUnit.BankReconService.CheckFileName_BankRecon(_IBankReconView.FileDestination);
                if (_IBankReconView.CanCreate)
                {
                    string _FileName = Path.GetFileNameWithoutExtension(_IBankReconView.FileDestination);
                    if (_IBankReconView.FileDestination.Contains("CIB_"))
                    {
                        //IsCIB = true; 
                        _IBankReconView.IsCIB = true;
                        _FileName = _FileName.Replace("CIB_", "");
                    }
                    _IBankReconView.BankCode = _FileName.Substring(0, _FileName.IndexOf("-"));
                    _IBankReconView.BankAcctNo = _FileName.Substring(_FileName.LastIndexOf('-') + 1);
                }
            }
            catch (Exception ex)
            {
                _IBankReconView.CanCreate = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void Save()
        {
            
                _IBankReconView.LoadingValue = 30;
                _IBankReconView.LoadingMessage = "Extracting Data";
                //List<TblBankReconDtl> BankReconDtlList = new List<TblBankReconDtl>();
                //BankReconDtlList.AddRange(_IBankReconView.Extracted_BankReconDtl);

                _IBankReconView.LoadingMessage = "Saving Bank Recon 0%";
                string _BankReconNo = _ServiceUnit.BankReconService.CreateBankReconHdr(_IBankReconView.FileDestination, _IBankReconView.EmpCode);
                for (int i = 0; i < _IBankReconView.Extracted_BankReconDtl.Count; i++)
                {
                    try
                    {
                        int row = i + 1;
                        _IBankReconView.LoadingValue = 0;
                        _IBankReconView.LoadingMessage = "Saving Bank Recon " + ((row * 100) / _IBankReconView.Extracted_BankReconDtl.Count) + " %";
                        //if (_IBankReconView.IsCIB)
                        //{
                        //    if (_IBankReconView.Extracted_BankReconDtl[i].CheckNo.Contains("-"))
                        //    {
                        //        _IBankReconView.Extracted_BankReconDtl[i].CheckNo = _IBankReconView.Extracted_BankReconDtl[i].CheckNo.Substring(_IBankReconView.Extracted_BankReconDtl[i].CheckNo.LastIndexOf('-') + 1).Trim();
                        //    }
                        //    else
                        //    {
                        //        _IBankReconView.Extracted_BankReconDtl[i].CheckNo = _IBankReconView.Extracted_BankReconDtl[i].CheckNo.Substring(_IBankReconView.Extracted_BankReconDtl[i].CheckNo.LastIndexOf('#') + 1).Trim();
                        //    }
                        //}
                        _IBankReconView.Extracted_BankReconDtl[i].BankReconNo = _BankReconNo;

                        _ServiceUnit.BankReconService.CreateBankReconDtl(_IBankReconView.Extracted_BankReconDtl[i], _IBankReconView.EmpCode, _IBankReconView.IsCIB);
                    }
                    catch (Exception ex)
                    {
                        _IBankReconView.CanCreate = false;
                        this.NotifyInterface(ex.Message, false);
                        break;
                    } 
                }
                _IBankReconView.DisplayTotalAmount = "Total amount uploaded: " + _IBankReconView.Extracted_BankReconDtl.Sum(a => a.Amount).ToString("N2") + "\n" + "Total Rows: " + _IBankReconView.Extracted_BankReconDtl.Count;
           
        }

        public void GetBankReconListByBankAcctNo()
        {
            _IBankReconView.qryBankReconList = _ServiceUnit.BankReconService.GetBankReconList_ByBankAcctNo(_IBankReconView.qryBankReconCriteria);
        }

        public void GetBankReconListByCheckNo()
        {
            _IBankReconView.qryBankReconList = _ServiceUnit.BankReconService.GetBankReconList_ByCheckNo(_IBankReconView.qryBankReconCriteria);
        }

        public void CanCreate()
        {
            try
            {
                _IBankReconView.LoadingValue = 30;
                _IBankReconView.LoadingMessage = "Extracting Data";
                //IList<TblBankReconDtl> _Extracted_BankReconDtl = new List<TblBankReconDtl>();
                //IList<TblBankReconDtl> _Return_BankReconDtl = new List<TblBankReconDtl>();
                string _TrxType = string.Empty;
                _TrxType = "CV";
                if (_IBankReconView.IsCIB)
                {
                    _TrxType = "CIB";
                }
                _IBankReconView.Extracted_BankReconDtl = _ServiceUnit.BankReconService.ExtractExcelData(_IBankReconView.FileDestination, _IBankReconView.BankCode, _TrxType, _IBankReconView.IsCIB);
                _IBankReconView.LoadingMessage = "Checking Data";
                _IBankReconView.CanCreate = _ServiceUnit.BankReconService.CanCreate(_IBankReconView.Extracted_BankReconDtl, _TrxType);
                //_IBankReconView.Extracted_BankReconDtl = _ServiceUnit.BankReconService.ExtractExcelData(_IBankReconView.FileDestination,_IBankReconView.BankCode);

                //List<TblBankReconDtl> BankReconDtlList = new List<TblBankReconDtl>();
                //BankReconDtlList.AddRange(_IBankReconView.Extracted_BankReconDtl);
                //string _CheckNoNotExists = string.Empty;



                //_IBankReconView.LoadingMessage = "Checking Details 0%";
                //for (int i = 0; i < _Extracted_BankReconDtl.Count; i++)
                //{
                //    int row = i + 1;
                //    _IBankReconView.LoadingValue = 0;
                //    _IBankReconView.LoadingMessage = "Getting Bank Recon Details " + ((row * 100) / _Extracted_BankReconDtl.Count) + " %";

                //    if (_IBankReconView.IsCIB)
                //    {
                //        if (_Extracted_BankReconDtl[i].CheckNo.Contains("-"))
                //        {
                //            _Extracted_BankReconDtl[i].CheckNo = _Extracted_BankReconDtl[i].CheckNo.Substring(_Extracted_BankReconDtl[i].CheckNo.LastIndexOf('-') + 1).Trim();
                //        }
                //        else
                //        {
                //            _Extracted_BankReconDtl[i].CheckNo = _Extracted_BankReconDtl[i].CheckNo.Substring(_Extracted_BankReconDtl[i].CheckNo.LastIndexOf('#') + 1).Trim();
                //        }
                //    }

                //    _IBankReconView.CanCreate = _ServiceUnit.BankReconService.CanCreate(_Extracted_BankReconDtl[i].CheckNo);

                //    if (string.IsNullOrEmpty(_ServiceUnit.BankReconService.CheckChkNo(_Extracted_BankReconDtl[i].CheckNo)))
                //    {
                //        _CheckNoNotExists += "\n " + _Extracted_BankReconDtl[i].CheckNo;

                //        //continue;
                //    }

                //    _Return_BankReconDtl.Add(_Extracted_BankReconDtl[i]);
                //}

                //if (_Return_BankReconDtl.Count <= 0)
                //{
                //    throw new Exception("No checks were found. Checking Completed.");
                //}

                //_IBankReconView.NotExistsCheckNoList = _CheckNoNotExists;
                //_IBankReconView.Extracted_BankReconDtl = _Return_BankReconDtl;
            }
            catch (Exception ex)
            {
                _IBankReconView.CanCreate = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GetCheckHistoryByDate()
        {
            _IBankReconView.TblChkHistory = _ServiceUnit.BankReconService.GetCheckHistoryByDate(_IBankReconView.qryChkHistoryCriteria);
        }

        public void GetTypeOfPaymentList()
        {
            _IBankReconView.qryPaymentTypeBankAccounts = _ServiceUnit.BankReconService.GetTypeOfPaymentList();
        }

        public void GetBankReconReport()
        {
            _IBankReconView.LoadingValue = 0;
            _IBankReconView.LoadingMessage = "Fetching Date";
            _IBankReconView.qryBankReconReport = _ServiceUnit.BankReconService.GetBankReconReport(_IBankReconView.qryReconReportCriteria);
            _IBankReconView.LoadingMessage = "Fetching Finish!";
        }

        public void CanCreateReport()
        {
            try
            {
                _IBankReconView.CanCreate = _ServiceUnit.BankReconService.CanCreateReconReport(_IBankReconView.qryBankReconReport);
            }
            catch (Exception ex)
            {
                _IBankReconView.CanCreate = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CreateReconReport()
        {
            try
            {
                string FileName = string.Empty;
                string Path = string.Empty;
                object MisValue = System.Reflection.Missing.Value;

                string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;
                Path = _IBankReconView.BankRecon_RptLocalPath;

                Path = Path + _IBankReconView._RefCompany.CompanyCode.ToUpper() + @"\" + Date;
                if (!File.Exists(Path))
                {
                    //File.Delete(BankCode);
                    Directory.CreateDirectory(Path);
                }

                FileName = Path + @"\" + "BankRecon_" + _IBankReconView.qryReconReportCriteria.RptType.ToUpper();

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


                xlWorkSheet.Cells[1, 1] = "POSTING DATE";
                xlWorkSheet.Cells[1, 2] = "BRANCH DESCRIPTION";
                xlWorkSheet.Cells[1, 3] = "DEBIT";
                xlWorkSheet.Cells[1, 4] = "CREDIT";
                xlWorkSheet.Cells[1, 5] = "CHECK NUMBER";
                xlWorkSheet.Cells[1, 6] = "DATE OF CHECK";
                xlWorkSheet.Cells[1, 7] = "PAYMENT STATUS";

                int _CurrentRow = 1;
                for (int i = 0; i < _IBankReconView.qryBankReconReport.Count; i++)
                {
                    int row = i + 1;
                    _IBankReconView.LoadingValue = 0;
                    _IBankReconView.LoadingMessage = "Generating Bank Recon Details " + ((row * 100) / _IBankReconView.qryBankReconReport.Count) + " %";

                    _CurrentRow = _CurrentRow + 1;

                    xlWorkSheet.Cells[_CurrentRow, 1] = _IBankReconView.qryBankReconReport[i].PostingDate;
                    xlWorkSheet.Cells[_CurrentRow, 2].NumberFormat = "@";
                    xlWorkSheet.Cells[_CurrentRow, 2] = _IBankReconView.qryBankReconReport[i].BranchDesc;
                    xlWorkSheet.Cells[_CurrentRow, 3].NumberFormat = "#,###,###.00;(#,###,###.00)";
                    xlWorkSheet.Cells[_CurrentRow, 3] = _IBankReconView.qryBankReconReport[i].Debit;
                    xlWorkSheet.Cells[_CurrentRow, 4].NumberFormat = "#,###,###.00;(#,###,###.00)";
                    xlWorkSheet.Cells[_CurrentRow, 4] = _IBankReconView.qryBankReconReport[i].Credit;
                    xlWorkSheet.Cells[_CurrentRow, 5].NumberFormat = "@";
                    xlWorkSheet.Cells[_CurrentRow, 5] = _IBankReconView.qryBankReconReport[i].CheckNo;
                    xlWorkSheet.Cells[_CurrentRow, 6] = _IBankReconView.qryBankReconReport[i].ClearedDate;
                    xlWorkSheet.Cells[_CurrentRow, 7].NumberFormat = "@";
                    xlWorkSheet.Cells[_CurrentRow, 7] = _IBankReconView.qryBankReconReport[i].PaymentStatus;

                    if (_IBankReconView.qryBankReconReport[i].PaymentStatus == "CANCELLED")
                    {
                        for (int Col = 1; Col < 7; Col++)
                        {
                            xlRange = (Excel.Range)xlWorkSheet.Cells[_CurrentRow, Col];
                            xlRange.Font.Color = System.Drawing.Color.Red;
                        }
                    }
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
                System.Diagnostics.Process.Start(FileName);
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

        public void GetUnreconList()
        {
            _IBankReconView.qryUnreconciledList = _ServiceUnit.BankReconService.GetUnreconciledList(_IBankReconView.qryLookUpCriteria);
        }

        public void TagAsVerified()
        {
            for (int i = 0; i < _IBankReconView.qryVerifiyList.Count; i++)
            {
                int row = i + 1;
                _IBankReconView.LoadingValue = 0;

                _ServiceUnit.BankReconService.UpdateAsVerified(_IBankReconView.qryVerifiyList[i]);
                _IBankReconView.LoadingMessage = "Tagging as Verified " + ((row * 100) / _IBankReconView.qryVerifiyList.Count) + " %";

            }
            this.NotifyInterface("Tagging Finish.", true);
        }

        public void GetClassIDList()
        {
            _IBankReconView.RefPaymentRequestType = _ServiceUnit.BankReconService.GetClassIDList();
        }

        public void GetChkEndorsementList()
        {
            _IBankReconView.LoadingMessage = "Fetching Data";
            _IBankReconView.LoadingValue = 0;
            _IBankReconView.qryChkEndorsementList = _ServiceUnit.BankReconService.GetChkEndorsementList(_IBankReconView.qryLookUpCriteria);
        }

        public void CanEndorseChk()
        {
            try
            {
                _IBankReconView.LoadingMessage = "Checking Details and PIS Server";
                _IBankReconView.CanEndorse = _ServiceUnit.BankReconService.CanEndorseChk();
                //for (int i = 0; i < _IBankReconView.SelectedPyList.Count; i++)
                //{
                    //_IBankReconView.CanEndorse = _ServiceUnit.BankReconService.CanEndorseChk(_IBankReconView.SelectedPyList[i]);
                //}
            }
            catch (Exception e)
            {
                _IBankReconView.CanEndorse = false;
                this.NotifyInterface("Checking Endorsement Error: " + e.Message, true);
            }
        }

        public void EndorseSelectedPayment()
        {
            for (int i = 0; i < _IBankReconView.SelectedPyList.Count; i++)
            { 
                try
                {
                    int row = i + 1;
                    _IBankReconView.LoadingValue = 0;

                    _ServiceUnit.BankReconService.EndorseCheck(_IBankReconView.SelectedPyList[i], _IBankReconView.EmpCode);

                    _IBankReconView.LoadingMessage = "Endorsing Data " + ((row * 100) / _IBankReconView.SelectedPyList.Count) + " %";
                }
                catch (Exception e)
                {
                    if (!string.IsNullOrEmpty(e.Message))
                    {
                        if (e.Message.ToUpper().Contains("VIOLATION OF PRIMARY KEY"))
                        {
                            continue;
                        }
                    }
                    this.NotifyInterface("Endorsement Error on Payment No: " + _IBankReconView.SelectedPyList[i] + ". " + e.Message, true);
                    break;
                }
            }
        }


        public void CreateEndorsementReport()
        {
            try
            {
                string FileName = string.Empty;
                string Path = string.Empty;
                object MisValue = System.Reflection.Missing.Value;

                string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;
                Path = _IBankReconView.BankRecon_RptLocalPath;

                Path = Path + _IBankReconView._RefCompany.CompanyCode.ToUpper() + @"\" + Date;
                if (!File.Exists(Path))
                {
                    //File.Delete(BankCode);
                    Directory.CreateDirectory(Path);
                }

                FileName = Path + @"\" + "BankRecon_EndorsedCheck";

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

                xlWorkSheet.Cells[1, 1] = "";
                xlWorkSheet.Cells[1, 2] = "Remarks";
                xlWorkSheet.Cells[1, 3] = "Payment Date";
                xlWorkSheet.Cells[1, 4] = "Payment Name";
                xlWorkSheet.Cells[1, 5] = "Payment No.";
                xlWorkSheet.Cells[1, 6] = "Check No./Batch No.";
                xlWorkSheet.Cells[1, 7] = "Check Amount";
                xlWorkSheet.Cells[1, 8] = "Date Cleared";
                xlWorkSheet.Cells[1, 9] = "APV No.";
                xlWorkSheet.Cells[1, 10] = "Form Of Payment";
                xlWorkSheet.Cells[1, 11] = "Status";
                xlWorkSheet.Cells[1, 12] = "Check Additional CV Name";

                int _CurrentRow = 1;
                for (int i = 0; i < _IBankReconView.SelectedPyList.Count; i++)
                {
                    int row = i + 1;
                    _IBankReconView.LoadingValue = 0;
                    _IBankReconView.LoadingMessage = "Generating Bank Recon Endorsement Report " + ((row * 100) / _IBankReconView.SelectedPyList.Count) + " %";

                    _CurrentRow = _CurrentRow + 1;
                    qryRptEndorsedCheck _qryRptEndorsedCheck = new qryRptEndorsedCheck();
                    _qryRptEndorsedCheck = _ServiceUnit.BankReconService.GetEndorsedCheckRptByPayNo(_IBankReconView.SelectedPyList[i]);

                    xlWorkSheet.Cells[_CurrentRow, 1] = i + 1;
                    xlWorkSheet.Cells[_CurrentRow, 2] = _qryRptEndorsedCheck.Remarks;
                    xlWorkSheet.Cells[_CurrentRow, 3] = _qryRptEndorsedCheck.PaymentDate;
                    xlWorkSheet.Cells[_CurrentRow, 4] = _qryRptEndorsedCheck.PayeeName;
                    xlWorkSheet.Cells[_CurrentRow, 5] = _qryRptEndorsedCheck.PaymentNo;
                    xlWorkSheet.Cells[_CurrentRow, 6] = _qryRptEndorsedCheck.CheckNo;
                    xlWorkSheet.Cells[_CurrentRow, 7].NumberFormat = "@";
                    xlWorkSheet.Cells[_CurrentRow, 7] = _qryRptEndorsedCheck.CheckAmount;
                    xlWorkSheet.Cells[_CurrentRow, 8] = _qryRptEndorsedCheck.DateCleared;
                    xlWorkSheet.Cells[_CurrentRow, 9] = _qryRptEndorsedCheck.APVNo;
                    xlWorkSheet.Cells[_CurrentRow, 10] = _qryRptEndorsedCheck.FOP;
                    xlWorkSheet.Cells[_CurrentRow, 11] = _qryRptEndorsedCheck.Status;
                    xlWorkSheet.Cells[_CurrentRow, 12] = _qryRptEndorsedCheck.AddtlCVName; 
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
                System.Diagnostics.Process.Start(FileName);
            }
            catch (Exception ex)
            {
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlRange);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkBook);
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(xlApp);
                _IBankReconView.CanEndorse = false;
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
