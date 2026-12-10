using System;
using System.Collections.Generic;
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
using Microsoft.VisualBasic;
using System.Configuration;
using SPASv1.Forms.AR;
using Uploadingv5.Repository.Connection;

namespace SPASv1.Forms.AP
{
    public partial class pnlPaymentMaintenance : pnlSlider, IPaymentMaintenanceView
    {
        #region Private Member Variables

        private string ICR_ServerPath_Uploads = Path.Combine(ConfigurationManager.AppSettings.Get("Payment_ICR_Upload"), GlobalVar.RefCompany.CompanyCode, "ICR Uploads\\");
        private string Daily_Issued_Checks_Template = ConfigurationManager.AppSettings.Get("Daily_Issued_Checks_Template");
        private string Daily_Issued_Checks_SavePath = ConfigurationManager.AppSettings.Get("Daily_Issued_Checks_SavePath"); 
        private string LoaderTemplate_Path = Path.Combine(ConfigurationManager.AppSettings.Get("LoaderTemplate_Path"), GlobalVar.RefCompany.CompanyCode);
        private string APV_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("APV_LoaderTemplate_Path");
        private string _NewTabSelected_PaymentNo;

        private Form _owner;
        Utility _Utility;
        PaymentMaintenancePresenter _PaymentMaintenancePresenter;
        Encryption _Encryption;

        private DataTable _ICR_Excel_Details;

        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;

        private IList<qryPaymentTypeBankAccounts> _qryPaymentTypeBankAccounts;
        private IList<qryPaymentsList> _qryPaymentsList;
        private IList<qryICRCheckNoList> _qryICRCheckNoList;
        private IList<qryICR_Uploading_Result> _qryICR_Uploading_Result;
        private IList<qryICR_DailySummary> _qryICR_DailySummary;
        private qryCNAuthorizationAccount _qryCNAuthorizationAccount;
        private qryAdvisePaymentListCriteria _qryAdvisePaymentListCriteria;
        private IList<qryAdvisePaymentList> _qryAdvisePaymentList;
        private IList<qryAdvisePaymentList> _SelectedAdviseList;
        private List<string> _IncompletePaymentNoList;

        private List<string> Success_ICR;
        private List<string> Failed_ICR;

        private qryPaymentMaintenanceCriteria _qryPaymentMaintenanceCriteria;
        private qryICR_DailySummaryCriteria _qryICR_DailySummaryCriteria;

        private object objLookUp;
        private object LookUp_ShrtCt;
        private object objPosting;
        private object objUpload;

        private bool _Posting_IsMISPSelected;
        private bool _success;
        private bool _isSuccess;
        private bool _IsReadyToUpload;
        private bool _CanUpload;
        private bool _CanPost;
        private bool _CanPrint;
        private bool _IsAuthorizedCN;
        private bool _IsCIB;
        private bool _IsSuccessAdvise;
        private bool _CanSendAvise;

        private string _PaymentStat;
        private string _RequestStat;
        private string _SelectedBatchNo;
        private string _SelectedPaymentNo;
        private string _ICR_PaymentNo;
        private string _ExcelFile;
        private string _BankCode;
        private string _CIBCheckNo;

        private int _LoadingValue;
        private int _UploadValue;

        private DateTime _PostingDate;
        private DateTime _NewTab_SelectedPaymentDate;

        private List<string> _SelectedPaymentList = new List<string>();

        private frmDeleteBox _frmDeleteBox = new frmDeleteBox();

        #endregion


        public pnlPaymentMaintenance(Form owner)
            : base(owner)
        {
            InitializeComponent();
            _owner = owner;
            //this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();
            SendAdvise_dgvPaymentList.AutoGenerateColumns = false;
        }

        private void pnlPaymentMaintenance_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _Encryption = new Encryption();
            _PaymentMaintenancePresenter = new PaymentMaintenancePresenter(this);
            LoadReferences();

        }

        private void LoadReferences()
        {
            //Posting_pnlSearchByBatch.Height = 0;
            _Utility.GetStartDateEndDate(ref Posting_dtpStartDate, ref Posting_dtpEndDate);
            _PaymentMaintenancePresenter.GetTypeOfPayment();
            _Utility.GetStartDateEndDate(ref SendAdvise_dtpStartDate, ref SendAdvise_dtpEndDate);
            SendAdvise_pnlSearchAPVNo.Height = 0;
            SendAdvise_pnlBatchList.Height = 0;
            SendAdvise_lblListInfo.Visible = false;
            SendAdvise_cmbAdviseType.SelectedIndex = 0;
            //_PaymentMaintenancePresenter.readCompanyPaymentsBankAccounts(); 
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

        #region Posting

        private void Posting_cmbSearchBy_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return;
            }
            ////Posting_dgv_InvoicePosting.Hide();
            //if (Posting_dgv_InvoicePosting.Columns != null)
            //{
            //    Posting_dgv_InvoicePosting.Columns.RemoveAt(0);
            //}

            //Posting_dgv_InvoicePosting.Columns.Clear();
            Posting_dgv_PaymentPosting.DataSource = null;
            //lblTotalChecked.Text = "0";
            //lblTotalInvoice.Text = "0";
        }

        private void BGWorker_LookUp_DoWork(object sender, DoWorkEventArgs e)
        {
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {
                    case "GET TYPE OF PAYMENT LIST FOR POSTING":
                        {
                            _PaymentMaintenancePresenter.GetFOPListByDate();
                        }
                        break;

                    case "SEARCH PAYMENT FOR POSTING":
                        //case "POSTING PAYMENT NO":
                        {
                            _PaymentMaintenancePresenter.GetPaymentsList_ForPosting();
                        }
                        break;
                    case "READ ICR EXCEL":
                        {
                            _PaymentMaintenancePresenter.Read_ICR_Excel();
                        }
                        break;
                    //case "CIB INVALID PAYMENT":
                    //    {
                    //        _PaymentMaintenancePresenter.GetUnpostedCIBList();
                    //    }
                    //    break;
                    case "GET PAYMENT LIST FOR ADVISE":
                        {
                            _PaymentMaintenancePresenter.GetPaymentListForSendingAdvise();
                        }
                        break;
                }
            }
        }

        private void BGWorker_LookUp_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (objLookUp.ToString().ToUpper())
            {
                default:

                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                    break;

                //_Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                //break;

                //default:
                //    //lbl_Loading.Text = Convert.ToString(e.ProgressPercentage);
                //    //lblBatchUploadStat.Text = Convert.ToString(e.UserState + " " + e.ProgressPercentage + "%");
                //    break;
            }
        }

        private void BGWorker_LookUp_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {
                    case "GET TYPE OF PAYMENT LIST FOR POSTING":
                        {
                            //Posting_cmbTOP.DataSource = _qryPaymentTypeBankAccounts.OrderBy(x => x.PaymentType).OrderBy(x => x.PaymentType).ToList();
                            //Posting_cmbTOP.ValueMember = "PaymentType";
                            //Posting_cmbTOP.DisplayMember = "PaymentType";
                            //Posting_cmbTOP.SelectedIndex = -1;
                        }
                        break;
                    case "SEARCH PAYMENT FOR POSTING":
                        {
                            Posting_dgv_PaymentPosting.DataSource = null;
                            Posting_dgv_PaymentPosting.DataSource = _Utility.ToDataTable<qryPaymentsList>
                                (_qryPaymentsList.ToList());
                            Posting_lblTotalAmount.Text = _qryPaymentsList.Sum(a => a.PaymentAmount).ToString("N2");
                            int[] hide = new int[] { };
                            //hide = new int[] 
                            //                {
                            //                   8,9 
                            //                };
                            _Utility.FormatDataGridView(ref Posting_dgv_PaymentPosting, true, true, true, hide);
                            _Utility.AddSelectAllToDgv(Posting_dgv_PaymentPosting, "ChkPaymentPosting_Main");

                        }
                        break;
                    case "PAYMENTS LIST BY BATCH":
                        {
                            if (_qryPaymentsList.Count <= 0)
                            {
                                return;
                            }
                            //Posting_cmbSearchBatchNo.DataSource = _qryPaymentsList.Select(a => a.BatchNo).Distinct().ToList();
                            //Posting_cmbSearchBatchNo.CreateControl();
                            //Posting_cmbSearchBatchNo.SelectedIndex = -1;
                            //Posting_dgv_PaymentPosting.DataSource = null;
                        }
                        break;

                    case "GET PAYMENT LIST FOR ADVISE":
                        {
                            _Loading.LoadingUpdate(100, "Finish");
                            if (_qryAdvisePaymentList == null || _qryAdvisePaymentList.Count <= 0)
                            {
                                return;
                            }
                            SendAdvise_cmbBatchFrom.DataSource = _qryAdvisePaymentList.OrderBy(a => a.BatchNo).Select(x => x.BatchNo).Distinct().ToList();
                            SendAdvise_cmbBatchTo.DataSource = _qryAdvisePaymentList.OrderBy(a => a.BatchNo).Select(x => x.BatchNo).Distinct().ToList();
                            PanelAnimation.ShowAnimation(SendAdvise_pnlBatchList, 35);
                            //SendAdvise_cmbDgvCol.DisplayMember = "Display";
                            //SendAdvise_cmbDgvCol.ValueMember = "Value";
                            //SendAdvise_cmbDgvCol.DataSource = SendAdvise_dgvPaymentList.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText)).Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();
                        }
                        break;

                    //case "PAYMENTS LIST BY BATCH":
                    //    {
                    //        Posting_cmbSearchBatchNo.DataSource = _qryPaymentsListByBatch.Select(a => a.BatchNo).ToList();
                    //        Posting_cmbSearchBatchNo.CreateControl();
                    //        Posting_cmbSearchBatchNo.SelectedIndex = -1;
                    //        DataTable dt = _Utility.ToDataTable<qryPaymentsListByBatch>(_qryPaymentsListByBatch.ToList());
                    //        Posting_dgv_PaymentPosting.DataSource = dt;
                    //        HidePostingPanel();
                    //        Posting_pnlSearchByBatch.Dock = DockStyle.Top;
                    //        PanelAnimation.ShowAnimation(Posting_pnlSearchByBatch, 35);
                    //    }
                    //    break;
                    //case "CIB INVALID PAYMENT":
                    //    {
                    //        SendAdvise_dgvPaymentList.Columns.Clear();
                    //        SendAdvise_dgvPaymentList.Refresh();
                    //        DataTable dt = _Utility.ToDataTable<qryPostedInvoiceList>(_qryCIBList);
                    //        SendAdvise_dgvPaymentList.DataSource = dt;
                    //        if (SendAdvise_dgvPaymentList.Height > 1)
                    //        {
                    //            PanelAnimation.HideAnimation(SendAdvise_pnlSearchAPVNo);
                    //            SendAdvise_txtAPVNo.Text = ""; 
                    //        }

                    //        int[] hide = new int[] { };
                    //        //hide = new int[] 
                    //        //                {
                    //        //                   8,9 
                    //        //                };
                    //        _Utility.FormatDataGridView(ref SendAdvise_dgvPaymentList, true, true, true, hide);
                    //        _Utility.AddSelectAllToDgv(SendAdvise_dgvPaymentList, "ChkPaymentCIB_Main");

                    //        //Transmittal_lblTotalRows.Text = _qryPostedInvoiceList.Count.ToString("N");
                    //        //Transmittal_lblTotalAmount.Text = _qryPostedInvoiceList.Sum(a => a.AmountDue).ToString("N2");
                    //        //Transmittal_lblTotalAmountSelected.Text = "0.00";
                    //        //Transmittal_lblCountSelectedRow.Text = "0";
                    //        _Loading.LoadingUpdate(100, "Finish");
                    //    }
                    //break;
                }
            }
            Cursor.Current = Cursors.Default;
        }

        private void InvalidNotif_dgvPaymentList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //int[] hide = new int[] { };
            ////hide = new int[] 
            ////                {
            ////                   8,9 
            ////                };
            //_Utility.FormatDataGridView(ref InvalidNotif_dgvPaymentList, true, true, true, hide);
            //_Utility.AddSelectAllToDgv(InvalidNotif_dgvPaymentList, "ChkPaymentCIB_Main");

            SendAdvise_dgvPaymentList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            SendAdvise_dgvPaymentList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            SendAdvise_dgvPaymentList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void Posting_btn_SearchByDate_Click(object sender, EventArgs e)
        {

        }


        private void Posting_txtPaymentNo_KeyDown(object sender, KeyEventArgs e)
        {
            //switch (e.KeyCode)
            //{
            //    case Keys.Enter:
            //    case Keys.F2:
            //        if (ShowLoading_CheckWorker())
            //        {

            //            _qryPaymentMaintenanceCriteria = new qryPaymentMaintenanceCriteria();
            //            _qryPaymentMaintenanceCriteria.StarDate = Posting_dtpStartDate.Value;
            //            _qryPaymentMaintenanceCriteria.EndDate = Posting_dtpEndDate.Value;
            //            _qryPaymentMaintenanceCriteria.PaymentNo = Posting_txtPaymentNo.Text;
            //            _qryPaymentMaintenanceCriteria.FOP = "";
            //            objLookUp = "SEARCH PAYMENT FOR POSTING";
            //            Cursor.Current = Cursors.WaitCursor;
            //            BGWorker_LookUp.RunWorkerAsync();
            //        }
            //        break;
            //}
        }

        private void Posting_cmbSearchBatchNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //_PaymentPresenter.readPaymentsList(); 
            //_qryPaymentsList_Copy = _qryPaymentsList.Where(Details => Details.BatchNo == Posting_cmbSearchBatchNo.SelectedValue.ToString()).ToList();
            Posting_dgv_PaymentPosting.DataSource = _Utility.ToDataTable<qryPaymentsList>(_qryPaymentsList);
        }

        private void Posting_btn_Refresh_Click(object sender, EventArgs e)
        {
            //switch (Posting_cmbSearchBy.Text)
            //{
            //    case "Payment Date":
            //        PanelAnimation.HideAnimation(Posting_pnlSearchByDate);
            //        break; 
            //    case "Batch No.":
            //        PanelAnimation.HideAnimation(Posting_pnlSearchByBatch);
            //        break;
            //    case "FOP":
            //        PanelAnimation.HideAnimation(Posting_pnlSearchByFOP);
            //        break;

            //    //case "FOP":
            //    //    HidePanel();
            //    //    pnlSearchByDate.Dock = DockStyle.Top;
            //    //    PanelAnimation.ShowAnimation(pnlSearchByDate, 35);
            //    //    break;
            //}

            _Utility.Clear(PostingPanel);
            _Utility.GetStartDateEndDate(ref Posting_dtpStartDate, ref Posting_dtpEndDate);
            Posting_lblTotalAmount.Text = "0.00";
            Posting_lblTotalSelectedRows.Text = "0";
            _Utility.AddSelectAllToDgv(Posting_dgv_PaymentPosting, "ChkPaymentPosting_Main");
        }

        private void Posting_btnPost_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(Posting_dgv_PaymentPosting) && !BGWorker_Posting.IsBusy)
            {
                if (_MsgBox.NotifyInterface("POSTING", "Are you sure to POST this Invoice?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _frmDeleteBox = new frmDeleteBox();
                    string Post = "all selected items?";
                    //if (_frmDeleteBox.ShowConfirmDialog(ref Post, frmDeleteBox.InputDialogType.Post) == DialogResult.Yes)
                    //{
                    //if (CheckNameAuthorization())
                    //{
                    _SelectedPaymentList.Clear();
                    _SelectedPaymentList = Posting_dgv_PaymentPosting.Rows.OfType<DataGridViewRow>()
                         .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                         .Select(r => r.Cells[2].Value.ToString())
                         .ToList();
                    _RequestStat = "PPMT";
                    objPosting = "POST LIST OF PAYMENTS";
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    Cursor.Current = Cursors.WaitCursor;
                    BGWorker_Posting.RunWorkerAsync();
                    //}
                    //}
                }
            }
        }

        private void BGWorker_Posting_DoWork(object sender, DoWorkEventArgs e)
        {
            if (objPosting != null && !string.IsNullOrEmpty(objPosting.ToString()))
            {
                switch (objPosting.ToString().ToUpper())
                {
                    case "POST LIST OF PAYMENTS":
                        {
                            _PaymentMaintenancePresenter.CanPost();
                            if (_CanPost)
                            {
                                _PaymentMaintenancePresenter.PostPaymentByPaymentNo();
                            }
                        }
                        break;
                }
            }
        }

        private void BGWorker_Posting_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (objPosting.ToString().ToUpper())
            {
                //case "POST LIST OF PAYMENTS":

                //    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                //    break;

                //_Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                //break;

                default:
                    //lbl_Loading.Text = Convert.ToString(e.ProgressPercentage);
                    //lblBatchUploadStat.Text = Convert.ToString(e.UserState + " " + e.ProgressPercentage + "%");
                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
                    break;
            }
        }

        private void BGWorker_Posting_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Cursor.Current = Cursors.Default;
            if (objPosting != null && !string.IsNullOrEmpty(objPosting.ToString()))
            {
                switch (objPosting.ToString().ToUpper())
                {
                    case "POST LIST OF PAYMENTS":
                        {
                            _Loading.LoadingUpdate(100, "Finish");
                            Posting_btn_Refresh_Click(sender, e);
                            if (_CanPost)
                            {  
                                _MsgBox.NotifyInterface("Success", "Payment Posted!",
                                                    frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                                return;
                            }
                            _MsgBox.NotifyInterface("Notification", "Posting Completed!",
                                                  frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK); 
                        }
                        break;
                }
            }
        }

        public IList<qryPaymentTypeBankAccounts> qryPostingTypeOfPayment_List
        {
            set
            {
                qryPaymentTypeBankAccounts _qryPaymentTypeBankAccounts_AddALL = new qryPaymentTypeBankAccounts();
                _qryPaymentTypeBankAccounts_AddALL.PaymentType = "ALL";
                value.Add(_qryPaymentTypeBankAccounts_AddALL);
                //_qryPaymentTypeBankAccounts = value.OrderBy(x => x.PaymentType).OrderBy(x => x.PaymentType).ToList();

                _qryPaymentTypeBankAccounts = new List<qryPaymentTypeBankAccounts>();
                _qryPaymentTypeBankAccounts = value.ToList();

                Posting_cmbTOP.DataSource = value.OrderBy(x => x.PaymentType).OrderBy(x => x.PaymentType).ToList();
                Posting_cmbTOP.ValueMember = "PaymentType";
                Posting_cmbTOP.DisplayMember = "PaymentType";
                Posting_cmbTOP.SelectedIndex = -1;
            }
        }

        public qryPaymentMaintenanceCriteria qryPaymentMaintenanceCriteria
        {
            get
            {
                return _qryPaymentMaintenanceCriteria;
            }
        }

        public string LookUp_LoadingMessage
        {
            set { BGWorker_LookUp.ReportProgress(_LoadingValue, value); }
        }

        public int LookUp_LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public bool ShowLoading_CheckWorker()
        {
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return false;
            }
            else
            {
                _Loading = new frmLoading(this);
                _Loading.Show();
                return true;
            }
        }

        private void Posting_cmbTOP_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void Posting_dtpStartDate_CloseUp(object sender, EventArgs e)
        {

        }



        public IList<qryPaymentsList> qryPaymentListForPosting
        {
            set
            {
                _qryPaymentsList = new List<qryPaymentsList>();
                _qryPaymentsList = value.ToList();
            }
        }

        public bool IsMISPSelected
        {
            get { return _Posting_IsMISPSelected; }
        }

        private void Posting_dgv_PaymentPosting_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            Posting_dgv_PaymentPosting.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Posting_dgv_PaymentPosting.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            Posting_dgv_PaymentPosting.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Posting_dgv_PaymentPosting_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref Posting_dgv_PaymentPosting, e);
            ((MaterialSkin.Controls.MaterialCheckBox)Posting_dgv_PaymentPosting.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkPaymentPosting_Main").ToUpper()).FirstOrDefault()).Checked =
               Posting_dgv_PaymentPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == Posting_dgv_PaymentPosting.RowCount;
        }

        private void Posting_dgv_PaymentPosting_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {

        }

        public string SelectedPaymentNo
        {
            get
            {
                return _SelectedPaymentNo;
            }
        }

        public TblEmployee TblEmployee
        {
            get { return GlobalVar.TblEmployee; }
        }

        public RefCompany _RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }


        public List<string> PaymentList
        {
            get
            { return _SelectedPaymentList; }
        }

        public string EmpCode
        {
            get { return GlobalVar.TblEmployee.EmpCode; }
        }

        public string PaymentStat
        {
            get { return _PaymentStat; }
        }


        public string Posting_LoadingMessage
        {
            set { BGWorker_Posting.ReportProgress(_LoadingValue, value); }
        }

        public int Posting_LoadingValue
        {
            get
            {
                return _LoadingValue;
            }
            set
            {
                _LoadingValue = value;
            }
        }

        #endregion


        #region ICR

        private void ICR_txtUploadExcel_Click(object sender, EventArgs e)
        {
            _Utility.SelectExcelFile(ref ICR_txtUploadExcel);
            if (!BGWorker_LookUp.IsBusy && !string.IsNullOrEmpty(ICR_txtUploadExcel.Text))
            {
                _ExcelFile = ICR_txtUploadExcel.Text;
                switch (ICR_cmbUploadType.Text.ToUpper())
                {
                    case "UPDATING CHECK NO.":
                        objLookUp = "READ ICR EXCEL";
                        break;
                    default:
                        //objLookUp = "READ COLLECTION RPT EXCEL";
                        _IsReadyToUpload = true;
                        return;
                    //break;
                }
                Cursor.Current = Cursors.WaitCursor;
                _Loading = new frmLoading(this);
                _Loading.Show();
                //pnlLoading.Visible = true;
                //BGWorker_LookUp.IsRunning = true;
                BGWorker_LookUp.RunWorkerAsync();
            }
        }

        private void ICR_txtUploadExcel_ButtonClick(object sender, EventArgs e)
        {
            if (!BGWorker_Upload.IsBusy && !string.IsNullOrEmpty(ICR_txtUploadExcel.Text) && _IsReadyToUpload && !string.IsNullOrEmpty(ICR_cmbUploadType.Text))
            {
                switch (ICR_cmbUploadType.Text.ToUpper())
                {
                    case "UPDATING CHECK NO.":
                        objUpload = "CHECK COLUMNS ICR";
                        break;

                    case "COLLECTION REPORT":
                        objUpload = "UPLOAD COLLECTION REPORT";
                        break;

                    default:
                        return;
                }
                _ExcelFile = ICR_txtUploadExcel.Text;
                _Loading = new frmLoading(this);
                _Loading.Show();

                Cursor.Current = Cursors.WaitCursor;
                //pnlLoading.Visible = true;
                //BGWorker_LookUp.IsRunning = true;
                BGWorker_Upload.RunWorkerAsync();
            }
        }

        public string ICR_ExcelFile_Path
        {
            get { return _ExcelFile; }
        }


        private void BGWorker_Upload_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (objUpload.ToString().ToUpper())
            {
                case "UPLOAD COLLECTION REPORT":
                    {
                        _PaymentMaintenancePresenter.ReadAndExtractCollReportData();
                        //CAN CREATE
                    }
                    break;
                case "CHECK COLUMNS ICR":
                    {
                        _PaymentMaintenancePresenter.CheckCols_Extract_ICR();
                        _PaymentMaintenancePresenter.CanUploadICR();
                    }
                    break;
                case "UPLOAD ICR":
                    {
                        _PaymentMaintenancePresenter.Upload_ICR();
                    }
                    break;
                case "PRINT EXCEL DAILY SUMMARY ICR":
                    {
                        _PaymentMaintenancePresenter.GetDailySummaryICR();
                        _PaymentMaintenancePresenter.CanPrint_Summary();
                        if (_CanPrint)
                        {
                            _PaymentMaintenancePresenter.CreateDailySummaryICR_ExcelFile();
                        }
                    }
                    break;
                case "SEND ADVISE":
                    {
                        _PaymentMaintenancePresenter.CanSendAdvise();
                        if (_CanSendAvise)
                        {
                            _PaymentMaintenancePresenter.SendAdvise();
                        }
                    }
                    break;
            }
        }

        public string Uploading_LoadingMessage
        {
            set { BGWorker_Upload.ReportProgress(_UploadValue, value); }
        }

        public int Uploading_LoadingValue
        {
            get
            {
                return _UploadValue;
            }
            set
            {
                _UploadValue = value;
            }
        }

        private void BGWorker_Upload_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (objUpload.ToString().ToUpper())
            {
                default:

                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                    break;

                //_Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                //break;

                //default:
                //    //lbl_Loading.Text = Convert.ToString(e.ProgressPercentage);
                //    //lblBatchUploadStat.Text = Convert.ToString(e.UserState + " " + e.ProgressPercentage + "%");
                //    break;
            }
        }

        private void BGWorker_Upload_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            switch (objUpload.ToString().ToUpper())
            {
                case "UPLOAD COLLECTION REPORT":
                    {
                        if (_IsReadyToUpload)
                        {
                            _Loading.LoadingUpdate(100, "Uploading Finish");
                            _MsgBox.NotifyInterface("Upload Finish", "",
                                   frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                            ICR_txtUploadExcel.Text = "";
                            ICR_dgvCheckResult.DataSource = _Utility.ToDatable_ByListString(_IncompletePaymentNoList,"Payment List Not Found");
                        }
                    }
                    break;
                case "ICR":
                    {
                        //           _MsgBox.NotifyInterface("Success", "Checks has been updated!",
                        //frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        Cursor.Current = Cursors.Default;
                    }
                    break;

                case "CHECK COLUMNS ICR":
                    {
                        if (!_CanUpload)
                        {
                            //           _MsgBox.NotifyInterface("Success", "Checks has been updated!",
                            //frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                            _Loading.LoadingUpdate(100, "Uploading Failed");
                        }
                        if (!BGWorker_Upload.IsBusy)
                        {
                            objUpload = "UPLOAD ICR";
                            Cursor.Current = Cursors.WaitCursor;
                            BGWorker_Upload.RunWorkerAsync();
                        }
                    }
                    break;

                case "UPLOAD ICR":
                    {
                        if (_CanUpload)
                        {
                            string ErrorMessage = "";
                            ErrorMessage = Provide_ICR_ErrorMessage();
                            //string SuccessMessage = ""; 
                            //_MsgBox.NotifyInterface("Updating Check Finish", "Checks that has been updated is " + Success_ICR.Count
                            //    + ErrorMessage,
                            //     frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                            string _SaveFileToServer = string.Empty;
                            _SaveFileToServer = CreateDirectory(_BankCode, ICR_ServerPath_Uploads);
                            _SaveFileToServer = _SaveFileToServer + "." + ICR_txtUploadExcel.Text.Substring(ICR_txtUploadExcel.Text.LastIndexOf('.') + 1);
                            System.IO.File.Copy(ICR_txtUploadExcel.Text, _SaveFileToServer, true);
                            ICR_lblUpdatingCheckResult.Visible = true;
                            ICR_dgvCheckResult.DataSource = _qryICR_Uploading_Result;
                            ICR_pnlCheckUploadedTotal.Visible = true;
                            ICR_lblUploadedChecksTotal.Text = _qryICR_Uploading_Result.Count.ToString();
                            ICR_lblFailedChecksTotal.Text = _qryICR_Uploading_Result.Where(t => t.Result.ToUpper() == "FAILED").Count().ToString();
                            ICR_lblSuccessChecksTotal.Text = _qryICR_Uploading_Result.Where(t => t.Result.ToUpper() == "SUCCESS").Count().ToString();
                            ICR_txtUploadExcel.Enabled = false;
                            _MsgBox.NotifyInterface("Updating Check Finish", "",
                                 frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        }
                        else
                        {
                            _MsgBox.NotifyInterface("Invalid FIle Uploaded", "Columns for Check Number and Payment was not found.",
                               frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        }
                    }

                    break;

                case "PRINT EXCEL DAILY SUMMARY ICR":
                    {
                        if (_CanPrint)
                        {
                            _MsgBox.NotifyInterface("Report Successfully Exported", "",
                                frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        }
                    }
                    break;

                case "SEND ADVISE":
                    {
                        _Loading.LoadingUpdate(100, "Finish");
                        if (_CanSendAvise)
                        {
                            _MsgBox.NotifyInterface("Sending Advice", "Advise Succesfully Sent!",
                                frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                            InvalidNotif_btnLookUp_Click(sender, e);
                        }
                    }
                    break;
            }
        }

        public string Provide_ICR_ErrorMessage()
        {
            string _ErrorMessage = "";
            if (Failed_ICR == null)
            {
                _ErrorMessage = "\n While failed checks has 0.";
            }
            else
            {
                if (Failed_ICR.Count > 0)
                {
                    _ErrorMessage = "\n While failed checks has " + Failed_ICR.Count + " that has an error of " + string.Join(";", Failed_ICR.Distinct().ToList());
                }
            }

            return _ErrorMessage;
        }

        private void ICR_btnRefResh_Click(object sender, EventArgs e)
        {
            ICR_txtUploadExcel.Text = "";
            if (!BGWorker_Upload.IsBusy)
            {
                BGWorker_Upload.CancelAsync();

            }
            if (!BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
            }
            _qryICR_Uploading_Result = new List<qryICR_Uploading_Result>();
            _ICR_Excel_Details = new DataTable();
            _qryICRCheckNoList = new List<qryICRCheckNoList>();
            ICR_lblUpdatingCheckResult.Visible = false;
            ICR_dgvCheckResult.DataSource = null;
            ICR_pnlCheckUploadedTotal.Visible = false;
            ICR_lblUploadedChecksTotal.Text = "";
            ICR_lblSuccessChecksTotal.Text = "";
            ICR_lblFailedChecksTotal.Text = "";
            _UploadValue = 0;
            ICR_txtUploadExcel.Enabled = true;
        }

        public bool IsReadyToUpload_ICR
        {
            get
            {
                return _IsReadyToUpload;
            }
            set
            {
                _IsReadyToUpload = value;
            }
        }

        public DataTable ICR_Excel_Details
        {
            get
            {
                return _ICR_Excel_Details;
            }
            set
            {
                _ICR_Excel_Details = value;
            }
        }

        public bool CanUpload
        {
            get
            {
                return _CanUpload;
            }
            set
            {
                _CanUpload = value;
            }
        }

        public IList<qryICRCheckNoList> qryICRCheckNoList
        {
            get
            {
                return _qryICRCheckNoList;
            }
            set
            {
                _qryICRCheckNoList = new List<qryICRCheckNoList>();
                _qryICRCheckNoList = value;
            }
        }


        public string BankCode
        {
            get { return _BankCode; }
            set { _BankCode = value; }
        }

        public string CreateDirectory(string BankCode, string Path)
        {
            string FileName = string.Empty;
            //if (!Directory.Exists(CWS_TextPath))
            //{
            //    Directory.CreateDirectory(CWS_TextPath);
            //}
            //else
            //{
            string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;
            if (!File.Exists(Path + @"\" + Date))
            {
                //File.Delete(BankCode);
                Directory.CreateDirectory(Path + @"\" + Date);
            }

            if (!File.Exists(Path + @"\" + Date + @"\" + BankCode))
            {
                Directory.CreateDirectory(Path + @"\" + Date + @"\" + BankCode);
            }

            FileName = Path + @"\" + Date + @"\" + BankCode + @"\" + BankCode + " " + Date + " " +
            DateTime.Now.Hour + "-" + DateTime.Now.Minute + "-" + DateTime.Now.Second + "-" + DateTime.Now.Millisecond;

            return FileName;
            //}
        }

        #endregion // ICR

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void ICR_dgvCheckResult_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            //hide = new int[] 
            //                {
            //                   8,9 
            //                };
            _Utility.FormatDataGridView(ref ICR_dgvCheckResult, false, true, true, hide);
        }

        public IList<qryICR_Uploading_Result> qryICR_Uploading_Result
        {
            set
            {
                _qryICR_Uploading_Result = new List<qryICR_Uploading_Result>();
                _qryICR_Uploading_Result = value.OrderByDescending(r => r.Result).ToList();
            }
        }

        public bool CanPost
        {
            set { _CanPost = value; }
        }

        private void DailySummary_btnExportExcel_Click(object sender, EventArgs e)
        {
            if (BGWorker_Upload.IsBusy)
            {
                BGWorker_Upload.CancelAsync();
                return;
            }
            _qryICR_DailySummaryCriteria = new qryICR_DailySummaryCriteria();
            objUpload = "PRINT EXCEL DAILY SUMMARY ICR";
            _Loading = new frmLoading(this);
            _Loading.Show();
            BGWorker_Upload.RunWorkerAsync();
        }



        public IList<qryICR_DailySummary> qryICR_DailySummary
        {
            get
            {
                return _qryICR_DailySummary;
            }
            set
            {
                _qryICR_DailySummary = value.ToList();
            }
        }

        public qryICR_DailySummaryCriteria qryICR_DailySummaryCriteria
        {
            get { return _qryICR_DailySummaryCriteria; }
        }

        public bool CanPrint
        {
            set { _CanPrint = value; }
        }

        public string DailyICRSummary_Template_Report_Path
        {
            get { return Daily_Issued_Checks_Template; }
        }

        public string DailyICRSummary_SavePath
        {
            get { return Daily_Issued_Checks_SavePath; }
        }

        private void Posting_SearchPostedPayment_Click(object sender, EventArgs e)
        {
            Posting_SearchPaymentFunction();
        }

        public void Posting_SearchPaymentFunction()
        {
            if (ShowLoading_CheckWorker())
            {
                _qryPaymentMaintenanceCriteria = new qryPaymentMaintenanceCriteria();
                _qryPaymentMaintenanceCriteria.StarDate = Posting_dtpStartDate.Value;
                _qryPaymentMaintenanceCriteria.EndDate = Posting_dtpEndDate.Value;
                _qryPaymentMaintenanceCriteria.PaymentNo = "";
                _qryPaymentMaintenanceCriteria.FOP = "";
                if (Posting_cmbTOP.Text != "ALL")
                {
                    _qryPaymentMaintenanceCriteria.FOP = Posting_cmbTOP.Text;
                }
                objLookUp = "SEARCH PAYMENT FOR POSTING";
                Cursor.Current = Cursors.WaitCursor;
                BGWorker_LookUp.RunWorkerAsync();
            }
        }

        private void Posting_dgv_PaymentPosting_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //if (_Utility.DgvHasChecked(Posting_dgv_PaymentPosting))
            //{

            //}
            //else
            //{

            //}
            SumSelectedAPV(ref Posting_dgv_PaymentPosting, Posting_lblTotalSelectedRows);
        }


        public DateTime PostingDate
        {
            get { return _PostingDate; }
        }

        public bool IsAuthorized
        {
            get
            {
                return _IsAuthorizedCN;
            }
            set
            {
                _IsAuthorizedCN = value;
            }
        }

        public bool CheckNameAuthorization()
        {
            bool _IsAuthorize = true;

            Control[,] _Controls;

            System.Windows.Forms.Label lblUser = new System.Windows.Forms.Label();
            lblUser.Text = "Username:";
            lblUser.AutoSize = true;

            System.Windows.Forms.Label lblPassword = new System.Windows.Forms.Label();
            lblPassword.Text = "Password:";
            lblPassword.AutoSize = true;

            MetroFramework.Controls.MetroTextBox txtUserName = new MetroFramework.Controls.MetroTextBox();
            txtUserName.Name = "txtUserName";
            txtUserName.CharacterCasing = CharacterCasing.Upper;

            MetroFramework.Controls.MetroTextBox txtPassword = new MetroFramework.Controls.MetroTextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.CharacterCasing = CharacterCasing.Upper;
            txtPassword.UseSystemPasswordChar = true;

            _Controls = new Control[,] { { lblUser, txtUserName }, { lblPassword, txtPassword } };

            //frmInputBox frmInputBox = new frmInputBox("Enter Debit of " + f.Records[1].ToString(),
            //                                                 ref _Controls);
            //frmInputBox.ShowDialog();

            frmInputBox _frmInputBox = new frmInputBox("Authorization Login", ref _Controls);
            //string Post = "all selected items?";

            //TESTING


            while (_frmInputBox.ShowDialog() == DialogResult.OK)
            {
                _qryCNAuthorizationAccount = new qryCNAuthorizationAccount();
                _qryCNAuthorizationAccount.UserName = _Controls[0, 1].Text;
                _qryCNAuthorizationAccount.Password = _Encryption.Encrypt(_Controls[1, 1].Text);
                _PaymentMaintenancePresenter.AuthorizeCheckName();
                if (_IsAuthorizedCN) //palitan ang name ng _IsAuthorized
                {
                    _MsgBox.NotifyInterface("Success!", "Authorization Complete", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                    //Message box for Authorization Success!
                    _IsAuthorize = true;
                    break;
                }
            }

            if (!_IsAuthorizedCN && _frmInputBox.ShowDialog() == DialogResult.Cancel)
            {
                _MsgBox.NotifyInterface("Notice", "User Cancelled",
                            frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                //MetroMessageBox.Show(this, "", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //txtAdditionalCV.Text = _OriginalCheckName;
                _IsAuthorize = false;
            }

            return _IsAuthorize;
        }

        public qryCNAuthorizationAccount qryCNAuthorizationAccount
        {
            get { return _qryCNAuthorizationAccount; }
        }

        public string EmpID
        {
            get { return GlobalVar.TblUser.EmpID; }
        }

        private void SumSelectedAPV(ref DataGridView dgv, Label lblSelectedRows)
        {
            //Decimal _total = Convert.ToDecimal(lblSumSelected.Text);

            //if (e.ColumnIndex == dgv.Columns[0].Index)
            //{
            //    DataGridViewRow rw = (DataGridViewRow)dgv.Rows[e.RowIndex];
            //    switch (Convert.ToBoolean(rw.Cells[0].Value))
            //    {
            //        case true:
            //            _total += Convert.ToDecimal(rw.Cells[AmountRow].Value);
            //            break;

            //        case false:
            //            _total -= Convert.ToDecimal(rw.Cells[AmountRow].Value);
            //            break;
            //    }
            //}

            //if (_total <= 0)
            //{
            //    lblSumSelected.Text = "0.00";
            //}
            //lblSumSelected.Text = _total.ToString("N2");
            lblSelectedRows.Text = dgv.Rows.OfType<DataGridViewRow>()
                             .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                             .Count().ToString();
        }

        public void Show_PaymentMaintenance_NewTab()
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
        }

        public void Show_PaymentMaintenance_PostingNewTab(string PaymentNo)
        {
            this.NewTab();
            PaymentMaintenance_BodyTab.SelectedTab = tab_posting;
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            _NewTabSelected_PaymentNo = PaymentNo;
            _PaymentMaintenancePresenter.GetInvoiceDateByPaymentNo();
            Posting_dtpStartDate.Value = _NewTab_SelectedPaymentDate;
            Posting_SearchPaymentFunction();
        }

        private void PaymentMaintenance_BodyTab_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + PaymentMaintenance_BodyTab.SelectedTab.Text.ToString();
        }

        public string NewTabSelected_PaymentNo
        {
            get
            {
                return _NewTabSelected_PaymentNo;
            }
        }

        public DateTime NewTab_SelectedPaymentDate
        {
            set
            {
                _NewTab_SelectedPaymentDate = value;
            }
        }

        private void InvalidNotif_btnLookUp_Click(object sender, EventArgs e)
        {
            if (BGWorker_LookUp.IsBusy || string.IsNullOrEmpty(SendAdvise_cmbTOP.Text))
            {
                return;
            }

            //switch (SendAdvise_cmbAdviseType.Text.ToUpper())
            //{
            //    case "CREDIT ADVISE":
            //        objLookUp = "GET VALID PAYMENT LIST FOR ADVISE";
            //        break;

            //    //case "INVALID ACCOUNT ADVISE":
            //    //    objLookUp = "GET INVALID PAYMENT LIST FOR ADVISE";
            //    //    break;

            //    case "INVALID ACCOUNT ADVISE":
            //    default:
            //        return; 
            //}
            objLookUp = "GET PAYMENT LIST FOR ADVISE";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _qryAdvisePaymentListCriteria = new qryAdvisePaymentListCriteria();
            _qryAdvisePaymentListCriteria.StartDate = SendAdvise_dtpStartDate.Value.Date;
            _qryAdvisePaymentListCriteria.EndDate = SendAdvise_dtpEndDate.Value.Date;
            _qryAdvisePaymentListCriteria.FormOfPayment = SendAdvise_cmbTOP.Text;
            if (SendAdvise_cmbTOP.Text == "ALL")
            {
                switch (SendAdvise_cmbAdviseType.Text.ToUpper())
                {
                    case "CREDIT ADVISE":
                        _qryAdvisePaymentListCriteria.FormOfPayment = "";
                        break;

                    default:
                        _qryAdvisePaymentListCriteria.FormOfPayment = "CIB";
                        break;
                }

            }

            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return;
            }
            InvalidNotif_btnRefresh_Click(sender, e);
            _Utility.Remove_SelecAllInDgv(ref SendAdvise_dgvPaymentList, "ChkDgvSendAdviseMain");
            BGWorker_LookUp.RunWorkerAsync();
        }

        public qryAdvisePaymentListCriteria qryAdvisePaymentListCriteria
        {
            get
            {
                return _qryAdvisePaymentListCriteria;
            }
        }

        private void InvalidNotif_btnRefresh_Click(object sender, EventArgs e)
        {
            SendAdvise_dgvPaymentList.DataSource = null;
            _Utility.Remove_SelecAllInDgv(ref SendAdvise_dgvPaymentList, "ChkDgvSendAdviseMain");
            if (SendAdvise_pnlSearchAPVNo.Height > 1)
            {
                PanelAnimation.HideAnimation(SendAdvise_pnlSearchAPVNo);
                SendAdvise_txtSearchInGrid.Text = "";
            }
            if (SendAdvise_pnlBatchList.Height > 1)
            {
                PanelAnimation.HideAnimation(SendAdvise_pnlBatchList);
                SendAdvise_pnlBatchList.ResetText();
            }
            SendAdvise_lblTotal.Text = "0";
        }

        private void InvalidNotif_dgvPaymentList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref SendAdvise_dgvPaymentList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)SendAdvise_dgvPaymentList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkDgvSendAdviseMain").ToUpper()).FirstOrDefault()).Checked =
               SendAdvise_dgvPaymentList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == SendAdvise_dgvPaymentList.RowCount;
        }

        private void InvalidNotif_btnSendRequest_Click(object sender, EventArgs e)
        {
            if (!_Utility.DgvHasChecked(SendAdvise_dgvPaymentList) || BGWorker_Upload.IsBusy)
            {
                return;
            }

            switch (SendAdvise_cmbAdviseType.Text.ToUpper())
            {
                case "CREDIT ADVISE":
                    _IsSuccessAdvise = true;
                    break;
                default:
                    _IsSuccessAdvise = false;
                    break;
            }

            if (_MsgBox.NotifyInterface("SEND ADVISE", "Are you sure to Send Advise?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                _CIBCheckNo = string.Empty;
                _IsCIB = false;
                if (SendAdvise_cmbAdviseType.Text.ToUpper() == "CREDIT ADVISE"
                    && SendAdvise_dgvPaymentList.Rows.Cast<DataGridViewRow>()
                                                        .Where(a => Convert.ToBoolean(a.Cells[0].Value) == true && a.Cells["SendAdvise_ColType"].Value.ToString().Contains("CIB"))
                                                        .Select(a => a.Cells["SendAdvise_ColPaymentNo"].Value.ToString()).ToList().Count > 0)
                {
                    //Control[,] _Controls;

                    //System.Windows.Forms.Label lblUser = new System.Windows.Forms.Label();
                    //lblUser.Text = "Batch Reference No:"; 
                    //lblUser.AutoSize = true;

                    //MetroFramework.Controls.MetroTextBox txtUserName = new MetroFramework.Controls.MetroTextBox();
                    //txtUserName.Name = "txtBatchCheckNo";
                    //txtUserName.CharacterCasing = CharacterCasing.Upper;

                    //_Controls = new Control[,] { { lblUser, txtUserName } };

                    //frmInputBox _frmInputBox = new frmInputBox("CIB Batch Check No", ref _Controls);
                    //_frmInputBox.ShowDialog();

                    //_IsCIB = true;
                    //_CIBCheckNo = _Controls[0, 1].Text;
                }

                //if (string.IsNullOrEmpty(_CIBCheckNo) && _IsCIB)
                //{
                //    return;
                //}

                _SelectedAdviseList = new List<qryAdvisePaymentList>();
                ((List<qryAdvisePaymentList>)_SelectedAdviseList).AddRange(SendAdvise_dgvPaymentList.Rows.Cast<DataGridViewRow>()
                                                                            .Where(x => Convert.ToBoolean(x.Cells[0].Value) == true)
                                                                            .Select(x => new qryAdvisePaymentList()
                                                                            {
                                                                                BatchNo = x.Cells[1].Value.ToString(),
                                                                                PaymentNumber = x.Cells[2].Value.ToString(),
                                                                                PaymentDate = Convert.ToDateTime(x.Cells[3].Value),
                                                                                PaymentAmount = Convert.ToDecimal(x.Cells[4].Value),
                                                                                PaymentType = x.Cells[5].Value.ToString(),
                                                                                VendorName = x.Cells[6].Value.ToString(),
                                                                                CheckNo = x.Cells[7].Value.ToString(),
                                                                                DeptCode = x.Cells[8].Value.ToString(),
                                                                                Email = x.Cells[9].Value.ToString(),
                                                                                ContactNo = x.Cells[10].Value.ToString()
                                                                            }).OrderBy(a => a.DeptCode).ToList());

                objUpload = "SEND ADVISE";
                _Loading = new frmLoading(this);
                _Loading.Show();
                if (BGWorker_Upload.IsBusy)
                {
                    return;
                }
                BGWorker_Upload.RunWorkerAsync();
            }
        }


        public IList<qryAdvisePaymentList> qryAdvisePaymentList
        {
            set
            {
                _qryAdvisePaymentList = new List<qryAdvisePaymentList>();
                _qryAdvisePaymentList = value.ToList();
            }
        }

        private void SendAdvise_cmbBatchList_TextChanged(object sender, EventArgs e)
        {

        }

        private void SendAdvise_txtAPVNo_TextChanged(object sender, EventArgs e)
        {
            //_Utility.DynamicFilterDgv(SendAdvise_dgvPaymentList, SendAdvise_txtSearchInGrid.Text); 
            _Utility.DynamicFilterDgv_V2(ref SendAdvise_dgvPaymentList, SendAdvise_txtSearchInGrid.Text);
        }

        public IList<qryAdvisePaymentList> SelectedAdviseList
        {
            get { return _SelectedAdviseList; }
        }

        public string CIBCheckNo
        {
            get { return _CIBCheckNo; }
        }

        public bool IsCIB
        {
            get { return _IsCIB; }
        }

        public bool IsSuccessAdvise
        {
            get { return _IsSuccessAdvise; }
        }

        public bool CanSendAdvise
        {
            set { _CanSendAvise = value; }
        }


        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        private void SendAdvise_cmbAdviseType_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void SendAdvise_cmbAdviseType_SelectedValueChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SendAdvise_cmbAdviseType.Text))
            {
                return;
            }


            switch (SendAdvise_cmbAdviseType.Text)
            {
                case "Credit Advise":
                    SendAdvise_cmbTOP.DataSource = _qryPaymentTypeBankAccounts.OrderBy(x => x.PaymentType).Where(x => !x.PaymentType.Contains("CHECK VOUCHER") || x.PaymentType.Contains("ALL")).OrderBy(x => x.PaymentType).ToList();
                    break;

                case "Invalid Account Advise":
                    SendAdvise_cmbTOP.DataSource = _qryPaymentTypeBankAccounts.OrderBy(x => x.PaymentType).Where(x => x.PaymentType.Contains("CIB") || x.PaymentType.Contains("ALL")).OrderBy(x => x.PaymentType).ToList();
                    break;
            }

            SendAdvise_cmbTOP.ValueMember = "PaymentType";
            SendAdvise_cmbTOP.DisplayMember = "PaymentType";
            SendAdvise_cmbTOP.SelectedIndex = -1;

        }

        private void SendAdvise__btnSearchBatch_Click(object sender, EventArgs e)
        {
            SendAdvise_dgvPaymentList.DataSource = _Utility.ToDataTable<qryAdvisePaymentList>
                (_qryAdvisePaymentList.Where(x => Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) >= Convert.ToInt32(SendAdvise_cmbBatchFrom.Text.Replace("BN", "").Replace("-", ""))
                                                                   && Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) <= Convert.ToInt32(SendAdvise_cmbBatchTo.Text.Replace("BN", "").Replace("-", ""))).OrderBy(x => x.DeptCode).ToList());
            if (SendAdvise_dgvPaymentList.Rows.Count > 1)
            {
                PanelAnimation.ShowAnimation(SendAdvise_pnlSearchAPVNo, 35);
                SendAdvise_txtSearchInGrid.Text = "";
                SendAdvise_cmbTerritory.DataSource = _qryAdvisePaymentList.Where(x => Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) >= Convert.ToInt32(SendAdvise_cmbBatchFrom.Text.Replace("BN", "").Replace("-", ""))
                                                                   && Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) <= Convert.ToInt32(SendAdvise_cmbBatchTo.Text.Replace("BN", "").Replace("-", ""))).Select(x => x.Territory).Distinct().ToList();
            }

            int[] hide = new int[] { };
            //hide = new int[] 
            //                {
            //                   8,9 
            //                }; 
            //_Utility.FormatDataGridView(ref SendAdvise_dgvPaymentList, true, true, true, hide);
            _Utility.AddSelectAllToDgv(SendAdvise_dgvPaymentList, "ChkDgvSendAdviseMain");
            SendAdvise_lblTotal.Text = _qryAdvisePaymentList.Where(x => Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) >= Convert.ToInt32(SendAdvise_cmbBatchFrom.Text.Replace("BN", "").Replace("-", ""))
                                                                   && Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) <= Convert.ToInt32(SendAdvise_cmbBatchTo.Text.Replace("BN", "").Replace("-", ""))).Sum(a => a.PaymentAmount).ToString("N2");
            //Transmittal_lblTotalRows.Text = _qryPostedInvoiceList.Count.ToString("N");
            //Transmittal_lblTotalAmount.Text = _qryPostedInvoiceList.Sum(a => a.AmountDue).ToString("N2");
            //Transmittal_lblTotalAmountSelected.Text = "0.00";
            //Transmittal_lblCountSelectedRow.Text = "0";
        }

        private void SendAdvise_cmbTerritory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            SendAdvise_dgvPaymentList.DataSource = null;
            SendAdvise_dgvPaymentList.DataSource = _Utility.ToDataTable<qryAdvisePaymentList>
               (_qryAdvisePaymentList.Where(x => Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) >= Convert.ToInt32(SendAdvise_cmbBatchFrom.Text.Replace("BN", "").Replace("-", ""))
                                                                  && Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) <= Convert.ToInt32(SendAdvise_cmbBatchTo.Text.Replace("BN", "").Replace("-", ""))
                                                                  && x.Territory.ToUpper() == SendAdvise_cmbTerritory.SelectedItem.ToString().ToUpper()).OrderBy(x => x.DeptCode).ToList());
            _Utility.AddSelectAllToDgv(SendAdvise_dgvPaymentList, "ChkDgvSendAdviseMain");
            SendAdvise_lblTotal.Text = _qryAdvisePaymentList.Where(x => Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) >= Convert.ToInt32(SendAdvise_cmbBatchFrom.Text.Replace("BN", "").Replace("-", ""))
                                                                   && Convert.ToInt32(x.BatchNo.Replace("BN", "").Replace("-", "")) <= Convert.ToInt32(SendAdvise_cmbBatchTo.Text.Replace("BN", "").Replace("-", ""))
                                                                  && x.Territory.ToUpper() == SendAdvise_cmbTerritory.SelectedItem.ToString().ToUpper()).Sum(a => a.PaymentAmount).ToString("N2");
        }


        public IList<TblUploadedCollectionReport> UploadedCollRepList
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

        private void tsmenu_DlLoader_Click(object sender, EventArgs e)
        {
            string[] FileNames = new string[] { "COLLECTION UPLOAD TEMPLATE" };
            _Utility.Download_Template_Loader(FileNames, LoaderTemplate_Path, APV_LoaderTemplate_Path, true);
        }
         
        public List<string> IncompletePaymentNoList
        {
            set { _IncompletePaymentNoList = value; }
        }
    }
}
