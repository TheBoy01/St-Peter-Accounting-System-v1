using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Presentation.Interfaces;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using SPASv1.Forms.ActionFrm;
using SPASv1.Utilities;
using CrystalDecisions.Shared;
using System.IO;

namespace SPASv1.Forms
{
    public partial class frmReportViewer : Form
    {
        private IReport IReport;
        private ReportDocument reportDocument;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private string ReportPath = ConfigurationManager.AppSettings.Get("SPASv1_ReportPath");
        private string Testing_ReportPath = ConfigurationManager.AppSettings.Get("SPASv1_ReportPath_Testing");
        private string DatabaseUserName = ConfigurationManager.AppSettings.Get("Id");
        private string DatabasePassword = ConfigurationManager.AppSettings.Get("Password");
        private string Server = ConfigurationManager.AppSettings.Get("Server");
        private string Database = GlobalVar.RefCompany.CompanyCode; //ConfigurationManager.AppSettings.Get("Database");

        public frmReportViewer(IReport IReport)
        {
            InitializeComponent();
            reportDocument = new ReportDocument();
            this.IReport = IReport;
            this.Text = IReport.WindowName; switch (IReport.WindowName.ToUpper())
            {
                case "CHECK":
                case "VOUCHER":
                    this.CrystalReportViewer.AllowedExportFormats = 3;
                    break;
            }
        }

        private void frmReportViewer_Load(object sender, EventArgs e)
        {
            picLoading.Visible = true;
            this.LoadReport();
            //this.LoadReportVINCE();
        }

        //private void LoadReportVINCE()
        //{
        //    Tables _CrTables;
        //    TableLogOnInfo _CrTbLogInfo = new TableLogOnInfo();
        //    ConnectionInfo _CrConnection = new ConnectionInfo();

        //    reportDocument = new ReportDocument();
        //    reportDocument.Load(ReportPath + IReport.ReportName);

        //    _CrConnection.ServerName = "SPASv1";
        //    _CrConnection.DatabaseName = this.Database;
        //    _CrConnection.UserID = this.DatabaseUserName;
        //    _CrConnection.Password = this.DatabasePassword;

        //    _CrTables = reportDocument.Database.Tables;

        //    foreach (Table _tbl in _CrTables)
        //    {
        //        _CrTbLogInfo = _tbl.LogOnInfo;
        //        _CrTbLogInfo.ConnectionInfo = _CrConnection;
        //        _tbl.ApplyLogOnInfo(_CrTbLogInfo);
        //    }

        //    this.SetSelectionFormula();
        //    this.SetFormulFields();
        //    this.SetParameterFields();

        //    CrystalReportViewer.ReportSource = reportDocument;
        //    CrystalReportViewer.Refresh();
        //    //CrystalReportViewer.RefreshReport();
        //    CrystalReportViewer.Show();
        //    picLoading.Visible = false;
        //}

        private void LoadReport()
        {
            try
            {
                //reportDocument.Load(ReportPath + IReport.ReportName);
                //reportDocument.Refresh();
                ////reportDocument.SetDatabaseLogon(this.DatabaseUserName, this.DatabasePassword);
                //reportDocument.SetDatabaseLogon(this.DatabaseUserName, this.DatabasePassword, this.Server, this.Database);
                //this.SetSelectionFormula();
                //this.SetFormulFields();
                //this.SetParameterFields();
                //CrystalReportViewer.ReportSource = reportDocument;
                //CrystalReportViewer.Show();
                //picLoading.Visible = false;


                //reportDocument.Load(ReportPath + IReport.ReportName);
                //reportDocument.Refresh();
                //reportDocument.SetDatabaseLogon(this.DatabaseUserName, this.DatabasePassword);
                //reportDocument.SetDatabaseLogon(this.DatabaseUserName, this.DatabasePassword, this.Server, this.Database);
                //this.SetSelectionFormula();
                //this.SetFormulFields();
                //this.SetParameterFields();
                //CrystalReportViewer.ReportSource = reportDocument;

                //CrystalReportViewer.Show();
                //picLoading.Visible = false;
                Tables _CrTables;
                TableLogOnInfo _CrTbLogInfo = new TableLogOnInfo();
                ConnectionInfo _CrConnection = new ConnectionInfo();

                reportDocument = new ReportDocument();
                if (GlobalVar.RefCompany.CompanyCode == "TSPLP")
                {
                    reportDocument.Load(Testing_ReportPath + IReport.ReportName);
                }
                else
                {
                    reportDocument.Load(ReportPath + IReport.ReportName);
                }

                _CrConnection.ServerName = "SPASv1";
                _CrConnection.DatabaseName = this.Database;
                _CrConnection.UserID = this.DatabaseUserName;
                _CrConnection.Password = this.DatabasePassword;

                _CrTables = reportDocument.Database.Tables;

                foreach (Table _tbl in _CrTables)
                {
                    _CrTbLogInfo = _tbl.LogOnInfo;
                    _CrTbLogInfo.ConnectionInfo = _CrConnection;
                    _tbl.ApplyLogOnInfo(_CrTbLogInfo);
                }

                this.SetSelectionFormula();
                this.SetFormulFields();
                this.SetParameterFields();

                CrystalReportViewer.ReportSource = reportDocument;
                CrystalReportViewer.Refresh();
                //CrystalReportViewer.RefreshReport();
                CrystalReportViewer.Show();
                picLoading.Visible = false;
            }
            catch (Exception ex)
            {
                _MsgBox.NotifyInterface("REPORT | ERROR", ex.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        public void ExportToFileFormat(string ReportPath, ExportFormatType ExportFormat)
        {
            this.Cursor = Cursors.WaitCursor;
            int FileNameIndex = 0;
            string _OrigPath = ReportPath;

            while (File.Exists(ReportPath))
            {
                FileNameIndex += 1;
                ReportPath = "";
                ReportPath = _OrigPath.Insert(_OrigPath.LastIndexOf('.'), "(" + FileNameIndex + ")");
            }

            this.LoadReport();
            reportDocument.ExportToDisk(ExportFormat, ReportPath);
            System.Diagnostics.Process.Start(ReportPath);
            this.Cursor = Cursors.Arrow;
        }

        public void DownloadToTXT(string ReportPath)
        {
            this.Cursor = Cursors.WaitCursor;
            int FileNameIndex = 0;
            string _OrigPath = ReportPath;

            while (File.Exists(ReportPath))
            {
                FileNameIndex += 1;
                ReportPath = "";
                ReportPath = _OrigPath.Insert(_OrigPath.LastIndexOf('.'), "(" + FileNameIndex + ")");
            }

            this.LoadReport();
            ExportOptions CrExportOptions;
            DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            TextFormatOptions CrFormatTypeOptions = new TextFormatOptions();
            CrDiskFileDestinationOptions.DiskFileName = ReportPath;
            CrExportOptions = reportDocument.ExportOptions;
            {
                CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                CrExportOptions.ExportFormatType = ExportFormatType.Text;
                CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                CrExportOptions.FormatOptions = CrFormatTypeOptions;
            }

            reportDocument.Export();
            System.Diagnostics.Process.Start(ReportPath);
            this.Cursor = Cursors.Arrow;
        }

        public void DownloadToCSV(string ReportPath)
        {
            this.Cursor = Cursors.WaitCursor;
            int FileNameIndex = 0;
            string _OrigPath = ReportPath;

            while (File.Exists(ReportPath))
            {
                FileNameIndex += 1;
                ReportPath = "";
                ReportPath = _OrigPath.Insert(_OrigPath.LastIndexOf('.'), "(" + FileNameIndex + ")");
            }

            this.LoadReport();
            ExportOptions CrExportOptions;
            DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            CharacterSeparatedValuesFormatOptions CrFormatTypeOptions = new CharacterSeparatedValuesFormatOptions();
            CrDiskFileDestinationOptions.DiskFileName = ReportPath;
            CrExportOptions = reportDocument.ExportOptions;
            {
                CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                CrExportOptions.ExportFormatType = ExportFormatType.CharacterSeparatedValues;
                CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                CrExportOptions.FormatOptions = CrFormatTypeOptions;
            }

            reportDocument.Export();
            System.Diagnostics.Process.Start(ReportPath);
            this.Cursor = Cursors.Arrow;
        }

        public int getTotalPage()
        {
            int _TotalPage = 0;

            CrystalReportViewer.ShowLastPage();
            _TotalPage = CrystalReportViewer.GetCurrentPageNumber();
            CrystalReportViewer.ShowNthPage(1);

            return _TotalPage;
        }

        public void DownloadToExcel(string ReportPath)
        {
            this.Cursor = Cursors.WaitCursor;
            int FileNameIndex = 0;
            string _OrigPath = ReportPath;

            while (File.Exists(ReportPath))
            {
                FileNameIndex += 1;
                ReportPath = "";
                ReportPath = _OrigPath.Insert(_OrigPath.LastIndexOf('.'), "(" + FileNameIndex + ")");
            }

            this.LoadReport();
            ExportOptions CrExportOptions;
            DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            ExcelFormatOptions CrFormatTypeOptions = new ExcelFormatOptions();
            CrDiskFileDestinationOptions.DiskFileName = ReportPath;
            CrExportOptions = reportDocument.ExportOptions;
            {
                CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                CrExportOptions.ExportFormatType = ExportFormatType.ExcelWorkbook;
                CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                CrExportOptions.FormatOptions = CrFormatTypeOptions;
            }

            reportDocument.Export();
            //System.Diagnostics.Process.Start(ReportPath);
            this.Cursor = Cursors.Arrow;
        }

        public void DownloadToPDFReport(string _ReportPath)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                int FileNameIndex = 0;
                string _OrigPath = _ReportPath;

                while (File.Exists(_ReportPath))
                {
                    FileNameIndex += 1;
                    _ReportPath = "";
                    _ReportPath = _OrigPath.Insert(_OrigPath.LastIndexOf('.'), "(" + FileNameIndex + ")");
                }

                this.LoadReport();
                ExportOptions CrExportOptions;
                DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
                CrDiskFileDestinationOptions.DiskFileName = _ReportPath;
                CrExportOptions = reportDocument.ExportOptions;
                {
                    CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
                    CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
                    CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
                    CrExportOptions.FormatOptions = CrFormatTypeOptions;
                }

                reportDocument.Export();
                System.Diagnostics.Process.Start(_ReportPath);
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                _MsgBox.NotifyInterface("REPORT | ERROR", ex.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        private void SetSelectionFormula()
        {
            if (IReport.SelectionFormula != string.Empty && IReport.SelectionFormula != null)
            {
                reportDocument.RecordSelectionFormula = IReport.SelectionFormula;
            }
        }

        private void SetFormulFields()
        {
            if (IReport.FormulaFields != null)
            {
                //foreach (DataRow _row in IReport.FormulaFields.Rows)
                //{
                //    reportDocument.DataDefinition.FormulaFields[_row[0].ToString()].Text = "'" + _row[1].ToString() + "'";
                //}

                for (int i = 0; i <= IReport.FormulaFields.Rows.Count - 1; i++)
                {
                    if (IReport.FormulaFields.Rows[i][2].ToString() != "string")
                    {
                        reportDocument.DataDefinition.FormulaFields[IReport.FormulaFields.Rows[i][0].ToString()].Text = "" + IReport.FormulaFields.Rows[i][1] + "";
                    }
                    else
                    {
                        reportDocument.DataDefinition.FormulaFields[IReport.FormulaFields.Rows[i][0].ToString()].Text = "'" + IReport.FormulaFields.Rows[i][1].ToString() + "'";
                    }
                }
            }

        }


        private void SetParameterFields()
        {
            if (IReport.ParameterFields != null)
            {
                reportDocument.Refresh();

                //ParameterFields parameterFields = new ParameterFields();

                foreach (DataRow _row in IReport.ParameterFields.Rows)
                {
                    //try
                    //{
                    //    ParameterField parameterField = new ParameterField();
                    //    ParameterDiscreteValue parameterValue = new ParameterDiscreteValue();

                    //    parameterField.Name = _row[0].ToString();
                    //    parameterValue.Value = _row[1].ToString(); // Replace this with your desired parameter value
                    //    parameterField.CurrentValues.Add(parameterValue);

                    //    parameterFields.Add(parameterField);

                    reportDocument.SetParameterValue(_row[0].ToString(), _row[1].ToString());
                    //}
                    //catch (Exception)
                    //{

                    //    throw;
                    //}
                }

                //reportDocument.ParameterFields.Add(parameterFields);
                //for (int i = 0; i < IReport.ParameterFields.Rows.Count; i++)
                //{
                //    reportDocument.SetParameterValue(IReport.ParameterFields.Rows[i][0].ToString(), IReport.ParameterFields.Rows[i][1].ToString());
                //}
            }

        }

        private void SetDatabaseLogOn()
        {
            reportDocument.SetDatabaseLogon(this.DatabaseUserName, this.DatabasePassword, this.Server, this.Database);
        }

    }
}
