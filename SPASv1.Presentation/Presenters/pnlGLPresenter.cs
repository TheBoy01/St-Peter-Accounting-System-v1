using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;
using System.Data;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using System.Drawing;
using System.IO;
using System.Configuration;
using ClosedXML.Excel;
using System.Diagnostics;

namespace SPASv1.Presentation.Presenters
{
    public class pnlGLPresenter : Notification
    {
        private IpnlGL _view;
        private IfrmPopSelection _popview;
        private ServiceUnit _serviceUnit;
        private Excel.Application _xlApp;
        private Excel.Workbook _xlWorkBook;
        private Excel.Worksheet _xlWorkSheet;
        private Excel.Range _xlRange;
        private XLWorkbook wb;
        private qryGLReport _GLColumn;
        private DataTable _dtForExport;

        public pnlGLPresenter(IpnlGL view)
        {
            _view = view;
            _serviceUnit = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public pnlGLPresenter(IfrmPopSelection view)
        {
            _popview = view;
            _serviceUnit = new ServiceUnit();
            Change += _popview.GetMessage;
        }

        #region PopSelection

        public void LoadPopOutputReference()
        {
            try
            {
                _GLColumn = new qryGLReport();
                _popview.DtGLOutput = new DataTable();
                _popview.DtGLOutput.Columns.Add(new DataColumn("GLColumn"));

                foreach (String _ColName in _GLColumn.GetType().GetProperties().Where(a => a.Name != "Status" && a.Name != "Remove").Select(a => a.Name).ToList())
                {
                    _popview.DtGLOutput.Rows.Add(_ColName);
                }
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadPopJournalType()
        {
            try
            {
                _popview.DtJournalType = _serviceUnit.GLService.getJournalType();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadPopChartOfAccount()
        {
            try
            {
                _popview.DtCOA = _serviceUnit.GLService.getDtChartOfAccount();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadPopTerritory()
        {
            try
            {
                _popview.DtTerritoryCode = _serviceUnit.GLService.getDtTerritoryAccountCode();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadPopRegion()
        {
            try
            {
                _popview.DtDivisionCode = _serviceUnit.GLService.getDtDivisionAccountCode(_popview.TerritoryFilter);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadPopDepartment()
        {
            try
            {
                _popview.DtDepartmentCode = _serviceUnit.GLService.getDtDepartmentAccountCode(_popview.TerritoryFilter, _popview.DivisionFilter);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        public void LoadReference()
        {
            try
            {
                _view.ListRefGLSourceType = _serviceUnit.GLService.getGLSourceType();
                _view.ListRefGLOption = _serviceUnit.GLService.getRefGLOption();
                _view.ListRefChartOfAccount = _serviceUnit.GLService.getCOA();
                _view.ListRefTerritory = _serviceUnit.GLService.getRefTerritory();
                _view.ListRefDivision = _serviceUnit.GLService.getRefDivision();
                _view.ListRefDepartment = _serviceUnit.GLService.getRefDepartment();
                _view.BS_TrxYear = _serviceUnit.GLService.getDistinctGLTrxYear();
                _view.RefAccountingBooks = _serviceUnit.GLService.GetAcctBooksList();
                _view.RefaccountingDate = _serviceUnit.GLService.GetAcctDateList();
                _view.RefAccountingRptType = _serviceUnit.GLService.GetAcctRptList();
                _view.RefAccountingRptOutput = _serviceUnit.GLService.GetReportOutput();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GetSelectedOption()
        {
            try
            {
                _view.DtSelectedJournalType = new DataTable();
                _view.DtSelectedJournalType = _serviceUnit.GLService.getRefGLOptionJournalType(_view.SelectedOption);
                _view.DtSelectedJournalType.Columns.Remove(_view.DtSelectedJournalType.Columns["TemplateCode"]);

                _view.DtSelectedCOA = new DataTable();
                _view.DtSelectedCOA = _serviceUnit.GLService.getRefGLOptionCOA(_view.SelectedOption);
                _view.DtSelectedCOA.Columns.Remove(_view.DtSelectedCOA.Columns["TemplateCode"]);

                _view.DtSelectedColumn = new DataTable();
                _view.DtSelectedColumn = _serviceUnit.GLService.getRefGLOutput(_view.SelectedOption);
                _view.DtSelectedColumn.Columns.Remove(_view.DtSelectedColumn.Columns["TemplateCode"]);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void UpdateGLAccountNameToLatest()
        {
            try
            {
                _serviceUnit.GLService.updateGLAccountDesc();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadGLReport()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading General Ledger ..."; //+ _view.LoadingValue.ToString() + " %";

                _view.ListGLReport = new List<qryGLReport>();
                _view.ListGLReport = _serviceUnit.GLService.getGLReport(_view.StartDate, _view.EndDate, _view.SourceType, _view.COAFilter, _view.GLViewType, _view.TerritoryFilter, _view.DivisionFilter, _view.DepartmentFilter);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading General Ledger ..."; //+ _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void ExportGLReport()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Generating Excel ...";

                _dtForExport = new DataTable();
                _dtForExport = _view.DtGLReport.AsEnumerable().CopyToDataTable();

                String _FileName = _view.GLReportPath + "GL_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                foreach (String columns in _view.DtGLReport.Columns.Cast<DataColumn>().Select(a => a.ColumnName).Except(_view.VisibleCol).ToList())
                {
                    _dtForExport.Columns.Remove(columns);
                }

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Generating Excel 25 %";

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("GL Report");

                ws.Cell("A1").Value = "GENERAL LEDGER REPORT";
                ws.Cell("A2").Value = "Company : " + _view.RefCompany.ToUpper();
                ws.Cell("A3").Value = "Requested Date: " + DateTime.Now.ToString("MM/dd/yyyy");
                ws.Cell("A4").Value = "Printed By: " + _view.PrinterBy.ToUpper();
                ws.Cell("A5").Value = "Total Count : " + _dtForExport.Rows.Count;

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating Excel 30 %";

                //ws.Cell(7, 1).InsertTable(_view.DtGLReport);
                ws.Cell(7, 1).InsertTable(_dtForExport);

                //int iCounter = _view.DtGLReport.Rows.Count / 100000;

                //for (int iProduct = 0; iProduct < iCounter; iProduct++)
                //{
                //    ws.Cell(7 + (100000 * iProduct), 1).InsertData(_view.DtGLReport.AsEnumerable().Skip(100000 * (iProduct + 1)).Take(100000));

                //    GC.Collect();
                //    GC.WaitForPendingFinalizers();
                //    GC.Collect();
                //}

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating Excel 75 %";

                var wsRange = ws.Range(7, _dtForExport.Columns.Count - 1, _dtForExport.Rows.Count + 7, _dtForExport.Columns.Count - 1);
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                //ws.Columns(1, _dataForExcel.Columns.Count).AdjustToContents();

                _view.LoadingValue = 85;
                _view.LoadingMessage = "Generating Excel 85 %";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating Excel 100 %";

                Process.Start(_FileName);

                this.NotifyInterface("Successfully saved!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }


        public void LoadCashReceiptsJournal()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading Cash Receipts Journal ...";

                _view.DtRptManagerReport = new DataTable();
                _view.DtRptManagerReport = _serviceUnit.GLService.getCashReceiptsJournal(_view.StartDate, _view.EndDate);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading Cash Receipts Journal ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadGeneralLedger()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading General Ledger ...";

                _view.DtRptManagerReport = new DataTable();
                _view.DtRptManagerReport = _serviceUnit.GLService.getGeneralLedger(_view.StartDate, _view.EndDate);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading General Ledger ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadGeneralJournal()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading General Journal ...";

                _view.DtRptManagerReport = new DataTable();
                _view.DtRptManagerReport = _serviceUnit.GLService.getGeneralJournal(_view.StartDate, _view.EndDate);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading General Journal ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadTrialBalance()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading Trial Balance ...";

                _view.DtRptManagerReport = new DataTable();
                _view.DtRptManagerReport = _serviceUnit.GLService.getDTTrialBalance(_view.StartDate, _view.EndDate);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading Trial Balance ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadCommercial()
        {
            try
            {
                //_view.LoadingValue = 0;
                //_view.LoadingMessage = "Loading Trial Balance ...";

                _view.ListCommercialLoans = new List<qryCommercialLoans>();
                _view.ListCommercialLoans = _serviceUnit.GLService.getCommercialLoans(_view.StartDate, _view.EndDate);

                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Loading Trial Balance ...";

                //this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }


        public void CreateCRJCrystal()
        {
            try
            {
                //_view.LoadingValue = 0;
                //_view.LoadingMessage = "Generating Cash Receipts Journal ...";

                SPASv1.Presentation.Interfaces.Report _Report = new SPASv1.Presentation.Interfaces.Report();

                switch (_view.RptFileExtension)
                {
                    case ".pdf": _Report = _serviceUnit.GLService.GenerateCRJ(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName.ToUpper(), _view.SelectedCompany.Address, _view.SelectedCompany.TIN, "", _view.SelectedCompany.CertificateNo); break;

                    case ".xlsx":
                    case ".csv": _Report = _serviceUnit.GLService.GenerateCRJXLSX(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName.ToUpper(), _view.SelectedCompany.Address, _view.SelectedCompany.TIN, "", _view.SelectedCompany.CertificateNo); break;
                }

                //_view.LoadingValue = 50;
                //_view.LoadingMessage = "Generating Cash Receipts Journal 50 %";

                _view.ReportName = _Report.ReportName;
                _view.WindowName = _Report.WindowName;
                _view.SelectionFormula = _Report.SelectionFormula;
                _view.ParameterFields = _Report.ParameterFields;

                //_view.LoadingValue = 80;
                //_view.LoadingMessage = "Generating Cash Receipts Journal 80 %";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CreateGeneralJournalCrystal()
        {
            try
            {
                //_view.LoadingValue = 0;
                //_view.LoadingMessage = "Generating General Journal ...";

                SPASv1.Presentation.Interfaces.Report _Report = new SPASv1.Presentation.Interfaces.Report();

                switch (_view.RptFileExtension)
                {
                    case ".pdf": _Report = _serviceUnit.GLService.GenerateGeneralJournal(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName.ToUpper(), _view.SelectedCompany.Address, _view.SelectedCompany.TIN, "", _view.SelectedCompany.CertificateNo); break;

                    case ".xlsx":
                    case ".csv": _Report = _serviceUnit.GLService.GenerateGeneralJournalXLSX(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName.ToUpper(), _view.SelectedCompany.Address, _view.SelectedCompany.TIN, "", _view.SelectedCompany.CertificateNo); break;
                }

                //_view.LoadingValue = 50;
                //_view.LoadingMessage = "Generating General Journal 50 %";

                _view.ReportName = _Report.ReportName;
                _view.WindowName = _Report.WindowName;
                _view.SelectionFormula = _Report.SelectionFormula;
                _view.ParameterFields = _Report.ParameterFields;

                //_view.LoadingValue = 80;
                //_view.LoadingMessage = "Generating General Journal 80 %";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CreateGeneralLedgerCrystal()
        {
            try
            {
                //_view.LoadingValue = 0;
                //_view.LoadingMessage = "Generating General Ledger ...";

                SPASv1.Presentation.Interfaces.Report _Report = new SPASv1.Presentation.Interfaces.Report();

                switch (_view.RptFileExtension)
                {
                    case ".pdf": _Report = _serviceUnit.GLService.GenerateGeneralLedger(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName.ToUpper(), _view.SelectedCompany.Address, _view.SelectedCompany.TIN, "", _view.SelectedCompany.CertificateNo); break;

                    case ".xlsx":
                    case ".csv": _Report = _serviceUnit.GLService.GenerateGeneralLedgerXLSX(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName.ToUpper(), _view.SelectedCompany.Address, _view.SelectedCompany.TIN, "", _view.SelectedCompany.CertificateNo); break;
                }

                //_view.LoadingValue = 50;
                //_view.LoadingMessage = "Generating General Ledger 50 %";

                _view.ReportName = _Report.ReportName;
                _view.WindowName = _Report.WindowName;
                _view.SelectionFormula = _Report.SelectionFormula;
                _view.ParameterFields = _Report.ParameterFields;

                //_view.LoadingValue = 80;
                //_view.LoadingMessage = "Generating General Ledger 80 %";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void TrialBalanceCrystal()
        {
            try
            {
                //_view.LoadingValue = 0;
                //_view.LoadingMessage = "Generating Trial Balance Report ...";

                SPASv1.Presentation.Interfaces.Report _Report = new SPASv1.Presentation.Interfaces.Report();
                _Report = _serviceUnit.GLService.GenerateTrialBalance(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName);

                switch (_view.RptFileExtension)
                {
                    case ".pdf": _Report = _serviceUnit.GLService.GenerateTrialBalance(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName); break;

                    case ".xlsx":
                    case ".csv": _Report = _serviceUnit.GLService.GenerateTrialBalanceXLSX(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName); break;
                }

                _view.ReportName = _Report.ReportName;
                _view.WindowName = _Report.WindowName;
                _view.SelectionFormula = _Report.SelectionFormula;
                _view.ParameterFields = _Report.ParameterFields;

                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Generating Trial Balance Report ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void ConvertToXLSX(String ReportType, int TotalPage)
        {
            try
            {
                var missing = System.Reflection.Missing.Value;

                _xlApp = new Excel.Application();
                _xlWorkBook = _xlApp.Workbooks.Open(_view.ExcelFileName, false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                _xlWorkSheet = (Excel.Worksheet)_xlApp.ActiveWorkbook.ActiveSheet;
                _xlWorkSheet.Columns[1].ColumnWidth = 12.28;
                _xlWorkSheet.Columns[2].ColumnWidth = 12.28;
                _xlWorkSheet.Columns[3].ColumnWidth = 24.56;
                _xlWorkSheet.Columns[4].ColumnWidth = 12.28;
                _xlWorkSheet.Columns[5].ColumnWidth = 24.56;
                _xlWorkSheet.Columns[6].ColumnWidth = 12.28;
                _xlWorkSheet.Columns[7].ColumnWidth = 12.28;

                Excel.Range last = _xlWorkSheet.Cells.SpecialCells(Excel.XlCellType.xlCellTypeLastCell, Type.Missing);

                _xlWorkSheet.get_Range("A1", last).Cells.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                _xlWorkSheet.get_Range("A1", last).Cells.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;
                _xlWorkSheet.get_Range("A1", last).Cells.WrapText = true;
                _xlWorkSheet.get_Range("A1", last).Rows.AutoFit();

                //_xlWorkSheet.get_Range("A1", "G" + _view.DtRptManagerReport.Rows.Count).Cells.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                //_xlWorkSheet.get_Range("A1", "G" + _view.DtRptManagerReport.Rows.Count).Cells.VerticalAlignment = Excel.XlVAlign.xlVAlignTop;
                //_xlWorkSheet.get_Range("A1", "G" + _view.DtRptManagerReport.Rows.Count).Cells.WrapText = true;
                //_xlWorkSheet.get_Range("A1", "G" + _view.DtRptManagerReport.Rows.Count).Rows.AutoFit();

                _xlRange = _xlWorkSheet.get_Range("F1", last);
                //_xlRange = _xlWorkSheet.get_Range("F1", "G" + _view.DtRptManagerReport.Rows.Count);
                _xlRange.Style.NumberFormat = "#,###,###.00";
                _xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;

                for (int _row = 1; _row <= 6; _row++)
                {
                    _xlRange = (Excel.Range)_xlWorkSheet.Rows[_row];
                    _xlRange.Insert();
                }

                switch (ReportType.ToUpper())
                {
                    case "CRJ": _xlWorkSheet.Cells[1, 1].Value = "Cash Receipts Journal"; break;

                    case "GJ": _xlWorkSheet.Cells[1, 1].Value = "General Journal"; break;

                    case "GL": _xlWorkSheet.Cells[1, 1].Value = "General Ledger"; break;

                    case "PJ": _xlWorkSheet.Cells[1, 1].Value = "Purchase Journal"; break;
                }

                _xlWorkSheet.Cells[2, 1].Value = "COMPANY NAME : " + _view.SelectedCompany.CompanyName.ToUpper();
                _xlWorkSheet.Cells[3, 1].Value = "COMPANY ADDRESS : " + _view.SelectedCompany.Address;
                _xlWorkSheet.Cells[4, 1].Value = "TIN : " + _view.SelectedCompany.TIN;
                _xlWorkSheet.Cells[5, 1].Value = "PERIOD : " + _view.StartDate.ToString("MM/dd/yyyy") + " to " + _view.EndDate.ToString("MM/dd/yyyy");

                _xlWorkSheet.Cells[2, 5].Value = "RUN DATE : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt");
                _xlWorkSheet.Cells[3, 5].Value = "PAGE : 1 of " + TotalPage.ToString("N0");
                _xlWorkSheet.Cells[4, 5].Value = "APPLICATION SOFTWARE";
                _xlWorkSheet.Cells[5, 5].Value = "ACKNOWLEDGEMENT CERT NO. : " + _view.SelectedCompany.CertificateNo;

                _xlWorkBook.Application.DisplayAlerts = false;
                _xlWorkBook.CheckCompatibility = false;
                _xlWorkBook.Save();
                _xlApp.Quit();

                Process.Start(_view.ExcelFileName);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                Marshal.ReleaseComObject(_xlWorkSheet);
                Marshal.ReleaseComObject(_xlWorkBook);
                Marshal.ReleaseComObject(_xlApp);
            }
        }


        public void GenerateCashReceiptsJournal()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Generating Cash Receipts Journal ...";

                String _FileName = _view.GLReportPath + "GL_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("Cash Receipts Journal");

                ws.Cell("A1").Value = "Cash Receipts Journal";
                ws.Cell("A2").Value = "COMPANY NAME : " + _view.SelectedCompany.CompanyName.ToUpper();
                ws.Cell("A3").Value = "COMPANY ADDRESS : " + _view.SelectedCompany.Address;
                ws.Cell("A4").Value = "TIN : " + _view.SelectedCompany.TIN;
                ws.Cell("A5").Value = "PERIOD : " + _view.StartDate.ToString("MM/dd/yyyy") + " to " + _view.EndDate.ToString("MM/dd/yyyy");

                ws.Cell("E2").Value = "RUN DATE : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt");
                ws.Cell("E3").Value = "PAGE : ";
                ws.Cell("E4").Value = "APPLICATION SOFTWARE";
                ws.Cell("E5").Value = "ACKNOWLEDGEMENT CERT NO. : " + _view.SelectedCompany.CertificateNo;

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating Cash Receipts Journal 30 %";

                DataTable _dtGeneralLedger = new DataTable();
                _dtGeneralLedger = _serviceUnit.GLService.getCashReceiptsJournal(_view.StartDate, _view.EndDate);

                ws.Cell(7, 1).InsertTable(_dtGeneralLedger);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating Cash Receipts Journal 75 %";

                var wsRange = ws.Range(7, _dtGeneralLedger.Columns.Count - 1, _dtGeneralLedger.Rows.Count + 7, _dtGeneralLedger.Columns.Count - 1);
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                wsRange = ws.Range(7, _dtGeneralLedger.Columns.Count, _dtGeneralLedger.Rows.Count + 7, _dtGeneralLedger.Columns.Count);
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating Cash Receipts Journal 100 %";

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        public void GenerateGeneralLedger()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Generating General Ledger ...";

                String _FileName = _view.GLReportPath + "GL_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("General Ledger");

                ws.Cell("A1").Value = "General Ledger";
                ws.Cell("A2").Value = "COMPANY NAME : " + _view.SelectedCompany.CompanyName.ToUpper();
                ws.Cell("A3").Value = "COMPANY ADDRESS : " + _view.SelectedCompany.Address;
                ws.Cell("A4").Value = "TIN : " + _view.SelectedCompany.TIN;
                ws.Cell("A5").Value = "PERIOD : " + _view.StartDate.ToString("MM/dd/yyyy") + " to " + _view.EndDate.ToString("MM/dd/yyyy");

                ws.Cell("E2").Value = "RUN DATE : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt");
                ws.Cell("E3").Value = "PAGE : ";
                ws.Cell("E4").Value = "APPLICATION SOFTWARE";
                ws.Cell("E5").Value = "ACKNOWLEDGEMENT CERT NO. : " + _view.SelectedCompany.CertificateNo;

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating General Ledger 30 %";

                DataTable _dtGeneralLedger = new DataTable();
                _dtGeneralLedger = _serviceUnit.GLService.getGeneralLedger(_view.StartDate, _view.EndDate);

                ws.Cell(7, 1).InsertTable(_dtGeneralLedger);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating General Ledger 75 %";

                var wsRange = ws.Range(7, _dtGeneralLedger.Columns.Count - 1, _dtGeneralLedger.Rows.Count + 7, _dtGeneralLedger.Columns.Count - 1);
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                wsRange = ws.Range(7, _dtGeneralLedger.Columns.Count, _dtGeneralLedger.Rows.Count + 7, _dtGeneralLedger.Columns.Count);
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating General Ledger 100 %";

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        public void GenerateGeneralJournal()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Generating General Journal ...";

                String _FileName = _view.GLReportPath + "GJ_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("General Journal");

                ws.Cell("A1").Value = "General Journal";
                ws.Cell("A2").Value = "COMPANY NAME : " + _view.SelectedCompany.CompanyName.ToUpper();
                ws.Cell("A3").Value = "COMPANY ADDRESS : " + _view.SelectedCompany.Address;
                ws.Cell("A4").Value = "TIN : " + _view.SelectedCompany.TIN;
                ws.Cell("A5").Value = "PERIOD : " + _view.StartDate.ToString("MM/dd/yyyy") + " to " + _view.EndDate.ToString("MM/dd/yyyy");

                ws.Cell("E2").Value = "RUN DATE : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt");
                ws.Cell("E3").Value = "PAGE : ";
                ws.Cell("E4").Value = "APPLICATION SOFTWARE";
                ws.Cell("E5").Value = "ACKNOWLEDGEMENT CERT NO. : " + _view.SelectedCompany.CertificateNo;

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating General Journal 30 %";

                DataTable _dtGeneralLedger = new DataTable();
                _dtGeneralLedger = _serviceUnit.GLService.getGeneralJournal(_view.StartDate, _view.EndDate);

                ws.Cell(7, 1).InsertTable(_dtGeneralLedger);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating General Journal 75 %";

                var wsRange = ws.Range(7, _dtGeneralLedger.Columns.Count - 1, _dtGeneralLedger.Rows.Count + 7, _dtGeneralLedger.Columns.Count - 1);
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                wsRange = ws.Range(7, _dtGeneralLedger.Columns.Count, _dtGeneralLedger.Rows.Count + 7, _dtGeneralLedger.Columns.Count);
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating General Journal 100 %";

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        public void GenerateTrialBalance()
        {
            try
            {
                //_view.LoadingValue = 0;
                //_view.LoadingMessage = "Generating Trial Balance ...";

                IList<qryTrialBalance> _TrialBalance = new List<qryTrialBalance>();
                _TrialBalance = _serviceUnit.GLService.getTrialBalance(_view.StartDate, _view.EndDate);

                string _filename = _view.ExcelFileName;
                //string _filename = Path.Combine(_view.TrialBalancePath, "TB_" + DateTime.Now.ToString("MMddyy_HHmmss") + _view.RptFileExtension);
                //string _filename = Path.Combine(_view.TrialBalancePath, "TB_" + DateTime.Now.ToString("MMddyy_HHmmss") + ".xls");
                //File.Copy(_view.TrialBalanceTemplate, _filename, true);

                object misValue = System.Reflection.Missing.Value;

                _xlApp = new Microsoft.Office.Interop.Excel.Application();
                _xlWorkBook = _xlApp.Workbooks.Open(_view.TrialBalanceTemplate, false, true, misValue, misValue, misValue, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                _xlWorkSheet = (Excel.Worksheet)_xlApp.ActiveWorkbook.Sheets["trialbalance"];
                _xlApp.DisplayAlerts = false;

                _xlWorkSheet.Cells[2, 4] = "Run Date : " + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt");
                _xlWorkSheet.Cells[3, 2] = String.Join(" ", _view.SelectedCompany.CompanyName.ToLower().Split(' ').Select(a => a.Substring(0, 1).ToUpper() + a.Substring(1)).ToList());
                _xlWorkSheet.Cells[5, 2] = "For the period " + _view.StartDate.ToString("MM/dd/yyyy") + " to " + _view.EndDate.ToString("MM/dd/yyyy");

                for (int _row = 0; _row < _TrialBalance.Count; _row++)
                {
                    _xlRange = (Excel.Range)_xlWorkSheet.Rows[(8 + _row)];
                    _xlRange.Insert();

                    _xlWorkSheet.Cells[8 + _row, 2] = _TrialBalance[_row].AccountCode;
                    _xlWorkSheet.Cells[8 + _row, 3] = _TrialBalance[_row].AccountName;
                    _xlWorkSheet.Cells[8 + _row, 4] = _TrialBalance[_row].Type;
                    _xlWorkSheet.Cells[8 + _row, 5] = _TrialBalance[_row].Debit;
                    _xlWorkSheet.Cells[8 + _row, 6] = _TrialBalance[_row].Credit;
                    _xlWorkSheet.get_Range("B" + (8 + _row), "F" + (8 + _row)).Font.Bold = false;

                    //_view.LoadingValue = ((_row * 100) / _TrialBalance.Count);
                    //_view.LoadingMessage = "Generating Trial Balance " + _view.LoadingValue.ToString() + " %";
                }

                _xlWorkSheet.Cells[9 + _TrialBalance.Count, 5] = "=SUM(E8:E" + (8 + _TrialBalance.Count) + ")";
                _xlWorkSheet.Cells[9 + _TrialBalance.Count, 6] = "=SUM(F8:F" + (8 + _TrialBalance.Count) + ")";

                switch (_view.RptFileExtension)
                {
                    case ".pdf": _xlWorkSheet.get_Range("A1").EntireRow.Delete();
                        _xlWorkSheet.get_Range("A1").EntireColumn.Delete();

                        foreach (Excel.Worksheet _Sheet in _xlWorkBook.Worksheets)
                        {
                            _Sheet.PageSetup.PaperSize = Excel.XlPaperSize.xlPaperA4;
                            _Sheet.PageSetup.Zoom = false;
                            _Sheet.PageSetup.Orientation = Excel.XlPageOrientation.xlPortrait;
                            //_Sheet.PageSetup.FitToPagesTall = false;
                            _Sheet.PageSetup.FitToPagesWide = 1;
                            _Sheet.PageSetup.LeftMargin = 2;
                            _Sheet.PageSetup.TopMargin = 2;
                            _Sheet.PageSetup.RightMargin = 2;
                            _Sheet.PageSetup.BottomMargin = 2;
                            //_Sheet.PageSetup.LeftMargin = 1.8;
                            //_Sheet.PageSetup.TopMargin = 1.8;
                            //_Sheet.PageSetup.RightMargin = 1.8;
                            //_Sheet.PageSetup.BottomMargin = 1.8;
                            //_Sheet.PageSetup.HeaderMargin = 1;
                            //_Sheet.PageSetup.FooterMargin = 1;
                            _Sheet.PageSetup.CenterHorizontally = true;
                        }

                        _xlWorkBook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, _filename);
                        _xlWorkBook.Close(false, misValue, misValue);
                        _xlApp.Quit();
                        break;

                    case ".xlsx":
                    case ".csv": _xlWorkBook.Application.DisplayAlerts = false;
                        _xlWorkBook.CheckCompatibility = false;

                        if (_view.RptFileExtension == ".csv")
                        {
                            _xlWorkBook.SaveAs(_filename, Excel.XlFileFormat.xlCSV, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                        }
                        else
                        {
                            _xlWorkBook.SaveAs(_filename, Excel.XlFileFormat.xlWorkbookDefault, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                        }

                        _xlWorkBook.Close(true, misValue, misValue);
                        _xlApp.Quit();
                        break;
                }

                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Generating Trial Balance " + _view.LoadingValue.ToString() + " %";

                Process.Start(_filename);
            }
            catch (Exception ex)
            {
                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                Marshal.ReleaseComObject(_xlWorkSheet);
                Marshal.ReleaseComObject(_xlWorkBook);
                Marshal.ReleaseComObject(_xlApp);
            }
        }

        //public void PrintGLReport()
        //{
        //    try
        //    {
        //        _view.LoadingValue = 0;
        //        _view.LoadingMessage = "Generating Excel ...";

        //        DataTable _dataForExcel = new DataTable();
        //        _dataForExcel = _view.DtGLReport;
        //        List<String> _toRemove = new List<string>();
        //        _toRemove = _view.DtGLReport.Columns.Cast<DataColumn>().Select(a => a.ColumnName).Except(_view.VisibleCol).ToList();

        //        foreach (String columns in _toRemove)
        //        {
        //            _dataForExcel.Columns.Remove(columns);
        //        }

        //        object misValue = System.Reflection.Missing.Value;

        //        xlApp = new Microsoft.Office.Interop.Excel.Application();
        //        _xlWorkBook = xlApp.Workbooks.Add(misValue);
        //        _xlWorkSheet = (Excel.Worksheet)_xlWorkBook.Worksheets.get_Item(1);
        //        _xlWorkSheet.Name = "GL Report";
        //        xlApp.DisplayAlerts = false;

        //        _xlWorkSheet.Cells[1, 1] = "GENERAL LEDGER REPORT";
        //        _xlWorkSheet.Cells[2, 1] = "Company : " + _view.RefCompany.ToUpper();
        //        _xlWorkSheet.Cells[3, 1] = "Requested Date: " + DateTime.Now.ToString("MM/dd/yyyy");
        //        _xlWorkSheet.Cells[4, 1] = "Printed By: " + _view.PrinterBy.ToUpper();
        //        _xlWorkSheet.Cells[5, 1] = "Total Count : " + _view.DtGLReport.Rows.Count;

        //        foreach (String _col in _view.VisibleCol)
        //        {
        //            _xlWorkSheet.Cells[7, _view.VisibleCol.IndexOf(_col) + 1] = _col;
        //        }

        //        //foreach (DataRow _row in _dataForExcel.Rows)
        //        //{
        //        //    xlWorkSheet.Cells[8 + (_dataForExcel.Rows.IndexOf(_row) + 1), _view.VisibleCol.IndexOf(_col) + 1] = "";
        //        //}

        //        //for (int _row = 0; _row < _view.DtGLReport.Rows.Count; _row++)
        //        //{
        //        //    foreach (String _col in _view.VisibleCol)
        //        //    {
        //        //        switch (_col.ToUpper())
        //        //        {
        //        //            case "AMOUNT": 
        //        //                xlWorkSheet.Cells[8 + _row, _view.VisibleCol.IndexOf(_col) + 1] = _view.DtGLReport.Rows[_row][_col].ToString();
        //        //                xlWorkSheet.Cells[8 + _row, _view.VisibleCol.IndexOf(_col) + 1].NumberFormat = "#,###,###.00;(#,###,###.00)";
        //        //                break; // Convert.ToDecimal(_view.DtGLReport.Rows[_row][_col].ToString()).ToString("N2"); 

        //        //            case "REMARKS": xlWorkSheet.Cells[8 + _row, _view.VisibleCol.IndexOf(_col) + 1] = _view.DtGLReport.Rows[_row][_col].ToString().TrimEnd(); break;

        //        //            case "JOURNALDATE": xlWorkSheet.Cells[8 + _row, _view.VisibleCol.IndexOf(_col) + 1] = _view.DtGLReport.Rows[_row][_col].ToString(); break;

        //        //            default:
        //        //                xlWorkSheet.Cells[8 + _row, _view.VisibleCol.IndexOf(_col) + 1].NumberFormat = "@";
        //        //                xlWorkSheet.Cells[8 + _row, _view.VisibleCol.IndexOf(_col) + 1] = _view.DtGLReport.Rows[_row][_col].ToString();
        //        //                break;
        //        //        }
        //        //    }

        //        //    _view.LoadingValue = ((_row * 100) / _view.DtGLReport.Rows.Count);
        //        //    _view.LoadingMessage = "Loading GL For Printing " + _view.LoadingValue.ToString() + " %";
        //        //}

        //        _xlWorkSheet.Columns.AutoFit();
        //        xlApp.Visible = true;

        //        _view.LoadingValue = 100;
        //        _view.LoadingMessage = "Loading GL For Printing " + _view.LoadingValue.ToString() + " %";

        //        this.NotifyInterface(String.Empty, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        _view.LoadingValue = 100;
        //        _view.LoadingMessage = "Error";

        //        this.NotifyInterface(ex.Message, false);
        //    }
        //    finally
        //    {
        //        Marshal.ReleaseComObject(_xlWorkSheet);
        //        Marshal.ReleaseComObject(_xlWorkBook);
        //        Marshal.ReleaseComObject(xlApp);
        //    }
        //}

        public void EditExcel_CellFormat(int Row, int Col, bool IsBold, bool HasUnderlineTop, bool HasUnderlineBot, bool IsDecimal, ref Excel.Worksheet XlSheet)
        {
            //try
            //{
            _xlRange = (Excel.Range)XlSheet.Cells[Row, Col];

            if (IsBold)
            {
                _xlRange.Font.Bold = true;
            }

            if (HasUnderlineTop)
            {
                _xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous;
            }

            if (HasUnderlineBot)
            {
                _xlRange.Borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlLineStyle.xlContinuous;
            }

            if (IsDecimal)
            {
                decimal _Value = 0;
                _Value = Convert.ToDecimal(XlSheet.Cells[Row, Col].Value);

                //if (_Value <= 0)
                //{
                //xlRange.Font.Color = Color.Red;
                XlSheet.Cells[Row, Col].NumberFormat = "#,###,###.00;(#,###,###.00)";
                //xlRange.NumberFormat = "#,##0.00";
                //}

            }
            //}
            //catch (Exception)
            //{ 

            //} 
        }

        public void ExportBalanceSheetExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Generating Excel ...";

                //string _filename = Path.Combine(_view.BSIS_Path, "Adv_" + DateTime.Now.ToString("MMddyyhhmmss") + ".xls");
                //string _pdf = _filename.Replace(".xls", ".pdf");
                //File.Copy(_view.AdvancesTemplate, _filename, true);

                DateTime _ServerDate = _serviceUnit.GLService.GetServerDate();
                IList<qryIncomeStatementData> _qryIncomeAfterIncomeTax_List = new List<qryIncomeStatementData>();
                IList<qryTrustFundIncome> _qryBSISRetainedEarnings = new List<qryTrustFundIncome>();

                object misValue = System.Reflection.Missing.Value;

                _xlApp = new Microsoft.Office.Interop.Excel.Application();
                _xlWorkBook = _xlApp.Workbooks.Add(misValue);
                Excel.Worksheet IS_Sheet = (Excel.Worksheet)_xlWorkBook.Worksheets.get_Item(1);
                _xlWorkSheet = _xlWorkBook.Sheets.Add(misValue, misValue, 1, misValue)
                        as Excel.Worksheet;
                IS_Sheet.Name = "IS";
                _xlWorkSheet.Name = "BS";

                _xlApp.DisplayAlerts = false;

                Create_IncomeStatement_FinancialStatement_ExcelReport(_ServerDate, ref IS_Sheet, ref _qryIncomeAfterIncomeTax_List);
                Create_BalanceSheet_FinancialStatement_ExcelReport(_ServerDate, _qryIncomeAfterIncomeTax_List);

                //xlWorkSheet.PageSetup.Zoom = false;
                //xlWorkSheet.PageSetup.FitToPagesWide = 1;
                ////xlWorkSheet.PageSetup.LeftMargin = 1;
                ////xlWorkSheet.PageSetup.TopMargin = 1;
                ////xlWorkSheet.PageSetup.RightMargin = 1;
                ////xlWorkSheet.PageSetup.BottomMargin = 1;
                //xlWorkSheet.PageSetup.CenterHorizontally = true;
                //string _SaveBSISPath = ConfigurationManager.AppSettings.Get("BSIS_Path");
                //xlWorkBook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, _SaveBSISPath);

                _xlApp.Visible = true;

                //PdfSaveOptions pdfSaveOptions = new PdfSaveOptions();
                //xlWorkBook.SaveAs(@"C:\Users\al john\Documents\BSIS\DocumentConversionProgress.pdf", pdfSaveOptions);

                Marshal.FinalReleaseComObject(IS_Sheet);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                Marshal.ReleaseComObject(_xlWorkSheet);
                Marshal.ReleaseComObject(_xlWorkBook);
                Marshal.ReleaseComObject(_xlApp);

            }

            _view.LoadingValue = 100;
            _view.LoadingMessage = "BS IS Printing Completed!";
        }

        private void Create_IncomeStatement_FinancialStatement_ExcelReport(DateTime _ServerDate, ref Excel.Worksheet IS_Sheet,
                                                                            ref IList<qryIncomeStatementData> _qryIncomeAfterIncomeTax_List)
        {
            //DO INCOME STATEMENT x STATEMENT OF INCOME
            _qryIncomeAfterIncomeTax_List = new List<qryIncomeStatementData>();
            //_qryTrustFundIncome_List = new List<qryTrustFundIncome>();

            List<int> _TrxYearlist = new List<int>();
            _TrxYearlist.Add(_view.BS_Selected_TrxYear);
            _TrxYearlist.Add(_view.BS_Selected_TrxYear - 1);
            _TrxYearlist.OrderByDescending(i => i);

            int _IS_CurrentYear_Column = 2;
            int _SI_CurrentYear_Column = 12;
            foreach (int TrxYear in _TrxYearlist)
            {
                qryIncomeStatementData _qryIncomeAfterIncomeTax = new qryIncomeStatementData();
                qryIncomeStatementData _qryqryTrustFundIncome = new qryIncomeStatementData();
                //qryTrustFundIncome _qryqryTrustFundIncome = new qryTrustFundIncome();
                int _CurrentRow = 6;
                int _SI_TrxYearRow = 11;
                decimal _TotalAmountPer_Transaction = 0;
                decimal _IS_TotalIncome = 0;
                decimal _IS_TotalCostAndExpense = 0;
                decimal _IS_IncomeBeforeIncomeTax = 0;

                string _IS_TrxYearColumnCell = string.Empty;
                string _IS_ConcatHDRCell = string.Empty;
                string _IS_TotalIncome_Cell = string.Empty;
                string _IS_TotalCostAndExpense_Cell = string.Empty;
                string _IS_BeforeIncomeTax_Cell = string.Empty;
                string _IS_ProvisionIncomeTax_Cell = string.Empty;

                string _SI_TrxYearColumnCell = string.Empty;
                string _SI_HDRCell = string.Empty;
                string _SI_ConcatHDRCell = string.Empty;
                string _SI_TotalIncome_Cell = string.Empty;
                string _SI_TotalCostAndExpense_Cell = string.Empty;
                string _SI_BeforeIncomeTax_Cell = string.Empty;
                string _SI_ProvisionIncomeTax_Cell = string.Empty;

                _IS_CurrentYear_Column += 2;
                _SI_CurrentYear_Column += 1;
                IS_Sheet.Cells[4, _IS_CurrentYear_Column] = TrxYear;
                EditExcel_CellFormat(4, _IS_CurrentYear_Column, true, false, false, false, ref IS_Sheet);
                IS_Sheet.Cells[8, _SI_CurrentYear_Column] = TrxYear;
                EditExcel_CellFormat(8, _IS_CurrentYear_Column, true, false, false, false, ref IS_Sheet);

                switch (_IS_CurrentYear_Column)
                {
                    case 4:
                        _IS_TrxYearColumnCell = "D";
                        break;

                    case 6:
                        _IS_TrxYearColumnCell = "F";
                        break;
                }

                switch (_SI_CurrentYear_Column)
                {
                    case 13:
                        _SI_TrxYearColumnCell = "M";
                        break;

                    case 14:
                        _SI_TrxYearColumnCell = "N";
                        break;
                }

                IList<TblTrialBalance> _TB_List = new List<TblTrialBalance>();
                IList<RefIncomeStatementHdr> _ISHdr_List = new List<RefIncomeStatementHdr>();
                //_view.LoadingValue = ((_row * 100) / _TrxYearlist.Count);
                _view.LoadingMessage = "Loading IS for printing ";

                DateTime _StartDate = Convert.ToDateTime("01/01/" + TrxYear);
                DateTime _EndDate = Convert.ToDateTime("12/31/" + TrxYear);

                _serviceUnit.GLService.InsertTrialBalance(_StartDate, _EndDate);

                _TB_List = _serviceUnit.GLService.GetTB();
                _ISHdr_List = _serviceUnit.GLService.GetISHdr();

                _view.LoadingMessage = "Getting Detail References ";

                foreach (RefIncomeStatementHdr ISHdr in _ISHdr_List)
                {
                    _view.LoadingMessage = "Getting Header References ";
                    IList<RefIncomeStatementDtl> _ISDtl_List = new List<RefIncomeStatementDtl>();
                    _ISDtl_List = _serviceUnit.GLService.GetISDtlByBSHdr(ISHdr.Idx);
                    decimal _Hdr_TotalAmount = 0;

                    string _HDR_Formula_Start = string.Empty;
                    string _HDR_Formula_End = string.Empty;



                    List<int> _DistinctGroupCode = new List<int>();
                    _DistinctGroupCode = _serviceUnit.GLService.IS_GetDistinctGroupCodeByIdx(ISHdr.Idx);

                    //if (_DistinctGroupCode.Count > 1)
                    //{
                    foreach (int DistinctGroupCode in _DistinctGroupCode)
                    {
                        decimal _Dtl_TotalAmount = 0;
                        string _AccountDesc = string.Empty;
                        foreach (RefIncomeStatementDtl ISDtl in _ISDtl_List)
                        {
                            //Compute amount
                            if (DistinctGroupCode == ISDtl.GroupCode)
                            {
                                foreach (TblTrialBalance TB in _TB_List)
                                {
                                    if (TB.AccountCode == ISDtl.AccountCode)
                                    {
                                        switch (TB.Type)
                                        {
                                            case "ASSET":
                                            case "EXPENSE":
                                            case "DRAWINGS":
                                                if (TB.Debit > 0)
                                                {
                                                    _Dtl_TotalAmount += TB.Debit;
                                                }
                                                else
                                                {
                                                    _Dtl_TotalAmount = _Dtl_TotalAmount - TB.Credit;
                                                }

                                                break;

                                            case "LIABILITY":
                                            case "REVENUE":
                                            case "CAPITAL":
                                                if (TB.Credit > 0)
                                                {
                                                    _Dtl_TotalAmount += TB.Credit;
                                                }
                                                else
                                                {
                                                    _Dtl_TotalAmount = _Dtl_TotalAmount - TB.Debit;
                                                }
                                                break;
                                        }
                                    }
                                    _view.LoadingMessage = "Computing Debit/Credit " + _view.LoadingValue.ToString() + " %";
                                }
                            }
                        }
                        //pagkatapos niya mag loop ng every group code, dito nya na ilalagay ang Amount and description

                        if (_DistinctGroupCode.Count > 1)
                        {
                            _AccountDesc = _serviceUnit.GLService.GetGroupDescByGroupCode(DistinctGroupCode);
                            IS_Sheet.Cells[_CurrentRow, 2] = _AccountDesc;
                            IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = Math.Round(_Dtl_TotalAmount).ToString("N2");
                            EditExcel_CellFormat(_CurrentRow, _IS_CurrentYear_Column, false, false, false, true, ref IS_Sheet);

                            if (string.IsNullOrEmpty(_HDR_Formula_Start))
                            {
                                _HDR_Formula_Start = _IS_TrxYearColumnCell + _CurrentRow;
                            }

                            _HDR_Formula_End = _IS_TrxYearColumnCell + _CurrentRow;

                            switch (DistinctGroupCode)
                            {
                                case 4111:
                                    IS_Sheet.Cells[_CurrentRow - 1, 2] = "INCOME";
                                    break;

                                case 4411:
                                    IS_Sheet.Cells[_CurrentRow - 1, 2] = "Other Income";
                                    break;

                                case 5311:
                                    IS_Sheet.Cells[_CurrentRow - 1, 2] = "General & Administrative Expenses";
                                    break;
                            }
                            _CurrentRow += 1;
                        }
                        _Hdr_TotalAmount += _Dtl_TotalAmount;
                        //_AmountPer_Transaction += _Hdr_TotalAmount;
                    }
                    //xlRange = (Excel.Range)IS_Sheet.Rows[_CurrentRow];
                    //xlRange.Font.Bold = true;
                    IS_Sheet.Cells[_CurrentRow, 2] = ISHdr.FieldName;
                    EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref IS_Sheet);

                    //IS_Sheet.Cells[_CurrentRow, 3] = ISHdr.Idx;
                    //EditExcel_CellFormat(_CurrentRow, 3, true, false, false, false, ref IS_Sheet);

                    //xlRange = (Excel.Range)IS_Sheet.Cells[_CurrentRow, 3];
                    ////xlRange.Style.Color = 24 24 242;
                    //xlRange.Font.Bold = true;

                    //_TotalAmountPer_Transaction += _Hdr_TotalAmount;
                    if (!string.IsNullOrEmpty(_IS_ConcatHDRCell))
                    {
                        _IS_ConcatHDRCell += "+";
                    }
                    _IS_ConcatHDRCell += _IS_TrxYearColumnCell + _CurrentRow;
                    //IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                    if (string.IsNullOrEmpty(_HDR_Formula_Start))
                    {
                        IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                    }
                    else
                    {
                        IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = "=SUM(" + _HDR_Formula_Start + ":" + _HDR_Formula_End + ")";
                    }
                    EditExcel_CellFormat(_CurrentRow, _IS_CurrentYear_Column, true, true, false, true, ref IS_Sheet);
                    //xlRange = (Excel.Range)IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column];
                    //xlRange.Font.Bold = true;
                    //xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous;



                    //Statement of Income
                    IS_Sheet.Cells[_SI_TrxYearRow, 11] = ISHdr.FieldName;
                    IS_Sheet.Cells[_SI_TrxYearRow, _SI_CurrentYear_Column] = "=" + _IS_TrxYearColumnCell + _CurrentRow;
                    EditExcel_CellFormat(_SI_TrxYearRow, _SI_CurrentYear_Column, false, false, false, true, ref IS_Sheet);

                    if (!string.IsNullOrEmpty(_SI_ConcatHDRCell))
                    {
                        _SI_ConcatHDRCell += "+";
                    }
                    _SI_ConcatHDRCell += _SI_TrxYearColumnCell + _SI_TrxYearRow;
                    //IS_Sheet.Cells[_SI_TrxYearRow, 12] = ISHdr.Idx;
                    //IS_Sheet.Cells[_SI_TrxYearRow, _SI_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");

                    _CurrentRow += 2;
                    _SI_TrxYearRow += 1;

                    switch (ISHdr.Idx)
                    {
                        case 1:
                            IS_Sheet.Cells[_SI_TrxYearRow - 2, 11] = "INCOME";
                            EditExcel_CellFormat(_SI_TrxYearRow - 2, 11, true, false, false, false, ref IS_Sheet);
                            break;
                        case 2:
                            //_qryqryTrustFundIncome.TrxYear = TrxYear;
                            //_qryqryTrustFundIncome.Amount = _Hdr_TotalAmount;
                            _qryqryTrustFundIncome.TrxYear = TrxYear;
                            _qryqryTrustFundIncome.Cell_Amount = "IS!" + _IS_TrxYearColumnCell + _CurrentRow;
                            _qryqryTrustFundIncome.HdrName = "TRUST FUND";
                            _qryIncomeAfterIncomeTax_List.Add(_qryqryTrustFundIncome);
                            break;
                        case 3:
                        case 8:
                            _CurrentRow += 1;
                            break;
                        case 4:
                            //Income Statement
                            IS_Sheet.Cells[_CurrentRow, 2] = "Total Income";
                            EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref IS_Sheet);

                            IS_Sheet.Cells[_CurrentRow, 3] = "A";
                            EditExcel_CellFormat(_CurrentRow, 3, true, false, false, false, ref IS_Sheet);

                            //IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = Math.Round(_TotalAmountPer_Transaction).ToString("N2"); 
                            IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = "=" + _IS_ConcatHDRCell;
                            EditExcel_CellFormat(_CurrentRow, _IS_CurrentYear_Column, true, true, true, false, ref IS_Sheet);
                            _IS_TotalIncome_Cell = _IS_TrxYearColumnCell + _CurrentRow;

                            //_IS_TotalIncome += _TotalAmountPer_Transaction; 
                            _CurrentRow += 2;

                            //Statement Income 
                            IS_Sheet.Cells[_SI_TrxYearRow, 11] = "Total Income";
                            EditExcel_CellFormat(_SI_TrxYearRow, 11, true, true, true, false, ref IS_Sheet);

                            IS_Sheet.Cells[_SI_TrxYearRow, _SI_CurrentYear_Column] = "=" + _SI_ConcatHDRCell; // Math.Round(_TotalAmountPer_Transaction).ToString("N2");
                            EditExcel_CellFormat(_SI_TrxYearRow, _SI_CurrentYear_Column, true, true, true, true, ref IS_Sheet);
                            _SI_ConcatHDRCell = string.Empty;
                            _SI_TotalIncome_Cell = _SI_TrxYearColumnCell + _SI_TrxYearRow;

                            _SI_TrxYearRow += 2;
                            IS_Sheet.Cells[_SI_TrxYearRow, 11] = "COSTS AND EXPENSES";
                            EditExcel_CellFormat(_SI_TrxYearRow, 11, true, false, false, false, ref IS_Sheet);

                            _SI_TrxYearRow += 1;

                            //_TotalAmountPer_Transaction = 0;
                            _IS_ConcatHDRCell = string.Empty;
                            break;

                        case 9:
                            //Income Statement
                            IS_Sheet.Cells[_CurrentRow, 2] = "Total Costs and Expenses";
                            EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref IS_Sheet);

                            IS_Sheet.Cells[_CurrentRow, 3] = "B";
                            EditExcel_CellFormat(_CurrentRow, 3, true, false, false, false, ref IS_Sheet);
                            _IS_TotalCostAndExpense_Cell = _IS_TrxYearColumnCell + _CurrentRow;


                            //IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = Math.Round(_TotalAmountPer_Transaction).ToString("N2");
                            IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = "=" + _IS_ConcatHDRCell;
                            EditExcel_CellFormat(_CurrentRow, _IS_CurrentYear_Column, true, true, true, false, ref IS_Sheet);

                            _IS_TotalCostAndExpense += _TotalAmountPer_Transaction;
                            _CurrentRow += 3;

                            //Statement Income 
                            IS_Sheet.Cells[_SI_TrxYearRow, 11] = "Total Costs and Expenses";
                            EditExcel_CellFormat(_SI_TrxYearRow, 11, true, true, true, false, ref IS_Sheet);

                            IS_Sheet.Cells[_SI_TrxYearRow, _SI_CurrentYear_Column] = "=" + _SI_ConcatHDRCell; //Math.Round(_TotalAmountPer_Transaction).ToString("N2");
                            EditExcel_CellFormat(_SI_TrxYearRow, _SI_CurrentYear_Column, true, true, true, true, ref IS_Sheet);
                            _SI_ConcatHDRCell = string.Empty;
                            _SI_TotalCostAndExpense_Cell = _SI_TrxYearColumnCell + _SI_TrxYearRow; ;

                            _SI_TrxYearRow += 2;

                            _IS_ConcatHDRCell = string.Empty;
                            break;

                        case 10:
                            _CurrentRow -= 3;
                            IS_Sheet.Cells[_CurrentRow, 2] = "Income before Income Tax (A-B)";
                            EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref IS_Sheet);

                            _IS_BeforeIncomeTax_Cell = _IS_TrxYearColumnCell + _CurrentRow;
                            _IS_ProvisionIncomeTax_Cell = _IS_TrxYearColumnCell + (_CurrentRow + 1);

                            //IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = Math.Round(_IS_TotalIncome - _IS_TotalCostAndExpense).ToString("N2");
                            IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = "=" + _IS_TotalIncome_Cell + "-" + _IS_TotalCostAndExpense_Cell;
                            EditExcel_CellFormat(_CurrentRow, _IS_CurrentYear_Column, true, true, false, true, ref IS_Sheet);


                            _CurrentRow += 2;
                            _IS_IncomeBeforeIncomeTax = _IS_TotalIncome - _IS_TotalCostAndExpense;

                            IS_Sheet.Cells[_CurrentRow, 2] = "Income After Income Tax";
                            EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref IS_Sheet);

                            //IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = Math.Round(_IS_IncomeBeforeIncomeTax - _Hdr_TotalAmount).ToString("N2");
                            IS_Sheet.Cells[_CurrentRow, _IS_CurrentYear_Column] = "=" + _IS_BeforeIncomeTax_Cell + "-" + _IS_ProvisionIncomeTax_Cell;
                            EditExcel_CellFormat(_CurrentRow, _IS_CurrentYear_Column, true, true, true, true, ref IS_Sheet);

                            _qryIncomeAfterIncomeTax.TrxYear = TrxYear;
                            _qryIncomeAfterIncomeTax.Cell_Amount = "IS!" + _IS_TrxYearColumnCell + _CurrentRow; //Convert.ToDecimal(Math.Round(_IS_IncomeBeforeIncomeTax - _Hdr_TotalAmount).ToString("N2"));
                            _qryIncomeAfterIncomeTax.HdrName = "AFTER INCOME TAX";
                            _qryIncomeAfterIncomeTax_List.Add(_qryIncomeAfterIncomeTax);

                            //Statement Income 
                            _SI_ProvisionIncomeTax_Cell = _SI_TrxYearColumnCell + (_SI_TrxYearRow - 1);
                            _SI_TrxYearRow -= 2;
                            IS_Sheet.Cells[_SI_TrxYearRow, 11] = "INCOME BEFORE INCOME TAX";
                            EditExcel_CellFormat(_SI_TrxYearRow, 11, true, true, false, false, ref IS_Sheet);

                            IS_Sheet.Cells[_SI_TrxYearRow, _SI_CurrentYear_Column] = "=" + _SI_TotalIncome_Cell + "-" + _SI_TotalCostAndExpense_Cell; // Math.Round(_IS_TotalIncome - _IS_TotalCostAndExpense).ToString("N2");
                            EditExcel_CellFormat(_SI_TrxYearRow, _SI_CurrentYear_Column, true, true, false, true, ref IS_Sheet);
                            _SI_BeforeIncomeTax_Cell = _SI_TrxYearColumnCell + _SI_TrxYearRow;

                            _SI_TrxYearRow += 2;
                            IS_Sheet.Cells[_SI_TrxYearRow, 11] = "NET INCOME";
                            EditExcel_CellFormat(_SI_TrxYearRow, 11, true, true, false, false, ref IS_Sheet);

                            IS_Sheet.Cells[_SI_TrxYearRow, _SI_CurrentYear_Column] = "=" + _SI_BeforeIncomeTax_Cell + "-" + _SI_ProvisionIncomeTax_Cell;   //Math.Round((_IS_TotalIncome - _IS_TotalCostAndExpense) - _Hdr_TotalAmount).ToString("N2");
                            EditExcel_CellFormat(_SI_TrxYearRow, _SI_CurrentYear_Column, true, true, false, true, ref IS_Sheet);

                            break;
                    }
                }

                //_qryTrustFundIncome_List.Add(_qryqryTrustFundIncome);
            }


            IS_Sheet.Cells[1, 2] = _view.RefCompany;
            IS_Sheet.Cells[2, 2] = "INCOME STATEMENT";
            IS_Sheet.Cells[3, 2] = "'" + _ServerDate.ToString("MMMM dd") + ", " + _ServerDate.ToString("yyyy");
            IS_Sheet.Cells[4, 3] = "Notes";
            EditExcel_CellFormat(4, 3, true, false, false, false, ref IS_Sheet);

            IS_Sheet.Cells[1, 11] = _view.RefCompany;
            IS_Sheet.Cells[2, 11] = "STATEMENTS OF INCOME";
            //xlWorkSheet.Cells[3, 11] = "'" + _ServerDate.ToString("MMMM dd") + ", " + _ServerDate.ToString("yyyy");
            IS_Sheet.Cells[3, 11] = "FOR THE THREE MONTHS ENDED MARCH 31, 2021 and YEAR ENDED DECEMBER 31, 2020";
            IS_Sheet.get_Range("K7:N7", "K7:N7").Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous;
            IS_Sheet.get_Range("K9:N9", "K9:N9").Borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlLineStyle.xlContinuous;
            IS_Sheet.Cells[8, 11] = "(In Philippine Pesos)";
            IS_Sheet.Cells[8, 11].Font.Italic = true;
            IS_Sheet.Cells[8, 12] = "Notes";
            IS_Sheet.Columns.AutoFit();
            EditExcel_CellFormat(8, 12, true, false, false, false, ref IS_Sheet);


            _view.LoadingMessage = "Income Statement Printing Completed.";
            IS_Sheet.Columns.AutoFit();

            IS_Sheet.UsedRange.Font.Name = "Trebuchet MS";
            IS_Sheet.UsedRange.Font.Size = 9;
            IS_Sheet.get_Range("B1:B4", "K1:K4").Font.Bold = true;
            IS_Sheet.get_Range("B1:B4", "K1:K4").Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            IS_Sheet.get_Range("C:C", "C:C").Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            IS_Sheet.get_Range("L:L", "L:L").Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            IS_Sheet.get_Range("H:H", "H:H").ColumnWidth = 3;
            IS_Sheet.get_Range("H:H", "H:H").Interior.Color = Color.FromArgb(188, 188, 188);

        }

        public void Create_BalanceSheet_FinancialStatement_ExcelReport(DateTime _ServerDate, IList<qryIncomeStatementData> _qryIncomeAfterIncomeTax_List)
        //IList<qryTrustFundIncome> _qryTrustFundIncome_List)
        {
            //DO BALANCE SHEET x STATEMENT OF FINANCIAL POSITION 

            List<int> _TrxYearlist = new List<int>();
            _TrxYearlist.Add(_view.BS_Selected_TrxYear);
            _TrxYearlist.Add(_view.BS_Selected_TrxYear - 1);
            _TrxYearlist.OrderByDescending(i => i);

            int _BS_CurrentYear_Column = 2;
            int _FP_CurrentYear_Column = 12;
            foreach (int TrxYear in _TrxYearlist)
            {
                int _CurrentRow = 6;
                int _FP_TrxYearRow = 12;
                decimal _AmountPer_Transaction = 0;
                decimal _FP_TotalAsset = 0;
                decimal _FP_TotalLiabilities = 0;
                decimal _FP_TotalEquity = 0;
                string _Revaluation_FinancialAsset_TF = string.Empty; ;
                string _Revaluation_FinancialAsset = string.Empty; ;
                string _IncomeAfterIncomeTax_Cell = string.Empty;
                string _TrustFund_Cell = string.Empty;
                //decimal _TrustFundIncome = 0;

                string _FP_TotalAsset_Cell = string.Empty;
                string _FP_TotalLiabilities_Cell = string.Empty;
                string _FP_TotalEquity_Cell = string.Empty;

                string _BS_TrxYear_CellColumn = string.Empty;
                string _BS_ConcatHDRCell = string.Empty;
                string _BS_TotalAsset = string.Empty;
                string _BS_TotalLiabilities = string.Empty;
                string _BS_TotalEquity = string.Empty;

                string _FP_TrxYear_CellColumn = string.Empty;
                string _FP_ConcatHDRCell = string.Empty;

                foreach (qryIncomeStatementData item in _qryIncomeAfterIncomeTax_List)
                {
                    if (item.TrxYear == TrxYear)
                    {
                        switch (item.HdrName)
                        {
                            case "TRUST FUND":
                                _TrustFund_Cell = item.Cell_Amount;
                                break;

                            case "AFTER INCOME TAX":
                                _IncomeAfterIncomeTax_Cell = item.Cell_Amount;
                                break;
                        }
                    }
                }

                //foreach (qryTrustFundIncome item in _qryTrustFundIncome_List)
                //{
                //    if (item.TrxYear == TrxYear)
                //    {
                //        _TrustFundIncome = item.Amount;
                //        break;
                //    }
                //}

                _BS_CurrentYear_Column += 2;
                _FP_CurrentYear_Column += 1;
                _xlWorkSheet.Cells[4, _BS_CurrentYear_Column] = TrxYear;
                _xlWorkSheet.Cells[8, _FP_CurrentYear_Column] = TrxYear;
                _xlRange = (Excel.Range)_xlWorkSheet.Cells[8, _FP_CurrentYear_Column];
                _xlRange.Font.Bold = true;

                switch (_BS_CurrentYear_Column)
                {
                    case 4:
                        _BS_TrxYear_CellColumn = "D";
                        break;

                    case 6:
                        _BS_TrxYear_CellColumn = "F";
                        break;
                }

                switch (_FP_CurrentYear_Column)
                {
                    case 13:
                        //M
                        _FP_TrxYear_CellColumn = "M";
                        break;

                    case 14:
                        //N
                        _FP_TrxYear_CellColumn = "N";
                        break;
                }

                IList<TblTrialBalance> _TB_List = new List<TblTrialBalance>();
                IList<RefBalanceSheetHdr> _BSHdr_List = new List<RefBalanceSheetHdr>();
                //_view.LoadingValue = ((_row * 100) / _TrxYearlist.Count);
                _view.LoadingMessage = "Loading BS for printing " + _view.LoadingValue.ToString() + " %";

                DateTime _StartDate = Convert.ToDateTime("01/01/" + TrxYear);
                DateTime _EndDate = Convert.ToDateTime("12/31/" + TrxYear);

                _serviceUnit.GLService.InsertTrialBalance(_StartDate, _EndDate);

                _TB_List = _serviceUnit.GLService.GetTB();
                _BSHdr_List = _serviceUnit.GLService.GetBSHdr();

                _view.LoadingMessage = "Getting Detail References " + _view.LoadingValue.ToString() + " %";

                foreach (RefBalanceSheetHdr BSHdr in _BSHdr_List)
                {
                    _view.LoadingMessage = "Getting Header References " + _view.LoadingValue.ToString() + " %";
                    IList<RefBalanceSheetDtl> _BSDtl_List = new List<RefBalanceSheetDtl>();
                    _BSDtl_List = _serviceUnit.GLService.GetBSDtlByBSHdr(BSHdr.Idx);
                    decimal _Hdr_TotalAmount = 0;
                    decimal _FP_DeductionTotalAmount = 0;

                    string _BS_ConcatDtlCell = string.Empty;

                    List<int> _DistinctGroupCode = new List<int>();
                    List<string> _FP_HiddenDeduction = new List<string>();
                    _DistinctGroupCode = _serviceUnit.GLService.BS_GetDistinctGroupCodeByIdx(BSHdr.Idx);
                    _FP_HiddenDeduction = _serviceUnit.GLService.GetFPHiddentDeductionByIdx(BSHdr.Idx);

                    //Do Extra Computation 
                    foreach (string item in _FP_HiddenDeduction)
                    {
                        foreach (TblTrialBalance TB in _TB_List)
                        {
                            if (TB.AccountCode == item)
                            {
                                switch (TB.Type)
                                {
                                    case "ASSET":
                                    case "EXPENSE":
                                    case "DRAWINGS":
                                        _FP_DeductionTotalAmount += TB.Debit - TB.Credit;

                                        break;

                                    case "LIABILITY":
                                    case "REVENUE":
                                    case "CAPITAL":
                                        _FP_DeductionTotalAmount += TB.Credit - TB.Debit;
                                        break;
                                }
                            }
                        }
                    }

                    //if (_DistinctGroupCode.Count > 1)
                    //{
                    foreach (int DistinctGroupCode in _DistinctGroupCode)
                    {
                        decimal _Dtl_TotalAmount = 0;
                        string _AccountDesc = string.Empty;
                        foreach (RefBalanceSheetDtl BSDtl in _BSDtl_List)
                        {
                            if (DistinctGroupCode == BSDtl.GroupCode)
                            {
                                foreach (TblTrialBalance TB in _TB_List)
                                {
                                    if (TB.AccountCode == BSDtl.AccountCode)
                                    {
                                        switch (TB.Type)
                                        {
                                            case "ASSET":
                                            case "EXPENSE":
                                            case "DRAWINGS":
                                                if (TB.Debit > 0)
                                                {
                                                    _Dtl_TotalAmount += TB.Debit;
                                                }
                                                else
                                                {
                                                    _Dtl_TotalAmount = _Dtl_TotalAmount - TB.Credit;
                                                }

                                                break;

                                            case "LIABILITY":
                                            case "REVENUE":
                                            case "CAPITAL":
                                                if (TB.Credit > 0)
                                                {
                                                    _Dtl_TotalAmount += TB.Credit;
                                                }
                                                else
                                                {
                                                    _Dtl_TotalAmount = _Dtl_TotalAmount - TB.Debit;
                                                }
                                                break;
                                        }
                                    }
                                    _view.LoadingMessage = "Computing Debit/Credit " + _view.LoadingValue.ToString() + " %";
                                }
                            }
                        }
                        //pagkatapos niya mag loop ng every group code, dito nya na ilalagay ang Amount and description

                        if (_DistinctGroupCode.Count > 1)
                        {
                            _AccountDesc = _serviceUnit.GLService.GetGroupDescByGroupCode(DistinctGroupCode);
                            //xlRange = (Excel.Range)xlWorkSheet.Rows[_CurrentRow];
                            //xlRange.Font.Bold = false;
                            _xlWorkSheet.Cells[_CurrentRow, 2] = _AccountDesc;
                            _xlWorkSheet.Cells[_CurrentRow, _BS_CurrentYear_Column] = Math.Round(_Dtl_TotalAmount).ToString("N2");
                            EditExcel_CellFormat(_CurrentRow, _BS_CurrentYear_Column, false, false, false, true, ref _xlWorkSheet);

                            if (!string.IsNullOrEmpty(_BS_ConcatDtlCell))
                            {
                                _BS_ConcatDtlCell += "+";
                            }
                            _BS_ConcatDtlCell += _BS_TrxYear_CellColumn + _CurrentRow;

                            _CurrentRow += 1;
                        }
                        _Hdr_TotalAmount += _Dtl_TotalAmount;
                        //_AmountPer_Transaction += _Hdr_TotalAmount;
                    }

                    _xlWorkSheet.Cells[_CurrentRow, 2] = BSHdr.FieldName;
                    EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref _xlWorkSheet);

                    if (string.IsNullOrEmpty(_BS_ConcatDtlCell))
                    {
                        _xlWorkSheet.Cells[_CurrentRow, _BS_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount, 0).ToString("N2");
                    }
                    else
                    {
                        _xlWorkSheet.Cells[_CurrentRow, _BS_CurrentYear_Column] = "=" + _BS_ConcatDtlCell;//Math.Round(_Hdr_TotalAmount,0).ToString("N2");
                    }
                    EditExcel_CellFormat(_CurrentRow, _BS_CurrentYear_Column, true, true, false, true, ref _xlWorkSheet);

                    if (!string.IsNullOrEmpty(_BS_ConcatHDRCell))
                    {
                        _BS_ConcatHDRCell += "+";
                    }
                    _BS_ConcatHDRCell += _BS_TrxYear_CellColumn + _CurrentRow;
                    //_AmountPer_Transaction += _Hdr_TotalAmount;


                    _CurrentRow += 2;

                    //Do statement financial position

                    //xlWorkSheet.Cells[_FP_TrxYearRow, 12] = BSHdr.Idx;
                    //EditExcel_CellFormat(_FP_TrxYearRow, 12, true, false, false, false, ref xlWorkSheet);

                    //if (!string.IsNullOrEmpty(_FP_ConcatHDRCell))
                    //{
                    //    _FP_ConcatHDRCell += "+";
                    //}
                    //_FP_ConcatHDRCell += _FP_TrxYear_CellColumn + _FP_TrxYearRow;

                    switch (BSHdr.Idx)
                    {
                        case 1:
                            _xlWorkSheet.Cells[_FP_TrxYearRow - 1, 11] = "ASSETS";
                            EditExcel_CellFormat(_FP_TrxYearRow - 1, 12, true, false, false, false, ref _xlWorkSheet);

                            _FP_ConcatHDRCell += _FP_TrxYear_CellColumn + _FP_TrxYearRow;
                            break;

                        case 12:
                            //BALANCE SHEET

                            _xlWorkSheet.Cells[_CurrentRow, 2] = "Total Assets";
                            EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref _xlWorkSheet);
                            _xlWorkSheet.Cells[_CurrentRow, 3] = "A";
                            EditExcel_CellFormat(_CurrentRow, 3, true, false, false, false, ref _xlWorkSheet);
                            _xlWorkSheet.Cells[_CurrentRow, _BS_CurrentYear_Column] = "=" + _BS_ConcatHDRCell;//Math.Round(_AmountPer_Transaction).ToString("N2");
                            EditExcel_CellFormat(_CurrentRow, _BS_CurrentYear_Column, true, true, true, true, ref _xlWorkSheet);
                            _BS_TotalAsset = _BS_TrxYear_CellColumn + _CurrentRow;
                            //_FP_TotalAsset += Convert.ToDecimal( Math.Round(_AmountPer_Transaction).ToString("N2"));

                            //_AmountPer_Transaction = 0;
                            _BS_ConcatHDRCell = string.Empty;
                            _CurrentRow += 2;


                            /////////////////////////////////////////////// Statement of Financial Position

                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);

                            //_FP_TotalAsset += Convert.ToDecimal(Math.Round(_Hdr_TotalAmount).ToString("N2"));
                            //_FP_TrxYearRow += 1;
                            //Total of asset 
                            _xlWorkSheet.Cells[_FP_TrxYearRow + 1, 11] = "TOTAL ASSETS";
                            EditExcel_CellFormat(_FP_TrxYearRow + 1, 11, true, true, true, false, ref _xlWorkSheet);

                            _FP_ConcatHDRCell += ":" + _FP_TrxYear_CellColumn + _FP_TrxYearRow;

                            _xlWorkSheet.Cells[_FP_TrxYearRow + 1, _FP_CurrentYear_Column] = "=SUM(" + _FP_ConcatHDRCell + ")";//Math.Round(_FP_TotalAsset).ToString("N2"); 
                            EditExcel_CellFormat(_FP_TrxYearRow + 1, _FP_CurrentYear_Column, true, true, true, true, ref _xlWorkSheet);

                            _FP_TotalAsset_Cell = _FP_TrxYear_CellColumn + (_FP_TrxYearRow + 1);

                            //xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous; 

                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = BSHdr.FieldName;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, _FP_CurrentYear_Column] = "=" + _BS_TrxYear_CellColumn + (_CurrentRow - 4);// minus 4 kasi nag plus 2 sa 12th header
                            EditExcel_CellFormat(_FP_TrxYearRow, _FP_CurrentYear_Column, false, false, false, true, ref _xlWorkSheet);
                            _FP_TrxYearRow += 1;
                            continue;
                            //_FP_TrxYearRow += 2;
                            //xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "LIABILITIES AND STOCKHOLDERS' EQUITY";
                            //EditExcel_CellFormat(_FP_TrxYearRow, 11, true, false, false, false, ref xlWorkSheet);
                            //_FP_TrxYearRow += 2;
                            break;

                        case 13:
                            _FP_TrxYearRow += 2;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "LIABILITIES AND STOCKHOLDERS' EQUITY";
                            EditExcel_CellFormat(_FP_TrxYearRow, 11, true, false, false, false, ref _xlWorkSheet);
                            _FP_TrxYearRow += 1;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "LIABILITIES";
                            EditExcel_CellFormat(_FP_TrxYearRow, 11, true, false, false, false, ref _xlWorkSheet);
                            _FP_TrxYearRow += 1;

                            _FP_ConcatHDRCell = string.Empty;

                            _FP_ConcatHDRCell += _FP_TrxYear_CellColumn + _FP_TrxYearRow;
                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);

                            //_FP_TrxYearRow += 1;
                            break;

                        //case 16:
                        //case 18:
                        //case 19:
                        //case 14:
                        //case 17:
                        //case 15:
                        //    xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                        //    EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);
                        //    //_FP_TotalLiabilities += Convert.ToDecimal(Math.Round(_Hdr_TotalAmount ).ToString("N2"));
                        //    _FP_TrxYearRow += 1;
                        //    break;

                        case 20:
                            //BALANCE SHEET 
                            _xlWorkSheet.Cells[_CurrentRow, 2] = "Total Liabilities";
                            EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref _xlWorkSheet);

                            _xlWorkSheet.Cells[_CurrentRow, 3] = "B";
                            EditExcel_CellFormat(_CurrentRow, 3, true, false, false, false, ref _xlWorkSheet);

                            _xlWorkSheet.Cells[_CurrentRow, _BS_CurrentYear_Column] = "=" + _BS_ConcatHDRCell;//Math.Round(_AmountPer_Transaction).ToString("N2");
                            EditExcel_CellFormat(_CurrentRow, _BS_CurrentYear_Column, true, true, true, true, ref _xlWorkSheet);
                            _BS_TotalLiabilities = _BS_TrxYear_CellColumn + _CurrentRow;
                            _FP_TotalLiabilities += Convert.ToDecimal(Math.Round(_AmountPer_Transaction).ToString("N2"));
                            //_AmountPer_Transaction = 0;
                            _BS_ConcatHDRCell = string.Empty;
                            _CurrentRow += 2;

                            //////////////////////////////////////////////Statement of Financial Position

                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);
                            //_FP_TotalLiabilities += Convert.ToDecimal(Math.Round(_Hdr_TotalAmount ).ToString("N2"));
                            //_FP_TrxYearRow += 1;
                            //Total of asset 
                            _xlWorkSheet.Cells[_FP_TrxYearRow + 1, 11] = "TOTAL LIABILITIES";
                            EditExcel_CellFormat(_FP_TrxYearRow + 1, 11, true, true, true, false, ref _xlWorkSheet);

                            _FP_ConcatHDRCell += ":" + _FP_TrxYear_CellColumn + _FP_TrxYearRow;

                            _xlWorkSheet.Cells[_FP_TrxYearRow + 1, _FP_CurrentYear_Column] = "=SUM(" + _FP_ConcatHDRCell + ")";//Math.Round(_FP_TotalAsset).ToString("N2"); 
                            EditExcel_CellFormat(_FP_TrxYearRow + 1, _FP_CurrentYear_Column, true, true, true, true, ref _xlWorkSheet);

                            _FP_TotalLiabilities_Cell = _FP_TrxYear_CellColumn + (_FP_TrxYearRow + 1);

                            //xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous;
                            _FP_ConcatHDRCell = string.Empty;

                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = BSHdr.FieldName;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, _FP_CurrentYear_Column] = "=" + _BS_TrxYear_CellColumn + (_CurrentRow - 4);//Math.Round(_Hdr_TotalAmount).ToString("N2");
                            EditExcel_CellFormat(_FP_TrxYearRow, _FP_CurrentYear_Column, false, false, false, true, ref _xlWorkSheet);
                            _FP_TrxYearRow += 1;
                            continue;
                            //EditExcel_CellFormat(_FP_TrxYearRow, 12, true, true, true, false, ref xlWorkSheet);

                            //xlWorkSheet.Cells[_FP_TrxYearRow, 11] = BSHdr.FieldName;
                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = "=" + _FP_ConcatHDRCell;//Math.Round(_FP_TotalLiabilities).ToString("N2");

                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, true, true, true, true, ref xlWorkSheet);
                            ////xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous;
                            //_FP_TrxYearRow += 3;
                            //_FP_ConcatHDRCell = string.Empty;
                            break;

                        case 21:
                            _FP_TrxYearRow += 2;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "EQUITY";
                            EditExcel_CellFormat(_FP_TrxYearRow, 12, true, false, false, false, ref _xlWorkSheet);
                            _FP_TrxYearRow += 1;

                            _FP_ConcatHDRCell = string.Empty;

                            _FP_ConcatHDRCell += _FP_TrxYear_CellColumn + _FP_TrxYearRow;
                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                            //EditExcel_CellFormat(_FP_TrxYearRow, 12, false, false, false, true, ref xlWorkSheet);

                            //_FP_TotalEquity += Convert.ToDecimal(Math.Round(_Hdr_TotalAmount, 0).ToString("N2"));
                            //_FP_TrxYearRow += 1; 
                            break;

                        //case 22:

                        //    //_Hdr_TotalAmount = _Hdr_TotalAmount + _FP_DeductionTotalAmount;

                        //    xlWorkSheet.Cells[_FP_TrxYearRow - 1,  _FP_CurrentYear_Column] =  "=" + _BS_TrxYear_CellColumn + _CurrentRow + "-" + _FP_DeductionTotalAmount; //Math.Round(_Hdr_TotalAmount).ToString("N2");
                        //    EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);

                        //    break;
                        case 23:
                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = BSHdr.FieldName;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, _FP_CurrentYear_Column] = "=" + _BS_TrxYear_CellColumn + (_CurrentRow - 2) + "+(" + _IncomeAfterIncomeTax_Cell + "-(" + _TrustFund_Cell + "))";
                            EditExcel_CellFormat(_FP_TrxYearRow, _FP_CurrentYear_Column, false, false, false, true, ref _xlWorkSheet);
                            _FP_TrxYearRow += 1;
                            continue;
                            break;
                        //case 26:
                        //    xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                        //    EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);
                        //    _FP_TotalEquity += Convert.ToDecimal(Math.Round(_Hdr_TotalAmount).ToString("N2"));
                        //    _FP_TrxYearRow += 1;
                        //    break;

                        case 24:
                        case 28:
                            //if (string.IsNullOrEmpty(_Revaluation_FinancialAsset_TF))
                            //{
                            //    _Revaluation_FinancialAsset_TF = "=" + _FP_TrxYear_CellColumn + _FP_TrxYearRow; ;
                            //    _FP_ConcatHDRCell = string.Empty;
                            //    break;
                            //}
                            _Revaluation_FinancialAsset_TF += _BS_TrxYear_CellColumn + (_CurrentRow - 2) + "+";
                            //_FP_ConcatHDRCell = string.Empty;
                            continue;
                        //break;

                        case 30:
                            //_Revaluation_FinancialAsset_TF += "+" + _FP_ConcatHDRCell;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "Revaluation Reserve From Financial Assets- TF";

                            _Revaluation_FinancialAsset_TF += _BS_TrxYear_CellColumn + (_CurrentRow - 2); ;

                            _xlWorkSheet.Cells[_FP_TrxYearRow, _FP_CurrentYear_Column] = "=" + _Revaluation_FinancialAsset_TF;//Math.Round(_Hdr_TotalAmount).ToString("N2");
                            EditExcel_CellFormat(_FP_TrxYearRow, _FP_CurrentYear_Column, false, false, false, true, ref _xlWorkSheet);

                            //xlWorkSheet.Cells[_FP_TrxYearRow, 12] = "24,28,30";
                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] =_Revaluation_FinancialAsset_TF; //Math.Round(_Revaluation_FinancialAsset_TF).ToString("N2");
                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);
                            //_FP_TotalEquity += Convert.ToDecimal(Math.Round(_Revaluation_FinancialAsset_TF).ToString("N2"));
                            //_FP_TrxYearRow += 1;
                            _FP_TrxYearRow += 1;
                            continue;
                            break;

                        case 25:
                        case 27:
                            _Revaluation_FinancialAsset += _BS_TrxYear_CellColumn + (_CurrentRow - 2) + "+";
                            continue;
                            break;

                        case 29:
                            //_Revaluation_FinancialAsset += "+" + _FP_ConcatHDRCell;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "Revaluation Reserve From Financial Assets";

                            _Revaluation_FinancialAsset += _BS_TrxYear_CellColumn + (_CurrentRow - 2);

                            _xlWorkSheet.Cells[_FP_TrxYearRow, _FP_CurrentYear_Column] = "=" + _Revaluation_FinancialAsset;//Math.Round(_Hdr_TotalAmount).ToString("N2");
                            EditExcel_CellFormat(_FP_TrxYearRow, _FP_CurrentYear_Column, false, false, false, true, ref _xlWorkSheet);

                            _FP_TrxYearRow += 1;
                            continue;
                            //xlWorkSheet.Cells[_FP_TrxYearRow, 12] = "25,27,29";
                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = _Revaluation_FinancialAsset;//Math.Round(_Revaluation_FinancialAsset).ToString("N2");
                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);

                            //_FP_TotalEquity += Convert.ToDecimal(Math.Round(_Revaluation_FinancialAsset).ToString("N2"));

                            //_FP_TrxYearRow += 1;
                            break;

                        case 31:
                            //BALANCE SHEET
                            _xlWorkSheet.Cells[_CurrentRow, 2] = "Total Equity";
                            EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref _xlWorkSheet);

                            _xlWorkSheet.Cells[_CurrentRow, 3] = "C";
                            EditExcel_CellFormat(_CurrentRow, 3, true, false, false, false, ref _xlWorkSheet);

                            _xlWorkSheet.Cells[_CurrentRow, _BS_CurrentYear_Column] = "=" + _BS_ConcatHDRCell;//Math.Round(_AmountPer_Transaction, 0).ToString("N2");
                            EditExcel_CellFormat(_CurrentRow, _BS_CurrentYear_Column, true, true, true, true, ref _xlWorkSheet);
                            _BS_TotalEquity = _BS_TrxYear_CellColumn + _CurrentRow;
                            //_FP_TotalEquity += Convert.ToDecimal( Math.Round(_AmountPer_Transaction, 0).ToString("N2"));

                            _CurrentRow += 2;
                            _xlWorkSheet.Cells[_CurrentRow, 2] = "Income After Income Tax";
                            EditExcel_CellFormat(_CurrentRow, 2, true, false, false, false, ref _xlWorkSheet);

                            _xlWorkSheet.Cells[_CurrentRow, _BS_CurrentYear_Column] = "=" + _IncomeAfterIncomeTax_Cell; //Math.Round(_IncomeAfterIncomeTax, 0).ToString("N2");
                            EditExcel_CellFormat(_CurrentRow, _BS_CurrentYear_Column, true, false, false, true, ref _xlWorkSheet);

                            _CurrentRow += 2;
                            _xlWorkSheet.Cells[_CurrentRow, 2] = "Total Liabilities And Equity (B+C)";
                            _xlWorkSheet.Cells[_CurrentRow, _BS_CurrentYear_Column] = "=" + _BS_TotalLiabilities + "+" + _BS_TotalEquity;//Math.Round(_FP_TotalLiabilities + _AmountPer_Transaction + _IncomeAfterIncomeTax, 0).ToString("N2");
                            EditExcel_CellFormat(_CurrentRow, _BS_CurrentYear_Column, true, true, true, true, ref _xlWorkSheet);

                            //_AmountPer_Transaction = 0;
                            _BS_ConcatHDRCell = string.Empty;

                            /////////////////////////////// Statement of Financial Position
                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_Hdr_TotalAmount).ToString("N2");
                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, true, true, true, true, ref xlWorkSheet);

                            //_FP_TotalEquity += Convert.ToDecimal(Math.Round(_Hdr_TotalAmount).ToString("N2"));
                            //_FP_TrxYearRow += 1;

                            //Total of asset 
                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = BSHdr.FieldName;
                            _xlWorkSheet.Cells[_FP_TrxYearRow, _FP_CurrentYear_Column] = "=" + _BS_TrxYear_CellColumn + (_CurrentRow - 2);//Math.Round(_Hdr_TotalAmount).ToString("N2");
                            EditExcel_CellFormat(_FP_TrxYearRow, _FP_CurrentYear_Column, false, false, false, true, ref _xlWorkSheet);

                            _xlWorkSheet.Cells[_FP_TrxYearRow + 1, 11] = "TOTAL EQUITY";
                            EditExcel_CellFormat(_FP_TrxYearRow + 1, 11, true, true, true, false, ref _xlWorkSheet);

                            _FP_ConcatHDRCell += ":" + _FP_TrxYear_CellColumn + _FP_TrxYearRow;

                            _FP_TotalEquity_Cell = _FP_TrxYear_CellColumn + (_FP_TrxYearRow + 1);

                            _xlWorkSheet.Cells[_FP_TrxYearRow + 1, _FP_CurrentYear_Column] = "=SUM(" + _FP_ConcatHDRCell + ")";//Math.Round(_FP_TotalAsset).ToString("N2"); 
                            EditExcel_CellFormat(_FP_TrxYearRow + 1, _FP_CurrentYear_Column, true, true, true, true, ref _xlWorkSheet);

                            //xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous;
                            _FP_ConcatHDRCell = string.Empty;
                            _FP_TrxYearRow += 2; //add 2 kasi nasa row siya ng Header 31
                            _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "TOTAL LIABILITIES AND EQUITY";
                            EditExcel_CellFormat(_FP_TrxYearRow, 11, true, true, true, false, ref _xlWorkSheet);
                            _xlWorkSheet.Cells[_FP_TrxYearRow, _FP_CurrentYear_Column] = "=SUM(" + _FP_TotalLiabilities_Cell + "+" + _FP_TotalEquity_Cell + ")";
                            EditExcel_CellFormat(_FP_TrxYearRow, _FP_CurrentYear_Column, true, true, true, true, ref _xlWorkSheet);
                            continue;

                            //xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "TOTAL EQUITY";

                            //EditExcel_CellFormat(_FP_TrxYearRow, 11, true, true, true, false, ref xlWorkSheet);

                            //EditExcel_CellFormat(_FP_TrxYearRow, 12, true, true, true, false, ref xlWorkSheet);

                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_FP_TotalEquity).ToString("N2");

                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, true, true, true, true, ref xlWorkSheet);

                            ////xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous;
                            //_FP_TrxYearRow += 1;
                            //xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "TOTAL LIABILITIES AND EQUITY";

                            //EditExcel_CellFormat(_FP_TrxYearRow, 11, true, true, true, false, ref xlWorkSheet);

                            //EditExcel_CellFormat(_FP_TrxYearRow, 12, true, true, true, false, ref xlWorkSheet);

                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_FP_TotalLiabilities + _FP_TotalEquity).ToString("N2");

                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, true, true, true, true, ref xlWorkSheet);

                            //_FP_TrxYearRow += 1;
                            //xlWorkSheet.Cells[_FP_TrxYearRow, 11] = "(See Accompanying Notes to Financial Statements)";
                            //xlRange = (Excel.Range)xlWorkSheet.Cells[_FP_TrxYearRow, 11];
                            //xlRange.Font.Italic = true;

                            //_FP_TrxYearRow += 1;
                            //decimal _Total_Liabilities_Equity = 0;
                            //_Total_Liabilities_Equity = _FP_TotalLiabilities + _FP_TotalEquity;
                            //xlWorkSheet.Cells[_FP_TrxYearRow,  _FP_CurrentYear_Column] = Math.Round(_FP_TotalAsset - _Total_Liabilities_Equity).ToString("N2");
                            //EditExcel_CellFormat(_FP_TrxYearRow,  _FP_CurrentYear_Column, false, false, false, true, ref xlWorkSheet);

                            break;
                    }
                    //Get the Field name and value of the field
                    _xlWorkSheet.Cells[_FP_TrxYearRow, 11] = BSHdr.FieldName;
                    _xlWorkSheet.Cells[_FP_TrxYearRow, _FP_CurrentYear_Column] = "=" + _BS_TrxYear_CellColumn + (_CurrentRow - 2);//Math.Round(_Hdr_TotalAmount).ToString("N2");
                    EditExcel_CellFormat(_FP_TrxYearRow, _FP_CurrentYear_Column, false, false, false, true, ref _xlWorkSheet);
                    _FP_TrxYearRow += 1;
                }
            }

            _view.LoadingMessage = "BS Printing Completed " + _view.LoadingValue.ToString() + " %";
            _xlWorkSheet.Columns.AutoFit();

            _xlWorkSheet.Cells[1, 2] = _view.RefCompany;
            _xlWorkSheet.Cells[2, 2] = "BALANCE SHEET";
            _xlWorkSheet.Cells[3, 2] = "'" + _ServerDate.ToString("MMMM dd") + ", " + _ServerDate.ToString("yyyy");
            _xlWorkSheet.Cells[4, 3] = "Notes";


            _xlWorkSheet.Cells[1, 11] = _view.RefCompany;
            _xlWorkSheet.Cells[2, 11] = "STATEMENTS OF FINANCIAL POSITION";
            //xlWorkSheet.Cells[3, 11] = "'" + _ServerDate.ToString("MMMM dd") + ", " + _ServerDate.ToString("yyyy");
            _xlWorkSheet.Cells[3, 11] = "March 31, 2021 and December 31,  2020";
            _xlWorkSheet.get_Range("K7:N7", "K7:N7").Borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlLineStyle.xlContinuous;
            _xlWorkSheet.get_Range("K9:N9", "K9:N9").Borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlLineStyle.xlContinuous;
            _xlWorkSheet.Cells[8, 11] = "(In Philippine Pesos)";
            _xlWorkSheet.Cells[8, 11].Font.Italic = true;
            _xlWorkSheet.Cells[8, 12] = "Notes";

            _xlWorkSheet.UsedRange.Font.Name = "Trebuchet MS";
            _xlWorkSheet.UsedRange.Font.Size = 9;
            _xlWorkSheet.get_Range("B1:B4", "K1:K4").Font.Bold = true;
            _xlWorkSheet.get_Range("B1:B4", "K1:K4").Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            _xlWorkSheet.get_Range("C:C", "C:C").Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            _xlWorkSheet.get_Range("L:L", "L:L").Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            _xlWorkSheet.get_Range("H:H", "H:H").ColumnWidth = 3;
            _xlWorkSheet.get_Range("H:H", "H:H").Interior.Color = Color.FromArgb(188, 188, 188);
        }

        public void GetRptStartDate()
        {
            _view.StartDate = _serviceUnit.GLService.GetRptDateByTrxName(_view.SelectedAcctDateTrx.StartDate);
        }

        public void GetRptEndDate()
        {
            _view.EndDate = _serviceUnit.GLService.GetRptDateByTrxName(_view.SelectedAcctDateTrx.EndDate);
        }

        //public void GetPurchaseJournalPerTrx()
        //{
        //    _view.LoadingValue = 0;
        //    _view.LoadingMessage = "Generating Excel Report of " + _view.qryRptManagerCriteria.RptType;
        //    _view.PurchaseJournalPerTrxList = _serviceUnit.GLService.GetPJPerTrx(_view.qryRptManagerCriteria);
        //}

        public void GeneratePJCrystalRpt()
        {
            //_view.LoadingValue = 0;
            //_view.LoadingMessage = "Getting Details of " + _view.qryRptManagerCriteria.RptType;

            //switch (_view.qryRptManagerCriteria.BookID.ToUpper())
            //{
            //    case "PJ":
            //        switch (_view.qryRptManagerCriteria.RptType)
            //        {
            //            case "Purchase Journal per Transactions":
            //                _view.PurchaseJournalPerTrxList = _serviceUnit.GLService.GetPJPerTrx(_view.qryRptManagerCriteria);

            //                _view.LoadingMessage = "Generating Excel Report of " + _view.qryRptManagerCriteria.RptType;
            //                CreatePurchaseJournalPerTrxExcel();
            //                break;
            //        }
            //        break; 
            //}
            try
            {
                //_view.LoadingValue = 0;
                //_view.LoadingMessage = "Generating Purchase Journal ...";

                SPASv1.Presentation.Interfaces.Report _Report = new SPASv1.Presentation.Interfaces.Report();

                switch (_view.RptFileExtension)
                {
                    // case ".pdf": _Report = _serviceUnit.GLService.GenerateGeneralJournal(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName.ToUpper(), _view.SelectedCompany.Address, _view.SelectedCompany.TIN, "", _view.SelectedCompany.CertificateNo); break;
                    case ".pdf":
                    case ".xlsx":
                    case ".csv": _Report = _serviceUnit.GLService.GeneratePJRpt(_view.StartDate, _view.EndDate, _view.SelectedCompany.CompanyName.ToUpper(), _view.SelectedCompany.Address, _view.SelectedCompany.TIN, "", _view.SelectedCompany.CertificateNo); break;
                }

                //_view.LoadingValue = 50;
                //_view.LoadingMessage = "Generating Purchase Journal 50 %";

                _view.ReportName = _Report.ReportName;
                _view.WindowName = _Report.WindowName;
                _view.SelectionFormula = _Report.SelectionFormula;
                _view.ParameterFields = _Report.ParameterFields;

                //_view.LoadingValue = 80;
                //_view.LoadingMessage = "Generating Purchase Journal 80 %";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                //_view.LoadingValue = 100;
                //_view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CreatePurchaseJournalPerTrxExcel()
        {
            wb = new XLWorkbook(XLEventTracking.Disabled);
            var ws = wb.Worksheets.Add("Purchase Journal per Trx");

            // Insert DataTable to an Excel worksheet.
            _view.LoadingValue = 50;
            _view.LoadingMessage = "Generating Details of " + _view.qryRptManagerCriteria.RptType + " " + _view.LoadingValue + "%";

            ws.Cell(1, 2).Value = "Purchase Journal";
            ws.Cell(1, 2).Style.Font.FontSize = 16;

            ws.Cell(3, 1).Value = "COMPANY NAME:";
            ws.Cell(3, 3).Value = _view.RefCompany;

            ws.Cell(4, 1).Value = "COMPANY ADDRESS:";
            ws.Cell(4, 3).Value = "St. Peter Corporate Center, 999 EDSA Quezon City";

            ws.Cell(5, 1).Value = "TIN:";
            ws.Cell(5, 3).Value = "000-918-879-000";

            ws.Cell(6, 1).Value = "PERIOD:";
            ws.Cell(3, 6).Value = _view.qryRptManagerCriteria.StartDate.ToString("MM/dd/yyyy") + " to " + _view.qryRptManagerCriteria.EndDate.ToString("MM/dd/yyyy");

            ws.Cell(3, 6).Value = "RUN DATE:";
            ws.Cell(3, 8).Value = _serviceUnit.GLService.GetServerDate().ToString("M/dd/yyyy HH:mm:ss tt");

            ws.Cell(4, 6).Value = "PAGE";
            ws.Cell(1, 1).Value = " ";

            ws.Cell(5, 6).Value = "APPLICATION SOFTWARE:";
            ws.Cell(6, 6).Value = "ACKNOWLEGEMENT CERT NO.:  ";
            ws.Cell(6, 8).Value = "AC_125_122020_000023";

            ws.RangeUsed().Style.Font.FontName = "Trebuchet MS";
            var wsRange = ws.Range(7, 1, 7, 10);
            wsRange.Style.Border.SetBottomBorder(XLBorderStyleValues.Thick);

            var wsRange2 = ws.Range(1, 1, 6, 8);
            wsRange2.Style.Font.Bold = true;

            var wsRange_Amount = ws.Range(10, 6, _view.DtRptManagerReport.Rows.Count, 10);
            //var wsRange_NetPurch = ws.Range(1, 1, 6, 8);
            //var wsRange_VAT = ws.Range(1, 1, 6, 8);
            //var wsRange_EWT = ws.Range(1, 1, 6, 8);
            //var wsRange_ChkAmt = ws.Range(1, 1, 6, 8);
            wsRange_Amount.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";


            ws.Cell(9, 1).InsertTable(_view.DtRptManagerReport);

            _view.LoadingValue = 75;
            _view.LoadingMessage = "Saving Excel File of " + _view.qryRptManagerCriteria.RptType + " " + _view.LoadingValue + "%";

            int _Counter = 0;
            string _ReturnFilename = string.Empty;
            string FilePath = string.Empty;
            string _Path = string.Empty;

            _Path = Path.Combine(_view.RptManager_LocalPath, _serviceUnit.GLService.GetServerDate().ToString("MM-dd-yyyy"));

            if (!Directory.Exists(_Path))
            {
                Directory.CreateDirectory(_Path);
            }

            FilePath = Path.Combine(_Path, "Purchase Journal Per Trx");

            while (File.Exists(_ReturnFilename) || string.IsNullOrEmpty(_ReturnFilename))
            {
                _Counter++;
                _ReturnFilename = string.Empty;
                _ReturnFilename = FilePath + "_" + _Counter + ".xlsx";
            }

            wb.SaveAs(_ReturnFilename);
            _view.LoadingValue = 100;
            _view.LoadingMessage = "Saving Complete of " + _view.qryRptManagerCriteria.RptType + " " + _view.LoadingValue + "%";

            this.NotifyInterface(_view.qryRptManagerCriteria.RptType + " Has Been Successfully Generated!", true);
            System.Diagnostics.Process.Start(Path.GetFullPath(_Path));
            //IList<qryPurchaseJournalPerTrx> _PurchaseJournalPerTrx = new List<qryPurchaseJournalPerTrx>();
            //_PurchaseJournalPerTrx = _serviceUnit.GLService.GetPJPerTrx(_view.qryRptManagerCriteria);

            //object misValue = System.Reflection.Missing.Value;

            //xlApp = new Microsoft.Office.Interop.Excel.Application();
            //_xlWorkBook = xlApp.Workbooks.Add(misValue);
            //_xlWorkSheet = (Excel.Worksheet)_xlWorkBook.Worksheets.get_Item(1);//(Excel.Worksheet)xlApp.ActiveWorkbook.Sheets["Purchase Journal Per Transaction"];
            //xlApp.DisplayAlerts = false;
            //_xlRange = _xlWorkSheet.UsedRange;

            //_xlWorkSheet.Cells[1, 1] = "Purchase Journal";
            //_xlRange = (Excel.Range)_xlWorkSheet.Cells[1, 1];
            //_xlRange.Font.Bold = true;
            //_xlRange.Font.Size = 15;

            //_xlWorkSheet.Cells[3, 1] = "COMPANY NAME:";
            //_xlWorkSheet.Cells[3, 3] = _view.RefCompany;

            //_xlWorkSheet.Cells[4, 1] = "COMPANY ADDRESS:";
            //_xlWorkSheet.Cells[4, 3] = "St. Peter Corporate Center, 999 EDSA Quezon City";

            //_xlWorkSheet.Cells[5, 1] = "TIN:";
            //_xlWorkSheet.Cells[5, 3] = "000-918-879-000";

            //_xlWorkSheet.Cells[6, 1] = "PERIOD:";
            //_xlWorkSheet.Cells[3, 6] = _view.qryRptManagerCriteria.StartDate.ToString("MM/dd/yyyy") + " to " + _view.qryRptManagerCriteria..ToString("MM/dd/yyyy");

            //_xlWorkSheet.Cells[3, 6] = "RUN DATE:";
            //_xlWorkSheet.Cells[3, 8] = _serviceUnit.GLService.GetServerDate().ToString("M/dd/yyyy HH:mm:ss tt");

            //_xlWorkSheet.Cells[4, 6] = "PAGE";
            //_xlWorkSheet.Cells[1, 1] = " ";

            //_xlWorkSheet.Cells[5, 6] = "APPLICATION SOFTWARE:";
            //_xlWorkSheet.Cells[6, 6] = "ACKNOWLEGEMENT CERT NO.:  ";
            //_xlWorkSheet.Cells[6, 8] = "AC_125_122020_000023";

            //_xlWorkSheet.get_Range("A7:J7", "A7:J7").Borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlLineStyle.xlContinuous;

            //_xlWorkSheet.Cells[5, 2] = "For the period " + _view.StartDate.ToString("MM/dd/yyyy") + " to " + _view.EndDate.ToString("MM/dd/yyyy");
            //_view.LoadingValue = 0;


            //for (int _row = 0; _row < _PurchaseJournalPerTrx.Count; _row++)
            //{

            //    _xlWorkSheet.Cells[10 + _row, 1] = _PurchaseJournalPerTrx[_row].Date;
            //    _xlWorkSheet.Cells[10 + _row, 3] = _PurchaseJournalPerTrx[_row].PVNo;
            //    _xlWorkSheet.Cells[10 + _row, 4] = _PurchaseJournalPerTrx[_row].Supplier;
            //    _xlWorkSheet.Cells[10 + _row, 5] = _PurchaseJournalPerTrx[_row].TIN;
            //    _xlWorkSheet.Cells[10 + _row, 6] = _PurchaseJournalPerTrx[_row].Particulars;
            //    _xlWorkSheet.Cells[10 + _row, 6] = _PurchaseJournalPerTrx[_row].InvoiceAmount;
            //    _xlWorkSheet.Cells[10 + _row, 6] = _PurchaseJournalPerTrx[_row].NetPurchase;
            //    _xlWorkSheet.Cells[10 + _row, 6] = _PurchaseJournalPerTrx[_row].VAT;
            //    _xlWorkSheet.Cells[10 + _row, 6] = _PurchaseJournalPerTrx[_row].EWT;
            //    _xlWorkSheet.Cells[10 + _row, 6] = _PurchaseJournalPerTrx[_row].CheckAmount;

            //    _view.LoadingMessage = "Generating Details " + ((_row * 100) / _PurchaseJournalPerTrx.Count) +" %";
            //}

            //_xlWorkBook.Save();

            //_view.LoadingValue = 100;
            //_view.LoadingMessage = "Loading GL For Printing " + _view.LoadingValue.ToString() + " %";

            ////this.NotifyInterface("TB_" + DateTime.Now.ToString("MMddyy") + ".xls was successfully generated!", true);
            //this.NotifyInterface("Purchase Journal per Transaction was successfully generated!", true);

            //_xlWorkSheet.UsedRange.Font.Name = "Trebuchet MS";
            //_xlWorkSheet.get_Range("B1:B6", "H1:H6").Font.Bold = true;

            //xlApp.Visible = true;
        }

        public void ViewRptData()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Getting Details of " + _view.qryRptManagerCriteria.RptType;

                switch (_view.qryRptManagerCriteria.BookID.ToUpper())
                {
                    case "PJ":
                        switch (_view.qryRptManagerCriteria.RptType)
                        {
                            case "Purchase Journal per Transactions":
                                _view.PurchaseJournalPerTrxList = _serviceUnit.GLService.GetPJPerTrx(_view.qryRptManagerCriteria);

                                break;
                        }
                        break;
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Getting Details of " + _view.qryRptManagerCriteria.RptType;
                this.NotifyInterface("Searching Finish", true);
            }
            catch (Exception e)
            {
                this.NotifyInterface("Rpt Manager Searching Error: " + e.Message.ToString(), false);
            }
        }

        public void GenerateISBranch()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Generating Excel ...";

                //string _filename = Path.Combine(_view.BSIS_Path, "Adv_" + DateTime.Now.ToString("MMddyyhhmmss") + ".xls");
                //string _pdf = _filename.Replace(".xls", ".pdf");
                //File.Copy(_view.AdvancesTemplate, _filename, true);


                DateTime _ServerDate = _serviceUnit.GLService.GetServerDate();

                object misValue = System.Reflection.Missing.Value;

                _xlApp = new Microsoft.Office.Interop.Excel.Application();
                _xlWorkBook = _xlApp.Workbooks.Add(misValue);
                //Excel.Worksheet IS_ReportSheet = (Excel.Worksheet)_xlWorkBook.Worksheets.get_Item(1);
                _xlWorkSheet = _xlWorkBook.Sheets.Add(misValue, misValue, 1, misValue)
                        as Excel.Worksheet;
                _xlWorkSheet.Name = "Report";

                _xlApp.DisplayAlerts = false;

                //Create IS Header

                IList<RefRptISBranchHdr> _RefRptISBranchHdr = new List<RefRptISBranchHdr>();
                IList<RefRptISBranchDtl> _RefRptISBranchDtl = new List<RefRptISBranchDtl>();
                _RefRptISBranchHdr = _serviceUnit.GLService.GetISBranchHDRList();
                _RefRptISBranchDtl = _serviceUnit.GLService.GetISBranchDTLList();
                string _TerritoryAcctCode = string.Empty;
                string _DivisionCode = string.Empty;
                int _ColStart = 3;

                for (int i = 0; i < _RefRptISBranchHdr.Count; i++)
                {
                    _xlWorkSheet.Cells[_RefRptISBranchHdr[i].RowLoc, _RefRptISBranchHdr[i].ColLoc] = _RefRptISBranchHdr[i].HeaderName;
                }

                //Create IS Per Branch
                for (int i = 0; i < _view.qryISBranch_List.OrderBy(x => x.TerritoryAcctCode).ToList().Count; i++)
                {
                    string _CurrentAccount = string.Empty;
                    decimal _AccountTotal = 0.00M;
                    _ColStart++;

                    if (string.IsNullOrEmpty(_TerritoryAcctCode) || _TerritoryAcctCode != _view.qryISBranch_List[i].TerritoryAcctCode)
                    {
                        _TerritoryAcctCode = _view.qryISBranch_List[i].TerritoryAcctCode;
                        _DivisionCode = _view.qryISBranch_List[i].DivisionCode;
                        _xlWorkSheet.Cells[2, _ColStart] = "'" + _TerritoryAcctCode;
                        _xlWorkSheet.Cells[3, _ColStart] = "'" + _DivisionCode;
                    }

                    _xlWorkSheet.Cells[_RefRptISBranchHdr.Where(x => x.HeaderName == "INCOME").Select(x => x.RowLoc).FirstOrDefault(), _ColStart] = _view.qryISBranch_List[i].BranchCode;

                    //Run TB Creation per Department
                    _serviceUnit.GLService.CreateISBranchTB(_view.qryRptManagerCriteria.StartDate, _view.qryRptManagerCriteria.EndDate, _view.qryISBranch_List[i].BranchAcctCode);


                    for (int Dtl = 0; Dtl < _RefRptISBranchDtl.Count; Dtl++)
                    {
                        if (string.IsNullOrEmpty(_CurrentAccount))
                        {
                            _CurrentAccount = _RefRptISBranchDtl[Dtl].PrimaryHeader;
                        }

                        int _HeaderRowLocation = _serviceUnit.GLService.GetISBranchHdrRowLoc(_CurrentAccount);

                        //if Last
                        if (Dtl + 1 == _RefRptISBranchDtl.Count)
                        {
                            _HeaderRowLocation = _serviceUnit.GLService.GetISBranchHdrRowLoc(_RefRptISBranchDtl[Dtl].PrimaryHeader);
                            _xlWorkSheet.Cells[_HeaderRowLocation, _ColStart] = "=" + _RefRptISBranchDtl[Dtl].Formula.Replace("X", GetExcelColumnName(_ColStart));
                            EditExcel_CellFormat(_HeaderRowLocation, _ColStart, true, true, true, true, ref _xlWorkSheet);
                            _CurrentAccount = string.Empty;
                            continue;
                        }



                        //switch (_RefRptISBranchDtl[Dtl].AccountCode)
                        //{
                        //    case "":

                        //        break;

                        //    default:

                        if (!string.IsNullOrEmpty(_RefRptISBranchDtl[Dtl].AccountCode))
                        {
                            if (_RefRptISBranchDtl[Dtl].PercentageDeduction > 0)
                            {
                                _AccountTotal += _serviceUnit.GLService.GetAmountByAccountCode(_RefRptISBranchDtl[Dtl].AccountCode, _view.qryRptManagerCriteria.StartDate.Year.ToString()) * _RefRptISBranchDtl[Dtl].PercentageDeduction;
                            }
                            else
                            {
                                _AccountTotal += _serviceUnit.GLService.GetAmountByAccountCode(_RefRptISBranchDtl[Dtl].AccountCode, _view.qryRptManagerCriteria.StartDate.Year.ToString());
                            }
                        }

                        //With accountcode expense computation
                        if (_CurrentAccount != _RefRptISBranchDtl[Dtl + 1].PrimaryHeader)
                        {
                            //With Formula
                            if (string.IsNullOrEmpty(_RefRptISBranchDtl[Dtl].AccountCode))
                            {
                                _HeaderRowLocation = _serviceUnit.GLService.GetISBranchHdrRowLoc(_RefRptISBranchDtl[Dtl].PrimaryHeader);
                                _xlWorkSheet.Cells[_HeaderRowLocation, _ColStart] = "=" + _RefRptISBranchDtl[Dtl].Formula.Replace("X", GetExcelColumnName(_ColStart));
                                EditExcel_CellFormat(_HeaderRowLocation, _ColStart, true, true, true, true, ref _xlWorkSheet);
                                _CurrentAccount = string.Empty;
                                _AccountTotal = 0.00m;
                                continue;
                            }
                            //End of With Formula

                            //insert total if has acct code 
                            if (_CurrentAccount.ToUpper() == "OTHER INCOME - NET")
                            {
                                decimal _EVAT = 0.00M;
                                //Compute EVAT
                                //_AccountTotal = Convert.ToDecimal(1.12 * 0.12);
                                _EVAT = _serviceUnit.GLService.GetEVAT();
                                _AccountTotal = _AccountTotal * -1;
                                _AccountTotal = _AccountTotal + _EVAT;
                                _AccountTotal = _AccountTotal * -1;
                            }

                            _xlWorkSheet.Cells[_HeaderRowLocation, _ColStart] = _AccountTotal.ToString("N2");
                            EditExcel_CellFormat(_HeaderRowLocation, _ColStart, false, false, false, true, ref _xlWorkSheet);

                            _CurrentAccount = string.Empty;
                            _AccountTotal = 0.00m;
                            //_AccountTotal += _serviceUnit.GLService.GetAmountByAccountCode(_RefRptISBranchDtl[Dtl].AccountCode);

                            continue;
                        }
                        //        break;
                        //}
                    }
                    _xlWorkSheet.Columns[_ColStart].AutoFit();
                }

                //xlWorkSheet.PageSetup.Zoom = false;
                //xlWorkSheet.PageSetup.FitToPagesWide = 1;
                ////xlWorkSheet.PageSetup.LeftMargin = 1;
                ////xlWorkSheet.PageSetup.TopMargin = 1;
                ////xlWorkSheet.PageSetup.RightMargin = 1;
                ////xlWorkSheet.PageSetup.BottomMargin = 1;
                //xlWorkSheet.PageSetup.CenterHorizontally = true;
                //string _SaveBSISPath = ConfigurationManager.AppSettings.Get("BSIS_Path");
                //xlWorkBook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, _SaveBSISPath);
                _xlWorkSheet.Columns[3].AutoFit();

                _xlApp.Visible = true;

                //PdfSaveOptions pdfSaveOptions = new PdfSaveOptions();
                //xlWorkBook.SaveAs(@"C:\Users\al john\Documents\BSIS\DocumentConversionProgress.pdf", pdfSaveOptions);

            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                Marshal.ReleaseComObject(_xlWorkSheet);
                Marshal.ReleaseComObject(_xlWorkBook);
                Marshal.ReleaseComObject(_xlApp);

            }

            _view.LoadingValue = 100;
            _view.LoadingMessage = "IS-Branch Printing Completed!";

        }

        private string GetExcelColumnName(int columnNumber)
        {
            string columnName = "";

            while (columnNumber > 0)
            {
                int modulo = (columnNumber - 1) % 26;
                columnName = Convert.ToChar('A' + modulo) + columnName;
                columnNumber = (columnNumber - modulo) / 26;
            }

            return columnName;
        }
    }
}
