using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroPanelSlide.Panels;
using MetroFramework;
using MaterialSkin;
using SPASv1.Utilities;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.Views;
using SPASv1.Domain.Models;
using System.Configuration;
using System.IO;
using System.Runtime.InteropServices;
using SPASv1.Domain.LookUps;

namespace SPASv1.Forms.AR
{
    public partial class pnlCMDM : pnlSlider, IpnlCMDM, IReport
    {
        #region Variables

        private Utility _utility;
        private Form _owner;
        private frmLookUp _frmLookUp;
        private frmCMDMUpload _frmUpload;
        private frmLoading _Loading;
        private frmDeleteBox _ConfirmDialog = new frmDeleteBox();
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmPopReportVw _ReportVw = new frmPopReportVw();
        private frmNewTab _NewTab;
        private pnlCMDMPresenter _pnlCMDMPresenter;
        private OpenFileDialog _ofd;
        private String _CMDMServerAttachment = Path.Combine(ConfigurationManager.AppSettings.Get("Server_AttachmentPath"), GlobalVar.RefCompany.CompanyCode, "CMDM", "Attachment\\"); //ConfigurationManager.AppSettings.Get("Server_AttachmentPath");
        private String _CMDMLocalAttachment = Path.Combine(ConfigurationManager.AppSettings.Get("Local_AttachmentPath"), GlobalVar.RefCompany.CompanyCode, "CMDM", "Attachment\\");
        private String _LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("LoaderTemplate_Path");
        private String _CMDMOutBox = Path.Combine(ConfigurationManager.AppSettings.Get("Outbox"), GlobalVar.RefCompany.CompanyCode, "CMDM");

        private bool _NewCMDM;
        private bool _EditCMDM;
        private bool _isSuccess;

        private String _ViewDetailsReference;
        private String _InquiryEmp = String.Empty;

        //IpnlCMDM
        private Domain.Models.TblCMDM _TblCMDM;
        private String _Task = String.Empty;
        private String _SelectedCMDMNo;
        private String _SelectedTagType;
        private int _LoadingValue;
        private bool _CanDoTask;
        private IList<Domain.Models.TblEmployee> _ListEmployee;
        private IList<Domain.Models.TblCMDM> _ListTblCMDM;
        private DataTable _DtEntrySource;
        private String _FileName;
        private IList<Domain.Models.TblCMDM> _ListInquiry;
        private IList<Domain.Views.vw_CMDM> _ListViewForPosting;
        private IList<Domain.Models.TblCMDM> _ListForPostVoid;
        private IList<qryAccountCodes> _ListqryAccountCodes;
        private IList<TblCustomer> _ListCustomer;
        private IList<Domain.Models.TblCMDM> _ListSOA;
        private IList<qryMatch> _MatchSource;
        private IList<Domain.Models.TblChartOfAccounts> _ListTblChartOfAccounts;
        private string _WindowName;
        private string _ReportName;
        private string _SelectionFormula;
        private DataTable _FormulaFields;
        private DataTable _ParameterFields;
        private AutoCompleteStringCollection _UserSuggest;
        private DateTime _DateRangeFrom;
        private DateTime _DateRangeTo;
        private string _FilterCMDMType;
        private string _FilterStatus;
        private IList<vw_CMDM> _ListViewCMDMHistory;
        private string _FilterAuthor;
        private IList<vw_CMDMHistory> _ListCMDMHistory;

        #endregion

        public pnlCMDM(Form owner) : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();

            _owner = owner;
            _owner.Text = this.Tag.ToString() + " - " + CMDMTabControl.SelectedTab.Tag.ToString();
            _utility = new Utility();
            _pnlCMDMPresenter = new pnlCMDMPresenter(this);

            cal_CMDMCalendar.LostFocus += cal_CMDMCalendar_LostFocus;
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            dgv_MemoEntry.AutoGenerateColumns = false;
            dgv_InqTransactionDtl.AutoGenerateColumns = false;
            dgv_PSTForPosting.AutoGenerateColumns = false;
            dgv_HistoryInfo.AutoGenerateColumns = false;

            pnl_CRTCMDMSearch.Height = 0;

            this.DefaultDisplay();
            this.RefreshReference();
        }

        public pnlCMDM(Form owner, String Reference) : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();

            _owner = owner;
            _owner.Text = this.Tag.ToString() + " - " + CMDMTabControl.SelectedTab.Tag.ToString();
            _utility = new Utility();
            _pnlCMDMPresenter = new pnlCMDMPresenter(this);

            cal_CMDMCalendar.LostFocus += cal_CMDMCalendar_LostFocus;
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            dgv_MemoEntry.AutoGenerateColumns = false;
            dgv_InqTransactionDtl.AutoGenerateColumns = false;
            dgv_PSTForPosting.AutoGenerateColumns = false;
            dgv_HistoryInfo.AutoGenerateColumns = false;

            pnl_CRTCMDMSearch.Height = 0;

            this.ShowDetails(Reference);
        }

        #region Function

        public void CMDMNewTab(bool posting)
        {
            pnl_CMDMHeaderSeperator.Visible = false;
            btn_CMDMHeaderBack.Visible = false;
            this.NewTab();

            if (posting)
            {
                CMDMTabControl.SelectedTab = Tab_Posting;
            }
        }

        public void ShowDetails(String Reference)
        {
            _Task = "VIEW DETAILS";
            txt_CRTCMDMNo.Text = Reference;
            _ViewDetailsReference = Reference;
            this.UseBackgroundWorker();
        }

        public void LoadCMDM(String CMDMNo)
        {
            if (!String.IsNullOrWhiteSpace(CMDMNo))
            {
                _Task = "LOAD MEMO";
                _SelectedCMDMNo = CMDMNo;
                this.UseBackgroundWorker();
            }
        }

        private void LoadPosting()
        {
            _Task = "LOAD CMDM";
            this.UseBackgroundWorker();
        }

        private void DefaultDisplay()
        {
            _NewCMDM = false;
            _EditCMDM = false;
            _Task = String.Empty;
            _utility.Clear(pnl_CRTCMDMForm);
            _pnlCMDMPresenter.NewEntrySource();

            dgv_Attachment.Rows.Clear();
            dgv_Attachment.Refresh();
            txt_CRTCMDMNo.ShowButton = true;
            lbl_CRTCMDMStatus.Visible = false;

            this.EnableButtons(String.Empty);
            this.EnableControls(false, pnl_CRTCMDMForm);
            PanelAnimation.HideAnimation(pnl_CRTCMDMSearch);
        }

        private void SaveUpload()
        {
            _Task = "SAVE UPLOAD";
            this.UseBackgroundWorker();
        }

        private void NewCMDM()
        {
            _NewCMDM = true;
            _EditCMDM = false;
            _Task = "NEW MEMO";
            _utility.Clear(pnl_CRTCMDMForm);
            _pnlCMDMPresenter.NewEntrySource();

            dgv_Attachment.Rows.Clear();
            dgv_Attachment.Refresh();
            txt_CRTCMDMNo.ShowButton = false;
            lbl_CRTCMDMStatus.Visible = false;
            txt_CRTCMDMTrxDate.Text = DateTime.Now.ToString("MM/dd/yyyy");

            this.EnableButtons("NEW");
            this.EnableControls(true, pnl_CRTCMDMForm);
            this.EnableControls(true, pnl_Details);
            this.RefreshReference();
        }

        private void EditCMDM()
        {
            _NewCMDM = false;
            _EditCMDM = true;
            _Task = "EDIT MEMO";

            this.EnableButtons("EDIT");
            this.EnableControls(true, pnl_CRTCMDMForm);
            this.EnableControls(true, pnl_Details);

            lbl_CRTCMDMStatus.Visible = true;
            txt_CRTCMDMNo.ShowButton = false;
            cmb_CRTCMDMType.Enabled = false;
            dgv_MemoEntry.AllowUserToAddRows = true;
        }

        private void PostVoidCMDM(String _Status)
        {
            _TblCMDM = new Domain.Models.TblCMDM
            {
                CMDMNo = txt_CRTCMDMNo.Text,
                Status = _Status.ToUpper(),
                EditUser = GlobalVar.TblUser.EmpCode,
                EditDate = DateTime.Now
            };

            this.UseBackgroundWorker();
        }

        private void RefreshReference()
        {
            _Task = "LOAD REFERENCE";
            this.UseBackgroundWorker();
        }

        private void CheckLastTask()
        {
            if (_NewCMDM)
            {
                _Task = "NEW MEMO";
            }

            if (_EditCMDM)
            {
                _Task = "EDIT MEMO";
            }
        }

        private void CMDMAnimation(Panel Panel, int _height)
        {
            while (Panel.Height != 0)
            {
                Panel.Height -= 1;
            }

            _utility.Clear(Panel);

            Panel.Visible = false;
            Panel.Height = _height;
            Panel.BringToFront();
            Panel.Visible = true;

            PanelAnimation.ShowAnimation(Panel, _height);

            switch (cmb_CRTCMDMType.Text.ToUpper())
            {
                case "CREDIT MEMO": this.CreditMemo();
                    break;

                case "DEBIT MEMO": this.DebitMemo();
                    break;

                case "INCREASE ADJUSTMENTS": this.IncreaseAdjustment();
                    break;
            }
        }

        private void CreditMemo()
        {
            this.ControlVisible(true, new List<Control>() { lbl_MemoEmpID, lbl_MemoEmpName, lbl_MemoAdvances, lbl_MemoSettlement, lbl_MemoMatch, lbl_MemoAmount, lbl_MemoTerritory, lbl_MemoBranch, lbl_Attachment,
                border_cmbAdvances, border_cmbSettlement, border_cmbMatch, cmb_MemoAdvances, cmb_MemoSettlement, cmb_MemoMatch, txt_MemoEmpID, txt_MemoEmpName, txt_MemoAmount, txt_MemoTerritory, txt_MemoBranch, btn_Attachment });

            this.ControlVisible(false, new List<Control>() { lbl_MemoBank, lbl_MemoHandling, border_cmbBank, cmb_MemoBank, txt_MemoHandling });

            lbl_MemoEmpID.Location = new Point(11, 28);
            lbl_MemoEmpName.Location = new Point(11, 56);
            lbl_MemoAdvances.Location = new Point(11, 84);
            lbl_MemoSettlement.Location = new Point(11, 112);
            lbl_MemoMatch.Location = new Point(11, 140);
            lbl_MemoAmount.Location = new Point(11, 168);
            lbl_MemoTerritory.Location = new Point(434, 28);
            lbl_MemoBranch.Location = new Point(434, 56);
            lbl_Attachment.Location = new Point(434, 88);

            border_cmbAdvances.Location = new Point(189, 84);
            border_cmbSettlement.Location = new Point(189, 112);
            border_cmbMatch.Location = new Point(189, 140);
            cmb_MemoAdvances.Location = new Point(192, 86);
            cmb_MemoSettlement.Location = new Point(192, 114);
            cmb_MemoMatch.Location = new Point(192, 142);
            txt_MemoEmpID.Location = new Point(190, 28);
            txt_MemoEmpName.Location = new Point(190, 56);
            txt_MemoAmount.Location = new Point(190, 168);
            txt_MemoTerritory.Location = new Point(613, 28);
            txt_MemoBranch.Location = new Point(613, 56);
            btn_Attachment.Location = new Point(613, 88);

            dgv_Attachment.Location = new Point(434, 120);
            dgv_Attachment.Size = new Size(408, 75);
        }

        private void DebitMemo()
        {
            this.ControlVisible(true, new List<Control>() { lbl_MemoEmpID, lbl_MemoEmpName, lbl_MemoAdvances, lbl_MemoSettlement, lbl_MemoAmount, lbl_MemoHandling, lbl_MemoTerritory, lbl_MemoBranch, lbl_Attachment,
                border_cmbAdvances, border_cmbSettlement, cmb_MemoAdvances, cmb_MemoSettlement, txt_MemoEmpID, txt_MemoEmpName, txt_MemoAmount, txt_MemoHandling, txt_MemoTerritory, txt_MemoBranch, btn_Attachment});

            this.ControlVisible(false, new List<Control>() { lbl_MemoMatch, lbl_MemoBank, border_cmbMatch, border_cmbBank, cmb_MemoMatch, cmb_MemoBank });

            lbl_MemoEmpID.Location = new Point(11, 28);
            lbl_MemoEmpName.Location = new Point(11, 56);
            lbl_MemoAdvances.Location = new Point(11, 84);
            lbl_MemoSettlement.Location = new Point(11, 112);
            lbl_MemoAmount.Location = new Point(11, 140);
            lbl_MemoHandling.Location = new Point(11, 168);
            lbl_MemoTerritory.Location = new Point(434, 28);
            lbl_MemoBranch.Location = new Point(434, 56);
            lbl_Attachment.Location = new Point(434, 88);

            border_cmbAdvances.Location = new Point(189, 84);
            border_cmbSettlement.Location = new Point(189, 112);
            cmb_MemoAdvances.Location = new Point(192, 86);
            cmb_MemoSettlement.Location = new Point(192, 114);
            txt_MemoEmpID.Location = new Point(190, 28);
            txt_MemoEmpName.Location = new Point(190, 56);
            txt_MemoAmount.Location = new Point(190, 140);
            txt_MemoHandling.Location = new Point(190, 168);
            txt_MemoTerritory.Location = new Point(613, 28);
            txt_MemoBranch.Location = new Point(613, 56); 
            btn_Attachment.Location = new Point(613, 88);

            dgv_Attachment.Location = new Point(434, 120);
            dgv_Attachment.Size = new Size(408, 75);
        }

        private void IncreaseAdjustment()
        {
            this.ControlVisible(true, new List<Control>() { lbl_MemoBank, lbl_MemoAmount, lbl_MemoHandling, lbl_MemoTerritory, lbl_MemoBranch, lbl_Attachment,
                border_cmbBank, cmb_MemoBank, txt_MemoAmount, txt_MemoHandling, txt_MemoTerritory, txt_MemoBranch, btn_Attachment});

            this.ControlVisible(false, new List<Control>() { lbl_MemoEmpID, lbl_MemoEmpName, lbl_MemoAdvances, lbl_MemoSettlement, lbl_MemoMatch, border_cmbAdvances, border_cmbSettlement, border_cmbMatch,
                txt_MemoEmpID, txt_MemoEmpName, cmb_MemoAdvances, cmb_MemoSettlement, cmb_MemoMatch });

            lbl_MemoBank.Location = new Point(11, 28);
            lbl_MemoAmount.Location = new Point(11, 56);
            lbl_MemoHandling.Location = new Point(11, 84);
            lbl_MemoTerritory.Location = new Point(11, 112);
            lbl_MemoBranch.Location = new Point(11, 140);
            lbl_Attachment.Location = new Point(434, 28);

            border_cmbBank.Location = new Point(189, 28);
            cmb_MemoBank.Location = new Point(192, 30);
            txt_MemoAmount.Location = new Point(190, 56);
            txt_MemoHandling.Location = new Point(190, 84);
            txt_MemoTerritory.Location = new Point(190, 112);
            txt_MemoBranch.Location = new Point(190, 140); 
            btn_Attachment.Location = new Point(613, 28);

            dgv_Attachment.Location = new Point(434, 60);
            dgv_Attachment.Size = new Size(408, 109);
        }

        public void EnableButtons(String function)
        {
            switch (function.ToUpper())
            {
                case "NEW":
                case "EDIT":

                    btn_CRTCMDMOptSearch.Enabled = true;
                    btn_CRTCMDMOptNew.Enabled = false;
                    btn_CRTCMDMOptEdit.Enabled = false;
                    btn_CRTCMDMOptDelete.Enabled = false;
                    btn_CRTCMDMOptSave.Enabled = true;
                    btn_CRTCMDMOptClear.Enabled = true;
                    btn_CRTCMDMOptCancel.Enabled = true;
                    btn_CRTCMDMOptPrint.Enabled = false;
                    btn_CRTCMDMOptRefresh.Enabled = true;
                    break;

                case "UPLOAD": btn_CRTCMDMOptUpload.Enabled = true; break;

                case "LOAD":
                                        
                    btn_CRTCMDMOptSearch.Enabled = true;
                    btn_CRTCMDMOptNew.Enabled = true;
                    btn_CRTCMDMOptEdit.Enabled = true;
                    btn_CRTCMDMOptDelete.Enabled = true;
                    btn_CRTCMDMOptSave.Enabled = false;
                    btn_CRTCMDMOptClear.Enabled = false;
                    btn_CRTCMDMOptCancel.Enabled = false;
                    btn_CRTCMDMOptPrint.Enabled = true;
                    btn_CRTCMDMOptRefresh.Enabled = true;
                    break;

                default:

                    if (_frmUpload == null)
                    {
                        btn_CRTCMDMOptSearch.Enabled = true;
                    }
                    else
                    {
                        btn_CRTCMDMOptSearch.Enabled = false;
                    }

                    btn_CRTCMDMOptUpload.Enabled = true;
                    btn_CRTCMDMOptNew.Enabled = true;
                    btn_CRTCMDMOptEdit.Enabled = false;
                    btn_CRTCMDMOptDelete.Enabled = false;
                    btn_CRTCMDMOptSave.Enabled = false;
                    btn_CRTCMDMOptClear.Enabled = false;
                    btn_CRTCMDMOptCancel.Enabled = false;
                    btn_CRTCMDMOptPrint.Enabled = false;
                    btn_CRTCMDMOptRefresh.Enabled = true;
                    break;
            }
        }

        private void EnableControls(bool isEnable, Control _panel)
        {
            foreach (Control _ctrl in _panel.Controls)
            {
                if (_ctrl is MetroFramework.Controls.MetroTextBox && ((MetroFramework.Controls.MetroTextBox)_ctrl).ShowButton == true || 
                        _ctrl is MetroFramework.Controls.MetroDateTime ||
                        _ctrl is ComboBox || _ctrl is DataGridView || _ctrl is Button)
                {
                    _ctrl.Enabled = isEnable;
                }
                else if (_ctrl is Panel)
                {
                    this.EnableControls(isEnable, _ctrl);
                }
            }

            txt_CRTCMDMNo.Enabled = true;
        }

        private void ControlVisible(bool isVisible, List<Control> _controls)
        {
            foreach (Control _ctrl in _controls)
            {
                _ctrl.Visible = isVisible;
            }
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void LoadInquiry()
        {
            _Task = "LOAD INQUIRY";
            _TblCMDM = new TblCMDM { EmpID = _InquiryEmp };

            this.UseBackgroundWorker();
        }

        private void ComputeDataGridView(object sender)
        {
            switch (((DataGridView)sender).Tag.ToString().ToUpper())
            {
                case "MEMO":

                    lbl_EntryDebit.Text = _utility.DgvComputeTotal(ref dgv_MemoEntry, "Memo_Debit").ToString("N2");
                    lbl_EntryCredit.Text = _utility.DgvComputeTotal(ref dgv_MemoEntry, "Memo_Credit").ToString("N2");
                    lbl_EntryTotalRow.Text = "Total Rows : " + dgv_MemoEntry.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count();
                    break;

                case "INQUIRY":

                    lbl_InqTotalRow.Text = "Total Rows : " + dgv_InqTransactionDtl.RowCount;
                    lbl_InqTotalAmount.Text = _utility.DgvComputeTotal(ref dgv_InqTransactionDtl, "inq_Amount").ToString("N2");
                    break;

                case "FOR POSTING":

                    _utility.AddSelectAllToDgv(dgv_PSTForPosting, "PSTForPostingAll");
                    lbl_PSTForPostingRows.Text = "Total Rows : " + dgv_PSTForPosting.RowCount;
                    break;

                case "HISTORY": lbl_HistoryInfoCount.Text = "Total Rows : " + dgv_HistoryInfo.RowCount; break;
            }
        }

        #endregion

        #region Rules

        private Boolean CanLoadCMDM()
        {
            if (_NewCMDM)
            {
                if (_MsgBox.NotifyInterface("CMDM | LOAD", "You are currently creating a new CMDM.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            if (_EditCMDM)
            {
                if (_MsgBox.NotifyInterface("CMDM | LOAD", "You are currently editing " + txt_CRTCMDMNo.Text + ".\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanCreateCMDM()
        {
            if (_NewCMDM)
            {
                _MsgBox.NotifyInterface("CMDM | NEW", "You're already creating new CMDM.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditCMDM)
            {
                if (_MsgBox.NotifyInterface("CMDM | NEW", "You are currently editing " + txt_CRTCMDMNo.Text + "\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    return true;
                }

                return false;
            }

            return true;
        }

        private Boolean CanEditCMDM()
        {
            if (_NewCMDM)
            {
                _MsgBox.NotifyInterface("CMDM | EDIT", "New CMDM is still in process.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditCMDM)
            {
                _MsgBox.NotifyInterface("CMDM | EDIT", "You're already editing " + txt_CRTCMDMNo.Text + ".", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _pnlCMDMPresenter.CanDoTask("EDIT");

            return _CanDoTask;
        }

        private Boolean CanDeleteCMDM()
        {
            if (_NewCMDM)
            {
                _MsgBox.NotifyInterface("CMDM | DELETE", "You're creating a new CMDM.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditCMDM)
            {
                _MsgBox.NotifyInterface("CMDM | DELETE", "You're currently editing " + txt_CRTCMDMNo.Text + " .\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _SelectedCMDMNo = txt_CRTCMDMNo.Text.ToUpper();
            _pnlCMDMPresenter.CanDoTask("DELETE");

            if (_CanDoTask != true)
            {
                return false;
            }

            //if (_ConfirmDialog.ShowConfirmDialog(ref _SelectedCMDMNo, frmDeleteBox.InputDialogType.Void) != DialogResult.Yes)
            //{
            //    return false;
            //}

            if (_MsgBox.NotifyInterface("CMDM | VOID", "Are you sure to void " + _SelectedCMDMNo + " ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanSaveCMDM()
        {
            switch (_Task.ToUpper())
            {
                case "NEW MEMO":
                case "EDIT MEMO": if (!_utility.isValidDate(txt_CRTCMDMTrxDate.Text, "CMDM")) { return false; }

                    _TblCMDM = new Domain.Models.TblCMDM
                    {
                        CMDMNo = txt_CRTCMDMNo.Text,
                        CMDMType = cmb_CRTCMDMType.SelectedValue.ToString().ToUpper(),
                        TransactionDate = String.IsNullOrWhiteSpace(txt_CRTCMDMTrxDate.Text) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(txt_CRTCMDMTrxDate.Text),
                        Reference = txt_CRTCMDMReference.Text.ToUpper().Trim(),
                        Remarks = txt_CRTCMDMRemarks.Text.Trim(),
                        AccountNo = cmb_MemoBank.SelectedValue == null ? String.Empty : cmb_MemoBank.SelectedValue.ToString(),
                        EmpID = txt_MemoEmpID.Text,
                        EmpName = txt_MemoEmpName.Text,
                        TerritoryCode = txt_MemoTerritory.Text.Split('/').FirstOrDefault(),
                        RegionCode = txt_MemoTerritory.Text.Split('/').LastOrDefault(),
                        BranchCode = txt_MemoBranch.Text,
                        AdvancesType = cmb_MemoAdvances.Text,
                        Settlement = cmb_MemoSettlement.Text,
                        Match = cmb_MemoMatch.Visible == true ? cmb_MemoMatch.SelectedItem == null ? String.Empty : cmb_MemoMatch.SelectedValue.ToString() : String.Empty,
                        Amount = String.IsNullOrWhiteSpace(txt_MemoAmount.Text) ? 0 : Convert.ToDecimal(txt_MemoAmount.Text),
                        HandlingFee = String.IsNullOrWhiteSpace(txt_MemoHandling.Text) ? 0 : Convert.ToDecimal(txt_MemoHandling.Text),
                        AuditUser = GlobalVar.TblUser.EmpCode,
                        AuditDate = DateTime.Now,
                        EditUser = GlobalVar.TblUser.EmpCode,
                        EditDate = DateTime.Now
                    };

                    _pnlCMDMPresenter.CanDoTask("NEW");

                    if (_CanDoTask != true) { return false; }
                    break;

                case "UPLOAD": _pnlCMDMPresenter.CanDoTask("UPLOAD");

                    if (_CanDoTask != true) { return false; }
                    break;
            }

            if (_MsgBox.NotifyInterface("CMDM | SAVE", "CMDM will be saved.\nDo you want to continue ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanViewForPosting()
        {
            if (String.IsNullOrWhiteSpace(txt_PSTDateFrom.Text) || String.IsNullOrWhiteSpace(txt_PSTDateTo.Text))
            {
                _MsgBox.NotifyInterface("CMDM | POSTING", "Please indicate date range you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (!_utility.isValidDate(txt_PSTDateFrom.Text, "CMDM | POSTING") || !_utility.isValidDate(txt_PSTDateTo.Text, "CMDM | POSTING"))
            {
                return false;
            }
            else if (Convert.ToDateTime(txt_PSTDateFrom.Text) > Convert.ToDateTime(txt_PSTDateTo.Text))
            {
                _MsgBox.NotifyInterface("CMDM | POSTING", "Date FROM should be less than Date TO.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (comboBox1.SelectedItem == null || String.IsNullOrWhiteSpace(comboBox1.Text))
            {
                _MsgBox.NotifyInterface("CMDM | POSTING", "Please select CMDM Type you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (comboBox2.SelectedItem == null || String.IsNullOrWhiteSpace(comboBox2.Text))
            {
                _MsgBox.NotifyInterface("CMDM | POSTING", "Please select status you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _DateRangeFrom = Convert.ToDateTime(txt_PSTDateFrom.Text);
            _DateRangeTo = Convert.ToDateTime(txt_PSTDateTo.Text);
            _FilterCMDMType = comboBox1.SelectedValue.ToString();
            _FilterStatus = comboBox2.Text;

            return true;
        }

        private Boolean CanPostVoidCMDM(String _do, DataGridView _dgv)
        {
            if (_dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() <= 0)
            {
                _MsgBox.NotifyInterface("CMDM | POSTING", "Please select CMDM you want to " + _do + ".", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _ListForPostVoid = new List<TblCMDM>();

            foreach (DataGridViewRow _row in _dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true))
            {
                _TblCMDM = new TblCMDM
                {
                    CMDMNo = _row.Cells["ForPosting_CMDMNo"].Value.ToString(),
                    CMDMType = _row.Cells["ForPosting_CMDMTypeID"].Value.ToString(),
                    Status = _row.Cells["ForPosting_Status"].Value.ToString(),
                    EditUser = GlobalVar.TblUser.EmpCode
                };

                _ListForPostVoid.Add(_TblCMDM);
                _pnlCMDMPresenter.CanDoTask(_do.ToUpper());

                if (_CanDoTask != true)
                {
                    return false;
                }
            }

            switch (_do.ToUpper())
            {
                case "POST":

                    if (_MsgBox.NotifyInterface("CMDM | POST", "Are you sure you want to post selected items ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                    {
                        return false;
                    }

                    //if (_ConfirmDialog.ShowConfirmDialog(frmDeleteBox.InputDialogType.Post, "Are you sure you want to post selected items ?") != DialogResult.Yes)
                    //{
                    //    return false;
                    //}

                    break;

                case "VOID":

                    if (_MsgBox.NotifyInterface("CMDM | VOID", "Are you sure you want to void selected items ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                    {
                        return false;
                    }

                    //if (_ConfirmDialog.ShowConfirmDialog(frmDeleteBox.InputDialogType.Void, "Are you sure you want to void selected items ?") != DialogResult.Yes)
                    //{
                    //    return false;
                    //}

                    break;
            }

            return true;
        }

        private Boolean CanAddEntry(DataGridViewRow _DgvRow, String ColumnHeader)
        {
            if (_DgvRow.IsNewRow)
            {
                return false;
            }

            switch (ColumnHeader.ToUpper())
            {
                case "COA":

                    if (!_ListTblChartOfAccounts.Any(a => a.AccountCode == _DgvRow.Cells["Memo_COA"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("CMDM | ADD ENTRY", "Please select a Chart of Account you want to entry.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["Memo_COA"].Value = _ListTblChartOfAccounts.Where(a => a.AccountCode == _DgvRow.Cells["Memo_COA"].Value.ToString()).Select(a => a.AccountCode).FirstOrDefault();
                        _DgvRow.Cells["Memo_Description"].Value = _ListTblChartOfAccounts.Where(a => a.AccountCode == _DgvRow.Cells["Memo_COA"].Value.ToString()).Select(a => a.AccountDesc).FirstOrDefault();

                        if (String.IsNullOrWhiteSpace(_DgvRow.Cells["Memo_Branch"].Value.ToString()))
                        {
                            _DgvRow.Cells["Memo_Territory"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == txt_MemoBranch.Text.ToUpper()).Select(a => a.TerritoryAcc).FirstOrDefault();
                            _DgvRow.Cells["Memo_Region"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == txt_MemoBranch.Text.ToUpper()).Select(a => a.DivisionAcc).FirstOrDefault();
                            _DgvRow.Cells["Memo_BranchAcc"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == txt_MemoBranch.Text.ToUpper()).Select(a => a.DeptAcc).FirstOrDefault();
                            _DgvRow.Cells["Memo_Branch"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == txt_MemoBranch.Text.ToUpper()).Select(a => a.DeptCode).FirstOrDefault();
                        }
                    }

                    break;


                case "DESCRIPTION":

                    if (!_ListTblChartOfAccounts.Any(a => a.AccountDesc == _DgvRow.Cells["Memo_Description"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("CMDM | ADD ENTRY", "Please select a Chart of Account you want to entry.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["Memo_COA"].Value = _ListTblChartOfAccounts.Where(a => a.AccountDesc == _DgvRow.Cells["Memo_Description"].Value.ToString()).Select(a => a.AccountCode).FirstOrDefault();
                        _DgvRow.Cells["Memo_Description"].Value = _ListTblChartOfAccounts.Where(a => a.AccountDesc == _DgvRow.Cells["Memo_Description"].Value.ToString()).Select(a => a.AccountDesc).FirstOrDefault();

                        if (String.IsNullOrWhiteSpace(_DgvRow.Cells["Memo_Branch"].Value.ToString()))
                        {
                            _DgvRow.Cells["Memo_Territory"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == txt_MemoBranch.Text.ToUpper()).Select(a => a.TerritoryAcc).FirstOrDefault();
                            _DgvRow.Cells["Memo_Region"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == txt_MemoBranch.Text.ToUpper()).Select(a => a.DivisionAcc).FirstOrDefault();
                            _DgvRow.Cells["Memo_BranchAcc"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == txt_MemoBranch.Text.ToUpper()).Select(a => a.DeptAcc).FirstOrDefault();
                            _DgvRow.Cells["Memo_Branch"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == txt_MemoBranch.Text.ToUpper()).Select(a => a.DeptCode).FirstOrDefault();
                        }
                    }

                    break;

                case "DEPARTMENT CODE":

                    if (!_ListqryAccountCodes.Any(a => a.DeptCode == _DgvRow.Cells["Memo_Branch"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("CMDM | ADD ENTRY", "Please select valid Branch Code.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["Memo_Territory"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == _DgvRow.Cells["Memo_Branch"].Value.ToString()).Select(a => a.TerritoryAcc).FirstOrDefault();
                        _DgvRow.Cells["Memo_Region"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == _DgvRow.Cells["Memo_Branch"].Value.ToString()).Select(a => a.DivisionAcc).FirstOrDefault();
                        _DgvRow.Cells["Memo_BranchAcc"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == _DgvRow.Cells["Memo_Branch"].Value.ToString()).Select(a => a.DeptAcc).FirstOrDefault();
                        _DgvRow.Cells["Memo_Branch"].Value = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == _DgvRow.Cells["Memo_Branch"].Value.ToString()).Select(a => a.DeptCode).FirstOrDefault();
                    }

                    break;

                case "DEBIT":
                case "CREDIT":

                    decimal _debit, _credit;
                    decimal.TryParse(_DgvRow.Cells["Memo_Debit"].Value.ToString(), out _debit);
                    decimal.TryParse(_DgvRow.Cells["Memo_Credit"].Value.ToString(), out _credit);

                    if (_debit <= 0 && _credit <= 0 || _debit != 0 && _credit != 0)
                    {
                        _MsgBox.NotifyInterface("CMDM | ADD ENTRY", "Invalid Debit and Credit are detected in row " + (_DgvRow.Index + 1).ToString() + ".", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["Memo_Debit"].Value = _debit.ToString("N2");
                        _DgvRow.Cells["Memo_Credit"].Value = _credit.ToString("N2");

                        this.ComputeDataGridView(dgv_MemoEntry);
                    }

                    break;

                default: return false;
            }

            return true;
        }

        private Boolean CanDeleteEntry()
        {
            if (dgv_MemoEntry.SelectedRows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count() <= 0)
            {
                _MsgBox.NotifyInterface("CMDM | DELETE ENTRY", "Please select entries you want to delete.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_MsgBox.NotifyInterface("CMDM | DELETE ENTRY", "Are you sure you want to remove selected entries ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanPrint()
        {
            if (_NewCMDM)
            {
                _MsgBox.NotifyInterface("CMDM | PRINT", "You are currently creating a new CMDM.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditCMDM)
            {
                _MsgBox.NotifyInterface("CMDM | PRINT", "Please save the CMDM first before printing.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _utility.CreateFolder(_CMDMOutBox);

            return true;
        }

        private Boolean CanRemoveAttachment()
        {
            if (dgv_Attachment.SelectedRows.Count <= 0)
            {
                _MsgBox.NotifyInterface("CMDM | ATTACHMENT", "Please highlight or select file you want to remove from attachment.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_MsgBox.NotifyInterface("CMDM | ATTACHMENT", "Are you sure to you want to remove selected files ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.No)
            {
                return false;
            }

            return true;
        }

        private Boolean CanDownload()
        {
            if (_NewCMDM)
            {
                _MsgBox.NotifyInterface("CMDM | DOWNLOAD", "You are currently creating a new CMDM.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            return true;
        }

        private Boolean CanViewInquiry()
        {
            if (String.IsNullOrWhiteSpace(txt_InqDateFrom.Text) || String.IsNullOrWhiteSpace(txt_InqDateTo.Text))
            {
                _MsgBox.NotifyInterface("CMDM | INQUIRY", "Please indicate date range you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (!_utility.isValidDate(txt_InqDateFrom.Text, "CMDM | INQUIRY") || !_utility.isValidDate(txt_InqDateTo.Text, "CMDM | INQUIRY"))
            {
                return false;
            }
            else if (Convert.ToDateTime(txt_InqDateFrom.Text) > Convert.ToDateTime(txt_InqDateTo.Text))
            {
                _MsgBox.NotifyInterface("CMDM | INQUIRY", "Date FROM should be less than Date TO.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (String.IsNullOrWhiteSpace(_InquiryEmp) || String.IsNullOrWhiteSpace(txt_InqEmpName.Text))
            {
                _MsgBox.NotifyInterface("CMDM | INQUIRY", "Please select an employee.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _DateRangeFrom = Convert.ToDateTime(txt_InqDateFrom.Text);
            _DateRangeTo = Convert.ToDateTime(txt_InqDateTo.Text);

            return true;
        }

        private Boolean CanViewDetails(DataGridView dgv)
        {
            if (dgv.Columns.Cast<DataGridViewColumn>().Where(a => a.GetType() == typeof(DataGridViewCheckBoxColumn)).Count() > 0)
            {
                if (dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() <= 0)
                {
                    _MsgBox.NotifyInterface("CMDM | VIEW", "Please select one(1) CMDM you want to view\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                    return false;
                }

                _SelectedCMDMNo = dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Select(a => a.Cells[1].Value.ToString()).FirstOrDefault();
            }
            else
            {
                if (dgv.SelectedRows.Count != 1)
                {
                    _MsgBox.NotifyInterface("CMDM | VIEW", "Please highlight or select one(1) CMDM you want to view.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                    return false;
                }

                _SelectedCMDMNo = dgv.SelectedRows[0].Cells[dgv.Columns.Cast<DataGridViewColumn>().Where(a => a.DataPropertyName == "CMDMNo").Select(a => a.Index).FirstOrDefault()].Value.ToString();
            }

            return true;
        }

        private Boolean CanPrintSOA()
        {
            if (dgv_InqTransactionDtl.RowCount <= 0)
            {
                _MsgBox.NotifyInterface("CMDM | PRINT SOA", "No transactions can be printed.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (dgv_InqTransactionDtl.SelectedRows.Count <= 0)
            {
                _MsgBox.NotifyInterface("CMDM | PRINT SOA", "Please select one(1) transaction you want to print.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            return true;
        }

        private Boolean CanCreateDefaultRow()
        {
            if (_DtEntrySource.Rows.Count > 3 || _NewCMDM == false)
            {
                return false;
            }

            return true;
        }

        private Boolean CanViewCMDMHistory()
        {
            if (String.IsNullOrWhiteSpace(txt_HistoryDateFrom.Text) || String.IsNullOrWhiteSpace(txt_HistoryDateTo.Text))
            {
                _MsgBox.NotifyInterface("CMDM | HISTORY", "Please indicate date range you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (!_utility.isValidDate(txt_HistoryDateFrom.Text, "CMDM | HISTORY") || !_utility.isValidDate(txt_HistoryDateTo.Text, "CMDM | HISTORY"))
            {
                return false;
            }
            else if (Convert.ToDateTime(txt_HistoryDateFrom.Text) > Convert.ToDateTime(txt_HistoryDateTo.Text))
            {
                _MsgBox.NotifyInterface("CMDM | HISTORY", "Date FROM should be less than Date TO.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (comboBox3.SelectedItem == null || String.IsNullOrWhiteSpace(comboBox3.Text))
            {
                _MsgBox.NotifyInterface("CMDM | HISTORY", "Please select CMDM Type you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (comboBox4.SelectedItem == null || String.IsNullOrWhiteSpace(comboBox4.Text))
            {
                _MsgBox.NotifyInterface("CMDM | HISTORY", "Please select CMDM Author.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _DateRangeFrom = Convert.ToDateTime(txt_HistoryDateFrom.Text);
            _DateRangeTo = Convert.ToDateTime(txt_HistoryDateTo.Text);
            _FilterCMDMType = comboBox3.SelectedValue.ToString();
            _FilterAuthor = comboBox4.SelectedValue.ToString();

            return true;
        }

        #endregion

        #region Events & Methods

        #region CREATE CMDM

        private void btn_CRTCMDMOptSearch_Click(object sender, EventArgs e)
        {
            switch (pnl_CRTCMDMSearch.Height)
            {
                case 0: PanelAnimation.ShowAnimation(pnl_CRTCMDMSearch, 35);
                    break;

                case 35: PanelAnimation.HideAnimation(pnl_CRTCMDMSearch);
                    _utility.Clear(pnl_CRTCMDMSearch);
                    break;
            }
        }

        private void btn_CRTCMDMOptUpload_Click(object sender, EventArgs e)
        {
            _frmUpload = new frmCMDMUpload(this);
            _frmUpload.Show();

            btn_CRTCMDMOptUpload.Enabled = false;
        }

        private void btn_CRTCMDMOptNew_Click(object sender, EventArgs e)
        {
            if (this.CanCreateCMDM())
            {
                this.NewCMDM();
            }
        }

        private void btn_CRTCMDMOptEdit_Click(object sender, EventArgs e)
        {
            if (this.CanEditCMDM())
            {
                this.EditCMDM();
            }
        }

        private void btn_CRTCMDMOptDelete_Click(object sender, EventArgs e)
        {
            if (this.CanDeleteCMDM())
            {
                _Task = "DELETE MEMO";
                this.UseBackgroundWorker();
            }
        }

        private void btn_CRTCMDMOptSave_Click(object sender, EventArgs e)
        {
            if (this.CanSaveCMDM())
            {
                switch (_Task.ToUpper())
                {
                    case "NEW MEMO":
                    case "EDIT MEMO": this.UseBackgroundWorker(); break;

                    case "UPLOAD": this.SaveUpload(); break;
                }
            }
        }

        private void btn_CRTCMDMOptClear_Click(object sender, EventArgs e)
        {
            _utility.Clear(pnl_CRTCMDMForm);

            if (_EditCMDM)
            {
                txt_CRTCMDMNo.Text = _TblCMDM.CMDMNo;
                cmb_CRTCMDMType.Text = _TblCMDM.CMDMType;
            }
        }

        private void btn_CRTCMDMOptCancel_Click(object sender, EventArgs e)
        {
            if (this.CanLoadCMDM())
            {
                if (_NewCMDM)
                {
                    this.DefaultDisplay();
                }

                if (_EditCMDM)
                {
                    this.LoadCMDM(txt_CRTCMDMNo.Text);
                }
            }
        }

        private void btn_CRTCMDMOptPrint_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);

            PrintContextMenu.Show(ptLowerLeft);
        }

        private void btn_CRTCMDMOptRefresh_Click(object sender, EventArgs e)
        {
            this.RefreshReference();
        }

        private void btn_CRTCMDMOptDefaultEntry_Click(object sender, EventArgs e)
        {
            frmSetEntry _f = new frmSetEntry();
            _f.Show();
        }

        private void btn_CRTCMDMOptDownload_Click(object sender, EventArgs e)
        {
            string[] FileNames = new string[] { "CMDM_LOADER" };
            _utility.Download_Template_Loader(FileNames, _LoaderTemplate_Path, _CMDMOutBox + @"\", true);
        }

        private void btn_Attachment_Click(object sender, EventArgs e)
        {
            _ofd = new OpenFileDialog();
            _ofd.Filter = "Text files (*.txt)|*.txt|CSV files (*.csv)|*.csv|Excel Files|*.xls;*.xlsx|Word Documents|*.doc|Pdf Files|*.pdf|Image Files(*.BMP;*.JPG;*.PNG)|*.BMP;*.JPG;*.PNG";

            if (_ofd.ShowDialog() == DialogResult.OK)
            {
                dgv_Attachment.Rows.Add(_ofd.FileName, Path.GetFileName(_ofd.FileName));
            }
        }

        private void txt_CRTCMDMTrxDate_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "CMDM"))
            {
                Point ptLowerLeft = new Point(0, txt_CRTCMDMTrxDate.Height);
                ptLowerLeft = txt_CRTCMDMTrxDate.PointToScreen(ptLowerLeft);
                cal_CMDMCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_CMDMHeader.Height + CMDMTabSelector.Height + txt_CRTCMDMTrxDate.Height)));
                cal_CMDMCalendar.Tag = txt_CRTCMDMTrxDate.Tag.ToString();
                cal_CMDMCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_CRTCMDMTrxDate.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_CRTCMDMTrxDate.Text);
                cal_CMDMCalendar.Visible = true;
                this.ActiveControl = cal_CMDMCalendar;
            }
        }

        private void txt_MemoEmpName_TextChanged(object sender, EventArgs e)
        {
            if (cmb_CRTCMDMType.Text.ToUpper() == "CREDIT MEMO")
            {
                _utility.InvokeComboBox(cmb_MemoMatch, "Principal", "CMDMNo", _utility.ToDataTable<qryMatch>(_MatchSource.Where(a => a.EmpID == txt_MemoEmpID.Text).ToList()));
            }
        }

        private void cmb_CRTCMDMTagType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmb_CRTCMDMTagType.SelectedItem != null)
            {
                _Task = "SHOW BATCH";
                _SelectedTagType = cmb_CRTCMDMTagType.SelectedItem.ToString();

                this.UseBackgroundWorker();
            }
        }

        private void cmb_CRTCMDMBatch_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmb_CRTCMDMBatch.SelectedItem != null)
            {
                this.NewCMDM();

                txt_CRTCMDMNo.Text = String.Empty;
                cmb_CRTCMDMType.SelectedIndex = 0;
                txt_CRTCMDMTrxDate.Text = new DateTime(2017, 06, 17).ToString("MM/dd/yyyy");
                txt_CRTCMDMReference.Text = cmb_CRTCMDMBatch.SelectedItem.ToString();
                txt_CRTCMDMRemarks.Text = "0611370  CMIPIL UN-REM";

                txt_MemoEmpName.Text = "RECORTE, RODRIGO";
                cmb_MemoAdvances.SelectedIndex = 0;
                cmb_MemoSettlement.SelectedIndex = 5;
                txt_MemoAmount.Text = "550.00";
                txt_MemoHandling.Text = "0.00";
                txt_MemoTerritory.Text = "MWT";
                txt_MemoBranch.Text = "IPIL";
            }
        }

        private void cmb_CRTCMDMType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmb_CRTCMDMType.Text.ToUpper())
            {
                case "CREDIT MEMO":
                case "DEBIT MEMO":
                case "INCREASE ADJUSTMENTS":

                    this.CMDMAnimation(pnl_Memo, 210);
                    dgv_MemoEntry.Enabled = true;
                    dgv_MemoEntry.AllowUserToAddRows = true;
                    break;

                default:

                    this.CMDMAnimation(pnl_Memo, 0);
                    dgv_MemoEntry.Enabled = false;
                    dgv_MemoEntry.AllowUserToAddRows = false;
                    break;
            }
        }

        private void cmb_MemoBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_CRTCMDMType.SelectedValue != null)
            {
                if (!String.IsNullOrWhiteSpace(txt_MemoAmount.Text) || !String.IsNullOrWhiteSpace(txt_MemoHandling.Text))
                {
                    if (this.CanCreateDefaultRow())
                    {
                        _pnlCMDMPresenter.CreateDefaultEntry();
                    }
                }
            }
        }

        private void dgv_MemoEntry_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.CanAddEntry(dgv_MemoEntry.Rows[e.RowIndex], dgv_MemoEntry.CurrentCell.OwningColumn.HeaderText);
        }

        private void dgv_MemoEntry_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            switch (dgv_MemoEntry.Columns[e.ColumnIndex].Name)
            {
                //case "Memo_COA":
                case "Memo_Description":
                case "Memo_Branch": dgv_MemoEntry.BeginEdit(true); break;

                case "Memo_Territory":
                case "Memo_Region": SendKeys.Send("{TAB}"); break;
            }
        }

        private void dgv_MemoEntry_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox)
            {
                switch (dgv_MemoEntry.Columns[dgv_MemoEntry.CurrentCell.ColumnIndex].Name)
                {
                    case "Memo_COA":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_ListTblChartOfAccounts.Select(a => a.AccountCode).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Normal;
                        ((TextBox)e.Control).KeyPress += HandleNumeric;
                        ((TextBox)e.Control).KeyPress -= HandleMoney;
                        break;

                    case "Memo_Description":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_ListTblChartOfAccounts.Select(a => a.AccountDesc).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Normal;
                        ((TextBox)e.Control).KeyPress -= HandleNumeric;
                        ((TextBox)e.Control).KeyPress -= HandleMoney;
                        break;

                    case "Memo_Branch":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_ListqryAccountCodes.Select(a => a.DeptCode).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).KeyPress -= HandleNumeric;
                        ((TextBox)e.Control).KeyPress -= HandleMoney;
                        break;

                    case "Memo_Debit":
                    case "Memo_Credit": ((TextBox)e.Control).KeyPress += HandleMoney; break;
                }
            }
        }

        #endregion

        #region INQUIRY

        private void btn_InquiryOptPrint_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);

            Context_AddEntry.Visible = false;
            Context_DeleteEntry.Visible = false;
            Context_PostCMDM.Visible = false;
            Context_VoidCMDM.Visible = false;
            Context_RemoveAttachment.Visible = false;
            Context_ViewAttachment.Visible = false;
            Context_ViewCMDM.Visible = false;
            Context_ViewNewTab.Visible = false;
            Context_PrintSOA.Visible = true;
            Context_ExportSOA.Visible = true;
            Context_History.Visible = false;

            CMDMMenuStrip.Show(ptLowerLeft);
        }

        private void btn_InqView_Click(object sender, EventArgs e)
        {
            if (this.CanViewInquiry())
            {
                this.LoadInquiry();
            }

            //(dgv_InqTransactionDtl.DataSource as DataTable).DefaultView.RowFilter = "(TransactionDate >= #" + date_InqFrom.Value.ToString("MM/dd/yyyy") + "# AND TransactionDate <= #" + date_InqTo.Value.ToString("MM/dd/yyyy") + "#)";
        }

        private void txt_InqDateFrom_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "CMDM | INQUIRY"))
            {
                Point ptLowerLeft = new Point(0, txt_InqDateFrom.Height);
                ptLowerLeft = txt_InqDateFrom.PointToScreen(ptLowerLeft);
                cal_CMDMCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_CMDMHeader.Height + CMDMTabSelector.Height + txt_InqDateFrom.Height)));
                cal_CMDMCalendar.Tag = txt_InqDateFrom.Tag.ToString();
                cal_CMDMCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_InqDateFrom.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_InqDateFrom.Text);
                cal_CMDMCalendar.Visible = true;
                this.ActiveControl = cal_CMDMCalendar;
            }
        }

        private void txt_InqDateTo_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "CMDM | INQUIRY"))
            {
                Point ptLowerLeft = new Point(0, txt_InqDateTo.Height);
                ptLowerLeft = txt_InqDateTo.PointToScreen(ptLowerLeft);
                cal_CMDMCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_CMDMHeader.Height + CMDMTabSelector.Height + txt_InqDateTo.Height)));
                cal_CMDMCalendar.Tag = txt_InqDateTo.Tag.ToString();
                cal_CMDMCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_InqDateTo.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_InqDateTo.Text);
                cal_CMDMCalendar.Visible = true;
                this.ActiveControl = cal_CMDMCalendar;
            }
        }

        #endregion

        #region POSTING

        private void btn_PSTOptSearch_Click(object sender, EventArgs e)
        {
            if (this.CanViewForPosting())
            {
                this.LoadPosting();
            }
        }

        private void btn_PSTOptPost_Click(object sender, EventArgs e)
        {
            if (this.CanPostVoidCMDM("Post", dgv_PSTForPosting))
            {
                _Task = "POST CMDM";
                this.PostVoidCMDM("POSTED");
            }
        }

        private void btn_PSTOptVoid_Click(object sender, EventArgs e)
        {
            if (this.CanPostVoidCMDM("Void", dgv_PSTForPosting))
            {
                _Task = "VOID CMDM";
                this.PostVoidCMDM("VOID");
            }
        }

        private void txt_PSTDateFrom_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "CMDM | POSTING"))
            {
                Point ptLowerLeft = new Point(0, txt_PSTDateFrom.Height);
                ptLowerLeft = txt_PSTDateFrom.PointToScreen(ptLowerLeft);
                cal_CMDMCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_CMDMHeader.Height + CMDMTabSelector.Height + txt_PSTDateFrom.Height)));
                cal_CMDMCalendar.Tag = txt_PSTDateFrom.Tag.ToString();
                cal_CMDMCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_PSTDateFrom.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_PSTDateFrom.Text);
                cal_CMDMCalendar.Visible = true;
                this.ActiveControl = cal_CMDMCalendar;
            }
        }

        private void txt_PSTDateTo_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "CMDM | POSTING"))
            {
                Point ptLowerLeft = new Point(0, txt_PSTDateTo.Height);
                ptLowerLeft = txt_PSTDateTo.PointToScreen(ptLowerLeft);
                cal_CMDMCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_CMDMHeader.Height + CMDMTabSelector.Height + txt_PSTDateTo.Height)));
                cal_CMDMCalendar.Tag = txt_PSTDateTo.Tag.ToString();
                cal_CMDMCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_PSTDateTo.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_PSTDateTo.Text);
                cal_CMDMCalendar.Visible = true;
                this.ActiveControl = cal_CMDMCalendar;
            }
        }

        private void cmb_PSTForPostingAuthor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_PSTForPostingAuthor.SelectedItem != null)
            {
                _utility.MultipleFilterDGV(dgv_PSTForPosting, new List<string>() { "AuthorName", cmb_PSTForPostingFilter.SelectedValue.ToString() }, new List<string>() { cmb_PSTForPostingAuthor.SelectedValue.ToString(), txt_PSTForPostingSearch.Text });
            }
        }

        #endregion

        #region HISTORY

        private void btn_HistoryOptView_Click(object sender, EventArgs e)
        {
            if (this.CanViewCMDMHistory())
            {
                _Task = "HIST RANGE";
                this.UseBackgroundWorker();
            }
        }

        private void txt_HistoryDateFrom_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "CMDM | HISTORY"))
            {
                Point ptLowerLeft = new Point(0, txt_HistoryDateFrom.Height);
                ptLowerLeft = txt_HistoryDateFrom.PointToScreen(ptLowerLeft);
                cal_CMDMCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_CMDMHeader.Height + CMDMTabSelector.Height + txt_HistoryDateFrom.Height)));
                cal_CMDMCalendar.Tag = txt_HistoryDateFrom.Tag.ToString();
                cal_CMDMCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_HistoryDateFrom.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_HistoryDateFrom.Text);
                cal_CMDMCalendar.Visible = true;
                this.ActiveControl = cal_CMDMCalendar;
            }
        }

        private void txt_HistoryDateTo_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "CMDM | HISTORY"))
            {
                Point ptLowerLeft = new Point(0, txt_HistoryDateTo.Height);
                ptLowerLeft = txt_HistoryDateTo.PointToScreen(ptLowerLeft);
                cal_CMDMCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_CMDMHeader.Height + CMDMTabSelector.Height + txt_HistoryDateTo.Height)));
                cal_CMDMCalendar.Tag = txt_HistoryDateTo.Tag.ToString();
                cal_CMDMCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_HistoryDateTo.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_HistoryDateTo.Text);
                cal_CMDMCalendar.Visible = true;
                this.ActiveControl = cal_CMDMCalendar;
            }
        }

        private void dgv_HistoryInfo_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_HistoryInfo.SelectedRows.Count == 1 && e.RowIndex > -1)
            {
                _SelectedCMDMNo = dgv_HistoryInfo.SelectedRows[0].Cells["hstry_CMDMNo"].Value.ToString();

                _pnlCMDMPresenter.LoadHistory();
                _frmLookUp = new frmLookUp(_utility.ToDataTable<vw_CMDMHistory>(_ListCMDMHistory), "", "CMDM History", new string[,] { { "CMDM", String.Empty } }, new int[] { 1, 7, 9, 10, 11, 14, 17, 20, 22, 23 });
                _frmLookUp.ShowDialog();
            }
        }

        #endregion

        #region TextBox

        private void HandleDate(object sender, KeyPressEventArgs e)
        {
            _utility.ValidateKeyPress(ref e, Utility.State.Date, (MetroFramework.Controls.MetroTextBox)sender);
        }

        private void HandleCurrency(object sender, KeyPressEventArgs e)
        {
            //MetroFramework.Controls.MetroTextBox _textBox = (MetroFramework.Controls.MetroTextBox)sender;
            _utility.ValidateKeyPress(ref e, Utility.State.Float, (MetroFramework.Controls.MetroTextBox)sender);
        }

        private void HandleMoney(object sender, KeyPressEventArgs e)
        {
            _utility.ValidateKeyPress(ref e, Utility.State.Float, (TextBox)sender);
        }

        private void HandleNumeric(object sender, KeyPressEventArgs e)
        {
            _utility.ValidateKeyPress(ref e, Utility.State.Numeric, ((TextBox)sender));
        }

        private void ShowClearButton(object sender, EventArgs e)
        {
            _utility.ShowTxtBoxClearButton(sender, e);
        }

        private void ChangeToMoney(object sender, EventArgs e)
        {
            _utility.txt_convertToDecimal_Leave(sender, e);
        }

        private void CreateDefaultRows(object sender, EventArgs e)
        {
            this.ChangeToMoney(sender, e);

            if (this.CanCreateDefaultRow())
            {
                _pnlCMDMPresenter.CreateDefaultEntry();
            }
        }

        private void SearchInGrid_ButtonClick(object sender, EventArgs e)
        {
            this.SearchInGrid(sender, new KeyEventArgs(Keys.Enter));
        }

        private void SearchInGrid(object sender, KeyEventArgs e)
        {
            switch (((MetroFramework.Controls.MetroTextBox)sender).Tag.ToString().ToUpper())
            {
                case "POST":

                    if (dgv_PSTForPosting.DataSource != null && e.KeyCode.Equals(Keys.Enter))
                    {
                        //_utility.DynamicFilterDgv(dgv_PSTForPosting, txt_PSTForPostingSearch.Text);
                        //_utility.FilterDataGridView(dgv_PSTForPosting, txt_PSTForPostingSearch.Text, cmb_PSTForPostingFilter.SelectedValue.ToString());
                        _utility.MultipleFilterDGV(dgv_PSTForPosting, new List<string>() { "AuthorName", cmb_PSTForPostingFilter.SelectedValue.ToString() }, new List<string>() { cmb_PSTForPostingAuthor.SelectedValue.ToString(), txt_PSTForPostingSearch.Text });
                    }
                    
                    break;

                case "INQUIRY":

                    if (dgv_InqTransactionDtl.DataSource != null && e.KeyCode.Equals(Keys.Enter))
                    {
                        _utility.FilterDataGridView(dgv_InqTransactionDtl, txt_InquirySearch.Text, cmb_InquiryFilter.SelectedValue.ToString());
                    }

                    break;

                case "HISTORY":

                    if (dgv_HistoryInfo.DataSource != null && e.KeyCode.Equals(Keys.Enter))
                    {
                        _utility.FilterDataGridView(dgv_HistoryInfo, txt_HistoryFilter.Text, cmb_HistoryFilter.SelectedValue.ToString());
                    }

                    break;
            }
        }

        private void txt_LookUp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.F2))
            {
                switch (((MetroFramework.Controls.MetroTextBox)sender).Tag.ToString().ToUpper())
                {
                    case "CMDMNO": _pnlCMDMPresenter.LookUpCMDM();

                        _frmLookUp = new frmLookUp(_utility.ToDataTable<TblCMDM>(_ListTblCMDM), "", "CMDM Look Up", new string[,] { { "CMDMNo", String.Empty } }, new int[] { 5, 6, 7, 8, 9, 11, 12, 13, 15, 19, 20 });
                        _frmLookUp.ShowDialog();

                        if (_frmLookUp.getSelectedRow() != null)
                        {
                            if (this.CanLoadCMDM())
                            {
                                this.LoadCMDM(_frmLookUp.getSelectedRow().Cells["CMDMNo"].Value.ToString());
                            }
                        }

                        break;

                    case "BRANCH": _pnlCMDMPresenter.LookUpBranch();

                        _frmLookUp = new frmLookUp(_utility.ToDataTable<qryAccountCodes>(_ListqryAccountCodes), "", "Department Look Up", new String[,] { { "TerritoryCode", String.Empty }, { "RegionCode", String.Empty }, { "Description", String.Empty } }, new int[] { 0, 4, 6, 7, 9 });
                        _frmLookUp.ShowDialog();

                        if (_frmLookUp.getSelectedRow() != null)
                        {
                            //txt_MemoTerritory.Text = _frmLookUp.getSelectedRow().Cells["TerritoryCode"].Value.ToString() + "/" + _frmLookUp.getSelectedRow().Cells["RegionCode"].Value.ToString();
                            //txt_MemoBranch.Text = _frmLookUp.getSelectedRow().Cells["BranchCode"].Value.ToString();
                            txt_MemoTerritory.Text = _frmLookUp.getSelectedRow().Cells["TerritoryCode"].Value.ToString() + "/" + _frmLookUp.getSelectedRow().Cells["DivisionCode"].Value.ToString();
                            txt_MemoBranch.Text = _frmLookUp.getSelectedRow().Cells["DeptCode"].Value.ToString();
                        }

                        break;

                    case "CREATE EMP":
                    case "INQUIRY EMP": _pnlCMDMPresenter.LookUpEmployee();

                        _frmLookUp = new frmLookUp(_utility.ToDataTable<TblCustomer>(_ListCustomer), "", "Employee Look Up", new int[] { 6, 7, 8, 9, 10 });
                        _frmLookUp.ShowDialog();

                        if (_frmLookUp.getSelectedRow() != null)
                        {
                            switch (((MetroFramework.Controls.MetroTextBox)sender).Tag.ToString().ToUpper())
                            {
                                case "CREATE EMP":

                                    txt_MemoEmpID.Text = _frmLookUp.getSelectedRow().Cells["CustomerID"].Value.ToString();
                                    txt_MemoEmpName.Text = String.IsNullOrWhiteSpace(_frmLookUp.getSelectedRow().Cells["CompanyName"].Value.ToString()) ? _frmLookUp.getSelectedRow().Cells["LastName"].Value.ToString() + "," + _frmLookUp.getSelectedRow().Cells["FirstName"].Value.ToString() + " " + _frmLookUp.getSelectedRow().Cells["MiddleName"].Value.ToString().Substring(0, 1) + "." : _frmLookUp.getSelectedRow().Cells["CompanyName"].Value.ToString();
                                    txt_MemoTerritory.Text = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == _frmLookUp.getSelectedRow().Cells["BranchCode"].Value.ToString()).Select(a => a.TerritoryCode).FirstOrDefault() + "/" + _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == _frmLookUp.getSelectedRow().Cells["BranchCode"].Value.ToString()).Select(a => a.DivisionCode).FirstOrDefault();
                                    txt_MemoBranch.Text = _ListqryAccountCodes.Where(a => a.DeptCode.ToUpper() == _frmLookUp.getSelectedRow().Cells["BranchCode"].Value.ToString()).Select(a => a.DeptCode).FirstOrDefault(); // _frmLookUp.getSelectedRow().Cells["DeptCode"].Value.ToString();
                                    break;

                                case "INQUIRY EMP":

                                    _InquiryEmp = _frmLookUp.getSelectedRow().Cells["CustomerID"].Value.ToString();
                                    txt_InqEmpName.Text = _frmLookUp.getSelectedRow().Cells["LastName"].Value.ToString() + "," + _frmLookUp.getSelectedRow().Cells["FirstName"].Value.ToString() + " " + _frmLookUp.getSelectedRow().Cells["MiddleName"].Value.ToString().Substring(0, 1) + ".";

                                    if (this.CanViewInquiry())
                                    {
                                        this.LoadInquiry();
                                    }

                                    break;
                            }
                        }

                        break;
                }
            }
        }

        private void txt_LookUp_ButtonClick(object sender, EventArgs e)
        {
            this.txt_LookUp_KeyDown(sender, new KeyEventArgs(Keys.F2));
        }

        #endregion

        #region DataGridView

        private void dgv_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            _utility.DgvChangeSortColor(sender, e);
        }

        private void dgv_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            _utility.AddIndexOnDgv(sender, e);
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                switch (((DataGridView)sender).Tag.ToString().ToUpper())
                {
                    case "INQUIRY": break;

                    case "FOR POSTING":

                        _utility.CheckItemOnDgv(ref dgv_PSTForPosting, e);

                        ((MaterialSkin.Controls.MaterialCheckBox)dgv_PSTForPosting.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("PSTForPostingAll").ToUpper()).FirstOrDefault()).Checked =
                            dgv_PSTForPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["ForPosting_Selection"].Value) == true).Count() == dgv_PSTForPosting.RowCount;
                        break;
                }
            }
        }

        private void dgv_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (((DataGridView)sender).SelectedRows.Count == 1 && e.RowIndex > -1)
            {
                _NewTab = new frmNewTab();
                _NewTab.ShowCMDM(((DataGridView)sender).SelectedRows[0].Cells[((DataGridView)sender).Columns.Cast<DataGridViewColumn>().Where(a => a.DataPropertyName == "CMDMNo").Select(a => a.Index).FirstOrDefault()].Value.ToString(), false);
            }
        }

        private void dgv_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            this.ComputeDataGridView(sender);
        }

        private void dgv_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.ComputeDataGridView(sender);
        }

        #endregion

        #region ContextMenuStrip

        private void CMDMMenuStrip_Opening(object sender, CancelEventArgs e)
        {
            if (CMDMMenuStrip.SourceControl != null)
            {
                switch (CMDMMenuStrip.SourceControl.Name)
                {
                    case "dgv_Attachment":

                        if (dgv_Attachment.SelectedRows.Count <= 0)
                        {
                            e.Cancel = true;
                        }
                        else
                        {
                            Context_AddEntry.Visible = false;
                            Context_DeleteEntry.Visible = false;
                            Context_PostCMDM.Visible = false;
                            Context_VoidCMDM.Visible = false;
                            Context_RemoveAttachment.Visible = _Task.ToUpper() == "LOAD MEMO" ? false : true;
                            Context_ViewAttachment.Visible = _Task.ToUpper() == "LOAD MEMO" ? true : false;
                            Context_ViewCMDM.Visible = false;
                            Context_ViewNewTab.Visible = false;
                            Context_History.Visible = false;
                            Context_PrintSOA.Visible = false;
                            Context_ExportSOA.Visible = false;
                        }

                        break;

                    case "dgv_MemoEntry":

                        if (_Task.ToUpper() == "LOAD MEMO" || dgv_MemoEntry.SelectedRows.Count <= 0)
                        {
                            e.Cancel = true;
                        }

                        Context_AddEntry.Visible = dgv_MemoEntry.SelectedRows.Count == 1 ? true : false;
                        Context_DeleteEntry.Visible = true;
                        Context_PostCMDM.Visible = false;
                        Context_VoidCMDM.Visible = false;
                        Context_RemoveAttachment.Visible = false;
                        Context_ViewAttachment.Visible = false;
                        Context_ViewCMDM.Visible = false;
                        Context_ViewNewTab.Visible = false;
                        Context_History.Visible = false;
                        Context_PrintSOA.Visible = false;
                        Context_ExportSOA.Visible = false;
                        break;

                    case "dgv_InqTransactionDtl":

                        if (dgv_InqTransactionDtl.RowCount <= 0 || dgv_InqTransactionDtl.SelectedRows.Count <= 0)
                        {
                            e.Cancel = true;
                        }
                        else
                        {
                            Context_AddEntry.Visible = false;
                            Context_DeleteEntry.Visible = false;
                            Context_PostCMDM.Visible = false;
                            Context_VoidCMDM.Visible = false;
                            Context_RemoveAttachment.Visible = false;
                            Context_ViewAttachment.Visible = false;
                            Context_ViewCMDM.Visible = true;
                            Context_ViewNewTab.Visible = true;
                            Context_History.Visible = false;
                            Context_PrintSOA.Visible = false;
                            Context_ExportSOA.Visible = false;
                        }

                        break;

                    case "dgv_PSTForPosting":

                        if (dgv_PSTForPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["ForPosting_Selection"].Value) == true).Count() <= 0)
                        {
                            e.Cancel = true;
                        }
                        else
                        {
                            Context_AddEntry.Visible = false;
                            Context_DeleteEntry.Visible = false;
                            Context_PostCMDM.Visible = true;
                            Context_VoidCMDM.Visible = true;
                            Context_RemoveAttachment.Visible = false;
                            Context_ViewAttachment.Visible = false;
                            Context_ViewCMDM.Visible = true;
                            Context_ViewNewTab.Visible = true;
                            Context_History.Visible = false;
                            Context_PrintSOA.Visible = false;
                            Context_ExportSOA.Visible = false;
                        }

                        break;

                    case "dgv_HistoryInfo":

                        if (dgv_HistoryInfo.RowCount <= 0 || dgv_HistoryInfo.SelectedRows.Count <= 0)
                        {
                            e.Cancel = true;
                        }
                        else
                        {
                            Context_AddEntry.Visible = false;
                            Context_DeleteEntry.Visible = false;
                            Context_PostCMDM.Visible = false;
                            Context_VoidCMDM.Visible = false;
                            Context_RemoveAttachment.Visible = false;
                            Context_ViewAttachment.Visible = false;
                            Context_ViewCMDM.Visible = true;
                            Context_ViewNewTab.Visible = true;
                            Context_History.Visible = true;
                            Context_PrintSOA.Visible = false;
                            Context_ExportSOA.Visible = false;
                        }

                        break;
                }
            }
        }

        private void Context_RemoveAttachment_Click(object sender, EventArgs e)
        {
            if (this.CanRemoveAttachment())
            {
                foreach (DataGridViewRow _row in dgv_Attachment.SelectedRows)
                {
                    _row.Visible = false;
                }
            }
        }

        private void Context_ViewAttachment_Click(object sender, EventArgs e)
        {
            if (dgv_Attachment.SelectedRows.Count == 1)
            {
                _utility.ViewAttachment(ref dgv_Attachment, dgv_Attachment.SelectedRows[0].Index, _CMDMLocalAttachment);
            }
        }

        private void Context_ViewCMDM_Click(object sender, EventArgs e)
        {
            if (this.CanViewDetails(((DataGridView)CMDMMenuStrip.SourceControl)))
            {
                this.LoadCMDM(_SelectedCMDMNo);
                CMDMTabControl.SelectedTab = Tab_CreateCMDM;
            }
        }

        private void Context_ViewNewTab_Click(object sender, EventArgs e)
        {
            if (this.CanViewDetails(((DataGridView)CMDMMenuStrip.SourceControl)))
            {
                _NewTab = new frmNewTab();
                _NewTab.ShowCMDM(_SelectedCMDMNo, false);
            }
        }

        private void Context_History_Click(object sender, EventArgs e)
        {
            if (dgv_HistoryInfo.SelectedRows.Count == 1 && dgv_HistoryInfo.SelectedRows[0].Cells["hstry_CMDMNo"].RowIndex > -1)
            {
                _SelectedCMDMNo = dgv_HistoryInfo.SelectedRows[0].Cells["hstry_CMDMNo"].Value.ToString();

                _pnlCMDMPresenter.LoadHistory();
                _frmLookUp = new frmLookUp(_utility.ToDataTable<vw_CMDMHistory>(_ListCMDMHistory), "", "CMDM History", new string[,] { { "CMDM", String.Empty } }, new int[] { 1, 7, 9, 10, 11, 14, 17, 20, 22, 23 });
                _frmLookUp.ShowDialog();
            }
        }

        private void Context_AddEntry_Click(object sender, EventArgs e)
        {
            if (_DtEntrySource.Rows.Count > 0 && dgv_MemoEntry.SelectedRows.Count == 1)
            {
                DataRow _newdatarow = DtEntrySource.NewRow();
                int _insertAtIndex = dgv_MemoEntry.SelectedRows[0].Index + 1;
                DtEntrySource.Rows.InsertAt(_newdatarow, _insertAtIndex);
                dgv_MemoEntry.Rows[_insertAtIndex].Selected = true;
            }
        }

        private void Context_DeleteEntry_Click(object sender, EventArgs e)
        {
            if (this.CanDeleteEntry())
            {
                foreach (DataGridViewRow _row in dgv_MemoEntry.SelectedRows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false))
                {
                    dgv_MemoEntry.Rows.Remove(_row);
                }
            }
        }

        private void Context_PrintSOA_Click(object sender, EventArgs e)
        {
            if (this.CanPrintSOA())
            {
                _TblCMDM = new Domain.Models.TblCMDM
                {
                    CMDMNo = dgv_InqTransactionDtl.SelectedRows[0].Cells["inq_SetUpSeqNo"].Value.ToString(),
                    EmpID = _InquiryEmp
                };

                _Task = "PRINT SOA";
                this.UseBackgroundWorker();
            }
        }

        private void Context_ExportSOA_Click(object sender, EventArgs e)
        {
            if (this.CanPrintSOA())
            {
                _TblCMDM = new Domain.Models.TblCMDM
                {
                    CMDMNo = dgv_InqTransactionDtl.SelectedRows[0].Cells["inq_SetUpSeqNo"].Value.ToString(),
                    EmpID = _InquiryEmp
                };

                _Task = "EXPORT SOA";
                this.UseBackgroundWorker();
            }
        }

        #endregion

        #region TabControl

        private void CMDMTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage != Tab_CreateCMDM)
            {
                if (this.CanLoadCMDM())
                {
                    this.DefaultDisplay();

                    if (e.TabPage == Tab_Posting)
                    {
                        txt_PSTDateFrom.Text = DateTime.Now.ToString("MM/dd/yyyy");
                        txt_PSTDateTo.Text = DateTime.Now.ToString("MM/dd/yyyy");
                    }
                    else if (e.TabPage == Tab_Inquiry)
                    {
                        txt_InqDateFrom.Text = DateTime.Now.ToString("MM/dd/yyyy");
                        txt_InqDateTo.Text = DateTime.Now.ToString("MM/dd/yyyy");
                    }
                    else if (e.TabPage == Tab_History)
                    {
                        txt_HistoryDateFrom.Text = DateTime.Now.ToString("MM/dd/yyyy");
                        txt_HistoryDateTo.Text = DateTime.Now.ToString("MM/dd/yyyy");
                    }
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }

        private void CMDMTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + CMDMTabControl.SelectedTab.Tag.ToString();
        }

        #endregion

        private void btn_CMDMHeaderBack_Click(object sender, EventArgs e)
        {
            if (this.CanLoadCMDM())
            {
                if (_frmUpload != null && _frmUpload.Visible == true)
                {
                    _frmUpload.Close();
                }

                this.swipe(false);
            }
        }

        private void PanelFilter_Resize(object sender, EventArgs e)
        {
            switch (((Panel)sender).Tag.ToString().ToUpper())
            {
                case "CREATE":
                    lbl_EntryDebit.Width = dgv_MemoEntry.Columns["Memo_Debit"].Width;
                    lbl_EntryCredit.Width = dgv_MemoEntry.Columns["Memo_Credit"].Width;
                    lbl_InqTotalRow.Width = pnl_InqTotal.Width / 2;
                    break;

                //case "POSTING":
                //    border_PSTForPostingFilter.Location = new Point((pnl_PSTForPostingHeader.Width + 1) - (border_PSTForPostingFilter.Width + txt_PSTForPostingSearch.Width), 3);
                //    txt_PSTForPostingSearch.Location = new Point(pnl_PSTForPostingHeader.Width - txt_PSTForPostingSearch.Width, 3);
                //    cmb_PSTForPostingFilter.Location = new Point(border_PSTForPostingFilter.Location.X + 3, 5);

                //    border_PSTForPostingAuthor.Location = new Point(border_PSTForPostingFilter.Location.X - (border_PSTForPostingAuthor.Width + 5), 3);
                //    lbl_PSTForPostingAuthor.Location = new Point(border_PSTForPostingAuthor.Location.X - (lbl_PSTForPostingAuthor.Width - 1), 3);
                //    cmb_PSTForPostingAuthor.Location = new Point(border_PSTForPostingAuthor.Location.X + 3, 5);
                //    break;

                case "INQUIRY":

                    border_InquiryFilter.Location = new Point((pnl_InqFilter.Width + 1) - (border_InquiryFilter.Width + txt_InquirySearch.Width), 3);
                    txt_InquirySearch.Location = new Point(pnl_InqFilter.Width - txt_InquirySearch.Width, 3);
                    cmb_InquiryFilter.Location = new Point(border_InquiryFilter.Location.X + 3, 5);
                    break;

                case "HISTORY":
                    border_HistoryFilter.Location = new Point((pnl_HistoryFilter.Width + 1) - (border_HistoryFilter.Width + txt_HistoryFilter.Width), 3);
                    txt_HistoryFilter.Location = new Point(pnl_HistoryFilter.Width - txt_HistoryFilter.Width, 3);
                    cmb_HistoryFilter.Location = new Point(border_HistoryFilter.Location.X + 3, 5);
                    break;
            }
        }

        private void cal_CMDMCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            switch (cal_CMDMCalendar.Tag.ToString().ToUpper())
            {
                case "CMDM": txt_CRTCMDMTrxDate.Text = cal_CMDMCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "POSTFROM": txt_PSTDateFrom.Text = cal_CMDMCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "POSTTO": txt_PSTDateTo.Text = cal_CMDMCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "HFROM": txt_HistoryDateFrom.Text = cal_CMDMCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "HTO": txt_HistoryDateTo.Text = cal_CMDMCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "IFROM": txt_InqDateFrom.Text = cal_CMDMCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "ITO": txt_InqDateTo.Text = cal_CMDMCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;
            }

            cal_CMDMCalendar.Visible = false;
        }

        private void cal_CMDMCalendar_LostFocus(object sender, EventArgs e)
        {
            cal_CMDMCalendar.Visible = false;
        }

        #endregion

        #region IpnlCMDM

        public TblUser TblUser
        {
            get { return GlobalVar.TblUser; }
        }

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("CMDM", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("CMDM | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                }
            }

            _isSuccess = e.Success;
        }

        public IList<RefCMDMType> RefCMDMType
        {
            set 
            { 
                _utility.InvokeComboBox(cmb_CRTCMDMType, "CMDMType", "CMDMTypeID", _utility.ToDataTable<RefCMDMType>(value));

                value.Insert(0, new RefCMDMType { CMDMTypeID = "", CMDMType = "ALL" });

                _utility.InvokeComboBox(comboBox1, "CMDMType", "CMDMTypeID", _utility.ToDataTable<RefCMDMType>(value));
                _utility.InvokeComboBox(comboBox3, "CMDMType", "CMDMTypeID", _utility.ToDataTable<RefCMDMType>(value));
            }
        }

        public IList<RefCMDMAdvancesType> RefCMDMAdvancesType
        {
            set { _utility.InvokeComboBox(cmb_MemoAdvances, "AdvancesType", "AdvancesType", _utility.ToDataTable<RefCMDMAdvancesType>(value)); }
        }

        public IList<RefCMDMSettlement> RefCMDMSettlement
        {
            set { _utility.InvokeComboBox(cmb_MemoSettlement, "SettlementOption", "SettlementOption", _utility.ToDataTable<RefCMDMSettlement>(value)); }
        }

        public IList<qryDepositoryBank> qryDepositoryBank
        {
            set { _utility.InvokeComboBox(cmb_MemoBank, "DepositoryBank", "AccountNo", _utility.ToDataTable<qryDepositoryBank>(value)); }
        }

        public IList<TblChartOfAccounts> TblChartOfAccounts
        {
            set { _ListTblChartOfAccounts = value; }
        }

        public IList<qryMatch> MatchSource
        {
            set { _MatchSource = value; }
        }

        public IList<TblEmployee> ListEmployee
        {
            set { _ListEmployee = value; }
        }

        public IList<TblCustomer> ListCustomer
        {
            set { _ListCustomer = value; }
        }

        public IList<TblCMDM> ListTblCMDM
        {
            set { _ListTblCMDM = value; }
        }

        public IList<String> TagType
        {
            set { _utility.InvokeComboBox(cmb_CRTCMDMTagType, value.ToList()); }
        }

        public IList<String> ListBatch
        {
            set { _utility.InvokeComboBox(cmb_CRTCMDMBatch, value.ToList()); }
        }

        public String Task
        {
            get { return _Task; }
            set { _Task = value; }
        }

        public String SelectedCMDMNo
        {
            get { return _SelectedCMDMNo; }
        }

        public Domain.Models.TblCMDM TblCMDM
        {
            get { return _TblCMDM; }
            set { _TblCMDM = value; }
        }

        public String LoadingMessage
        {
            set { backgroundWorker1.ReportProgress(_LoadingValue, value); }
        }

        public int LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public Boolean CanDoTask
        {
            get { return _CanDoTask; }
            set { _CanDoTask = value; }
        }

        public String SelectedTagType
        {
            get { return _SelectedTagType; }
        }

        public String FileName
        {
            get { return _FileName; }
        }

        public DataTable DtEntrySource
        {
            get { return _DtEntrySource; }
            set
            {
                _DtEntrySource = value;

                if (!dgv_MemoEntry.InvokeRequired)
                {
                    dgv_MemoEntry.DataSource = _DtEntrySource;
                }
            }
        }

        public IList<TblCMDM> ListInquiry
        {
            set
            {
                _ListInquiry = value;

                if (!dgv_InqTransactionDtl.InvokeRequired)
                {
                    dgv_InqTransactionDtl.DataSource = _ListInquiry;
                }
            }
        }

        public string PreparedBy
        {
            get { return GlobalVar.TblEmployee.FirstName + " " + GlobalVar.TblEmployee.LastName; }
        }

        public IList<vw_CMDM> ListViewForPosting
        {
            set { _ListViewForPosting = value; }
        }

        public IList<TblCMDM> ListForPostVoid
        {
            get { return _ListForPostVoid; }
        }

        public IList<qryAccountCodes> ListqryAccountCodes
        {
            set { _ListqryAccountCodes = value; }
        }

        public IList<TblCMDM> ListSOA
        {
            set { _ListSOA = value; }
        }

        public string SOATemplate
        {
            get { return ConfigurationManager.AppSettings.Get("CMDM_SOATemplate"); }
        }

        public string SOAOutput
        {
            get { return ConfigurationManager.AppSettings.Get("CMDM_SOAPath"); }
        }

        public string CMDMType
        {
            get { return cmb_CRTCMDMType.SelectedValue.ToString(); }
        }

        public decimal Amount
        {
            get { return String.IsNullOrWhiteSpace(txt_MemoAmount.Text) ? 0 : Convert.ToDecimal(txt_MemoAmount.Text); }
        }

        public decimal HandlingFee
        {
            get { return String.IsNullOrWhiteSpace(txt_MemoHandling.Text) ? 0 : Convert.ToDecimal(txt_MemoHandling.Text); }
        }

        public string BankAccount
        {
            get { return cmb_MemoBank.SelectedValue == null ? String.Empty : cmb_MemoBank.SelectedValue.ToString(); }
        }

        public string BranchCode
        {
            get { return String.IsNullOrWhiteSpace(txt_MemoBranch.Text) ? "" : txt_MemoBranch.Text; }
        }

        public string EntryTemplate
        {
            get { return ConfigurationManager.AppSettings.Get("Entry_Template"); }
        }

        public TblEmployee UserDetails
        {
            get { return GlobalVar.TblEmployee; }
        }

        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public DateTime DateRangeFrom
        {
            get { return _DateRangeFrom; }
        }

        public DateTime DateRangeTo
        {
            get { return _DateRangeTo; }
        }

        public string FilterCMDMType
        {
            get { return _FilterCMDMType; }
        }

        public string FilterStatus
        {
            get { return _FilterStatus; }
        }

        public IList<vw_CMDM> ListViewCMDMHistory
        {
            set { _ListViewCMDMHistory = value; }
        }

        public IList<qryUserFilter> ListCMDMUser
        {
            set
            {
                value.Insert(0, new qryUserFilter { EmpCode = "", DisplayName = "ALL" });
                _utility.InvokeComboBox(comboBox4, "DisplayName", "EmpCode", _utility.ToDataTable<qryUserFilter>(value));
            }
        }

        public string FilterAuthor
        {
            get { return _FilterAuthor; }
        }

        public IList<vw_CMDMHistory> ListCMDMHistory
        {
            set { _ListCMDMHistory = value; }
        }

        #region IReport

        public string WindowName
        {
            get { return _WindowName; }
            set { _WindowName = value; }
        }

        public string ReportName
        {
            get { return _ReportName; }
            set { _ReportName = value; }
        }

        public string SelectionFormula
        {
            get { return _SelectionFormula; }
            set { _SelectionFormula = value; }
        }

        public DataTable FormulaFields
        {
            get { return _FormulaFields; }
            set { _FormulaFields = value; }
        }

        public DataTable ParameterFields
        {
            get { return _ParameterFields; }
            set { _ParameterFields = value; }
        }

        #endregion

        #endregion

        #region Backgroundworker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                //CREATE CMDM
                case "VIEW DETAILS":
                case "LOAD REFERENCE": 
                    _pnlCMDMPresenter.LoadReferences();
                    _utility.CreateFolders(new List<String>() { _CMDMServerAttachment, _CMDMLocalAttachment });
                    break;

                case "SHOW BATCH": _pnlCMDMPresenter.LoadBatch(); break;

                case "LOAD MEMO": _pnlCMDMPresenter.LoadSelectedCMDM(); break;

                case "NEW MEMO": _pnlCMDMPresenter.SaveNewCMDM(); break;

                case "EDIT MEMO": _pnlCMDMPresenter.UpdateCMDM(); break;

                case "DELETE MEMO": _pnlCMDMPresenter.DeleteCMDM(); break;

                case "PRINT MEMO": 
                case "GEN MEMO": _pnlCMDMPresenter.PrintCMDMEntry(); break;

                case "PRINT MEMO DEPT":
                case "GEN MEMO DEPT": _pnlCMDMPresenter.PrintCMDMEntryDept(); break;

                //INQUIRY
                case "LOAD INQUIRY": _pnlCMDMPresenter.LoadCMDMInquiry(); break;

                case "PRINT SOA": _pnlCMDMPresenter.PrintSOA(); break;

                case "EXPORT SOA": _pnlCMDMPresenter.ExportSOA(); break;

                //POSTING
                case "LOAD CMDM": _pnlCMDMPresenter.LoadForPosting(); break;

                case "POST CMDM": _pnlCMDMPresenter.PostCMDM(); break;

                case "VOID CMDM": _pnlCMDMPresenter.VoidCMDM(); break;

                //HISTORY
                case "HIST RANGE": _pnlCMDMPresenter.LoadViewCMDMHistory(); break;
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (_isSuccess)
            {
                switch (_Task.ToUpper())
                {
                    case "VIEW DETAILS": //this.LoadCMDM(_ViewDetailsReference); break;

                    case "LOAD REFERENCE": this.CheckLastTask();

                        //_utility.InvokeComboBox(cmb_MemoMatch, "Principal", "CMDMNo", _utility.ToDataTable<qryMatch>(_MatchSource));

                        cmb_MemoBank.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cmb_MemoBank.AutoCompleteSource = AutoCompleteSource.ListItems;

                        cmb_MemoMatch.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cmb_MemoMatch.AutoCompleteSource = AutoCompleteSource.ListItems;

                        cmb_PSTForPostingFilter.DisplayMember = "Display";
                        cmb_PSTForPostingFilter.ValueMember = "Value";
                        cmb_PSTForPostingFilter.DataSource = dgv_PSTForPosting.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText)).Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();

                        cmb_InquiryFilter.DisplayMember = "Display";
                        cmb_InquiryFilter.ValueMember = "Value";
                        cmb_InquiryFilter.DataSource = dgv_InqTransactionDtl.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText) && a.HeaderText != "Transaction Date").Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();
                        
                        cmb_HistoryFilter.DisplayMember = "Display";
                        cmb_HistoryFilter.ValueMember = "Value";
                        cmb_HistoryFilter.DataSource = dgv_HistoryInfo.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText) && a.HeaderText != "Date").Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();

                        if (!String.IsNullOrWhiteSpace(txt_CRTCMDMNo.Text))
                        {
                            this.LoadCMDM(txt_CRTCMDMNo.Text);
                        }

                        break;

                    case "LOAD MEMO":

                        _NewCMDM = false;
                        _EditCMDM = false;

                        this.EnableButtons("LOAD");
                        this.EnableControls(false, pnl_CRTCMDMForm);

                        lbl_CRTCMDMStatus.Visible = true;
                        lbl_CRTCMDMStatus.Text = "STATUS : " + _TblCMDM.Status;
                        txt_CRTCMDMNo.ShowButton = true;
                        txt_CRTCMDMNo.Text = _TblCMDM.CMDMNo;
                        cmb_CRTCMDMType.SelectedValue = _TblCMDM.CMDMType;
                        txt_CRTCMDMTrxDate.Text = _TblCMDM.TransactionDate.ToString("MM/dd/yyyy");
                        txt_CRTCMDMReference.Text = _TblCMDM.Reference;
                        txt_CRTCMDMRemarks.Text = _TblCMDM.Remarks;
                        cmb_MemoBank.SelectedValue = _TblCMDM.AccountNo;
                        txt_MemoEmpID.Text = _TblCMDM.EmpID;
                        txt_MemoEmpName.Text = _TblCMDM.EmpName;
                        cmb_MemoAdvances.SelectedValue = _TblCMDM.AdvancesType;
                        cmb_MemoSettlement.SelectedValue = _TblCMDM.Settlement;
                        cmb_MemoMatch.SelectedValue = _TblCMDM.Match;
                        txt_MemoAmount.Text = _TblCMDM.Amount.ToString("N");
                        txt_MemoHandling.Text = _TblCMDM.HandlingFee.ToString("N");
                        txt_MemoBranch.Text = _TblCMDM.BranchCode;
                        txt_MemoTerritory.Text = _TblCMDM.TerritoryCode + "/" + _TblCMDM.RegionCode;

                        dgv_MemoEntry.DataSource = _DtEntrySource;
                        dgv_MemoEntry.Enabled = false;
                        dgv_MemoEntry.ClearSelection();
                        dgv_MemoEntry.AllowUserToAddRows = false;

                        _utility.LookUpDocs(ref dgv_Attachment, _TblCMDM.CMDMNo, _CMDMServerAttachment);

                        dgv_Attachment.Enabled = true;
                        dgv_Attachment.ClearSelection();
                        break;

                    case "NEW MEMO":

                        _utility.Create_UploadDocs(ref dgv_Attachment, _TblCMDM.CMDMNo, _CMDMServerAttachment);
                        this.LoadCMDM(_TblCMDM.CMDMNo.ToUpper());
                        break;

                    case "EDIT MEMO":
                        
                        _utility.Update_UploadDocs(ref dgv_Attachment, _TblCMDM.CMDMNo, _CMDMServerAttachment);
                        this.LoadCMDM(_TblCMDM.CMDMNo.ToUpper());
                        break;

                    case "PRINT MEMO":
                    case "PRINT MEMO DEPT":
                    case "GEN MEMO":
                    case "GEN MEMO DEPT": 
                        
                        System.Diagnostics.Process.Start(_FileName);
                        this.LoadCMDM(_TblCMDM.CMDMNo.ToUpper());
                        break;

                    case "DELETE MEMO": 

                        this.DefaultDisplay();
                        this.RefreshReference();
                        break;

                    case "LOAD CMDM": 
                        dgv_PSTForPosting.DataSource = _utility.ToDataTable<Domain.Views.vw_CMDM>(_ListViewForPosting);

                        var _comboSource = _ListViewForPosting.Select(a => new { Display = a.AuthorName, Value = a.AuthorName }).Distinct().OrderBy(a => a.Display).ToList();
                        _comboSource.Insert(0, new { Display = "ALL", Value = ""});
                        cmb_PSTForPostingAuthor.DisplayMember = "Display";
                        cmb_PSTForPostingAuthor.ValueMember = "Value";
                        cmb_PSTForPostingAuthor.DataSource = _comboSource;
                        break;

                    case "POST CMDM":
                    case "VOID CMDM": this.LoadPosting(); break;

                    case "LOAD INQUIRY": dgv_InqTransactionDtl.DataSource = _utility.ToDataTable<Domain.Models.TblCMDM>(_ListInquiry); break;

                    case "PRINT SOA":
                        frmReportViewer TransmittalReportViewer = new frmReportViewer(this);
                        TransmittalReportViewer.Show();
                        break;

                    case "HIST RANGE": dgv_HistoryInfo.DataSource = _utility.ToDataTable<vw_CMDM>(_ListViewCMDMHistory); break;
                }
            }
        }

        #endregion


        private void Context_PrintCMDM_Click(object sender, EventArgs e)
        {
            if (this.CanPrint())
            {
                _FileName = _CMDMOutBox + @"\" + _TblCMDM.CMDMNo + "_" + DateTime.Now.ToString("MMddyyyy_hhmmss") + ".pdf";

                _Task = "PRINT MEMO";
                this.UseBackgroundWorker();
            }
        }

        private void Context_PrintDept_Click(object sender, EventArgs e)
        {
            if (this.CanPrint())
            {
                _FileName = _CMDMOutBox + @"\" + _TblCMDM.CMDMNo + "_" + DateTime.Now.ToString("MMddyyyy_hhmmss") + ".pdf";

                _Task = "PRINT MEMO DEPT";
                this.UseBackgroundWorker();
            }
        }

        private void Context_GenerateCMDM_Click(object sender, EventArgs e)
        {
            if (this.CanPrint())
            {
                _FileName = _CMDMOutBox + @"\" + _TblCMDM.CMDMNo + "_" + DateTime.Now.ToString("MMddyyyy_hhmmss") + ".xls";

                _Task = "GEN MEMO";
                this.UseBackgroundWorker();
            }
        }

        private void Context_GenerateDept_Click(object sender, EventArgs e)
        {
            if (this.CanPrint())
            {
                _FileName = _CMDMOutBox + @"\" + _TblCMDM.CMDMNo + "_" + DateTime.Now.ToString("MMddyyyy_hhmmss") + ".xls";

                _Task = "GEN MEMO DEPT";
                this.UseBackgroundWorker();
            }
        }
    }
}   