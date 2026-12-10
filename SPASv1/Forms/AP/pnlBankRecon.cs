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
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.VisualBasic;
using System.Configuration;
using Uploadingv5.Repository.Connection;
using SPASv1.Forms.AR;
namespace SPASv1.Forms.AP
{
    public partial class pnlBankRecon : pnlSlider, IBankReconView
    {
        private string BankRecon_ServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("BankRecon_ServerPath"), GlobalVar.RefCompany.CompanyCode, "BankRecon Upload\\");
        private string LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("LoaderTemplate_Path");
        private string BankRecon_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("BankRecon_LoaderTemplate_Path");
        private string _BankRecon_RptLocalPath = ConfigurationManager.AppSettings.Get("APV_BankRecon_localPath");

        BankReconPresenter _BankReconPresenter;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;

        private object _TaskObject;

        Utility _Utility;
        private bool _success;
        private bool _isSuccess;
        private bool _CanCreate;
        private bool _IsCIB;
        private bool _CanEndorse;

        private int _LoadingValue;

        private string _FileDestination;
        private string _DisplayTotalAmt;
        private string _SelectedPaymentNo;
        private string _BankCode;
        private string _BankAcctNo;
        private string _NotExistsCheckNoList;


        private qryBankReconCriteria _qryBankReconCriteria;
        private qryChkOverrideCriteria _qryChkOverrideCriteria;
        private IList<qryBankReconList> _qryBankReconList;
        private IList<qryBankList> _qryBankList;
        private IList<TblBankReconDtl> _TblBankReconDtl;
        private IList<TblChkHistory> _TblChkHistory;
        private qryChkHistoryCriteria _qryChkHistoryCriteria;
        private qryReconReportCriteria _qryReconReportCriteria;
        private IList<qryBankReconReport> _qryBankReconReport;
        private qryLookUpCriteria _qryLookUpCriteria;
        private IList<qryUnreconciledList> _qryUnreconciledList;
        private IList<qryVerifiyList> _qryVerifiyList;
        private IList<RefPaymentRequestType> _RefPaymentRequestType;
        private IList<qryChkEndorsementList> _qryChkEndorsementList;

        private IList<string> _SelectedPyList = new List<string>();

        private void pnlBankRecon_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _BankReconPresenter = new BankReconPresenter(this);
            StartingState();
            LoadReference();
        }

        public pnlBankRecon(Form owner)
            : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();
        }

        private void HidePanels()
        {
            ReconList_pnlSearchByDate.Height = 0;
            ReconList_pnlChequeNo.Height = 0;
            Unrecon_pnlSearch.Height = 0;
            ChkEndorse_pnlSearch.Height = 0;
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

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            if (_TaskObject != null)
            {
                switch (_TaskObject.ToString().ToUpper())
                {
                    case "CHECK FILENAME":

                        _BankReconPresenter.CheckFileName();

                        break;

                    case "SAVE UPLOADED BANKRECON":
                        _BankReconPresenter.CanCreate();
                        if (_CanCreate)
                        {
                            _BankReconPresenter.Save();
                        }
                        break;

                    case "SEARCH BY BANK ACCT":

                        _BankReconPresenter.GetBankReconListByBankAcctNo();

                        break;

                    case "SEARCH BY CHEQUE NO":

                        _BankReconPresenter.GetBankReconListByCheckNo();

                        break;

                    case "SEARCH CHECK HISTORY":

                        _BankReconPresenter.GetCheckHistoryByDate();

                        break;

                    case "SEARCH BANK RECON REPORT":

                        _BankReconPresenter.GetBankReconReport();

                        break;

                    case "CREATE RECON REPORT":

                        _BankReconPresenter.CanCreateReport();
                        if (_CanCreate)
                        {
                            _BankReconPresenter.CreateReconReport();
                        }

                        break;

                    case "UNRECONCILED LIST":

                        _BankReconPresenter.GetUnreconList();

                        break;

                    case "VERIFY UNRECON LIST":

                        _BankReconPresenter.TagAsVerified();

                        break;

                    case "CHK ENDORSEMENT LIST":

                        _BankReconPresenter.GetChkEndorsementList();

                        break;

                    case "ENDORSE CHECK":

                        _BankReconPresenter.CanEndorseChk();
                        if (_CanEndorse)
                        {
                            _BankReconPresenter.CreateEndorsementReport();
                        }

                        break;

                    case "RESUME ENDORSE CHECK":

                        _BankReconPresenter.EndorseSelectedPayment();

                        break;
                }
            }
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _Loading.LoadingUpdate(100, "Task Finish");

            if (_TaskObject != null)
            {
                switch (_TaskObject.ToString().ToUpper())
                {
                    case "CHECK FILENAME":

                        if (!_CanCreate)
                        {
                            Recon_txtUploadFile.Text = string.Empty;
                        }

                        break;

                    case "SAVE UPLOADED BANKRECON":
                        Recon_txtUploadFile.Text = string.Empty;
                        if (!_CanCreate)
                        {
                            return;
                        }

                        Recon_lblTotalAmount.Text = _DisplayTotalAmt;
                        if (!string.IsNullOrEmpty(_NotExistsCheckNoList))
                        {
                            Recon_lblChkNotexist.Visible = true;
                            Recon_lblChkNotExists.Text = _NotExistsCheckNoList;
                        }
                        _MsgBox.NotifyInterface("Success", "Bank Recon Uploaded!",
                        frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);

                        break;

                    case "SEARCH BY BANK ACCT":
                    case "SEARCH BY CHEQUE NO":

                        ReconList_dgvReconList.DataSource = null;
                        ReconList_dgvReconList.DataSource = _Utility.ToDataTable<qryBankReconList>(_qryBankReconList);

                        break;

                    case "SEARCH CHECK HISTORY":

                        CheckHistory_dgvList.DataSource = null;
                        CheckHistory_dgvList.DataSource = _Utility.ToDataTable<TblChkHistory>(_TblChkHistory);

                        break;

                    case "SEARCH BANK RECON REPORT":

                        Report_DgvDetails.DataSource = null;
                        Report_DgvDetails.DataSource = _Utility.ToDataTable<qryBankReconReport>(_qryBankReconReport);
                        Report_lblTotalRows.Text = "Total Rows: " + _qryBankReconReport.Count.ToString("N2");
                        Report_lblTotalAmount.Text = "Total Amount: " + _qryBankReconReport.Sum(x => x.Debit).ToString("N2");

                        break;

                    case "UNRECONCILED LIST":

                        Unrecon_dgvList.DataSource = null;
                        Unrecon_dgvList.DataSource = _Utility.ToDataTable<qryUnreconciledList>(_qryUnreconciledList);

                        if (Unrecon_pnlSearch.Height <= 0 && _qryUnreconciledList.Count > 1)
                        {
                            _Utility.AddSelectAllToDgv(Unrecon_dgvList, "ChkUnreconList_Main");
                            PanelAnimation.ShowAnimation(Unrecon_pnlSearch, 37);
                        }
                        break;

                    case "VERIFY UNRECON LIST":

                        _Loading.LoadingUpdate(100, "Finish");
                        Unrecon_Search_Click(sender, e);

                        break;

                    case "CHK ENDORSEMENT LIST":

                        ChkEndorse_dgvList.DataSource = null;
                        ChkEndorse_dgvList.DataSource = _Utility.ToDataTable<qryChkEndorsementList>(_qryChkEndorsementList);

                        _Loading.LoadingUpdate(100, "Finish");

                        if (ChkEndorse_pnlSearch.Height <= 0 && _qryChkEndorsementList.Count > 1)
                        {
                            _Utility.AddSelectAllToDgv(ChkEndorse_dgvList, "ChkEndorse_Main");
                            PanelAnimation.ShowAnimation(ChkEndorse_pnlSearch, 37);
                        }

                        break;

                    case "ENDORSE CHECK":

                        _Loading.LoadingUpdate(100, "Finish");
                        if (_CanEndorse)
                        {
                            if (_MsgBox.NotifyInterface("Check Endorsement", "Are you sure to endorse?",
                                frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                            {
                                if (BGWorker.IsBusy)
                                {
                                    return;
                                }
                                _TaskObject = "RESUME ENDORSE CHECK";
                                _Loading = new frmLoading(this);
                                _Loading.Show();

                                Cursor.Current = Cursors.WaitCursor;
                                BGWorker.RunWorkerAsync();

                                // _BankReconPresenter.EndorseSelectedPayment();
                                //         _MsgBox.NotifyInterface("Success", "Selected payment check has been endorsed.",
                                //frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                            }

                            ChkEndorse_btnSearch_Click(sender, e);
                        }

                        break;

                    case "RESUME ENDORSE CHECK":

                                _Loading.LoadingUpdate(100, "Finish"); 
                                _MsgBox.NotifyInterface("Success", "Selected payment check has been endorsed.",
                       frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);

                        break;


                }
            }
        }

        private void Recon_txtUploadFile_Click(object sender, EventArgs e)
        {
            _Utility.SelectExcelFile(ref Recon_txtUploadFile);
            _TaskObject = "Check FileName";
            if (BGWorker.IsBusy == false && !string.IsNullOrEmpty(Recon_txtUploadFile.Text) && _TaskObject != null)
            {
                //_InvoicePresenter.GenerateBatchNo();
                string filename = System.IO.Path.GetFileName(Recon_txtUploadFile.Text);
                //pnlInvoiceMainPanel.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;
                //pnlBatchUploadLoading.Visible = true;
                _Loading = new frmLoading(this);
                _Loading.Show();
                _FileDestination = Recon_txtUploadFile.Text;

                BGWorker.RunWorkerAsync();
            }
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            if (btnbk1.Enabled != false)
            {
                this.swipe(false);
            }
        }

        public string FileDestination
        {
            get { return _FileDestination; }
        }

        public string LoadingMessage
        {
            set { BGWorker.ReportProgress(_LoadingValue, value); }
        }

        public int LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        private void Recon_txtUploadFile_ButtonClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Recon_txtUploadFile.Text))
            {
                return;
            }

            _TaskObject = "Save Uploaded BankRecon";
            if (BGWorker.IsBusy == false && !string.IsNullOrEmpty(Recon_txtUploadFile.Text) && _TaskObject != null)
            {
                //_InvoicePresenter.GenerateBatchNo();
                string filename = System.IO.Path.GetFileName(Recon_txtUploadFile.Text);
                string destFile = System.IO.Path.Combine(BankRecon_ServerPath, Path.GetFileName(Recon_txtUploadFile.Text));
                _Utility.Upload_AttachmentToServer(destFile, Recon_txtUploadFile.Text);
                //pnlInvoiceMainPanel.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;
                //pnlBatchUploadLoading.Visible = true;
                _Loading = new frmLoading(this);
                _Loading.Show();
                _FileDestination = Recon_txtUploadFile.Text;

                BGWorker.RunWorkerAsync();
            }
        }


        public bool CanCreate
        {
            get
            {
                return _CanCreate;
            }
            set
            {
                _CanCreate = value;
            }
        }


        public string EmpCode
        {
            get
            {
                return GlobalVar.TblEmployee.EmpCode;
            }
        }


        public string DisplayTotalAmount
        {
            set { _DisplayTotalAmt = value; }
        }

        private void ReconList_cmbSearchBy_SelectionChangeCommitted(object sender, EventArgs e)
        {
            switch (ReconList_cmbSearchBy.Text)
            {
                case "Transaction Date":
                    if (ReconList_pnlChequeNo.Height > 0)
                    {
                        PanelAnimation.HideAnimation(ReconList_pnlChequeNo);
                    }
                    PanelAnimation.ShowAnimation(ReconList_pnlSearchByDate, 66);

                    break;

                case "Cheque No.":
                    if (ReconList_pnlSearchByDate.Height > 0)
                    {
                        PanelAnimation.HideAnimation(ReconList_pnlSearchByDate);
                    }
                    PanelAnimation.ShowAnimation(ReconList_pnlChequeNo, 37);
                    break;

                default:

                    break;
            }
        }

        private void StartingState()
        {
            HidePanels();
            _Utility.GetStartDateEndDate(ref ReconList_dtpStartDate, ref ReconList_dtpEndDate);
            _Utility.GetStartDateEndDate(ref CheckHistory_dtpStartDate, ref CheckHistory_dtpEndDate);
            _Utility.GetStartDateEndDate(ref Report_dtpStartDate, ref Report_dtpEndDate);
            _Utility.GetStartDateEndDate(ref Unrecon_dtpStartDate, ref Unrecon_EndDate);
            _Utility.GetStartDateEndDate(ref ChkEndorse_dtpStartDate, ref ChkEndorse_dtpEndDate);
            ReconList_dgvReconList.AutoGenerateColumns = false;
            CheckHistory_dgvList.AutoGenerateColumns = false;
            Unrecon_dgvList.AutoGenerateColumns = false;
            ChkEndorse_dgvList.AutoGenerateColumns = false;
        }

        private void CollectDataReconList()
        {
            _qryBankReconCriteria = new qryBankReconCriteria();
            _qryBankReconCriteria.StartDate = ReconList_dtpStartDate.Value;
            _qryBankReconCriteria.EndDate = ReconList_dtpEndDate.Value;
            _qryBankReconCriteria.ChequeNo = ReconList_txtChequeNo.Text;
            _qryBankReconCriteria.BankAccountNo = ReconList_txtBankAcctNo.Text;
        }

        private void LoadReference()
        {
            _BankReconPresenter.LoadBankList();
            _BankReconPresenter.GetTypeOfPaymentList();
            _BankReconPresenter.GetClassIDList();
        }

        private void ReconList_txtBankAcctNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            {
                //btn_MakeInvoiceLookUp_Click(sender, e); 
                if (BGWorker.IsBusy == false && !string.IsNullOrEmpty(ReconList_txtBankAcctNo.Text))
                {
                    _TaskObject = "SEARCH BY BANK ACCT";
                    Cursor.Current = Cursors.WaitCursor;
                    CollectDataReconList();
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    BGWorker.RunWorkerAsync();
                }
            }
        }

        public qryBankReconCriteria qryBankReconCriteria
        {
            get { return _qryBankReconCriteria; }
        }


        public IList<qryBankReconList> qryBankReconList
        {
            set
            {
                _qryBankReconList = new List<qryBankReconList>();
                _qryBankReconList = value.ToList();
            }
        }

        public IList<qryBankList> qryBankList
        {
            set
            {
                //_qryBankList = new List<qryBankList>();
                //_qryBankList = value.ToList(); 
                AutoCompleteStringCollection BankDataCollection = new AutoCompleteStringCollection();
                BankDataCollection.AddRange(value.Select(a => a.BankCode + "-" + a.BankAcctNo).ToArray());
                ReconList_txtBankAcctNo.AutoCompleteCustomSource = BankDataCollection;
            }
        }


        public IList<TblBankReconDtl> Extracted_BankReconDtl
        {
            get
            {
                return _TblBankReconDtl;
            }
            set
            {
                _TblBankReconDtl = new List<TblBankReconDtl>();
                _TblBankReconDtl = value;
            }
        }

        private void ReconList_txtChequeNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            {
                //btn_MakeInvoiceLookUp_Click(sender, e); 
                if (BGWorker.IsBusy == false && !string.IsNullOrEmpty(ReconList_txtChequeNo.Text))
                {
                    _TaskObject = "SEARCH BY CHEQUE NO";
                    Cursor.Current = Cursors.WaitCursor;
                    CollectDataReconList();
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    BGWorker.RunWorkerAsync();
                }
            }
        }

        private void ReconList_dgvReconList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            ReconList_dgvReconList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            ReconList_dgvReconList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            ReconList_dgvReconList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (ReconList_dgvReconList.Rows.Count >= 1)
            {
                ReconList_pnlSearchInGrid.Visible = true;
            }
        }

        private void ReconList_txtSearchInGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _Utility.DynamicFilterDgv(ReconList_dgvReconList, ReconList_txtSearchInGrid.Text);
            }
        }

        private void Recon_btnDownload_Click(object sender, EventArgs e)
        {
            string[] FileNames = new string[] { "BANKRECON" };
            _Utility.Download_Template_Loader(FileNames, LoaderTemplate_Path, BankRecon_LoaderTemplate_Path, true);
        }

        private void Recon_btnRefresh_Click(object sender, EventArgs e)
        {
            Recon_lblTotalAmount.Text = string.Empty;
            Recon_txtUploadFile.Text = string.Empty;
            _TaskObject = null;
            _FileDestination = string.Empty;
            Recon_lblChkNotexist.Visible = false;
            Recon_lblChkNotExists.Text = string.Empty;
        }

        private void ReconList_btnRefresh_Click(object sender, EventArgs e)
        {
            if (ReconList_pnlChequeNo.Height > 0)
            {
                PanelAnimation.HideAnimation(ReconList_pnlChequeNo);
            }
            if (ReconList_pnlSearchByDate.Height > 0)
            {
                PanelAnimation.HideAnimation(ReconList_pnlSearchByDate);
            }
            ReconList_dgvReconList.DataSource = null;
            _Utility.Clear(ReconList_pnlChequeNo);
            _Utility.Clear(ReconList_pnlSearchByDate);
            ReconList_cmbSearchBy.Text = string.Empty;
            ReconList_txtSearchInGrid.Text = string.Empty;
            _Utility.GetStartDateEndDate(ref ReconList_dtpStartDate, ref ReconList_dtpEndDate);
            _TaskObject = null;
            _qryBankReconCriteria = null;
            _qryBankReconList = null;
        }

        private void ReconList_dgvReconList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (ReconList_dgvReconList.Rows.Count <= 0 && ReconList_dgvReconList.DataSource == null)
            {
                ReconList_pnlSearchInGrid.Visible = false;
            }
        }

        private void ReconList_dgvReconList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_qryChkOverrideCriteria.PaymentNumber != null)
            {
                frmChkOverride _frmChkOverride = new frmChkOverride(_qryChkOverrideCriteria);
                _frmChkOverride.ShowDialog();
            }
        }

        private void ReconList_dgvReconList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                try
                {
                    _qryChkOverrideCriteria = new qryChkOverrideCriteria();
                    if (e.RowIndex >= 0) //&& !string.IsNullOrEmpty(ReconList_dgvReconList.Rows[e.RowIndex].Cells["BankReconNo"].Value.ToString()))
                    {
                        ReconList_dgvReconList.CurrentCell = ReconList_dgvReconList.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        ReconList_dgvReconList.Rows[e.RowIndex].Selected = true;
                        ReconList_dgvReconList.Focus();


                        _qryChkOverrideCriteria.PaymentNumber = ReconList_dgvReconList.Rows[e.RowIndex].Cells["PaymentNumber"].Value.ToString();
                        _qryChkOverrideCriteria.BankReconNo = ReconList_dgvReconList.Rows[e.RowIndex].Cells["BankReconNo"].Value.ToString();
                        _qryChkOverrideCriteria.OldCheckNo = ReconList_dgvReconList.Rows[e.RowIndex].Cells["CheckNo"].Value.ToString();
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        private void CheckHistory_btnSearch_Click(object sender, EventArgs e)
        {
            //btn_MakeInvoiceLookUp_Click(sender, e); 
            if (BGWorker.IsBusy == false)
            {
                _qryChkHistoryCriteria = new qryChkHistoryCriteria();
                _qryChkHistoryCriteria.StartDate = CheckHistory_dtpStartDate.Value;
                _qryChkHistoryCriteria.EndDate = CheckHistory_dtpEndDate.Value;
                _TaskObject = "SEARCH CHECK HISTORY";
                Cursor.Current = Cursors.WaitCursor;
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGWorker.RunWorkerAsync();
            }
        }

        public IList<TblChkHistory> TblChkHistory
        {
            set
            {
                _TblChkHistory = new List<TblChkHistory>();
                _TblChkHistory = value;
            }
        }

        public qryChkHistoryCriteria qryChkHistoryCriteria
        {
            get
            {
                return _qryChkHistoryCriteria;
            }
        }

        private void CheckHistory_dgvList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            CheckHistory_dgvList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            CheckHistory_dgvList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            CheckHistory_dgvList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (CheckHistory_dgvList.Rows.Count >= 1)
            {
                CheckHistory_pnlSearchInGrid.Visible = true;
            }
        }

        private void CheckHistory_dgvList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (CheckHistory_dgvList.Rows.Count <= 0 && CheckHistory_dgvList.DataSource == null)
            {
                CheckHistory_pnlSearchInGrid.Visible = false;
            }
        }

        private void CheckHistory_btnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.GetStartDateEndDate(ref CheckHistory_dtpStartDate, ref CheckHistory_dtpEndDate);
            CheckHistory_dgvList.DataSource = null;
            CheckHistory_txtSearchInGrid.Text = string.Empty;

        }

        private void CheckHistory_txtSearchInGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _Utility.DynamicFilterDgv(CheckHistory_dgvList, CheckHistory_txtSearchInGrid.Text);
            }
        }


        public string BankCode
        {
            get
            {
                return _BankCode;
            }
            set
            {
                _BankCode = value;
            }
        }

        public string BankAcctNo
        {
            get
            {
                return _BankAcctNo;
            }
            set
            {
                _BankAcctNo = value;
            }
        }


        public string NotExistsCheckNoList
        {
            set { _NotExistsCheckNoList = value; }
        }


        public bool IsCIB
        {
            get
            {
                return _IsCIB;
            }
            set
            {
                _IsCIB = value;
            }
        }

        public IList<qryPaymentTypeBankAccounts> qryPaymentTypeBankAccounts
        {
            set
            {
                qryPaymentTypeBankAccounts _qryPaymentTypeBankAccounts = new qryPaymentTypeBankAccounts();
                _qryPaymentTypeBankAccounts.PaymentType = "ALL";
                value.Add(_qryPaymentTypeBankAccounts);

                Report_cmbFOP.DataSource = value.OrderBy(x => x.PaymentType).ToList(); ;
                Report_cmbFOP.ValueMember = "AccountNo";
                Report_cmbFOP.DisplayMember = "PaymentType";
                Report_cmbFOP.SelectedIndex = 0;
            }
        }

        private void Report_btnLookUp_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy || string.IsNullOrEmpty(Report_cmbRptType.Text))
            {
                return;
            }

            _qryReconReportCriteria = new qryReconReportCriteria();
            _qryReconReportCriteria.RptType = Report_cmbRptType.Text.ToUpper();
            _qryReconReportCriteria.StartDate = Report_dtpStartDate.Value;
            _qryReconReportCriteria.EndDate = Report_dtpEndDate.Value;
            _qryReconReportCriteria.FOP = Report_cmbFOP.Text;
            if (_qryReconReportCriteria.FOP == "ALL")
            {
                _qryReconReportCriteria.FOP = "";
            }
            _TaskObject = "SEARCH BANK RECON REPORT";
            _Loading = new frmLoading(this);
            _Loading.Show();
            BGWorker.RunWorkerAsync();
        }

        private void Report_btnPrint_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy)
            {
                return;
            }

            _TaskObject = "CREATE RECON REPORT";
            _Loading = new frmLoading(this);
            _Loading.Show();
            BGWorker.RunWorkerAsync();
        }

        private void Report_btnRefresh_Click(object sender, EventArgs e)
        {

        }

        public qryReconReportCriteria qryReconReportCriteria
        {
            get
            {
                return _qryReconReportCriteria;
            }
        }

        public IList<qryBankReconReport> qryBankReconReport
        {
            get
            {
                return _qryBankReconReport;
            }
            set
            {
                _qryBankReconReport = new List<qryBankReconReport>();
                _qryBankReconReport = value.ToList();
            }
        }

        private void Report_DgvDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            Report_DgvDetails.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Report_DgvDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            Report_DgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public string BankRecon_RptLocalPath
        {
            get
            {
                return _BankRecon_RptLocalPath;
            }
        }

        public RefCompany _RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public qryLookUpCriteria qryLookUpCriteria
        {
            get { return _qryLookUpCriteria; }
        }

        private void Unrecon_Search_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy)
            {
                return;
            }
            _TaskObject = "UNRECONCILED LIST";
            _Loading = new frmLoading(this);
            _Loading.Show();

            _qryLookUpCriteria = new qryLookUpCriteria();
            _qryLookUpCriteria.StartDate = Unrecon_dtpStartDate.Value;
            _qryLookUpCriteria.EndDate = Unrecon_EndDate.Value;

            Cursor.Current = Cursors.WaitCursor;
            BGWorker.RunWorkerAsync();
        }

        public IList<qryUnreconciledList> qryUnreconciledList
        {
            set
            {
                _qryUnreconciledList = new List<qryUnreconciledList>();
                _qryUnreconciledList = value;
            }
        }

        private void Unrecon_dgvList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref Unrecon_dgvList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)Unrecon_dgvList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkUnreconList_Main").ToUpper()).FirstOrDefault()).Checked =
               Unrecon_dgvList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == Unrecon_dgvList.RowCount;
        }

        private void Unrecon_btnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Remove_SelecAllInDgv(ref Unrecon_dgvList, "ChkUnreconList_Main");
            Unrecon_dgvList.DataSource = null;

            if (Unrecon_pnlSearch.Height > 0)
            {
                PanelAnimation.HideAnimation(Unrecon_pnlSearch);
            }
        }

        private void Unrecon_txtGridSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _Utility.DynamicFilterDgv(Unrecon_dgvList, Unrecon_txtGridSearch.Text);
            }
        }

        private void Unrecon_btnVerified_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(Unrecon_dgvList))
            {

                _qryVerifiyList = new List<qryVerifiyList>();
                _qryVerifiyList = Unrecon_dgvList.Rows
                         .OfType<DataGridViewRow>()
                         .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                         .Select
                         (
                            a => new qryVerifiyList()
                            {
                                BankReconNo = a.Cells[1].Value.ToString(),
                                CheckNo = a.Cells[2].Value.ToString()
                            }
                         ).ToList();

                if (BGWorker.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("VERIFY", "Are you sure to verify?",
                    frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _TaskObject = "VERIFY UNRECON LIST";
                    _Loading = new frmLoading(this);
                    _Loading.Show();

                    Cursor.Current = Cursors.WaitCursor;
                    BGWorker.RunWorkerAsync();
                }
            }
        }

        public IList<qryVerifiyList> qryVerifiyList
        {
            get
            {
                return _qryVerifiyList;
            }
        }

        private void Unrecon_btnVerfyAll_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy)
            {
                return;
            }

            if (_MsgBox.NotifyInterface("VERIFY", "Are you sure to verify?",
                frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                _qryVerifiyList = new List<qryVerifiyList>();
                _qryVerifiyList = _qryUnreconciledList
                         .Select
                         (
                            a => new qryVerifiyList()
                            {
                                BankReconNo = a.BankReconNo,
                                CheckNo = a.CheckNo
                            }
                         ).ToList();

                _TaskObject = "VERIFY UNRECON LIST";
                _Loading = new frmLoading(this);
                _Loading.Show();

                Cursor.Current = Cursors.WaitCursor;
                BGWorker.RunWorkerAsync();
            }
        }

        private void Unrecon_cmbStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            switch (Unrecon_cmbStatus.Text.ToUpper())
            {
                case "VERIFIED":
                case "UNVERIFIED":
                    Unrecon_dgvList.DataSource = null;
                    Unrecon_dgvList.DataSource = _Utility.ToDataTable<qryUnreconciledList>(_qryUnreconciledList.Select(x => x).Where(a => a.Status.ToUpper() == Unrecon_cmbStatus.Text.ToUpper()).ToList());
                    break;

                default:
                    Unrecon_dgvList.DataSource = null;
                    Unrecon_dgvList.DataSource = _Utility.ToDataTable<qryUnreconciledList>(_qryUnreconciledList.ToList());
                    break;
            }
        }

        private void Unrecon_dgvList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
        }

        public IList<RefPaymentRequestType> RefPaymentRequestType
        {
            set
            {
                ChkEndorse_cmbClassID.DisplayMember = "RequestDesc";
                ChkEndorse_cmbClassID.ValueMember = "RequestType";
                ChkEndorse_cmbClassID.DataSource = value.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();
            }
        }

        private void ChkEndorse_btnSearch_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy)
            {
                return;
            }
            _TaskObject = "CHK ENDORSEMENT LIST";
            _Loading = new frmLoading(this);
            _Loading.Show();

            _qryLookUpCriteria = new qryLookUpCriteria();
            _qryLookUpCriteria.StartDate = ChkEndorse_dtpStartDate.Value;
            _qryLookUpCriteria.EndDate = ChkEndorse_dtpEndDate.Value;
            _qryLookUpCriteria.ClassID = Convert.ToInt32(ChkEndorse_cmbClassID.SelectedValue);

            Cursor.Current = Cursors.WaitCursor;
            BGWorker.RunWorkerAsync();
        }

        public IList<qryChkEndorsementList> qryChkEndorsementList
        {
            set
            {
                _qryChkEndorsementList = new List<qryChkEndorsementList>();
                _qryChkEndorsementList = value.ToList();
            }
        }

        private void ChkEndorse_dgvList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref ChkEndorse_dgvList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)ChkEndorse_dgvList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkEndorse_Main").ToUpper()).FirstOrDefault()).Checked =
               ChkEndorse_dgvList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == ChkEndorse_dgvList.RowCount;
        }

        private void ChkEndorse_btnEndorse_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(ChkEndorse_dgvList))
            {
                if (BGWorker.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("CHECK ENDORSEMENT", "Are you sure to endorse?",
                    frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _SelectedPyList = new List<string>();
                    _SelectedPyList = ChkEndorse_dgvList.Rows.OfType<DataGridViewRow>()
                             .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                             .Select
                             (
                                a => a.Cells[1].Value.ToString()
                             ).ToList();

                    _TaskObject = "ENDORSE CHECK";
                    _Loading = new frmLoading(this);
                    _Loading.Show();

                    Cursor.Current = Cursors.WaitCursor;
                    BGWorker.RunWorkerAsync();
                }
            }
        }

        private void ChkEndorse_BtnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Remove_SelecAllInDgv(ref ChkEndorse_dgvList, "ChkEndorse_Main");
            ChkEndorse_dgvList.DataSource = null;

            if (ChkEndorse_pnlSearch.Height > 0)
            {
                PanelAnimation.HideAnimation(ChkEndorse_pnlSearch);
            }
        }


        public IList<string> SelectedPyList
        {
            get
            {
                return _SelectedPyList;
            }
        }

        public bool CanEndorse
        {
            get
            {
                return _CanEndorse;
            }
            set
            {
                _CanEndorse = value;
            }
        }

        private void Unrecon_DgvMenu_Opening(object sender, CancelEventArgs e)
        {
            switch (Unrecon_DgvMenu.SourceControl.Name)
            {
                default:

                    Unrecon_btnVerfyAll.Visible = false;
                    ChkEndorse_btnEndorseAll.Visible = true;

                    break;

                case "Unrecon_dgvList":

                    Unrecon_btnVerfyAll.Visible = true;
                    ChkEndorse_btnEndorseAll.Visible = false;

                    //if (dgv_InvoicePosting.SelectedRows.Count > 0 && cmbSearchBy.Text == "Batch No.")
                    //{
                    //    InvoiceViewDetails.Visible = false;
                    //    InvoiceViewInvList.Visible = true;
                    //    InvoiceViewAttachment.Visible = false;
                    //    InvoiceRemoveAttachment.Visible = false;
                    //    InvoiceDeleteDetail.Visible = false;
                    //    return;
                    //}

                    break;

            }
        }

        private void ChkEndorse_btnEndorseAll_Click(object sender, EventArgs e)
        {
            if (ChkEndorse_dgvList.Rows.Count > 0)
            {
                if (BGWorker.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("CHECK ENDORSEMENT", "Are you sure to endorse all?",
                    frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _SelectedPyList = new List<string>();
                    _SelectedPyList = ChkEndorse_dgvList.Rows.OfType<DataGridViewRow>()
                        //.Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                             .Select
                             (
                                a => a.Cells[1].Value.ToString()
                             ).ToList();

                    _TaskObject = "ENDORSE CHECK";
                    _Loading = new frmLoading(this);
                    _Loading.Show();

                    Cursor.Current = Cursors.WaitCursor;
                    BGWorker.RunWorkerAsync();
                }
            }
        }


    }
}

