using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroPanelSlide.Panels;
using SPASv1.Utilities;
using Transitions;
using System.IO;
using MetroFramework;
using SPASv1.Forms.ActionFrm;
using SPASv1.Presentation.Interfaces;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using MaterialSkin.Controls;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Data.OleDb;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.VisualBasic;
using System.Collections.Generic;
using System;
using CrystalDecisions.CrystalReports.Engine;
using SPASv1.Reports;
using CrystalDecisions.Shared;
using System.Configuration;


namespace SPASv1.Forms.AP
{
    public partial class pnlWitholdingTaxReport : pnlSlider, IWitholdingTaxReportView, IReport
    { 
        #region Private Member Variables

        Utility _Utility;
        WitholdingTaxReportPresenter _WitholdingTaxReportPresenter;

        private frmMessageBox _MsgBox = new frmMessageBox();
        public ReportDocument _RptDoc;
        private bool _success;
        private bool _isSuccess;
        private bool _CanUpdate;
        private bool _CanPrint;

        private string _SelectedInvoiceTax;
        private string _WindowName = string.Empty;
        private string _ReportName = string.Empty;
        private string _SelectionFormula = string.Empty; 

        private object objLookUp;

        DataTable _FormulaFields = new DataTable();

        private IList<qryTaxListingReport> _qryTaxListingReport;

        private List<string> _PrintedInvoiceList;

        #endregion

        public pnlWitholdingTaxReport(Form owner)
            : base(owner)
        {
            _Utility = new Utility();
            _WitholdingTaxReportPresenter = new WitholdingTaxReportPresenter(this);
            InitializeComponent();
            this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();
            StartingState();
            LoadReferences();
            _RptDoc = new ReportDocument();
        }

        private void StartingState()
        {
            //TaxListing_btnPrint.Enabled = false;
            //_Utility.GetStartDateEndDate(ref TaxListing_dtpStartDate,ref TaxListing_dtpEndDate);
            TaxListing_dtpStartDate.Value = DateTime.Now;
            TaxListing_dtpEndDate.Value = DateTime.Now;
        }

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            _success = e.Success;

            if (e.Success == false)
            {
                _MsgBox.NotifyInterface(this.Text, e.Message, frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                //MetroMessageBox.Show(this, e.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                _MsgBox.NotifyInterface(this.Text, e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                //MetroMessageBox.Show(this, e.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            _isSuccess = e.Success;
        }

        public void LoadReferences()
        {
            _WitholdingTaxReportPresenter.readClassIDs();
            _WitholdingTaxReportPresenter.readUsers();
        }

        public IList<RefPaymentRequestType> RefPaymentRequestType
        {
            set
            {
                RefPaymentRequestType _RefPaymentRequestType = new RefPaymentRequestType();
                _RefPaymentRequestType.RequestDesc = "ALL";
                value.Add(_RefPaymentRequestType);
                TaxListing_CmbClassIDList.DisplayMember = "RequestDesc";
                TaxListing_CmbClassIDList.ValueMember = "RequestType";
                TaxListing_CmbClassIDList.DataSource = value.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).OrderBy(x => x.RequestDesc).ToList();
                //Listing_CmbClassID.SelectedIndex = -1;
            }
        }

        private void TaxListing_btnLookUp_Click(object sender, System.EventArgs e)
        {
            objLookUp = "TAX INVOICE LIST";
            if (!string.IsNullOrEmpty(TaxListing_CmbClassIDList.Text) && !BGW_LookUp.IsBusy)
            {
                Cursor.Current = Cursors.WaitCursor;
                BGW_LookUp.RunWorkerAsync();
            }
        }

        private void BGW_LookUp_DoWork(object sender, DoWorkEventArgs e)
        {
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {

                    case "TAX INVOICE LIST":
                        {
                            //_WitholdingTaxReportPresenter.GetInvoiceTaxInfoList();
                        }
                        break;
                }
            }
        }

        private void BGW_LookUp_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString())
                {

                    case "TAX INVOICE LIST":
                        {
                            ShowTaxInvoiceList();
                        }
                        break;
                }
            }
        }

        private void ShowTaxInvoiceList()
        {
            if (TaxListing_CmbClassIDList.Text == "ALL")
            {
                _qryTaxListingReport = _qryTaxListingReport.Where(Details => Details.FirstName == TaxListing_cmbUsers.Text 
                                                        && Details.InvoiceDate.Date >= TaxListing_dtpStartDate.Value.Date
                                                        && Details.InvoiceDate.Date <= TaxListing_dtpEndDate.Value.Date).ToList();
                //if (_qryPaymentListingList.Count > 0)
                ////{
                //DataTable dt = _Utility.ToDataTable<qryTaxListingReport>(_qryTaxListingReport);
                //TaxListing_DgvTaxInvoiceList.DataSource = dt;
            }
            else
            {
                _qryTaxListingReport = _qryTaxListingReport.Where(Details => Details.FirstName == TaxListing_cmbUsers.Text 
                                                       && Details.InvoiceDate.Date >= TaxListing_dtpStartDate.Value.Date
                                                       && Details.InvoiceDate.Date <= TaxListing_dtpEndDate.Value.Date
                                                       && Details.ClassID == Convert.ToInt32(TaxListing_CmbClassIDList.SelectedValue)).ToList();
                //if (_qryPaymentListingList.Count > 0)
                //{
                //DataTable dt = _Utility.ToDataTable<qryTaxListingReport>(_qryTaxListingReport);
                //TaxListing_DgvTaxInvoiceList.DataSource = dt;
                //}
            }

            DataTable dt = _Utility.ToDataTable<qryTaxListingReport>(_qryTaxListingReport);
            TaxListing_DgvTaxInvoiceList.DataSource = dt;
        }

        #region Tax Listing



        #endregion


        public IList<qryTaxListingReport> qryTaxListingReport
        {
            get { return _qryTaxListingReport; }
            set { _qryTaxListingReport = value; }
        }

        private void TaxListing_DgvTaxInvoiceList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref TaxListing_DgvTaxInvoiceList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)TaxListing_DgvTaxInvoiceList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkTaxListing_Main").ToUpper()).FirstOrDefault()).Checked =
               TaxListing_DgvTaxInvoiceList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == TaxListing_DgvTaxInvoiceList.RowCount;
        }

        private void TaxListing_DgvTaxInvoiceList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //CheckedInvoice(ref TaxListing_DgvTaxInvoiceList, e);
        }

        private void TaxListing_DgvTaxInvoiceList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            hide = new int[] 
                            {
                              2,3,4,10,11,12,13
                            };
            _Utility.FormatDataGridView(ref TaxListing_DgvTaxInvoiceList, true, true, true, hide);
            _Utility.AddSelectAllToDgv(TaxListing_DgvTaxInvoiceList, "ChkTaxListing_Main");
        }

        private void TaxListing_DgvTaxInvoiceList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(TaxListing_DgvTaxInvoiceList, "ChkTaxListing_Main");
        }

        private void TaxListing_btnPrint_Click(object sender, EventArgs e)
        {
            //bool _CreateReport = false;
            if (_Utility.DgvHasChecked(TaxListing_DgvTaxInvoiceList))
            {
                _PrintedInvoiceList = new List<string>();
                for (int i = 0; i < TaxListing_DgvTaxInvoiceList.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(TaxListing_DgvTaxInvoiceList.Rows[i].Cells[0].Value) == true && TaxListing_DgvTaxInvoiceList.Rows[i].Cells[0].Value != "YES")
                    {
                        _PrintedInvoiceList.Add(TaxListing_DgvTaxInvoiceList.Rows[i].Cells["InvoiceNo"].Value.ToString());
                        //if (!string.IsNullOrEmpty(_SelectedInvoiceTax))
                        //{
                        //    _SelectedInvoiceTax += ','+ TaxListing_DgvTaxInvoiceList.Rows[i].Cells["InvoiceNo"].Value.ToString();
                        //}
                        //else
                        //{
                        //    _SelectedInvoiceTax = TaxListing_DgvTaxInvoiceList.Rows[i].Cells["InvoiceNo"].Value.ToString();
                        //}
                        //_CreateReport = true;
                    }
                }
                //switch (_CreateReport)
                //{
                //    case true:
                _WitholdingTaxReportPresenter.CheckInvoicePrinted(); // Check the authorization by empid and empcode, then return the invoice list that is not printed and printed.
                switch (_CanPrint)
                {
                    case true:

                        _WitholdingTaxReportPresenter.GetInvoiceToPrint();
                        _WitholdingTaxReportPresenter.GetWitholdingTaxReport();
                        frmReportViewer reportViewer = new frmReportViewer(this);
                        reportViewer.Show();
                        _WitholdingTaxReportPresenter.InsertPrintedInvoice();
                        TaxListing_btnLookUp_Click(sender,e);
                        break;

                    case false:
                        break;
                }
            }
                //_WitholdingTaxReportPresenter.Update
            //        break;
            //}

            _SelectedInvoiceTax = string.Empty;
        }

        public string SelectedInvoiceTax
        {
            get { return _SelectedInvoiceTax.Trim().TrimStart().TrimEnd(); }
            set { _SelectedInvoiceTax = value.Trim().TrimStart().TrimEnd(); }
        }

        public ReportDocument RptDoc
        {
            get 
            {
                return _RptDoc;
            }
            set 
            {
                _RptDoc = value;
            }
        }

        public string WindowName
        {
            get
            {
                return _WindowName;
            }
            set
            {
                _WindowName = value;
            }
        }

        public string ReportName
        {
            get
            {
                return _ReportName;
            }
            set
            {
                _ReportName = value;
            }
        }

        public string SelectionFormula
        {
            get
            {
                return _SelectionFormula;
            }
            set
            {
                _SelectionFormula = value;
            }
        }

        public DataTable FormulaFields
        {
            get
            {
                return _FormulaFields;
            }
            set
            {
                _FormulaFields = value;
            }
        } 

        public TblUser User
        {
            get { return GlobalVar.TblUser; }
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            if (btnbk1.Enabled != false)
            {
                this.swipe(false);
            }
        }


        List<string> IWitholdingTaxReportView._PrintedInvoiceList
        {
            get
            {
                return _PrintedInvoiceList;
            }
            set
            {
                _PrintedInvoiceList = value;
            }
        }


        public bool CanPrint
        {
            set { _CanPrint = value; }
        }

        private void TaxListing_btnClear_Click(object sender, EventArgs e)
        {
            _Utility.Clear(pnl_DgvWitHoldingTaxList);

        }

        public List<string> UsersList
        {
            set { TaxListing_cmbUsers.DataSource = value; }
        }


        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        private void metroLink3_Click(object sender, EventArgs e)
        {
            this.minimize();
        }


        public DataTable ParameterFields
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }
    }
}
 