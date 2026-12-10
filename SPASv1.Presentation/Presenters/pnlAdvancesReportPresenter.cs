using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Domain.LookUps;
using System.IO;
using System.ComponentModel;

namespace SPASv1.Presentation.Presenters
{
    public class pnlAdvancesReportPresenter : Notification
    {
        private IpnlAdvancesReport _view;
        private ServiceUnit _serviceUnit;
        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;
        private Excel.Range xlRange;
        private IList<qryAdvancesReport> _ListqryAdvancesReport;
        private IList<String> _ListEmployee;

        public pnlAdvancesReportPresenter(IpnlAdvancesReport view)
        {
            _view = view;
            _serviceUnit = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public void ExportToPDF()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Exporting Advances Report to PDF ...";

                string _filename = Path.Combine(_view.AdvancesOutput, "Adv_" + DateTime.Now.ToString("MMddyyhhmmss") + ".xls");
                string _pdf = _filename.Replace(".xls", ".pdf");
                File.Copy(_view.AdvancesTemplate, _filename, true);

                _ListqryAdvancesReport = new List<qryAdvancesReport>();
                _ListqryAdvancesReport = _serviceUnit.CMDMService.getAdvancesReport(_view.DateFrom, _view.DateTo);

                _ListEmployee = new List<String>();
                _ListEmployee = _ListqryAdvancesReport.Select(a => a.EmpName).Distinct().ToList();

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_filename, false, true, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet;

                xlWorkSheet.Cells[4, 1] = "For the period : " + _view.DateFrom.ToString("MM/dd/yyyy") + " to " + _view.DateTo.ToString("MM/dd/yyyy");
                xlWorkSheet.Cells[4, 7] = DateTime.Now.ToString("MM/dd/yyyy");
                xlWorkSheet.Cells[5, 7] = DateTime.Now.ToString("hh.mm.ss tt");

                xlRange = xlWorkSheet.Range[xlWorkSheet.Cells[4, 7], xlWorkSheet.Cells[5, 7]];
                xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;
                xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                int _detailrow = 0;

                for (int _employee = 0; _employee < _ListEmployee.Count; _employee++)
                {
                    decimal _subtotal = 0;

                    xlRange = (Excel.Range)xlWorkSheet.Rows[(8 + _employee) + _detailrow];
                    xlRange.Insert();

                    //font bold
                    xlWorkSheet.Cells[(8 + _employee) + _detailrow, 1] = "Employee : " + _ListEmployee[_employee];
                    xlWorkSheet.Range[xlWorkSheet.Cells[(8 + _employee) + _detailrow, 1], xlWorkSheet.Cells[(8 + _employee) + _detailrow, 7]].Merge();

                    xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, 1];
                    xlRange.Font.Bold = true;
                    xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                    xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                    _detailrow += 1;

                    foreach (qryAdvancesReport _detail in _ListqryAdvancesReport.Where(a => a.EmpName == _ListEmployee[_employee]).ToList())
                    {
                        xlRange = (Excel.Range)xlWorkSheet.Rows[(8 + _employee) + _detailrow];
                        xlRange.Insert();

                        PropertyDescriptorCollection props = TypeDescriptor.GetProperties(typeof(qryAdvancesReport));

                        for (int i = 0; i < props.Count - 2; i++)
                        {
                            if (props[i + 2].Name == "Amount")
                            {

                                //string _test = props[i + 2].GetValue(_detail).ToString();
                                //decimal _decimaltest = Convert.ToDecimal(_test);

                                xlWorkSheet.Cells[(8 + _employee) + _detailrow, i + 1] = props[i + 2].GetValue(_detail).ToString();

                                xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, i + 1];
                                xlRange.Font.Bold = false;
                                xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;
                                xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                                xlRange.NumberFormat = "#,###,###.00;(#,###,###.00)";
                            }
                            else
                            {
                                xlWorkSheet.Cells[(8 + _employee) + _detailrow, i + 1] = props[i + 2].GetValue(_detail).ToString();

                                xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, i + 1];
                                xlRange.Font.Bold = false;
                                xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                                xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                                if (props[i + 2].Name == "TransactionDate")
                                {
                                    xlRange.NumberFormat = "MM/dd/yyyy";
                                }
                            }
                        }

                        _subtotal += _detail.Amount;
                        _detailrow += 1;
                    }


                    //space for subtotal
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(8 + _employee) + _detailrow];
                    xlRange.Insert();
                    _detailrow += 1;
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(8 + _employee) + _detailrow];
                    xlRange.Insert();

                    xlWorkSheet.Cells[(8 + _employee) + _detailrow, 4] = "Sub total :";
                    xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, 4];
                    xlRange.Font.Bold = false;
                    xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                    xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                    xlWorkSheet.Cells[(8 + _employee) + _detailrow, 6] = _subtotal.ToString("N2");
                    xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, 6];
                    xlRange.Font.Bold = false;
                    xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;
                    xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                    xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].Weight = Excel.XlBorderWeight.xlThin;
                    xlRange.Borders[Excel.XlBordersIndex.xlEdgeBottom].Weight = Excel.XlBorderWeight.xlThin;
                }

                xlWorkSheet.Columns.AutoFit();

                for (int _col = 0; _col < 7; _col++)
                {
                    xlRange = xlWorkSheet.Cells[1, _col + 1];
                    xlRange.ColumnWidth = xlRange.ColumnWidth + 2;
                }

                xlWorkSheet.PageSetup.Zoom = false;
                xlWorkSheet.PageSetup.FitToPagesWide = 1;
                //xlWorkSheet.PageSetup.LeftMargin = 1;
                //xlWorkSheet.PageSetup.TopMargin = 1;
                //xlWorkSheet.PageSetup.RightMargin = 1;
                //xlWorkSheet.PageSetup.BottomMargin = 1;
                xlWorkSheet.PageSetup.CenterHorizontally = true;
                xlWorkBook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, _pdf);

                File.Delete(_filename);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Exporting Advances Report to PDF ...";

                this.ReleaseComObject();
                this.NotifyInterface(_pdf + " was successfully created!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.ReleaseComObject();
                this.NotifyInterface(ex.Message.ToString(), false);
            }
        }

        public void ExportToExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Exporting Advances Report to XLS ...";

                string _filename = Path.Combine(_view.AdvancesOutput, "Adv_" + DateTime.Now.ToString("MMddyyhhmmss") + ".xls");
                File.Copy(_view.AdvancesTemplate, _filename, true);

                _ListqryAdvancesReport = new List<qryAdvancesReport>();
                _ListqryAdvancesReport = _serviceUnit.CMDMService.getAdvancesReport(_view.DateFrom, _view.DateTo);

                _ListEmployee = new List<String>();
                _ListEmployee = _ListqryAdvancesReport.Select(a => a.EmpName).Distinct().ToList();

                var missing = System.Reflection.Missing.Value;

                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Open(_filename, false, false, missing, missing, missing, true, Excel.XlPlatform.xlWindows, '\t', false, false, 0, false, true, 0);
                xlWorkSheet = (Excel.Worksheet)xlApp.ActiveSheet;

                xlWorkSheet.Cells[4, 1] = "For the period : " + _view.DateFrom.ToString("MM/dd/yyyy") + " to " + _view.DateTo.ToString("MM/dd/yyyy");
                xlWorkSheet.Cells[4, 7] = DateTime.Now.ToString("MM/dd/yyyy");
                xlWorkSheet.Cells[5, 7] = DateTime.Now.ToString("hh.mm.ss tt");

                xlRange = xlWorkSheet.Range[xlWorkSheet.Cells[4, 7], xlWorkSheet.Cells[5, 7]];
                xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;
                xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                int _detailrow = 0;

                for (int _employee = 0; _employee < _ListEmployee.Count; _employee++)
                {
                    decimal _subtotal = 0;

                    xlRange = (Excel.Range)xlWorkSheet.Rows[(8 + _employee) + _detailrow];
                    xlRange.Insert();

                    //font bold
                    xlWorkSheet.Cells[(8 + _employee) + _detailrow, 1] = "Employee : " + _ListEmployee[_employee];
                    xlWorkSheet.Range[xlWorkSheet.Cells[(8 + _employee) + _detailrow, 1], xlWorkSheet.Cells[(8 + _employee) + _detailrow, 7]].Merge();

                    xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, 1];
                    xlRange.Font.Bold = true;
                    xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                    xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                    _detailrow += 1;

                    foreach (qryAdvancesReport _detail in _ListqryAdvancesReport.Where(a => a.EmpName == _ListEmployee[_employee]).ToList())
                    {
                        xlRange = (Excel.Range)xlWorkSheet.Rows[(8 + _employee) + _detailrow];
                        xlRange.Insert();

                        PropertyDescriptorCollection props = TypeDescriptor.GetProperties(typeof(qryAdvancesReport));

                        for (int i = 0; i < props.Count - 2; i++)
                        {
                            if (props[i + 2].Name == "Amount")
                            {
                                
                                //string _test = props[i + 2].GetValue(_detail).ToString();
                                //decimal _decimaltest = Convert.ToDecimal(_test);

                                xlWorkSheet.Cells[(8 + _employee) + _detailrow, i + 1] = props[i + 2].GetValue(_detail).ToString();

                                xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, i + 1];
                                xlRange.Font.Bold = false;
                                xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;
                                xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                                xlRange.NumberFormat = "#,###,###.00;(#,###,###.00)";
                            }
                            else
                            {
                                xlWorkSheet.Cells[(8 + _employee) + _detailrow, i + 1] = props[i + 2].GetValue(_detail).ToString();

                                xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, i + 1];
                                xlRange.Font.Bold = false;
                                xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                                xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                                if (props[i + 2].Name == "TransactionDate")
                                {
                                    xlRange.NumberFormat = "MM/dd/yyyy";
                                }
                            }
                        }

                        _subtotal += _detail.Amount;
                        _detailrow += 1;
                    }


                    //space for subtotal
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(8 + _employee) + _detailrow];
                    xlRange.Insert();
                    _detailrow += 1;
                    xlRange = (Excel.Range)xlWorkSheet.Rows[(8 + _employee) + _detailrow];
                    xlRange.Insert();

                    xlWorkSheet.Cells[(8 + _employee) + _detailrow, 4] = "Sub total :";
                    xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, 4];
                    xlRange.Font.Bold = false;
                    xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                    xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                    xlWorkSheet.Cells[(8 + _employee) + _detailrow, 6] = _subtotal.ToString("N2");
                    xlRange = xlWorkSheet.Cells[(8 + _employee) + _detailrow, 6];
                    xlRange.Font.Bold = false;
                    xlRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;
                    xlRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                    xlRange.Borders[Excel.XlBordersIndex.xlEdgeTop].Weight = Excel.XlBorderWeight.xlThin;
                    xlRange.Borders[Excel.XlBordersIndex.xlEdgeBottom].Weight = Excel.XlBorderWeight.xlThin;
                }

                xlWorkSheet.Columns.AutoFit();

                for (int _col = 0; _col < 7; _col++)
                {
                    xlRange = xlWorkSheet.Cells[1, _col + 1];
                    xlRange.ColumnWidth = xlRange.ColumnWidth + 2;
                }

                xlWorkSheet.PageSetup.Zoom = false;
                xlWorkSheet.PageSetup.FitToPagesWide = 1;
                //xlWorkSheet.PageSetup.LeftMargin = 1;
                //xlWorkSheet.PageSetup.TopMargin = 1;
                //xlWorkSheet.PageSetup.RightMargin = 1;
                //xlWorkSheet.PageSetup.BottomMargin = 1;
                xlWorkSheet.PageSetup.CenterHorizontally = true;
                xlWorkBook.Save();
                xlApp.Visible = true;

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Exporting Advances Report to XLS ...";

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

        private void ReleaseComObject()
        {
            Marshal.ReleaseComObject(xlWorkSheet);
            Marshal.ReleaseComObject(xlWorkBook);
            Marshal.ReleaseComObject(xlApp);
        }
    }
}
