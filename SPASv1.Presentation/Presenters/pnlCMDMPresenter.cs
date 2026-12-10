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

namespace SPASv1.Presentation.Presenters
{
    public class pnlCMDMPresenter : Notification
    {
        private IpnlCMDM _view;
        private ServiceUnit _serviceUnit;
        private TblEntry _TblEntry;
        private IList<TblEntry> _ListTblEntry;
        private IList<qryDefaultCMDM> _ListDefaultEntry;
        private IList<TblCMDM> _ListSOAExport;
        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;
        private Excel.Range xlRange;

        public pnlCMDMPresenter(IpnlCMDM view)
        {
            _view = view;
            _serviceUnit = new ServiceUnit();
            Change += _view.GetMessage;
        }

        #region References

        public void NewEntrySource()
        {
            try
            {
                _view.DtEntrySource = new DataTable();
                _view.DtEntrySource.Columns.Add(new DataColumn("AccountCode"));
                _view.DtEntrySource.Columns.Add(new DataColumn("AccountDesc"));
                _view.DtEntrySource.Columns.Add(new DataColumn("TerritoryCode"));
                _view.DtEntrySource.Columns.Add(new DataColumn("RegionCode"));
                _view.DtEntrySource.Columns.Add(new DataColumn("BranchAcc"));
                _view.DtEntrySource.Columns.Add(new DataColumn("BranchCode"));
                _view.DtEntrySource.Columns.Add(new DataColumn("Debit"));
                _view.DtEntrySource.Columns.Add(new DataColumn("Credit"));
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpEmployee()
        {
            try
            {
                //_view.ListEmployee = new List<TblEmployee>();
                //_view.ListEmployee = _serviceUnit.CMDMService.getEmployee();

                _view.ListCustomer = new List<TblCustomer>();
                _view.ListCustomer = _serviceUnit.CMDMService.getCustomer();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpBranch()
        {
            try
            {
                _view.ListqryAccountCodes = new List<qryAccountCodes>();
                _view.ListqryAccountCodes = _serviceUnit.CMDMService.getAccountCodes();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpCMDM()
        {
            try
            {
                _view.ListTblCMDM = new List<TblCMDM>();
                _view.ListTblCMDM = _serviceUnit.CMDMService.getAllCMDM();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadBatch()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading Batch ...";

                _view.ListBatch = new List<String>();
                _view.ListBatch = _serviceUnit.CMDMService.getBatch(_view.SelectedTagType);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading Batch ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadRefTagType()
        {
            try
            {
                _view.TagType = new List<String>();
                _view.TagType = _serviceUnit.CMDMService.getTagType();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load Tag Type reference", false);
            }
        }

        public void LoadRefCMDMType()
        {
            try
            {
                _view.RefCMDMType = new List<RefCMDMType>();
                _view.RefCMDMType = _serviceUnit.CMDMService.getCMDMType();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load CMDM Type reference.", false);
            }
        }

        public void LoadRefAdvancesType()
        {
            try
            {
                _view.RefCMDMAdvancesType = new List<RefCMDMAdvancesType>();
                _view.RefCMDMAdvancesType = _serviceUnit.CMDMService.getAdvancesType();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load Advances reference.", false);
            }
        }

        public void LoadRefSettlement()
        {
            try
            {
                _view.RefCMDMSettlement = new List<RefCMDMSettlement>();
                _view.RefCMDMSettlement = _serviceUnit.CMDMService.getSettlementOptions();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load Settlement reference.", false);
            }
        }

        public void LoadRefDepositoryBank()
        {
            try
            {
                _view.qryDepositoryBank = new List<qryDepositoryBank>();
                _view.qryDepositoryBank = _serviceUnit.CMDMService.getDepositoryBank();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load Depository Bank reference.", false);
            }
        }

        public void LoadRefChartOfAccounts()
        {
            try
            {
                _view.TblChartOfAccounts = new List<TblChartOfAccounts>();
                _view.TblChartOfAccounts = _serviceUnit.CMDMService.getChartOfAccounts();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load Chart of Accounts reference.", false);
            }
        }

        public void LoadRefMatch()
        {
            try
            {
                _view.MatchSource = new List<qryMatch>();
                _view.MatchSource = _serviceUnit.CMDMService.getMatchSource();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load match reference.", false);
            }
        }

        public void LoadCMDMUsers()
        {
            try
            {
                _view.ListCMDMUser = new List<qryUserFilter>();
                _view.ListCMDMUser = _serviceUnit.CMDMService.getCMDMUsers();
            }
            catch (Exception)
            {
                this.NotifyInterface("Unable to load CMDM Users.", false);
            }
        }

        public void LoadReferences()
        {
            try
            {
                this.LookUpBranch();

                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.LoadRefTagType();

                _view.LoadingValue = 13;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.LoadRefCMDMType();

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.LoadRefAdvancesType();

                _view.LoadingValue = 37;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.LoadRefSettlement();

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.LoadRefMatch();

                _view.LoadingValue = 62;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.LoadRefDepositoryBank();
                this.LoadCMDMUsers();

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.LoadRefChartOfAccounts();

                _view.LoadingValue = 88;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.LookUpCMDM();

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading references " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region Create CMDM Module 

        public void CreateDefaultEntry()
        {
            try
            {
                this.NewEntrySource();

                _ListDefaultEntry = new List<qryDefaultCMDM>();
                _ListDefaultEntry = _serviceUnit.CMDMService.CreateDefaultEntry_CMDM(_view.CMDMType, _view.Amount, _view.HandlingFee, _view.BankAccount, _view.BranchCode);

                foreach (qryDefaultCMDM _entry in _ListDefaultEntry)
                {
                    _view.DtEntrySource.Rows.Add(_entry.AccCode, _entry.AccDesc, _entry.TerritoryAcc, _entry.RegionAcc, _entry.BranchAcc,
                        _serviceUnit.CMDMService.getAccountCodes().Where(a => a.DeptAcc == _entry.BranchAcc).Select(a => a.DeptCode).FirstOrDefault(),
                        _entry.Debit.ToString("N2"), _entry.Credit.ToString("N2"));
                }
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadSelectedCMDM()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                _view.TblCMDM = _serviceUnit.CMDMService.getTblCMDM(_view.SelectedCMDMNo);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                switch (_view.TblCMDM == null)
                {
                    case true: this.NotifyInterface(_view.SelectedCMDMNo + " cannot be found.", false); break;

                    case false:

                        _ListTblEntry = new List<TblEntry>();
                        _ListTblEntry = _serviceUnit.CMDMService.getTblEntry(_view.TblCMDM.CMDMNo);

                        this.NewEntrySource();

                        foreach (TblEntry _Entry in _ListTblEntry)
                        {
                            _view.DtEntrySource.Rows.Add(_Entry.AccountCode, _Entry.AccountDesc, _Entry.TerritoryCode, _Entry.RegionCode, _Entry.BranchCode,
                                _serviceUnit.CMDMService.getAccountCodes().Where(a => a.DeptAcc == _Entry.BranchCode).Select(a => a.DeptCode).FirstOrDefault(),
                                _Entry.Debit.ToString("N2"), _Entry.Credit.ToString("N2"));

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

        public void SaveNewCMDM()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Saving CMDM " + _view.LoadingValue.ToString() + " %";

                _view.TblCMDM = _serviceUnit.CMDMService.CreateNewCMDM(_view.TblCMDM);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Saving CMDM " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _row in _view.DtEntrySource.Rows)
                {
                    _TblEntry = new TblEntry
                    {
                        Reference = _view.TblCMDM.CMDMNo,
                        AccountCode = _row["AccountCode"].ToString(),
                        AccountDesc = _row["AccountDesc"].ToString(),
                        BranchCode = _row["BranchAcc"].ToString(),
                        RegionCode = _row["RegionCode"].ToString(),//_view.ListqryAccountCodes.Where(a => a.DeptAcc == _row["BranchCode"].ToString()).Select(a => a.DivisionAcc).FirstOrDefault(),
                        TerritoryCode = _row["TerritoryCode"].ToString(),//_view.ListqryAccountCodes.Where(a => a.DeptAcc == _row["BranchCode"].ToString()).Select(a => a.TerritoryAcc).FirstOrDefault(),
                        Debit = Convert.ToDecimal(_row["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_row["Credit"].ToString()),
                        AuditUser = _view.TblCMDM.EditUser,
                        AuditDate = DateTime.Now,
                        EditUser = _view.TblCMDM.EditUser,
                        EditDate = DateTime.Now
                    };

                    _serviceUnit.CMDMService.SaveCMDMEntry(_TblEntry);

                    _view.LoadingValue = 50 + (((_view.DtEntrySource.Rows.IndexOf(_row) + 1) * 50) / _view.DtEntrySource.Rows.Count);
                    _view.LoadingMessage = "Saving CMDM " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Saving CMDM " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblCMDM.CMDMNo + " was successfully saved.", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void UpdateCMDM()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating CMDM " + _view.SelectedCMDMNo + " " + _view.LoadingValue.ToString() + " %";

                _serviceUnit.CMDMService.UpdateCMDM(_view.TblCMDM);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Updating CMDM " + _view.SelectedCMDMNo + " " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _row in _view.DtEntrySource.Rows)
                {
                    _TblEntry = new TblEntry
                    {
                        Reference = _view.TblCMDM.CMDMNo,
                        AccountCode = _row["AccountCode"].ToString(),
                        AccountDesc = _row["AccountDesc"].ToString(),
                        BranchCode = _row["BranchAcc"].ToString(),
                        RegionCode = _row["RegionCode"].ToString(),
                        TerritoryCode = _row["TerritoryCode"].ToString(),
                        //BranchCode = _row["BranchCode"].ToString(),
                        //RegionCode = _view.ListqryAccountCodes.Where(a => a.DeptAcc == _row["BranchCode"].ToString()).Select(a => a.DivisionAcc).FirstOrDefault(),
                        //TerritoryCode = _view.ListqryAccountCodes.Where(a => a.DeptAcc == _row["BranchCode"].ToString()).Select(a => a.TerritoryAcc).FirstOrDefault(),
                        Debit = Convert.ToDecimal(_row["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_row["Credit"].ToString()),
                        AuditUser = _view.TblCMDM.EditUser,
                        AuditDate = DateTime.Now,
                        EditUser = _view.TblCMDM.EditUser,
                        EditDate = DateTime.Now
                    };

                    _serviceUnit.CMDMService.SaveCMDMEntry(_TblEntry);

                    _view.LoadingValue = 50 + (((_view.DtEntrySource.Rows.IndexOf(_row) + 1) * 50) / _view.DtEntrySource.Rows.Count);
                    _view.LoadingMessage = "Updating CMDM " + _view.SelectedCMDMNo + " " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating CMDM " + _view.SelectedCMDMNo + " " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.SelectedCMDMNo + " was successfully updated.", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void DeleteCMDM()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Voiding " + _view.SelectedCMDMNo + " " + _view.LoadingValue.ToString() + " %";

                _serviceUnit.CMDMService.VoidCMDM(_view.TblCMDM);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Voiding " + _view.SelectedCMDMNo + " " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.SelectedCMDMNo + " was successfully voided.", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void PrintCMDMEntry()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Printing " + _view.TblCMDM.CMDMNo + " ...";

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_view.EntryTemplate, false, true, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //.ActiveWorkbook.Sheets["Report"]

                xlWorkSheet.Cells[5, 1] = "Run Date : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");
                xlWorkSheet.Cells[5, 7] = "Reference : " + _view.TblCMDM.CMDMNo.ToUpper();
                xlWorkSheet.Cells[6, 7] = "Transaction Date : " + _view.TblCMDM.TransactionDate.ToString("MM/dd/yyyy");
                xlWorkSheet.Cells[14, 1] = "Remarks : " + _view.TblCMDM.Remarks;
                xlWorkSheet.Cells[18, 1] = _view.UserDetails.FirstName + " " + _view.UserDetails.LastName;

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

                xlWorkSheet.PageSetup.Orientation = Excel.XlPageOrientation.xlPortrait;
                xlWorkSheet.PageSetup.PaperSize = Excel.XlPaperSize.xlPaperA4;
                xlWorkSheet.PageSetup.PrintArea = "A1:G" + (18 + _ListTblEntry.Count).ToString();
                xlWorkSheet.PageSetup.Zoom = false;
                xlWorkSheet.PageSetup.FitToPagesWide = 1;
                //xlWorkSheet.PageSetup.FitToPagesTall = 1;

                //xlApp.Visible = true;
                //xlWorkSheet.PrintPreview(missing);

                xlWorkBook.Application.DisplayAlerts = false;
                xlWorkBook.CheckCompatibility = false;

                if (_view.Task.ToUpper() == "GEN MEMO")
                {
                    xlWorkBook.SaveAs(_view.FileName);
                }
                else
                {
                    xlWorkBook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, _view.FileName);
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Printing " + _view.TblCMDM.CMDMNo + " ...";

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

                this.ReleaseComObject();
            }
        }

        public void PrintCMDMEntryDept()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Printing " + _view.TblCMDM.CMDMNo + " ...";

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_view.EntryTemplate, false, true, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //.ActiveWorkbook.Sheets["Report"]

                xlWorkSheet.Cells[5, 1] = "Run Date : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");
                xlWorkSheet.Cells[5, 7] = "Reference : " + _view.TblCMDM.CMDMNo.ToUpper();
                xlWorkSheet.Cells[6, 7] = "Transaction Date : " + _view.TblCMDM.TransactionDate.ToString("MM/dd/yyyy");
                xlRange = (Excel.Range)xlWorkSheet.Columns[6];
                xlRange.Insert();
                xlWorkSheet.Cells[8, 6] = "Department Code";
                xlWorkSheet.Cells[14, 1] = "Remarks : " + _view.TblCMDM.Remarks;
                xlWorkSheet.Cells[18, 1] = _view.UserDetails.FirstName + " " + _view.UserDetails.LastName;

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
                    xlWorkSheet.Cells[(10 + _currentRow), 6] = _serviceUnit.CMDMService.getAccountCodes().Where(a => a.DeptAcc == _ListTblEntry[_currentRow].BranchCode.ToString()).Select(a => a.DeptCode).FirstOrDefault();
                    xlWorkSheet.Cells[(10 + _currentRow), 7] = _ListTblEntry[_currentRow].Debit.ToString("N2");
                    xlWorkSheet.Cells[(10 + _currentRow), 8] = _ListTblEntry[_currentRow].Credit.ToString("N2");
                }

                xlRange = (Excel.Range)xlWorkSheet.Rows[9];
                xlRange.Delete();
                xlRange = (Excel.Range)xlWorkSheet.Rows[(9 + _ListTblEntry.Count)];
                xlRange.Delete();

                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 7] = "=SUM(G9:G" + (8 + _ListTblEntry.Count) + ")";
                xlWorkSheet.Cells[(10 + _ListTblEntry.Count), 8] = "=SUM(H9:H" + (8 + _ListTblEntry.Count) + ")";
                xlWorkSheet.get_Range("A8", "H" + (11 + _ListTblEntry.Count)).Columns.AutoFit();

                xlWorkSheet.PageSetup.Orientation = Excel.XlPageOrientation.xlPortrait;
                xlWorkSheet.PageSetup.PaperSize = Excel.XlPaperSize.xlPaperA4;
                xlWorkSheet.PageSetup.PrintArea = "A1:H" + (18 + _ListTblEntry.Count).ToString();
                xlWorkSheet.PageSetup.Zoom = false;
                xlWorkSheet.PageSetup.FitToPagesWide = 1;
                //xlWorkSheet.PageSetup.FitToPagesTall = 1;

                //xlApp.Visible = true;
                //xlWorkSheet.PrintPreview(missing);

                xlWorkBook.Application.DisplayAlerts = false;
                xlWorkBook.CheckCompatibility = false;

                if (_view.Task.ToUpper() == "GEN MEMO DEPT")
                {
                    xlWorkBook.SaveAs(_view.FileName);
                }
                else
                {
                    xlWorkBook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, _view.FileName);
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Printing " + _view.TblCMDM.CMDMNo + " ...";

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

                this.ReleaseComObject();
            }
        }

        #endregion

        #region Posting CMDM Module

        public void LoadForPosting()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                _view.ListViewForPosting = new List<vw_CMDM>();
                _view.ListViewForPosting = _serviceUnit.CMDMService.getCMDMForPosting(_view.DateRangeFrom, _view.DateRangeTo, _view.FilterCMDMType, _view.FilterStatus);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
        }

        public void PostCMDM()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Posting " + _view.LoadingValue.ToString() + " %";

                foreach (TblCMDM _TblCMDM in _view.ListForPostVoid)
                {
                    _serviceUnit.CMDMService.PostToGL(_TblCMDM);

                    _view.LoadingValue = ((_view.ListForPostVoid.IndexOf(_TblCMDM) + 1) * 100) / _view.ListForPostVoid.Count;
                    _view.LoadingMessage = "Posting " + _view.TblCMDM.CMDMNo + " " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Posting " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface("Posting success!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void VoidCMDM()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Voiding " + _view.LoadingValue.ToString() + " %";

                foreach (TblCMDM _TblCMDM in _view.ListForPostVoid)
                {
                    _serviceUnit.CMDMService.VoidCMDM(_TblCMDM);

                    _view.LoadingValue = ((_view.ListForPostVoid.IndexOf(_TblCMDM) + 1) * 100) / _view.ListForPostVoid.Count;
                    _view.LoadingMessage = "Voiding " + _view.TblCMDM.CMDMNo + " " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Voiding " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface("Voiding success!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region Inquiry CMDM Module

        public void LoadCMDMInquiry()
        {
            try 
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                _view.ListInquiry = new List<TblCMDM>();
                _view.ListInquiry = _serviceUnit.CMDMService.GetInquiry(_view.TblCMDM, _view.DateRangeFrom, _view.DateRangeTo);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
        }

        public void ExportSOA()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Exporting SOA ...";

                string _filename = Path.Combine(_view.SOAOutput, "SOA_" + DateTime.Now.ToString("MMddyyhhmmss") + ".xls");
                File.Copy(_view.SOATemplate, _filename, true);

                TblCustomer _SOAInfo = _serviceUnit.CMDMService.getCustomer().Where(a => a.CustomerID == _view.TblCMDM.EmpID).FirstOrDefault();
                String _BranchDesc = _serviceUnit.CMDMService.getBranch().Where(a => a.BranchCode == _SOAInfo.BranchCode).Select(a => a.Description).FirstOrDefault();

                _ListSOAExport = new List<TblCMDM>();
                _ListSOAExport = _serviceUnit.CMDMService.getSOAperRef(_view.TblCMDM.CMDMNo);

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_filename, false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                //xlWorkBook = xlApp.Workbooks.Open(_view.SOATemplate, false, true, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet; //.ActiveWorkbook.Sheets["Report"]

                xlWorkSheet.Cells[5, 1] = "Run Date : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");
                xlWorkSheet.Cells[6, 1] = "Employee Name : " + _SOAInfo.Lastname + ", " + _SOAInfo.Firstname + " " + _SOAInfo.Middlename.Substring(0, 1) + ".";
                xlWorkSheet.Cells[7, 1] = "Branch : " + _BranchDesc.ToUpper();

                for (int _currentRow = 0; _currentRow < _ListSOAExport.Count; _currentRow++)
                {
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(11 + _currentRow)];
                    xlRange.Insert();

                    xlWorkSheet.Cells[(10 + _currentRow), 1] = _ListSOAExport[_currentRow].TransactionDate.ToString("MM/dd/yyyy");
                    xlWorkSheet.Cells[(10 + _currentRow), 2] = _ListSOAExport[_currentRow].Remarks;
                    xlWorkSheet.Cells[(10 + _currentRow), 3] = _ListSOAExport[_currentRow].AdvancesType;
                    xlWorkSheet.Cells[(10 + _currentRow), 4] = _ListSOAExport[_currentRow].Settlement;
                    xlWorkSheet.Cells[(10 + _currentRow), 5] = _ListSOAExport[_currentRow].Reference;
                    xlWorkSheet.Cells[(10 + _currentRow), 6] = _ListSOAExport[_currentRow].CMDMNo;
                    xlWorkSheet.Cells[(10 + _currentRow), 7] = _ListSOAExport[_currentRow].CMDMType.ToUpper() == "DM" ? _ListSOAExport[_currentRow].Amount.ToString("N") : "(" + _ListSOAExport[_currentRow].Amount.ToString("N") + ")";
                }

                xlWorkSheet.Cells[(11 + _ListSOAExport.Count), 7] = "=SUM(G10:G" + (9 + _ListSOAExport.Count) + ")"; //_ListTblCMDM.Where(a => a.CMDMType.ToUpper() == "CMD").Sum(a => a.Amount)
                xlWorkSheet.Cells[(14 + _ListSOAExport.Count), 1] = "Prepared by : " + _view.PreparedBy;
                //xlWorkSheet.get_Range("A8", "G" + (14 + _ListTblCMDM.Count)).Columns.AutoFit();

                xlWorkBook.Save();
                xlApp.Visible = true;

                //if (!String.IsNullOrWhiteSpace(FileName))
                //{
                //    xlWorkBook.SaveAs(FileName, Excel.XlFileFormat.xlWorkbookNormal, missing, missing, missing, missing, Excel.XlSaveAsAccessMode.xlExclusive, missing, missing, missing, missing, missing);
                //}

                //xlWorkBook.Close(false, missing, missing);
                //xlApp.Quit();

                //_view.TblCMDM = _serviceUnit.CMDMService.getTblCMDM(_view.TblCMDM.CMDMNo);
                //_view.ListSOA = new List<TblCMDM>();

                //switch (_view.TblCMDM.CMDMType.ToUpper())
                //{
                //    case "DM": _view.ListSOA = _serviceUnit.CMDMService.PrintSOA(_view.TblCMDM.CMDMNo, _view.PreparedBy, _view.TblCMDM.EmpID); break;

                //    case "CM":

                //        if (String.IsNullOrWhiteSpace(_view.TblCMDM.Match))
                //        {
                //            _view.ListSOA = _serviceUnit.CMDMService.PrintSOA(_view.TblCMDM.CMDMNo, _view.PreparedBy, _view.TblCMDM.EmpID);
                //        }
                //        else
                //        {
                //            _view.ListSOA = _serviceUnit.CMDMService.PrintSOA(_view.TblCMDM.Match, _view.PreparedBy, _view.TblCMDM.EmpID);
                //        }
                        
                //        break;
                //}

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Exporting SOA ...";

                this.ReleaseComObject();
                this.NotifyInterface(_filename + " was successfully created!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.ReleaseComObject();
                this.NotifyInterface(ex.Message.ToString(), false);
            }
        }

        public void PrintSOA()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Generating SOA Report ...";

                SPASv1.Presentation.Interfaces.Report _Report = new SPASv1.Presentation.Interfaces.Report();
                _Report = _serviceUnit.CMDMService.PrintSOACrystal(_view.TblCMDM.CMDMNo, _view.PreparedBy, _view.TblCMDM.EmpID);

                _view.ReportName = _Report.ReportName;
                _view.WindowName = _Report.WindowName;
                _view.SelectionFormula = _Report.SelectionFormula;
                _view.ParameterFields = _Report.ParameterFields;

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating SOA Report ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region CMDM History Module

        public void LoadViewCMDMHistory()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading CMDM History " + _view.LoadingValue.ToString() + " %";

                _view.ListViewCMDMHistory = new List<vw_CMDM>();
                _view.ListViewCMDMHistory = _serviceUnit.CMDMService.getViewCMDMHistory(_view.DateRangeFrom, _view.DateRangeTo, _view.FilterCMDMType, _view.FilterAuthor);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading CMDM History " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(string.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadHistory()
        {
            try
            {
                //_view.LoadingValue = 0;
                //_view.LoadingMessage = "Loading CMDM History " + _view.LoadingValue.ToString() + " %";

                _view.ListCMDMHistory = new List<vw_CMDMHistory>();
                _view.ListCMDMHistory = _serviceUnit.CMDMService.getCMDMHistory(_view.SelectedCMDMNo);

                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Loading CMDM History " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(string.Empty, true);
            }
            catch (Exception ex)
            {
                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "ERROR";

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
                    case "NEW": _view.CanDoTask = _serviceUnit.CMDMService.CanCreateTblCMDM(_view.TblCMDM, _view.DtEntrySource); break;

                    case "EDIT": _view.CanDoTask = _serviceUnit.CMDMService.CanUpdateTblCMDM(_view.TblCMDM, _view.TblUser); break;

                    case "DELETE": _view.CanDoTask = _serviceUnit.CMDMService.CanDeleteTblCMDM(_view.TblCMDM.CMDMNo, _view.TblUser, _view.RefCompany.CompanyCode); break;

                    case "VOID": _view.CanDoTask = _serviceUnit.CMDMService.CanDeleteTblCMDM(_view.TblCMDM.CMDMNo, _view.TblUser, _view.RefCompany.CompanyCode); break;

                    case "POST": _view.CanDoTask = _serviceUnit.CMDMService.CanPostTblCMDM(_view.TblCMDM, _view.TblUser, _view.RefCompany.CompanyCode); break;

                    case "UPLOAD": _view.CanDoTask = _serviceUnit.CMDMService.CanUploadExcel(_view.FileName); break;
                }
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        private void ReleaseComObject()
        {
            Marshal.ReleaseComObject(xlWorkSheet);
            Marshal.ReleaseComObject(xlWorkBook);
            Marshal.ReleaseComObject(xlApp);
        }
    }
}
