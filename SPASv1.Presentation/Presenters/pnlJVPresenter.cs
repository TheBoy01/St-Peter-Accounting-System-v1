using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Domain.Views;
using System.IO;
using System.Diagnostics;
using SPASv1.Domain.LookUps;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using ClosedXML.Excel;

namespace SPASv1.Presentation.Presenters
{
    public class pnlJVPresenter : Notification
    {
        private IpnlJV _view;
        private ServiceUnit _serviceUnit;
        private String _UIMessage = String.Empty;
        private TblEntry _TblEntry;
        private IList<TblEntry> _ListTblEntry;
        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;
        private Excel.Range xlRange;
        private IList<qryAccountCodes> _ListqryAccountCodes;
        private IList<TblChartOfAccounts> _ListTblChartOfAccounts;

        public pnlJVPresenter(IpnlJV view)
        {
            _view = view;
            _serviceUnit = new ServiceUnit();
            Change += _view.GetMessage;
        }

        #region References

        public void NewDtJVSource()
        {
            try
            {
                _view.DtJVSource = new DataTable();
                _view.DtJVSource.Columns.Add(new DataColumn("AccountCode"));
                _view.DtJVSource.Columns.Add(new DataColumn("AccountDesc"));
                _view.DtJVSource.Columns.Add(new DataColumn("TerritoryCode"));
                _view.DtJVSource.Columns.Add(new DataColumn("RegionCode"));
                _view.DtJVSource.Columns.Add(new DataColumn("BranchCode"));
                _view.DtJVSource.Columns.Add(new DataColumn("BranchAcc"));
                _view.DtJVSource.Columns.Add(new DataColumn("Note"));
                _view.DtJVSource.Columns.Add(new DataColumn("Debit"));
                _view.DtJVSource.Columns.Add(new DataColumn("Credit"));
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadJVUser()
        {
            try
            {
                _view.ListJVUser = new List<qryUserFilter>();
                _view.ListJVUser = _serviceUnit.JVService.getJVUsers();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadRefSubClass()
        {
            try
            {
                _view.RefJVSubClass = new List<RefJVSubClass>();
                _view.RefJVSubClass = _serviceUnit.JVService.getJVSubClass();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadRefChartOfAccount()
        {
            try
            {
                _view.TblChartOfAccounts = new List<TblChartOfAccounts>();
                _view.TblChartOfAccounts = _serviceUnit.JVService.getChartOfAccounts();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load Chart of Accounts.", false);
            }
        }

        public void LoadReferences()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                this.LoadJVUser();
                this.LookUpDepartment();

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                this.LoadRefSubClass();

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                this.LoadRefChartOfAccount();

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                this.LookUpJournalVoucher();

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface("Unable to load references.", false);
            }
        }

        public void LookUpDepartment()
        {
            try
            {
                _view.ListqryAccountCodes = new List<qryAccountCodes>();
                _view.ListqryAccountCodes = _serviceUnit.JVService.getAccountCodes();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpJournalVoucher()
        {
            try
            {
                _view.ListTblJournalVoucher = new List<TblJournalVoucher>();
                _view.ListTblJournalVoucher = _serviceUnit.JVService.getJV();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region Create JV

        public void LoadSelectedJournalVoucher()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                _view.TblJournalVoucher = _serviceUnit.JVService.LoadJV(_view.TblJournalVoucher.JVNo);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                switch (_view.TblJournalVoucher == null)
                {
                    case true: this.NotifyInterface("Journal Voucher cannot be found.", false); break;

                    case false:

                        _view.ReversalJV = _serviceUnit.JVService.LoadJVReversal(_view.TblJournalVoucher.JVNo) == null ? String.Empty : _serviceUnit.JVService.LoadJVReversal(_view.TblJournalVoucher.JVNo).ReverseID;

                        _ListTblEntry = new List<TblEntry>();
                        _ListTblEntry = _serviceUnit.JVService.getTblEntry(_view.TblJournalVoucher.JVNo);

                        this.NewDtJVSource();

                        foreach (TblEntry _Entry in _ListTblEntry)
                        {
                            _view.DtJVSource.Rows.Add(_Entry.AccountCode, _Entry.AccountDesc, _Entry.TerritoryCode, _Entry.RegionCode,
                                _serviceUnit.JVService.getAccountCodes().Where(a => a.DeptAcc == _Entry.BranchCode).Select(a => a.DeptCode).FirstOrDefault(), 
                                _Entry.BranchCode, _Entry.Note, _Entry.Debit.ToString("N2"), _Entry.Credit.ToString("N2"));

                            _view.LoadingValue = 50 + (((_ListTblEntry.IndexOf(_Entry) + 1) * 50) / _ListTblEntry.Count);
                            _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";
                        }

                        this.NotifyInterface(String.Empty, true);

                        break;
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void SaveNewJV()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Saving JV " + _view.LoadingValue.ToString() + " %";

                _view.TblJournalVoucher = _serviceUnit.JVService.CreateNewJV(_view.TblJournalVoucher);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Saving JV " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _Entry in _view.DtJVSource.Rows)
                {
                    _TblEntry = new TblEntry
                    {
                        Reference = _view.TblJournalVoucher.JVNo,
                        AccountCode = _Entry["AccountCode"].ToString(),
                        AccountDesc = _serviceUnit.JVService.getChartOfAccounts().Where(a => a.AccountCode == _Entry["AccountCode"].ToString()).Select(a => a.AccountDesc).FirstOrDefault(),
                        TerritoryCode = _Entry["TerritoryCode"].ToString(),
                        RegionCode = _Entry["RegionCode"].ToString(),
                        BranchCode = _Entry["BranchAcc"].ToString(),
                        Debit = Convert.ToDecimal(_Entry["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_Entry["Credit"].ToString()),
                        Note = _Entry["Note"].ToString(),
                        AuditUser = _view.TblJournalVoucher.AuditUser,
                        AuditDate = DateTime.Now,
                        EditUser = _view.TblJournalVoucher.EditUser,
                        EditDate = DateTime.Now
                    };

                    _serviceUnit.JVService.InsertEntry(_TblEntry);

                    _view.LoadingValue = 50 + (((_view.DtJVSource.Rows.IndexOf(_Entry) + 1) * 50) / _view.DtJVSource.Rows.Count);
                    _view.LoadingMessage = "Saving JV " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Saving JV " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblJournalVoucher.JVNo + " was successfully saved!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void UpdateJV()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating " + _view.TblJournalVoucher.JVNo + " " + _view.LoadingValue.ToString() + " %";

                _serviceUnit.JVService.UpdateJV(_view.TblJournalVoucher);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Updating " + _view.TblJournalVoucher.JVNo + " " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _Entry in _view.DtJVSource.Rows)
                {
                    _TblEntry = new TblEntry
                    {
                        Reference = _view.TblJournalVoucher.JVNo,
                        AccountCode = _Entry["AccountCode"].ToString(),
                        AccountDesc = _serviceUnit.JVService.getChartOfAccounts().Where(a => a.AccountCode == _Entry["AccountCode"].ToString()).Select(a => a.AccountDesc).FirstOrDefault(),
                        TerritoryCode = _Entry["TerritoryCode"].ToString(),
                        RegionCode = _Entry["RegionCode"].ToString(),
                        BranchCode = _Entry["BranchAcc"].ToString(),
                        Debit = Convert.ToDecimal(_Entry["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_Entry["Credit"].ToString()),
                        Note = _Entry["Note"].ToString(),
                        AuditUser = _view.TblJournalVoucher.AuditUser,
                        AuditDate = DateTime.Now,
                        EditUser = _view.TblJournalVoucher.EditUser,
                        EditDate = DateTime.Now
                    };

                    _serviceUnit.JVService.InsertEntry(_TblEntry);

                    _view.LoadingValue = _view.LoadingValue + (((_view.DtJVSource.Rows.IndexOf(_Entry) + 1) * 50) / _view.DtJVSource.Rows.Count);
                    _view.LoadingMessage = "Updating " + _view.TblJournalVoucher.JVNo + " " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating " + _view.TblJournalVoucher.JVNo + " " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblJournalVoucher.JVNo + " was successfully updated.", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void DeleteJV()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Voiding " + _view.TblJournalVoucher.JVNo + " " + _view.LoadingValue.ToString() + " %";

                _serviceUnit.JVService.VoidJV(_view.TblJournalVoucher);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Deleting " + _view.TblJournalVoucher.JVNo + " " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblJournalVoucher.JVNo + "was successfully voided.", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void DownloadLoader()
        {
            try
            {
                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_view.ExcelFile, false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                //xlWorkBook = xlApp.Workbooks.Open(@"C:\Users\Rob\Desktop\JV_Loader Test.xls", false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveWorkbook.Sheets["DataSource"];
                xlWorkSheet.UsedRange.ClearContents();
                //xlWorkSheet.UsedRange.Delete(Excel.XlDeleteShiftDirection.xlShiftUp);
                xlWorkSheet.Cells[1, 1] = "DC Marker";
                xlWorkSheet.Cells[2, 1] = "C";
                xlWorkSheet.Cells[3, 1] = "D";

                xlWorkSheet.Cells[1, 3] = "Account Code";
                xlWorkSheet.Cells[1, 4] = "Account Description";

                _ListTblChartOfAccounts = new List<TblChartOfAccounts>();
                _ListTblChartOfAccounts = _serviceUnit.JVService.getChartOfAccounts();

                for (int _currentRow = 0; _currentRow < _ListTblChartOfAccounts.Count; _currentRow++)
                {
                    xlWorkSheet.Cells[1 + (_currentRow + 1), 3] = _ListTblChartOfAccounts[_currentRow].AccountCode.ToString();
                    xlWorkSheet.Cells[1 + (_currentRow + 1), 4] = _ListTblChartOfAccounts[_currentRow].AccountDesc.ToString();
                }

                xlWorkSheet.Cells[1, 6] = "Department Account";
                xlWorkSheet.Cells[1, 7] = "Department Code";
                xlWorkSheet.Cells[1, 8] = "Department Description";

                _ListqryAccountCodes = new List<qryAccountCodes>();
                _ListqryAccountCodes = _serviceUnit.JVService.getAccountCodes();

                for (int _currentRow = 0; _currentRow < _ListqryAccountCodes.Count; _currentRow++)
                {
                    xlWorkSheet.Cells[1 + (_currentRow + 1), 6] = _ListqryAccountCodes[_currentRow].DeptAcc.ToString();
                    xlWorkSheet.Cells[1 + (_currentRow + 1), 7] = _ListqryAccountCodes[_currentRow].DeptCode.ToString();
                    xlWorkSheet.Cells[1 + (_currentRow + 1), 8] = _ListqryAccountCodes[_currentRow].DeptDesc.ToString();
                }

                xlWorkBook.Application.DisplayAlerts = false;
                xlWorkBook.CheckCompatibility = false;
                xlWorkBook.Save();

                System.Diagnostics.Process.Start(Path.GetDirectoryName(_view.ExcelFile));
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message.ToString(), false);
            }
            finally
            {
                xlWorkBook.Close(false);
                xlApp.Quit();

                Marshal.ReleaseComObject(xlWorkSheet);
                Marshal.ReleaseComObject(xlWorkBook);
                Marshal.ReleaseComObject(xlApp);
            }
        }

        public void OpenExcelFile()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Opening file ...";

                _ListTblEntry = new List<TblEntry>();
                _ListTblEntry = _serviceUnit.JVService.UploadExcelFile(_view.ExcelFile);

                this.NewDtJVSource();

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Opening file " + _view.LoadingValue.ToString() + " %";

                foreach (TblEntry _Entry in _ListTblEntry)
                {
                    _view.DtJVSource.Rows.Add(_Entry.AccountCode, _Entry.AccountDesc, _Entry.TerritoryCode, _Entry.RegionCode, _Entry.BranchCode,
                        _serviceUnit.JVService.getAccountCodes().Where(a => a.DeptCode == _Entry.BranchCode).Select(a => a.DeptAcc).FirstOrDefault(), 
                         _Entry.Note, _Entry.Debit.ToString("N2"), _Entry.Credit.ToString("N2"));

                    _view.LoadingValue = 50 + (((_ListTblEntry.IndexOf(_Entry) + 1) * 50) / _ListTblEntry.Count);
                    _view.LoadingMessage = "Opening file " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Opening file " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void PrintJVEntry()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Printing " + _view.TblJournalVoucher.JVNo + " ...";

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_view.EntryTemplate, false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //.ActiveWorkbook.Sheets["Report"]

                xlWorkSheet.Cells[1, 1] = _view.RefCompany.CompanyName + "\nJournal Entry";
                xlWorkSheet.Cells[5, 1] = "Run Date : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");
                xlWorkSheet.Cells[5, 7] = "Reference : " + _view.TblJournalVoucher.JVNo.ToUpper();
                xlWorkSheet.Cells[6, 7] = "Transaction Date : " + _view.TblJournalVoucher.JVDate.ToString("MM/dd/yyyy");

                //getentry
                for (int _currentRow = 0; _currentRow < _ListTblEntry.Count; _currentRow++)
                {
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(10 + _currentRow)];
                    xlRange.Insert();

                    xlWorkSheet.Cells[(10 + _currentRow), 1] = _ListTblEntry[_currentRow].AccountCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 2] = _ListTblEntry[_currentRow].AccountDesc.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 3] = _ListTblEntry[_currentRow].TerritoryCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 4] = _ListTblEntry[_currentRow].RegionCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 5] = _ListTblEntry[_currentRow].BranchCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 6] = _ListTblEntry[_currentRow].Debit.ToString("N2");
                    xlWorkSheet.Cells[(10 + _currentRow), 7] = _ListTblEntry[_currentRow].Credit.ToString("N2");
                }

                xlRange = (Excel.Range)xlWorkSheet.Rows[9];
                xlRange.Delete();
                xlRange = (Excel.Range)xlWorkSheet.Rows[(9 + _ListTblEntry.Count)];
                xlRange.Delete();

                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 6] = "=SUM(F9:F" + (8 + _ListTblEntry.Count) + ")";
                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 7] = "=SUM(G9:G" + (8 + _ListTblEntry.Count) + ")";

                xlWorkSheet.get_Range("A8", "G" + (11 + _ListTblEntry.Count)).Columns.AutoFit();

                //new additional
                xlWorkSheet.Cells[(12 + _ListTblEntry.Count), 1] = "Remarks : " + _view.TblJournalVoucher.Remarks;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count), "G" + (13 + _ListTblEntry.Count)).Merge();
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.WrapText = true;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;

                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 1] = _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.AuditUser);
                xlWorkSheet.get_Range("A" + (17 + _ListTblEntry.Count)).Columns.AutoFit();

                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 2] = _view.TblJournalVoucher.Status.ToUpper() == "POSTED" ? _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.EditUser) : "";
                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 5] = _view.TblJournalVoucher.Status.ToUpper() == "POSTED" ? _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.EditUser) : "";
                //xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 7] = "=SUM(G9:G" + (8 + _ListTblEntry.Count) + ")";

                xlWorkSheet.PageSetup.Orientation = Excel.XlPageOrientation.xlPortrait;
                xlWorkSheet.PageSetup.PaperSize = Excel.XlPaperSize.xlPaperA4;
                xlWorkSheet.PageSetup.PrintArea = "A1:G" + (17 + _ListTblEntry.Count).ToString();
                xlWorkSheet.PageSetup.Zoom = false;
                xlWorkSheet.PageSetup.FitToPagesWide = 1;
                //xlWorkSheet.PageSetup.FitToPagesTall = 1;

                xlWorkBook.Application.DisplayAlerts = false;
                xlWorkBook.CheckCompatibility = false;
                xlWorkBook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, _view.ExcelFile);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Printing " + _view.TblJournalVoucher.JVNo + " ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
            finally
            {
                xlWorkBook.Close(false);
                xlApp.Quit();

                Marshal.ReleaseComObject(xlWorkSheet);
                Marshal.ReleaseComObject(xlWorkBook);
                Marshal.ReleaseComObject(xlApp);
            }
        }

        public void PrintJVEntryWithDept()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Printing " + _view.TblJournalVoucher.JVNo + " ...";

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_view.EntryTemplate, false, true, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //.ActiveWorkbook.Sheets["Report"]

                xlWorkSheet.Cells[1, 1] = _view.RefCompany.CompanyName + "\nJournal Entry";
                xlWorkSheet.Cells[5, 1] = "Run Date : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");
                xlWorkSheet.Cells[5, 7] = "Reference : " + _view.TblJournalVoucher.JVNo.ToUpper();
                xlWorkSheet.Cells[6, 7] = "Transaction Date : " + _view.TblJournalVoucher.JVDate.ToString("MM/dd/yyyy");

                xlRange = (Excel.Range)xlWorkSheet.Columns[6];
                xlRange.Insert();
                xlWorkSheet.Cells[8, 6] = "Department Code";

                //getentry
                for (int _currentRow = 0; _currentRow < _ListTblEntry.Count; _currentRow++)
                {
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(10 + _currentRow)];
                    xlRange.Insert();

                    xlWorkSheet.Cells[(10 + _currentRow), 1] = _ListTblEntry[_currentRow].AccountCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 2] = _ListTblEntry[_currentRow].AccountDesc.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 3] = _ListTblEntry[_currentRow].TerritoryCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 4] = _ListTblEntry[_currentRow].RegionCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 5] = _ListTblEntry[_currentRow].BranchCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 6] = _serviceUnit.JVService.getAccountCodes().Where(a => a.DeptAcc == _ListTblEntry[_currentRow].BranchCode.ToString()).Select(a => a.DeptCode).FirstOrDefault();
                    xlWorkSheet.Cells[(10 + _currentRow), 7] = _ListTblEntry[_currentRow].Debit.ToString("N2");
                    xlWorkSheet.Cells[(10 + _currentRow), 8] = _ListTblEntry[_currentRow].Credit.ToString("N2");
                }

                xlRange = (Excel.Range)xlWorkSheet.Rows[9];
                xlRange.Delete();
                xlRange = (Excel.Range)xlWorkSheet.Rows[(9 + _ListTblEntry.Count)];
                xlRange.Delete();

                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 7] = "=SUM(G9:G" + (8 + _ListTblEntry.Count) + ")";
                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 8] = "=SUM(H9:H" + (8 + _ListTblEntry.Count) + ")";

                xlWorkSheet.get_Range("A8", "G" + (11 + _ListTblEntry.Count)).Columns.AutoFit();

                //new additional
                xlWorkSheet.Cells[(12 + _ListTblEntry.Count), 1] = "Remarks : " + _view.TblJournalVoucher.Remarks;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count), "G" + (13 + _ListTblEntry.Count)).Merge();
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.WrapText = true;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;

                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 1] = _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.AuditUser);
                xlWorkSheet.get_Range("A" + (17 + _ListTblEntry.Count)).Columns.AutoFit();

                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 2] = _view.TblJournalVoucher.Status.ToUpper() == "POSTED" ? _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.EditUser) : "";
                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 5] = _view.TblJournalVoucher.Status.ToUpper() == "POSTED" ? _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.EditUser) : "";

                xlWorkSheet.PageSetup.Orientation = Excel.XlPageOrientation.xlPortrait;
                xlWorkSheet.PageSetup.PaperSize = Excel.XlPaperSize.xlPaperA4;
                xlWorkSheet.PageSetup.PrintArea = "A1:H" + (17 + _ListTblEntry.Count).ToString();
                xlWorkSheet.PageSetup.Zoom = false;
                xlWorkSheet.PageSetup.FitToPagesWide = 1;
                //xlWorkSheet.PageSetup.FitToPagesTall = 1;

                xlWorkBook.Application.DisplayAlerts = false;
                xlWorkBook.CheckCompatibility = false;
                xlWorkBook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, _view.ExcelFile);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Printing " + _view.TblJournalVoucher.JVNo + " ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
            finally
            {
                xlWorkBook.Close(false);
                xlApp.Quit();

                Marshal.ReleaseComObject(xlWorkSheet);
                Marshal.ReleaseComObject(xlWorkBook);
                Marshal.ReleaseComObject(xlApp);
            }
        }

        public void GenerateJVEntryExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Printing " + _view.TblJournalVoucher.JVNo + " ...";

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_view.EntryTemplate, false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //.ActiveWorkbook.Sheets["Report"]

                xlWorkSheet.Cells[1, 1] = _view.RefCompany.CompanyName + "\nJournal Entry";
                xlWorkSheet.Cells[5, 1] = "Run Date : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");
                xlWorkSheet.Cells[5, 7] = "Reference : " + _view.TblJournalVoucher.JVNo.ToUpper();
                xlWorkSheet.Cells[6, 7] = "Transaction Date : " + _view.TblJournalVoucher.JVDate.ToString("MM/dd/yyyy");

                //getentry
                for (int _currentRow = 0; _currentRow < _ListTblEntry.Count; _currentRow++)
                {
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(10 + _currentRow)];
                    xlRange.Insert();

                    xlWorkSheet.Cells[(10 + _currentRow), 1] = _ListTblEntry[_currentRow].AccountCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 2] = _ListTblEntry[_currentRow].AccountDesc.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 3] = _ListTblEntry[_currentRow].TerritoryCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 4] = _ListTblEntry[_currentRow].RegionCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 5] = _ListTblEntry[_currentRow].BranchCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 6] = _ListTblEntry[_currentRow].Debit.ToString("N2");
                    xlWorkSheet.Cells[(10 + _currentRow), 7] = _ListTblEntry[_currentRow].Credit.ToString("N2");
                }

                xlRange = (Excel.Range)xlWorkSheet.Rows[9];
                xlRange.Delete();
                xlRange = (Excel.Range)xlWorkSheet.Rows[(9 + _ListTblEntry.Count)];
                xlRange.Delete();

                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 6] = "=SUM(F9:F" + (8 + _ListTblEntry.Count) + ")";
                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 7] = "=SUM(G9:G" + (8 + _ListTblEntry.Count) + ")";

                xlWorkSheet.get_Range("A8", "G" + (11 + _ListTblEntry.Count)).Columns.AutoFit();

                //new additional
                xlWorkSheet.Cells[(12 + _ListTblEntry.Count), 1] = "Remarks : " + _view.TblJournalVoucher.Remarks;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count), "G" + (13 + _ListTblEntry.Count)).Merge();
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.WrapText = true;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;

                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 1] = _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.AuditUser);
                xlWorkSheet.get_Range("A" + (17 + _ListTblEntry.Count)).Columns.AutoFit();

                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 2] = _view.TblJournalVoucher.Status.ToUpper() == "POSTED" ? _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.EditUser) : "";
                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 5] = _view.TblJournalVoucher.Status.ToUpper() == "POSTED" ? _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.EditUser) : "";
                //xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 7] = "=SUM(G9:G" + (8 + _ListTblEntry.Count) + ")";

                xlWorkSheet.PageSetup.Orientation = Excel.XlPageOrientation.xlPortrait;
                xlWorkSheet.PageSetup.PaperSize = Excel.XlPaperSize.xlPaperA4;
                xlWorkSheet.PageSetup.PrintArea = "A1:G" + (17 + _ListTblEntry.Count).ToString();
                xlWorkSheet.PageSetup.Zoom = false;
                xlWorkSheet.PageSetup.FitToPagesWide = 1;
                //xlWorkSheet.PageSetup.FitToPagesTall = 1;

                xlWorkBook.Application.DisplayAlerts = false;
                xlWorkBook.CheckCompatibility = false;
                xlWorkBook.SaveAs(_view.ExcelFile);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Printing " + _view.TblJournalVoucher.JVNo + " ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
            finally
            {
                xlWorkBook.Close(false);
                xlApp.Quit();

                Marshal.ReleaseComObject(xlWorkSheet);
                Marshal.ReleaseComObject(xlWorkBook);
                Marshal.ReleaseComObject(xlApp);
            }
        }

        public void GenerateJVEntryExcelDept()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Printing " + _view.TblJournalVoucher.JVNo + " ...";

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_view.EntryTemplate, false, true, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //.ActiveWorkbook.Sheets["Report"]

                xlWorkSheet.Cells[1, 1] = _view.RefCompany.CompanyName + "\nJournal Entry";
                xlWorkSheet.Cells[5, 1] = "Run Date : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");
                xlWorkSheet.Cells[5, 7] = "Reference : " + _view.TblJournalVoucher.JVNo.ToUpper();
                xlWorkSheet.Cells[6, 7] = "Transaction Date : " + _view.TblJournalVoucher.JVDate.ToString("MM/dd/yyyy");

                xlRange = (Excel.Range)xlWorkSheet.Columns[6];
                xlRange.Insert();
                xlWorkSheet.Cells[8, 6] = "Department Code";

                //getentry
                for (int _currentRow = 0; _currentRow < _ListTblEntry.Count; _currentRow++)
                {
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(10 + _currentRow)];
                    xlRange.Insert();

                    xlWorkSheet.Cells[(10 + _currentRow), 1] = _ListTblEntry[_currentRow].AccountCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 2] = _ListTblEntry[_currentRow].AccountDesc.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 3] = _ListTblEntry[_currentRow].TerritoryCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 4] = _ListTblEntry[_currentRow].RegionCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 5] = _ListTblEntry[_currentRow].BranchCode.ToString();
                    xlWorkSheet.Cells[(10 + _currentRow), 6] = _serviceUnit.JVService.getAccountCodes().Where(a => a.DeptAcc == _ListTblEntry[_currentRow].BranchCode.ToString()).Select(a => a.DeptCode).FirstOrDefault();
                    xlWorkSheet.Cells[(10 + _currentRow), 7] = _ListTblEntry[_currentRow].Debit.ToString("N2");
                    xlWorkSheet.Cells[(10 + _currentRow), 8] = _ListTblEntry[_currentRow].Credit.ToString("N2");
                }

                xlRange = (Excel.Range)xlWorkSheet.Rows[9];
                xlRange.Delete();
                xlRange = (Excel.Range)xlWorkSheet.Rows[(9 + _ListTblEntry.Count)];
                xlRange.Delete();

                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 7] = "=SUM(G9:G" + (8 + _ListTblEntry.Count) + ")";
                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 8] = "=SUM(H9:H" + (8 + _ListTblEntry.Count) + ")";

                xlWorkSheet.get_Range("A8", "G" + (11 + _ListTblEntry.Count)).Columns.AutoFit();

                //new additional
                xlWorkSheet.Cells[(12 + _ListTblEntry.Count), 1] = "Remarks : " + _view.TblJournalVoucher.Remarks;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count), "G" + (13 + _ListTblEntry.Count)).Merge();
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.WrapText = true;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                xlWorkSheet.get_Range("A" + (12 + _ListTblEntry.Count)).Cells.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;

                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 1] = _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.AuditUser);
                xlWorkSheet.get_Range("A" + (17 + _ListTblEntry.Count)).Columns.AutoFit();

                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 2] = _view.TblJournalVoucher.Status.ToUpper() == "POSTED" ? _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.EditUser) : "";
                xlWorkSheet.Cells[(17 + _ListTblEntry.Count), 5] = _view.TblJournalVoucher.Status.ToUpper() == "POSTED" ? _serviceUnit.JVService.getEmployeeDtl(_view.TblJournalVoucher.EditUser) : "";

                xlWorkSheet.PageSetup.Orientation = Excel.XlPageOrientation.xlPortrait;
                xlWorkSheet.PageSetup.PaperSize = Excel.XlPaperSize.xlPaperA4;
                xlWorkSheet.PageSetup.PrintArea = "A1:H" + (17 + _ListTblEntry.Count).ToString();
                xlWorkSheet.PageSetup.Zoom = false;
                xlWorkSheet.PageSetup.FitToPagesWide = 1;
                //xlWorkSheet.PageSetup.FitToPagesTall = 1;

                xlWorkBook.Application.DisplayAlerts = false;
                xlWorkBook.CheckCompatibility = false;
                xlWorkBook.SaveAs(_view.ExcelFile);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Printing " + _view.TblJournalVoucher.JVNo + " ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
            finally
            {
                xlWorkBook.Close(false);
                xlApp.Quit();

                Marshal.ReleaseComObject(xlWorkSheet);
                Marshal.ReleaseComObject(xlWorkBook);
                Marshal.ReleaseComObject(xlApp);
            }
        }

        #endregion

        #region Posting JV

        public void LoadPostingJournalVoucher()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading ...";

                _view.ListJVForPosting = new List<vw_JournalVoucher>();
                _view.ListJVForPosting = _serviceUnit.JVService.getJVForPosting(_view.DateRangeFrom, _view.DateRangeTo, _view.FilterSubClass, _view.FilterStatus);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void PostJV()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Posting " + _view.LoadingValue.ToString() + " %";

                foreach (TblJournalVoucher _tblJV in _view.ListJVToBeApprovePost)
                {
                    _serviceUnit.JVService.PostJV(_tblJV);

                    _view.LoadingValue = ((_view.ListJVToBeApprovePost.IndexOf(_tblJV) + 1) * 100) / _view.ListJVToBeApprovePost.Count;
                    _view.LoadingMessage = "Posting " + _tblJV.JVNo + " " + _view.LoadingValue.ToString() + " %";
                }

                this.NotifyInterface("Posting success!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void VoidJV()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Voiding " + _view.LoadingValue.ToString() + " %";

                foreach (TblJournalVoucher _tblJV in _view.ListJVToBeApprovePost)
                {
                    _serviceUnit.JVService.VoidJV(_tblJV);

                    _view.LoadingValue = ((_view.ListJVToBeApprovePost.IndexOf(_tblJV) + 1) * 100) / _view.ListJVToBeApprovePost.Count;
                    _view.LoadingMessage = "Voiding " + _tblJV.JVNo + " " + _view.LoadingValue.ToString() + " %";
                }

                this.NotifyInterface("Voiding success!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void ExportToExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Exporting " + _view.LoadingValue.ToString() + " %";

                XLWorkbook wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("JV For Posting");

                ws.Cell("A1").Value = "JV No.";
                ws.Cell("B1").Value = "Sub-Class";
                ws.Cell("C1").Value = "JV Date";
                ws.Cell("D1").Value = "Reference";
                ws.Cell("E1").Value = "Remarks";
                ws.Cell("F1").Value = "Total Amount";
                ws.Cell("G1").Value = "Status";
                ws.Cell("H1").Value = "Name";

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Exporting to Excel 30 %";

                //DataView _dtview = new System.Data.DataView(_view.DtAccomplishment);
                //DataTable _dtExport = _dtview.ToTable("Selected", false, "InChargeName", "Division", "Department", "BranchCode", "ConcernDesc", "DateReported", "DateAccomplished", "Status", "Solution", "RequestThru", "CategoryDesc", "Duration", "Problem");

                //ws.Cell(2, 1).InsertData(_dtExport);
                ws.Cell(2, 1).InsertData(_view.DtForExport);
                ws.Columns().AdjustToContents();

                _view.LoadingValue = 85;
                _view.LoadingMessage = "Exporting to Excel 85 %";

                wb.SaveAs(_view.ExcelFile);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Exporting to Excel 100 %";

                this.NotifyInterface("Export to excel success!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region History JV

        public void LoadHistoryRange()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading JV History " + _view.LoadingValue.ToString() + " %";

                _view.ListJVHistory = new List<vw_JournalVoucher>();
                _view.ListJVHistory = _serviceUnit.JVService.getJVHistoryRange(_view.DateRangeFrom, _view.DateRangeTo, _view.FilterSubClass, _view.FilterName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading JV History " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(string.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadJVHistory()
        {
            try
            {
                _view.SelectedJVHistory = new List<vw_JVHistory>();
                _view.SelectedJVHistory = _serviceUnit.JVService.getSelectedJVHistory(_view.SelectedJV);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region Rules

        public void CanDoTask(String Rule)
        {
            try
            {
                switch (Rule.ToUpper())
                {
                    case "VIEW": _view.CanDoTask = _serviceUnit.JVService.CanViewJV(_view.SelectedJV); break;

                    case "EXCEL": _view.CanDoTask = _serviceUnit.JVService.CanUploadExcel(_view.ExcelFile); break;

                    case "NEW": _view.CanDoTask = _serviceUnit.JVService.CanCreateJV(_view.TblJournalVoucher, _view.DtJVSource); break;

                    case "UPDATE": _view.CanDoTask = _serviceUnit.JVService.CanUpdateJV(_view.TblJournalVoucher, _view.DtJVSource); break;

                    case "EDIT": _view.CanDoTask = _serviceUnit.JVService.CanEditJV(_view.TblJournalVoucher, _view.TblUser); break;

                    case "VOID": _view.CanDoTask = _serviceUnit.JVService.CanDeleteJV(_view.TblJournalVoucher, _view.TblUser, _view.RefCompany.CompanyCode); break;

                    case "POST": _view.CanDoTask = _serviceUnit.JVService.CanPostJV(_view.TblJournalVoucher, _view.TblUser, _view.RefCompany.CompanyCode); break;

                    case "REVERSE": _view.CanDoTask = _serviceUnit.JVService.CanAddReversal(_view.SelectedJV); break;
                }
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion
    }
}
