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
using SPASv1.Service.Utilities;

namespace SPASv1.Presentation.Presenters
{
    public class PaymentMaintenancePresenter
    {
        IPaymentMaintenanceView _IPaymentMaintenanceView;
        private ServiceUnit _ServiceUnit;

        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;
        private Excel.Range xlRange;

        public PaymentMaintenancePresenter(IPaymentMaintenanceView IPaymentMaintenanceView)
        {
            this._IPaymentMaintenanceView = IPaymentMaintenanceView;
            _ServiceUnit = new ServiceUnit();
            Change += IPaymentMaintenanceView.GetMessage;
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
            throw new NotImplementedException();
        }

        public void GetFOPListByDate()
        {
            _IPaymentMaintenanceView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentMaintenanceView.qryPostingTypeOfPayment_List = _ServiceUnit.PaymentMaintenanceService.GetFOPListByDate(_IPaymentMaintenanceView.IsMISPSelected, _IPaymentMaintenanceView.qryPaymentMaintenanceCriteria);
            _IPaymentMaintenanceView.LookUp_LoadingValue = 100;
            _IPaymentMaintenanceView.LookUp_LoadingMessage = "Search Complete";

        }

        public void GetPaymentsList_ForPosting()
        {
            _IPaymentMaintenanceView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentMaintenanceView.qryPaymentListForPosting = _ServiceUnit.PaymentMaintenanceService.GetPaymentsList_ForPosting(_IPaymentMaintenanceView.IsMISPSelected, _IPaymentMaintenanceView.qryPaymentMaintenanceCriteria);
            _IPaymentMaintenanceView.LookUp_LoadingValue = 100;
            _IPaymentMaintenanceView.LookUp_LoadingMessage = "Search Complete";
        }

        public void PostPaymentByPaymentNo()
        {
            string _CurrentPaymentNo = string.Empty;
            bool _IsCSP = false;
            bool _IsMktgExp = false;
            List<string> _CSPPaymentList = new List<string>();
            List<string> _MktgPaymentList = new List<string>();
            string[] ClassIDList = { "CSP", "MKTG SRV EXPENSE" };

            _IPaymentMaintenanceView.Posting_LoadingValue = 0;

            try
            {
                for (int i = 0; i < _IPaymentMaintenanceView.PaymentList.Count; i++)
                {
                    _CurrentPaymentNo = _IPaymentMaintenanceView.PaymentList[i];
                    int row = i + 1;

                    _IPaymentMaintenanceView.Posting_LoadingMessage = "Posting Payment " + ((row * 100) / _IPaymentMaintenanceView.PaymentList.Count);

                    //if (!_IsCSP)
                    //{
                    if (ClassIDList.Contains(_ServiceUnit.PaymentMaintenanceService.GetClassIDByPaymentNo(_IPaymentMaintenanceView.PaymentList[i])))
                    {
                        if (_ServiceUnit.PaymentMaintenanceService.CheckClassIDByPyNo(_IPaymentMaintenanceView.PaymentList[i], 2))
                        {
                            _IsCSP = true;
                            _CSPPaymentList.Add(_IPaymentMaintenanceView.PaymentList[i]);
                            continue;
                        }
                        //}
                        //if (!_IsMktgExp)
                        //{
                        if (_ServiceUnit.PaymentMaintenanceService.CheckClassIDByPyNo(_IPaymentMaintenanceView.PaymentList[i], 18))
                        {
                            _IsMktgExp = true;
                            _MktgPaymentList.Add(_IPaymentMaintenanceView.PaymentList[i]);
                            continue;
                        }
                    }
                    //}

                    //if (ClassIDList.Contains(_ServiceUnit.PaymentMaintenanceService.GetClassIDByPaymentNo(_IPaymentMaintenanceView.PaymentList[i])))
                    _ServiceUnit.PaymentMaintenanceService.PostPaymentByPaymentNo(_IPaymentMaintenanceView.PaymentList[i], _IPaymentMaintenanceView.EmpCode, _IPaymentMaintenanceView.RefCompany);
                }

                // if (string.IsNullOrEmpty(_ServiceUnit.PaymentMaintenanceService.CheckChapelCompanyCode(_IPaymentMaintenanceView.RefCompany.CompanyCode.ToUpper())))//(!_IPaymentMaintenanceView.RefCompany.CompanyCode.Contains("SPLP"))
                if (!_IPaymentMaintenanceView.RefCompany.CompanyCode.ToUpper().Equals("SPLPI"))
                {
                    return;
                }

                if (_IsCSP)
                {
                    _IPaymentMaintenanceView.Posting_LoadingMessage = "Inserting CSP Collection Entries";
                    _ServiceUnit.PaymentMaintenanceService.CreateCSPCollection(_CSPPaymentList, _IPaymentMaintenanceView.EmpCode, _IPaymentMaintenanceView.RefCompany);
                }

                if (_IsMktgExp)
                {
                    _IPaymentMaintenanceView.Posting_LoadingMessage = "Inserting Marketing Collection Entries";
                    _ServiceUnit.PaymentMaintenanceService.CreateMktgCollection(_MktgPaymentList, _IPaymentMaintenanceView.EmpCode, _IPaymentMaintenanceView.RefCompany);
                }

                _IPaymentMaintenanceView.Posting_LoadingMessage = "Posting Complete";
            }
            catch (Exception e)
            {
                _IPaymentMaintenanceView.CanPost = false;
                this.NotifyInterface("Posting Error on Payment No: " + _CurrentPaymentNo + " : " + e.Message, false);
                _IPaymentMaintenanceView.Posting_LoadingMessage = "Posting Error";
            }
        }

        public void Read_ICR_Excel()
        {
            try
            {
                _IPaymentMaintenanceView.LookUp_LoadingMessage = "Reading File";
                _IPaymentMaintenanceView.IsReadyToUpload_ICR = false;
                if (_ServiceUnit.PaymentMaintenanceService.CanReadFile(_IPaymentMaintenanceView.ICR_ExcelFile_Path))
                {
                    _IPaymentMaintenanceView.BankCode = "";
                    string _BankCode = string.Empty;
                    _BankCode = _ServiceUnit.PaymentMaintenanceService.Check_FileName(_IPaymentMaintenanceView.ICR_ExcelFile_Path);
                    if (!string.IsNullOrEmpty(_BankCode))
                    {
                        _IPaymentMaintenanceView.IsReadyToUpload_ICR = true;
                        _IPaymentMaintenanceView.BankCode = _BankCode;
                    }
                    //_IPaymentMaintenanceView.IsReadyToUpload_ICR = ;
                    if (_IPaymentMaintenanceView.IsReadyToUpload_ICR)
                    {
                        _IPaymentMaintenanceView.ICR_Excel_Details = _ServiceUnit.PaymentMaintenanceService.ReadExcelFileToDataTable(_IPaymentMaintenanceView.ICR_ExcelFile_Path);
                        _IPaymentMaintenanceView.LookUp_LoadingValue = 100;
                        _IPaymentMaintenanceView.LookUp_LoadingMessage = "Reading Finish";
                    }
                }
            }
            catch (Exception e)
            {
                _IPaymentMaintenanceView.IsReadyToUpload_ICR = false;
                this.NotifyInterface(e.Message, false);
                _IPaymentMaintenanceView.LookUp_LoadingValue = 100;
                _IPaymentMaintenanceView.LookUp_LoadingMessage = "Reading Failed";
            }
        }

        public void CheckCols_Extract_ICR()
        {
            try
            {
                IList<qryICRCheckNoList> _qryICRCheckNoList = new List<qryICRCheckNoList>();
                DataTable _ICR_DT = new DataTable();
                _ICR_DT = _IPaymentMaintenanceView.ICR_Excel_Details;
                int _CheckNo_Row = 0;
                int _CheckNo_Col = 0;
                int _PaymentNo_Col = 0;
                _IPaymentMaintenanceView.CanUpload = false;

                int _Set_PaymentNo_Col = 0;
                int _Set_CheckNo_Col = 0;
                int _Set_Row = 0;
                string _Check_CheckNoCol = string.Empty;
                string _Check_PaymentNoCol = string.Empty;

                if (_ICR_DT.Rows.Count > 0)
                {
                    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Finding check and required columns";

                    //string[] columnNames = _ICR_DT.Columns.Cast<DataColumn>()
                    //                 .Select(x => x.ColumnName.ToUpper())
                    //                 .ToArray();
                    //if (columnNames.Length > 0)
                    //{
                    switch (_IPaymentMaintenanceView.BankCode)
                    {
                        case "BDO":
                            _Set_PaymentNo_Col = 6;
                            _Set_CheckNo_Col = 2;
                            _Set_Row = 4;
                            _Check_CheckNoCol = "CHECK NUMBER";
                            _Check_PaymentNoCol = "CLIENT TRANSACTION NUMBER";
                            break;

                        case "PNB":
                        case "MBTC":
                            _Set_PaymentNo_Col = 5;
                            _Set_CheckNo_Col = 0;
                            _Set_Row = 3;
                            _Check_CheckNoCol = "Check Number";
                            _Check_PaymentNoCol = "Client Ref. No.";
                            break;

                        case "UB":
                        case "UBP":
                            _Set_PaymentNo_Col = 4;
                            _Set_CheckNo_Col = 0;
                            _Set_Row = 0;
                            _Check_CheckNoCol = "CHECKNO";
                            _Check_PaymentNoCol = "VOUCHERNO";
                            break;
                    }
                    //foreach (string item in columnNames)
                    //{
                    //    if (item == "CHECK NUMBER" || item == "CHECK NO" || item == "CHECKNO")
                    //    {
                    //        _CheckNo_Row = 0;
                    //        _CheckNo_Col = 0;
                    //        //break;
                    //    }
                    //    if (item == "CLIENT TRANSACTION NUMBER" || item == "VOUCHER NO" || item == "VOUCHERNO")
                    //    {
                    //        _PaymentNo_Col = 4;
                    //        //break;
                    //    }

                    //    if (_PaymentNo_Col > 0)
                    //    {
                    //        _IPaymentMaintenanceView.CanUpload = true;
                    //        break;
                    //    }
                    //}
                    //}
                    if (_Set_PaymentNo_Col <= 0)
                    {
                        throw new Exception("Invalid Bank Code uploaded");
                    }
                    else
                    {
                        //for (int col = 0; col < _ICR_DT.Columns.Count; col++)
                        //{

                        //checking
                        //for (int row = _Set_Row; row < _ICR_DT.Rows.Count; row++)
                        //{ 
                        //    string _CheckNo_ColName = _ICR_DT.Rows[row][_Set_CheckNo_Col].ToString().ToUpper().TrimStart().TrimEnd();
                        //    string _PaymentNo_ColName = _ICR_DT.Rows[row][_Set_PaymentNo_Col].ToString().ToUpper().TrimStart().TrimEnd();

                        //    if (_CheckNo_ColName.ToUpper() != _Check_CheckNoCol.ToUpper() || _CheckNo_ColName != _Check_PaymentNoCol.ToUpper())
                        //    {
                        //        throw new Exception("Invalid Bank Code insert in Filename");
                        //    }
                        //    else
                        //    {
                        //        _Set_Row += 1;
                        //        break;
                        //    }
                        //}
                        //Extract
                        _Set_Row += 1;
                        for (int row = _Set_Row; row < _ICR_DT.Rows.Count; row++)
                        {
                            if (_ICR_DT.Rows[row][_Set_CheckNo_Col] != null && _ICR_DT.Rows[row][_Set_PaymentNo_Col] != null)
                            {
                                if (!string.IsNullOrEmpty(_ICR_DT.Rows[row][_Set_CheckNo_Col].ToString()) && !string.IsNullOrEmpty(_ICR_DT.Rows[row][_Set_PaymentNo_Col].ToString()))
                                {
                                    qryICRCheckNoList ICRExcelData = new qryICRCheckNoList();
                                    string PaymentNumber = string.Empty;
                                    ICRExcelData.CheckNo = _ICR_DT.Rows[row][_Set_CheckNo_Col].ToString().Replace(@"'", "").TrimStart().TrimEnd();
                                    PaymentNumber = _ICR_DT.Rows[row][_Set_PaymentNo_Col].ToString().Replace(@"'", "").TrimStart().TrimEnd().PadLeft(10, '0');

                                    //if (PaymentNumber.Count() == 10)
                                    //{
                                    //    PaymentNumber = PaymentNumber.Remove(0, 2);
                                    //    PaymentNumber = "PV" + PaymentNumber;
                                    //}
                                    //else
                                    //{
                                    //    PaymentNumber = PaymentNumber.Remove(0, 1);
                                    //    PaymentNumber = "PV00" + PaymentNumber;
                                    //}
                                    //PaymentNumber = PaymentNumber.Insert(2, "-");
                                    //PaymentNumber = PaymentNumber.Insert(5, "-");

                                    ICRExcelData.PaymentNo = PaymentNumber;
                                    _qryICRCheckNoList.Add(ICRExcelData);
                                }
                            }
                        }
                        if (_qryICRCheckNoList.Count > 0)
                        {
                            _IPaymentMaintenanceView.qryICRCheckNoList = new List<qryICRCheckNoList>();
                            _IPaymentMaintenanceView.qryICRCheckNoList = _qryICRCheckNoList;
                            //_IPaymentMaintenanceView.CanUpload = true;
                        }
                        //}
                    }

                    //Extract
                    //if (_IPaymentMaintenanceView.CanUpload)
                    //{
                    //    for (int i = _CheckNo_Row + 1; i < _ICR_DT.Rows.Count; i++)
                    //    {
                    //        _IPaymentMaintenanceView.Uploading_LoadingMessage = "Extracting Data Row: " + i;

                    //        if (_ICR_DT.Rows[i][_CheckNo_Col] != null)
                    //        {
                    //            if (!string.IsNullOrEmpty(_ICR_DT.Rows[i][_CheckNo_Col].ToString()) && !string.IsNullOrEmpty(_ICR_DT.Rows[i][_PaymentNo_Col].ToString()))
                    //            {
                    //                qryICRCheckNoList ICRExcelData = new qryICRCheckNoList();
                    //                string PaymentNumber = string.Empty;
                    //                ICRExcelData.CheckNo = _ICR_DT.Rows[i][_CheckNo_Col].ToString().Replace(@"'", "");
                    //                PaymentNumber = _ICR_DT.Rows[i][_PaymentNo_Col].ToString().Replace(@"'", "");

                    //                //if (PaymentNumber.Count() == 10)
                    //                //{
                    //                //    PaymentNumber = PaymentNumber.Remove(0, 2);
                    //                //    PaymentNumber = "PV" + PaymentNumber;
                    //                //}
                    //                //else
                    //                //{
                    //                //    PaymentNumber = PaymentNumber.Remove(0, 1);
                    //                //    PaymentNumber = "PV00" + PaymentNumber;
                    //                //}
                    //                //PaymentNumber = PaymentNumber.Insert(2, "-");
                    //                //PaymentNumber = PaymentNumber.Insert(5, "-");

                    //                ICRExcelData.PaymentNo = PaymentNumber;
                    //                _qryICRCheckNoList.Add(ICRExcelData);
                    //            }
                    //        }
                    //        else
                    //        {
                    //            break;
                    //        }
                    //    }
                    //    if (_qryICRCheckNoList.Count > 0)
                    //    {
                    //        _IPaymentMaintenanceView.qryICRCheckNoList = new List<qryICRCheckNoList>();
                    //        _IPaymentMaintenanceView.qryICRCheckNoList = _qryICRCheckNoList;
                    //    }
                    //}
                }
            }
            catch (Exception e)
            {
                _IPaymentMaintenanceView.Uploading_LoadingMessage = "Uploading Failed";
                _IPaymentMaintenanceView.CanUpload = false;
                this.NotifyInterface(e.Message, false);
            }
        }

        public void Upload_ICR()
        {
            if (_IPaymentMaintenanceView.qryICRCheckNoList != null)
            {
                if (_IPaymentMaintenanceView.qryICRCheckNoList.Count > 0)
                {
                    IList<qryICR_Uploading_Result> _qryICR_Uploading_Result_List = new List<qryICR_Uploading_Result>();

                    for (int i = 0; i < _IPaymentMaintenanceView.qryICRCheckNoList.Count; i++)
                    {
                        int row = i + 1;
                        _IPaymentMaintenanceView.Uploading_LoadingValue = ((row * 100) / _IPaymentMaintenanceView.qryICRCheckNoList.Count);
                        _IPaymentMaintenanceView.Uploading_LoadingMessage = "Updating Check No. " + _IPaymentMaintenanceView.Uploading_LoadingValue.ToString() + " %";
                        qryICR_Uploading_Result _qryICR_Uploading_Result = new qryICR_Uploading_Result();
                        try
                        {
                            //_ServiceUnit.PaymentMaintenanceService.CorrectPaymentStatByPaymentNo(_IPaymentMaintenanceView.qryICRCheckNoList[i].PaymentNo);
                            if (_ServiceUnit.PaymentMaintenanceService.ICR_CanUpdateChequeNo(_IPaymentMaintenanceView.qryICRCheckNoList[i].PaymentNo))
                            {
                                _ServiceUnit.PaymentMaintenanceService.UpdateCheckNoByPaymentNumber(_IPaymentMaintenanceView.qryICRCheckNoList[i],
                                                                                                    _IPaymentMaintenanceView.TblEmployee.EmpCode);
                                _qryICR_Uploading_Result.PaymentNo = _IPaymentMaintenanceView.qryICRCheckNoList[i].PaymentNo;
                                _qryICR_Uploading_Result.Result = "Success";
                                _qryICR_Uploading_Result.CheckNo = _IPaymentMaintenanceView.qryICRCheckNoList[i].CheckNo;
                                _qryICR_Uploading_Result.Error = "";
                            }
                        }
                        catch (Exception e)
                        {
                            _qryICR_Uploading_Result.PaymentNo = _IPaymentMaintenanceView.qryICRCheckNoList[i].PaymentNo;
                            _qryICR_Uploading_Result.Result = "Failed";
                            _qryICR_Uploading_Result.Error = e.Message;
                        }
                        _qryICR_Uploading_Result_List.Add(_qryICR_Uploading_Result);
                    }
                    _IPaymentMaintenanceView.qryICR_Uploading_Result = _qryICR_Uploading_Result_List;
                }
            }
        }

        public void CanPost()
        {
            string _CurrentPaymentNo = string.Empty;
            try
            {
                for (int i = 0; i < _IPaymentMaintenanceView.PaymentList.Count; i++)
                {
                    _CurrentPaymentNo = _IPaymentMaintenanceView.PaymentList[i];
                    int row = i + 1;
                    _IPaymentMaintenanceView.Posting_LoadingValue = 0;
                    _IPaymentMaintenanceView.Posting_LoadingMessage = "Checking Payment(s) " + ((row * 100) / _IPaymentMaintenanceView.PaymentList.Count) + " %";

                    //_IPaymentMaintenanceView.CanPost = _ServiceUnit.PaymentMaintenanceService.CanPost(_IPaymentMaintenanceView.PaymentList[i], _IPaymentMaintenanceView.EmpCode, _IPaymentMaintenanceView.RefCompany.CompanyCode);
                    //_IPaymentMaintenanceView.CanPost = _ServiceUnit.PaymentMaintenanceService.CanPost(_IPaymentMaintenanceView.PaymentList[i], _IPaymentMaintenanceView.EmpCode, _IPaymentMaintenanceView.RefCompany.CompanyCode);

                    _IPaymentMaintenanceView.CanPost = _ServiceUnit.PaymentMaintenanceService.CanPost(_IPaymentMaintenanceView.PaymentList[i], _IPaymentMaintenanceView.EmpCode,
                                                       _IPaymentMaintenanceView.RefCompany.CompanyCode, _IPaymentMaintenanceView.PaymentList);
                }
            }
            catch (Exception e)
            {
                _IPaymentMaintenanceView.LookUp_LoadingValue = 100;
                _IPaymentMaintenanceView.CanPost = false;
                this.NotifyInterface("Checking of Posting Error: " + _CurrentPaymentNo + " : " + e.Message, false);
            }
        }

        public void GetDailySummaryICR()
        {
            _IPaymentMaintenanceView.Uploading_LoadingMessage = "Fetching Data";
            _IPaymentMaintenanceView.qryICR_DailySummary = _ServiceUnit.PaymentMaintenanceService.GetDailySummaryICR(_IPaymentMaintenanceView.qryICR_DailySummaryCriteria);
        }

        public void CanPrint_Summary()
        {
            try
            {
                _IPaymentMaintenanceView.Uploading_LoadingMessage = "Checking Data";
                _IPaymentMaintenanceView.CanPrint = _ServiceUnit.PaymentMaintenanceService.CanPrint_Summary(_IPaymentMaintenanceView.qryICR_DailySummary);
            }
            catch (Exception e)
            {
                _IPaymentMaintenanceView.Uploading_LoadingValue = 100;
                _IPaymentMaintenanceView.Uploading_LoadingMessage = "Fetching Finish";
                _IPaymentMaintenanceView.CanPrint = false;
                this.NotifyInterface(e.Message, false);
            }

        }

        public void CreateDailySummaryICR_ExcelFile()
        {
            string FileName = string.Empty;
            string ErrorMessage = string.Empty;
            try
            {

                object MisValue = System.Reflection.Missing.Value;
                //string _SelectedBatchNo_ForTransmittalRpt = string.Empty;
                //_SelectedBatchNo_ForTransmittalRpt = string.Join(",", _IPaymentView.SelectedPaymentList_ForPrinting.Select(r => r.BatchNo)
                //    .Distinct().ToList());

                xlApp = new Excel.Application();
                xlApp.DisplayAlerts = false;
                xlWorkBook = xlApp.Workbooks.Add(_IPaymentMaintenanceView.DailyICRSummary_Template_Report_Path);
                //xlWorkBook = xlApp.Workbooks.Open(@"\\rudy_itd\SPAS_excel_template\Transmittal Template.xls",
                //false, false, MisValue, MisValue, MisValue, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //xlWorkbook.Sheets[1];
                xlRange = xlWorkSheet.UsedRange;

                for (int i = 0; i < _IPaymentMaintenanceView.qryICR_DailySummary.Count; i++)
                {
                    int row = i + 1;
                    int _CurrentRow = 2 + i;
                    _IPaymentMaintenanceView.Uploading_LoadingValue = ((row * 100) / _IPaymentMaintenanceView.qryICR_DailySummary.Count);
                    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Creating Daily ICR Summary " + _IPaymentMaintenanceView.Uploading_LoadingValue.ToString() + " %";
                    //_SelectedPaymentList.Add(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString());

                    xlWorkSheet.Cells[_CurrentRow, 1] = row;
                    xlWorkSheet.Cells[_CurrentRow, 2] = _IPaymentMaintenanceView.qryICR_DailySummary[i].Remarks;
                    xlWorkSheet.Cells[_CurrentRow, 3] = _IPaymentMaintenanceView.qryICR_DailySummary[i].PaymentDate.ToString("MM/dd/yyyy");
                    xlWorkSheet.Cells[_CurrentRow, 4] = _IPaymentMaintenanceView.qryICR_DailySummary[i].PayeeName;
                    xlWorkSheet.Cells[_CurrentRow, 5] = _IPaymentMaintenanceView.qryICR_DailySummary[i].PaymentNumber;
                    xlWorkSheet.Cells[_CurrentRow, 6] = _IPaymentMaintenanceView.qryICR_DailySummary[i].CheckNo;
                    xlWorkSheet.Cells[_CurrentRow, 7] = Math.Round(_IPaymentMaintenanceView.qryICR_DailySummary[i].PaymentAmount, 2).ToString("N");
                    xlWorkSheet.Cells[_CurrentRow, 8] = _IPaymentMaintenanceView.qryICR_DailySummary[i].APVNo;
                    xlWorkSheet.Cells[_CurrentRow, 9] = _IPaymentMaintenanceView.qryICR_DailySummary[i].FormOfPayment;
                    xlWorkSheet.Cells[_CurrentRow, 10] = _IPaymentMaintenanceView.qryICR_DailySummary[i].Status;
                    xlWorkSheet.Cells[_CurrentRow, 11] = _IPaymentMaintenanceView.qryICR_DailySummary[i].CheckName;

                }

                string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;
                if (!File.Exists(_IPaymentMaintenanceView.DailyICRSummary_SavePath + @"\" + Date))
                {
                    Directory.CreateDirectory(_IPaymentMaintenanceView.DailyICRSummary_SavePath + @"\" + Date);
                }

                FileName = _IPaymentMaintenanceView.DailyICRSummary_SavePath + @"\" + Date + @"\" + "Daily ICR Summary - " + DateTime.Now.ToString("MMMM, dd yyyy");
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
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.ToString();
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
            if (string.IsNullOrEmpty(ErrorMessage))
            {
                System.Diagnostics.Process.Start(FileName);
            }
        }

        public void AuthorizeCheckName()
        {
            try
            {
                _IPaymentMaintenanceView.IsAuthorized = _ServiceUnit.PaymentMaintenanceService.AuthorizeCheckName(_IPaymentMaintenanceView.qryCNAuthorizationAccount, _IPaymentMaintenanceView.EmpID);

            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IPaymentMaintenanceView.IsAuthorized = false;
            }
        }

        public void GetTypeOfPayment()
        {
            _IPaymentMaintenanceView.qryPostingTypeOfPayment_List = _ServiceUnit.PaymentMaintenanceService.GetTypeOfPayment();
        }

        public void GetInvoiceDateByPaymentNo()
        {
            _IPaymentMaintenanceView.NewTab_SelectedPaymentDate = _ServiceUnit.PaymentMaintenanceService.GetInvoiceDateByPaymentNo(_IPaymentMaintenanceView.NewTabSelected_PaymentNo);
        }

        public void GetPaymentListForSendingAdvise()
        {
            _IPaymentMaintenanceView.LookUp_LoadingMessage = "Fetching Data";
            _IPaymentMaintenanceView.LookUp_LoadingValue = 0;
            _IPaymentMaintenanceView.qryAdvisePaymentList = _ServiceUnit.PaymentMaintenanceService.GetPaymentListForSendingAdvise(_IPaymentMaintenanceView.qryAdvisePaymentListCriteria);
            _IPaymentMaintenanceView.LookUp_LoadingMessage = "Search Complete";
        }

        public void SendAdvise()
        {
            _IPaymentMaintenanceView.Uploading_LoadingMessage = "Fetching Data";
            _IPaymentMaintenanceView.Uploading_LoadingValue = 0;

            //if (_IPaymentMaintenanceView.RefCompany.CompanyCode.ToUpper() == "TSPLP")
            //{
            //    return;
            //}
            EmailAndSMSSendingFor_PH();

        }

        private void EmailAndSMSSendingFor_PH() //EROP,CAB/ECAB/ADB,CSV,ROP
        {
            StringBuilder _EmailContentBody = new StringBuilder();
            StringBuilder _PHInfoContent = new StringBuilder();
            string _CurrentDeptCode = string.Empty;

            for (int i = 0; i < _IPaymentMaintenanceView.SelectedAdviseList.Count; i++)
            {
                try
                {
                    StringBuilder _sb = new StringBuilder();
                    StringBuilder _EROPOrigBranchLetter = new StringBuilder();
                    StringBuilder _EROPRequestingBranchLetter = new StringBuilder();

                    int row = i + 1;
                    _IPaymentMaintenanceView.Uploading_LoadingValue = 0;

                    if (string.IsNullOrEmpty(_CurrentDeptCode))
                    {
                        string _RequesterBranchCode = string.Empty;
                        //List<string> _Remarks = new List<string>();
                        //_Remarks = _ServiceUnit.PaymentMaintenanceService.GetSplitRemarksByPVNo(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber);

                        //_RequesterBranchCode = (from Word in _Remarks
                        //                        where !string.IsNullOrEmpty(_ServiceUnit.PaymentMaintenanceService.CheckDeptCode(Word))
                        //                        select Word.ToString()).FirstOrDefault();

                        _RequesterBranchCode = _ServiceUnit.PaymentMaintenanceService.GetChequeBranchOnPYRemarks(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber);

                        //if (string.IsNullOrEmpty(_RequesterBranchCode))
                        //{
                        //    string rmrks = string.Empty;
                        //    rmrks = _ServiceUnit.PaymentMaintenanceService.GetRemarksByPVNo(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber);
                        //    rmrks = rmrks.TrimStart().TrimEnd();
                        //    rmrks = rmrks.Substring(rmrks.IndexOf(" ")).TrimStart();
                        //    rmrks = rmrks.Substring(0, 6);

                        //    if (!string.IsNullOrEmpty(_ServiceUnit.PaymentMaintenanceService.CheckDeptCode(rmrks)))
                        //    {
                        //        _RequesterBranchCode = rmrks;
                        //    }
                        //}

                        _CurrentDeptCode = _RequesterBranchCode;
                        if (string.IsNullOrEmpty(_RequesterBranchCode))
                        {
                            switch (_ServiceUnit.BankMaintenanceService.GetClassIDByPaymentNo(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber).ToUpper())
                            {
                                case "CSV2":
                                case "INVENTORY":
                                    break;

                                default:
                                    throw new Exception("Payment No: " + _IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber + " has empty branchcode in Remarks.");
                            }
                        }
                    }


                    //if (_IPaymentMaintenanceView.IsCIB && !string.IsNullOrEmpty(_IPaymentMaintenanceView.CIBCheckNo))
                    //{
                    //    //Update Check no6
                    //    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Updating CIB Checkno(s) " + ((row * 100) / _IPaymentMaintenanceView.SelectedAdviseList.Count) + " %";
                    //    qryICRCheckNoList _qryICRCheckNoList = new qryICRCheckNoList();
                    //    _qryICRCheckNoList.PaymentNo = _IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber;
                    //    _qryICRCheckNoList.CheckNo = _IPaymentMaintenanceView.CIBCheckNo;
                    //    _ServiceUnit.PaymentMaintenanceService.UpdateCheckNoByPaymentNumber(_qryICRCheckNoList, _IPaymentMaintenanceView.EmpCode);
                    //}
                    //switch (_ServiceUnit.PaymentMaintenanceService.GetClassIDByPaymentNo(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber))
                    //{
                    //    case "EROP": 
                    if (_IPaymentMaintenanceView.RefCompany.CompanyCode != "TSPLP")
                    {
                        switch (_ServiceUnit.PaymentMaintenanceService.GetClassIDByPaymentNo(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber))
                        {
                            case "EROP":
                                _ServiceUnit.PaymentMaintenanceService.EstoreNotif(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber);
                                break;
                        }
                    }
                    //        break;

                    //    default:
                    //        break;
                    //}
                    //_IPaymentMaintenanceView.Uploading_LoadingMessage = "Creating Email " + ((row * 100) / _IPaymentMaintenanceView.SelectedAdviseList.Count) + " %";

                    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Sending SMS " + ((row * 100) / _IPaymentMaintenanceView.SelectedAdviseList.Count) + " %";
                    _ServiceUnit.PaymentMaintenanceService.SendSMSNotificationToPH(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber,
                                                                                   _IPaymentMaintenanceView.IsSuccessAdvise, _IPaymentMaintenanceView.EmpCode,
                                                                                   _CurrentDeptCode, _IPaymentMaintenanceView.RefCompany);

                    //if (_IPaymentMaintenanceView.RefCompany.CompanyCode == "TSPLP" && 
                    //    _ServiceUnit.PaymentMaintenanceService.GetPaymentTypeByPaymentNo(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber) != 2)
                    //{
                    //    _CreatePhContent = _ServiceUnit.PaymentMaintenanceService.CreatePHContent(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber);
                    //} 

                    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Sending Email " + ((row * 100) / _IPaymentMaintenanceView.SelectedAdviseList.Count) + " %";
                    _ServiceUnit.PaymentMaintenanceService.SendEmailNotificationToPH(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber,
                                                                                    _IPaymentMaintenanceView.IsSuccessAdvise, _IPaymentMaintenanceView.SelectedAdviseList[i].DeptCode,
                                                                                    _IPaymentMaintenanceView.EmpCode);

                    if (_ServiceUnit.PaymentMaintenanceService.GetClassIDByPaymentNo(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber).Equals("INVENTORY"))
                    {
                        continue;
                    }

                    _sb = _ServiceUnit.PaymentMaintenanceService.CreateEmailContent(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber);

                    _EmailContentBody.Append(_sb);
                    //_PHInfoContent.Append(_CreatePhContent);
                    if (_IPaymentMaintenanceView.SelectedAdviseList.Count == i + 1)
                    {
                        _IPaymentMaintenanceView.Uploading_LoadingMessage = "Sending Email to Branch " + ((row * 100) / _IPaymentMaintenanceView.SelectedAdviseList.Count) + " %";
                        _ServiceUnit.PaymentMaintenanceService.SendEmailNotificationToBranch(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber,
                                                                                         _IPaymentMaintenanceView.IsSuccessAdvise,
                                                                                         _CurrentDeptCode, _EmailContentBody, _IPaymentMaintenanceView.EmpCode);
                        _CurrentDeptCode = string.Empty;
                        _EmailContentBody = new StringBuilder();
                    }
                    else
                    {
                        if (_CurrentDeptCode != _IPaymentMaintenanceView.SelectedAdviseList[i + 1].DeptCode)
                        {
                            _IPaymentMaintenanceView.Uploading_LoadingMessage = "Sending Email to Branch " + ((row * 100) / _IPaymentMaintenanceView.SelectedAdviseList.Count) + " %";
                            _ServiceUnit.PaymentMaintenanceService.SendEmailNotificationToBranch(_IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber,
                                                                                                _IPaymentMaintenanceView.IsSuccessAdvise,
                                                                                                _CurrentDeptCode, _EmailContentBody, _IPaymentMaintenanceView.EmpCode);
                            _CurrentDeptCode = string.Empty;
                            _EmailContentBody = new StringBuilder();
                        }
                    }

                    //Send notification to Branch using EROP template.
                    _ServiceUnit.PaymentMaintenanceService.SendEROPBranchAdvise(_IPaymentMaintenanceView.SelectedAdviseList[i], _IPaymentMaintenanceView.IsSuccessAdvise, _IPaymentMaintenanceView.EmpCode);

                }
                catch (Exception e)
                {
                    _IPaymentMaintenanceView.CanSendAdvise = false;
                    this.NotifyInterface("Sending Advice Error on Payment Number:  " + _IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber + " : " + e.Message, false);
                    break;
                }
            }
        }

        public void CanSendAdvise()
        {
            _IPaymentMaintenanceView.Uploading_LoadingMessage = "Checking Payment(s)";
            _IPaymentMaintenanceView.Uploading_LoadingValue = 0;

            string _CurrentPaymentNo = string.Empty;
            try
            {
                for (int i = 0; i < _IPaymentMaintenanceView.SelectedAdviseList.Count; i++)
                {
                    int row = i + 1;
                    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Checking Payment(s)" + ((row * 100) / _IPaymentMaintenanceView.SelectedAdviseList.Count) + " %";
                    _CurrentPaymentNo = _IPaymentMaintenanceView.SelectedAdviseList[i].PaymentNumber;
                    _IPaymentMaintenanceView.CanSendAdvise = _ServiceUnit.PaymentMaintenanceService.CanAdvise(_IPaymentMaintenanceView.SelectedAdviseList[i], _IPaymentMaintenanceView.IsSuccessAdvise);
                }
            }
            catch (Exception e)
            {
                _IPaymentMaintenanceView.LookUp_LoadingValue = 100;
                _IPaymentMaintenanceView.CanSendAdvise = false;
                this.NotifyInterface("Checking of Advise Payment Error:  " + _CurrentPaymentNo + " : " + e.Message, false);
            }

        }

        public void ReadAndExtractCollReportData()
        {
            List<string> _PaymentNoList = new List<string>();
            TblUploadedCollectionReport _TblUploadedCollectionReport = new TblUploadedCollectionReport();
            try
            {
                _IPaymentMaintenanceView.Uploading_LoadingMessage = "Reading File";
                _IPaymentMaintenanceView.IsReadyToUpload_ICR = false;

                _IPaymentMaintenanceView.ICR_Excel_Details = _ServiceUnit.PaymentMaintenanceService.ReadExcelFileToDataTable(_IPaymentMaintenanceView.ICR_ExcelFile_Path);
                //_IPaymentMaintenanceView.LookUp_LoadingValue = 100;
                if (_IPaymentMaintenanceView.ICR_Excel_Details.Rows.Count <= 0)
                {
                    throw new Exception("File uploaded is empty.");
                }

                _IPaymentMaintenanceView.Uploading_LoadingMessage = "Extracting Data";

                //IList<TblUploadedCollectionReport> _TblUploadedCollectionReportList = new List<TblUploadedCollectionReport>();
                for (int row = 0; row < _IPaymentMaintenanceView.ICR_Excel_Details.Rows.Count; row++)
                {
                    int rw = row + 1;
                    _IPaymentMaintenanceView.Uploading_LoadingValue = 0;
                    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Creating Data at row " + row + " in excel";

                    _TblUploadedCollectionReport = new TblUploadedCollectionReport();
                    if (_IPaymentMaintenanceView.ICR_Excel_Details == null || _IPaymentMaintenanceView.ICR_Excel_Details.Rows.Count <= 0)
                    {
                        break;
                    }
                    if (string.IsNullOrEmpty(_IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][1].ToString()))
                    {
                        break;
                    }
                    var _UploadedCollRpt = _ServiceUnit.PaymentMaintenanceService.CheckPaymentNo(_IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][6].ToString());
                    if (!string.IsNullOrEmpty(_UploadedCollRpt))
                    {
                        continue;
                    }



                    string _CompanyCode = string.Empty;
                    //_RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName(_RepositoryUnit.TblVendorRepository.GetVendorName_ByVendorID(_VendorID));
                    string _InvoiceNo = _ServiceUnit.PaymentMaintenanceService.GetInvoiceNoByPaymentNo(_IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][6].ToString());
                    string _VendorID = _ServiceUnit.PaymentMaintenanceService.GetVendorIDByInvoiceNo(_InvoiceNo);
                    _CompanyCode = _ServiceUnit.PaymentMaintenanceService.GetCompanyCodeByByName(_VendorID);

                    _TblUploadedCollectionReport.ORNo = _IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][3].ToString();
                    _TblUploadedCollectionReport.DepositDateTime = Convert.ToDateTime(_IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][4].ToString());
                    _TblUploadedCollectionReport.DepositAmount = Convert.ToDecimal(_IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][5].ToString());
                    _TblUploadedCollectionReport.PaymentNo = _IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][6].ToString();
                    _TblUploadedCollectionReport.PaymentDate = Convert.ToDateTime(_IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][2]);
                    _TblUploadedCollectionReport.CheckBookID = _IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][8].ToString();
                    _TblUploadedCollectionReport.AuditUser = _IPaymentMaintenanceView.EmpCode;
                    _TblUploadedCollectionReport.AuditDate = _ServiceUnit.PaymentMaintenanceService.GetServerDate();

                    _TblUploadedCollectionReport.DepoCheckBookID = _ServiceUnit.PaymentMaintenanceService.GetFOP(_CompanyCode,
                                                                                                                 _IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][9].ToString(), _IPaymentMaintenanceView.RefCompany.CompanyCode);

                    _TblUploadedCollectionReport.BankAcctCode = _ServiceUnit.PaymentMaintenanceService.GetBankAcctCode(_CompanyCode,
                                                                                                                       _IPaymentMaintenanceView.ICR_Excel_Details.Rows[row][9].ToString(), _IPaymentMaintenanceView.RefCompany.CompanyCode);

                    if (!Utility.IsValidEntity(_TblUploadedCollectionReport))
                    {
                        throw new Exception("Unable to upload. Invalid uploaded information.");
                    }

                    _ServiceUnit.PaymentMaintenanceService.CreateCollectionReport(_TblUploadedCollectionReport);
                    _PaymentNoList.Add(_TblUploadedCollectionReport.PaymentNo);
                }

                GetIncompletePaymentNo(_PaymentNoList);
                _IPaymentMaintenanceView.IsReadyToUpload_ICR = true;
            }
            catch (Exception e)
            {
                _ServiceUnit.PaymentMaintenanceService.DelUploadedColByPayNo(_PaymentNoList);
                _IPaymentMaintenanceView.IsReadyToUpload_ICR = false;
                this.NotifyInterface(e.Message, false);
                _IPaymentMaintenanceView.Uploading_LoadingValue = 100;
                _IPaymentMaintenanceView.Uploading_LoadingMessage = "Reading Failed";
            }
        }

        public void GetIncompletePaymentNo(List<string> PaymentNoList)
        {
            try
            {
                List<string> _IncompletePaymentNoList = new List<string>();

                _IncompletePaymentNoList = _ServiceUnit.PaymentMaintenanceService.GetIncompletePaymentNoList(PaymentNoList);
                _IPaymentMaintenanceView.IncompletePaymentNoList = _IncompletePaymentNoList;
            }
            catch (Exception e)
            {
                _IPaymentMaintenanceView.IsReadyToUpload_ICR = false;
                this.NotifyInterface(e.Message, false);
                _IPaymentMaintenanceView.Uploading_LoadingValue = 100;
                _IPaymentMaintenanceView.Uploading_LoadingMessage = "Reading Failed";
            }
        }
         
        public void CanUploadICR()
        {
            _IPaymentMaintenanceView.Uploading_LoadingMessage = "Checking Details";
            //_IPaymentMaintenanceView.Uploading_LoadingValue = 0;

            for (int i = 0; i < _IPaymentMaintenanceView.qryICRCheckNoList.Count; i++)
            {
                try
                {
                    int row = i + 1;
                    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Checking Details " + ((row * 100) / _IPaymentMaintenanceView.qryICRCheckNoList.Count) + " %";
                    _IPaymentMaintenanceView.CanUpload = _ServiceUnit.PaymentMaintenanceService.CanUploadICR(_IPaymentMaintenanceView.qryICRCheckNoList[i]);
                }
                catch (Exception ex)
                {
                    _IPaymentMaintenanceView.Uploading_LoadingMessage = "Uploading Failed";
                    _IPaymentMaintenanceView.CanUpload = false;
                    this.NotifyInterface(ex.Message, false);
                }
            }
        }

    }
}
