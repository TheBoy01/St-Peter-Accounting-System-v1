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
    public partial class pnlChequeAssign : pnlSlider, IChequeAssignView
    {

        #region Private Member Variables

        Utility _Utility;
        Encryption _Encryption;
        ChequeSettingPresenter _ChequeSettingPresenter;

        private Form _owner;
        private frmLoading _Loading;
        private frmMessageBox _MsgBox = new frmMessageBox();

        private string _Task;
        private string _BankAcctNo;
        private string _BankCode;
        private string _TypeOfPayment;
        private string _ExcelPath;

        private bool _isSuccess;
        private bool _CanCreate;
        private bool _CanUpload;

        private qryNewAssignCheck _qryNewAssignCheck;

        private IList<qryAssignCheck> _qryBankinfoList;
        private IList<TblAssignCheck> _TblAssignCheckList;
        private IList<TblCheckTracking> _TblCheckTracking;

        private int _LoadingValue;
        private int _UploadedTrackNo;
        private int _UploadedPaymentNo;

        private string LoaderTemplate_Path = Path.Combine(ConfigurationManager.AppSettings.Get("LoaderTemplate_Path"), GlobalVar.RefCompany.CompanyCode);
        private string APV_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("APV_LoaderTemplate_Path");

        #endregion

        public pnlChequeAssign(Form owner)
            : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();
            _owner = owner;
            _owner.Text = this.Tag.ToString();
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void pnlChequeAssign_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _Encryption = new Encryption();
            _ChequeSettingPresenter = new ChequeSettingPresenter(this);
        }

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        { 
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

        private void Assign_txtBankAcctNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.F2 || e.KeyData == Keys.Enter)
            {
                if (BgWorker.IsBusy) 
                {
                    return;
                }

                _BankAcctNo = AssignChk_txtBankAcctNo.Text;
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                _Task = "SEARCH BANK ACCOUNT";
                BgWorker.RunWorkerAsync();
            }
        }

        public string BankAcctNo
        {
            get
            {
                return _BankAcctNo;
            }
        }

        private void BgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task)
            {
                case "UPLOAD TRACKING NO":
                    if (_CanUpload)
                    {
                        _ChequeSettingPresenter.UploadTrackingNo();
                    }
                    break;

                case "CHECK TRACKING NO":
                    _ChequeSettingPresenter.CanUploadTrackingNo();
                    break;

                case "SEARCH BANK ACCOUNT":

                    _ChequeSettingPresenter.GetBankAccountsByAcctNo();

                    break;

                case "CREATE ASSIGN CHECK":

                    _ChequeSettingPresenter.CanCreateAssignCheck();
                    if (_CanCreate)
                    {
                        _ChequeSettingPresenter.CreateChequeAssign();
                    }

                    break;

                case "SEARCH ACTIVE ASSIGNED CHECKS":

                    _ChequeSettingPresenter.GetActiveAssignedCheckByAcctNo();

                    break;

                case "READ EXCEL":



                    break;
            }
        }

        private void BgWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void BgWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _Loading.LoadingUpdate(100, "Finish");
            switch (_Task)
            {
                case "UPLOAD TRACKING NO":

                    _MsgBox.NotifyInterface("Success", "Check tracking no. saved!",
                        frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);

                    UploadTrackNo_lblTrackingNo.Text = "Uploaded Tracking No. Total: " + _UploadedTrackNo;
                    UploadTrackNo_lblPaymentNo.Text = "Uploaded Payment No. Total: " + _UploadedPaymentNo;

                    break;

                case "CHECK TRACKING NO":

                    if (_CanUpload)
                    {
                        if (_MsgBox.NotifyInterface("Upload Tracking No", "Are you sure to upload tracking no list?",
                        frmMessageBox.NotifyInterfaceType.Question,
                        frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                        {
                            _Loading = new frmLoading(this);
                            _Loading.Show();
                            Cursor.Current = Cursors.WaitCursor;
                            _Task = "UPLOAD TRACKING NO";
                            BgWorker.RunWorkerAsync();
                        }
                    }

                    break;

                case "SEARCH BANK ACCOUNT":
                    frmLookUp f = new frmLookUp(_Utility.ToDataTable(_qryBankinfoList), "AccountNo", "Bank Look Up");
                    f.ShowDialog();

                    if (f.Records == null)
                    {
                        return;
                    }

                    PanelAnimation.ShowAnimation(Assign_pnlChequeForm, 40);

                    _BankCode = f.Records[0].ToString();
                    AssignChk_txtBankAcctNo.Text = f.Records[2].ToString();
                    _BankAcctNo = f.Records[2].ToString();
                    AssignChk_txtBankAcctNo.Enabled = false;

                    AssignChk_lblListOfCheque.Visible = true;
                    AssignChk_dgvChequeAssignList.Visible = true;
                    _TypeOfPayment = f.Records[5].ToString();
                    AssignChk_lblBankCode.Text = f.Records[1].ToString() + " - " + f.Records[5].ToString();

                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    Cursor.Current = Cursors.WaitCursor;
                    _Task = "SEARCH ACTIVE ASSIGNED CHECKS";
                    BgWorker.RunWorkerAsync();

                    break;

                case "CREATE ASSIGN CHECK":

                    if (_CanCreate)
                    {
                        _MsgBox.NotifyInterface("Success", "Cheque series saved!",
                        frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);

                        _Loading = new frmLoading(this);
                        _Loading.Show();
                        Cursor.Current = Cursors.WaitCursor;
                        _Task = "SEARCH ACTIVE ASSIGNED CHECKS";
                        BgWorker.RunWorkerAsync();
                    }

                    break;

                case "SEARCH ACTIVE ASSIGNED CHECKS":

                    AssignChk_dgvChequeAssignList.DataSource = _Utility.ToDataTable<TblAssignCheck>(_TblAssignCheckList);
                    int[] HiddenFields = new int[] { 7, 8 };
                    _Utility.FormatDataGridView(ref AssignChk_dgvChequeAssignList, false, false, true, HiddenFields);

                    break;
            }
        }

        public IList<qryAssignCheck> qryBankinfoList
        {
            set 
            {
                _qryBankinfoList = new List<qryAssignCheck>();
                _qryBankinfoList = value.ToList();
            }
        }

        public IList<TblAssignCheck> TblAssignCheck_List
        {
            set 
            {
                _TblAssignCheckList = new List<TblAssignCheck>();
                _TblAssignCheckList = value.ToList();
            }
        }

        private void AssignChk_btnClear_Click(object sender, EventArgs e)
        {
            AssignChk_txtBankAcctNo.Text = string.Empty;  
            AssignChk_txtBankAcctNo.Enabled = true;
            PanelAnimation.HideAnimation(Assign_pnlChequeForm);

            AssignChk_lblListOfCheque.Visible = false;
            AssignChk_dgvChequeAssignList.Visible = false;
            AssignChk_lblBankCode.Text = string.Empty;
            AssignChk_dgvChequeAssignList.DataSource = null;

            AssignChk_txtChkStart.Text = string.Empty;
            AssignChk_txtBooletQty.Value = 1;
        }

        private void AssignChk_txtChkStart_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void AssignChk_txtChkStart_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, AssignChk_txtChkStart);
        }

        private void AssignChk_btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_BankAcctNo))
            {
                return;
            }

            if (_MsgBox.NotifyInterface("Save Assigned Cheque Series", "Are you sure to SAVE this series of cheque?",
             frmMessageBox.NotifyInterfaceType.Question,
             frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                _qryNewAssignCheck = new qryNewAssignCheck();
                _qryNewAssignCheck.DocStart = AssignChk_txtChkStart.Text;
                _qryNewAssignCheck.Qty = Convert.ToInt32(AssignChk_txtBooletQty.Value);
                _qryNewAssignCheck.RemainingQty = Convert.ToInt32(AssignChk_txtBooletQty.Value);
                _qryNewAssignCheck.BankAcctNo = AssignChk_txtBankAcctNo.Text;
                _qryNewAssignCheck.BankCode = _BankCode;
                _qryNewAssignCheck.TypeOfPayment = _TypeOfPayment;

                if (BgWorker.IsBusy)
                {
                    return;
                }

                _BankAcctNo = AssignChk_txtBankAcctNo.Text;
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                _Task = "CREATE ASSIGN CHECK";
                BgWorker.RunWorkerAsync();
            }
        }

        public string EmpCode
        {
            get
            {
                return GlobalVar.TblEmployee.EmpCode;
            }
        }

        public qryNewAssignCheck qryNewAssignCheck
        {
            get
            {
                return _qryNewAssignCheck;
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

        public string TaskLoadingMsg
        {
            set { BgWorker.ReportProgress(_LoadingValue, value); }
        }

        public int TaskLoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public string TypeOfPayment
        {
            get { return _TypeOfPayment; }
        }

        private void TrackingNo_txtUpload_Click(object sender, EventArgs e)
        {
            _Utility.SelectExcelFile(ref TrackingNo_txtUpload);
        }

        private void TrackingNo_txtUpload_ButtonClick(object sender, EventArgs e)
        {
            if (!BgWorker.IsBusy && !string.IsNullOrEmpty(TrackingNo_txtUpload.Text))
            {
                _ExcelPath = TrackingNo_txtUpload.Text;
                _Task = "CHECK TRACKING NO";
                //switch (ICR_cmbUploadType.Text.ToUpper())
                //{
                //    case "UPDATING CHECK NO.": 
                //        _Task = "READ ICR EXCEL";
                //        break;
                //    default:
                //        //objLookUp = "READ COLLECTION RPT EXCEL";
                //        //_IsReadyToUpload = true;
                //        return;
                //    //break;
                //}
                Cursor.Current = Cursors.WaitCursor;
                _Loading = new frmLoading(this);
                _Loading.Show();
                //pnlLoading.Visible = true;
                //BGWorker_LookUp.IsRunning = true;
                BgWorker.RunWorkerAsync();
            }
        }

        public IList<TblCheckTracking> TblCheckTracking_List
        {
            get
            {
                return _TblCheckTracking.ToList();
            }
            set
            {
                _TblCheckTracking = new List<TblCheckTracking>();
                _TblCheckTracking = value.ToList();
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

        public string ExcelPath
        {
            get { return _ExcelPath; }
        }


        public TblEmployee TblEmployee
        {
            get { return GlobalVar.TblEmployee; }
        }

        public TblUser TblUser
        {
            get { return GlobalVar.TblUser; }
        }

        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        private void tsmenu_DlTrackingNoTemplate_Click(object sender, EventArgs e)
        {
            string[] FileNames = new string[] { "TRACKINGNO UPLOAD TEMPLATE" };
            _Utility.Download_Template_Loader(FileNames, LoaderTemplate_Path, APV_LoaderTemplate_Path, true);
        }

        private void tsmenu_TrackingNoRpt_Click(object sender, EventArgs e)
        {
            string[] FileNames = new string[] { "TRACKING CHECK PIVOT" };
            _Utility.Download_Template_Loader(FileNames, LoaderTemplate_Path, APV_LoaderTemplate_Path, true);
        }
        
        public int PaymentNoUploaded
        {
            set { _UploadedPaymentNo = value; }
        }

        public int TrackingNoUploaded
        {
            set { _UploadedTrackNo = value; }
        }

        private void TrackNo_btnClear_Click(object sender, EventArgs e)
        {
          
        }

        private void TrackNo_btnRefresh_Click(object sender, EventArgs e)
        {
            TrackingNo_txtUpload.Text = string.Empty;
            UploadTrackNo_lblPaymentNo.Text = string.Empty;
            UploadTrackNo_lblTrackingNo.Text = string.Empty;
            _ExcelPath = string.Empty;
            _Task = string.Empty;
        }
    }
}
