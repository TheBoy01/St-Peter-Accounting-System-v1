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
using MaterialSkin.Controls;
using MetroFramework;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.Models;
using System.IO;
using System.Configuration;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Globalization;

namespace SPASv1.Forms.AR
{
    public partial class pnlJV : pnlSlider, IpnlJV
    {
        #region Variables

        private Utility _utility;
        private Form _owner;
        private frmLookUp _frmLookUp;
        private frmNewTab _NewTab;
        private frmLoading _Loading;
        private frmDeleteBox _ConfirmDialog = new frmDeleteBox();
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmSchedReversal _Reverse = new frmSchedReversal();
        private pnlJVPresenter _pnlJVPresenter;
        private DataTable _dtChartOfAccount;
        private OpenFileDialog _ofd;
        private SaveFileDialog _sfd;
        private String _JVServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("JV_AttachmentServer"), GlobalVar.RefCompany.CompanyCode, "JV", "Attachment\\");
        private String _JVLocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Local_AttachmentPath"), GlobalVar.RefCompany.CompanyCode, "JV", "Attachment\\");
        private String _LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("LoaderTemplate_Path");
        //private String _JVLoaderPath = ConfigurationManager.AppSettings.Get("JV_Loader");
        private String _JVOutBox = Path.Combine(ConfigurationManager.AppSettings.Get("Outbox"), GlobalVar.RefCompany.CompanyCode, "JV");

        private bool _NewJV;
        private bool _EditJV;
        private bool _isSuccess;

        //IpnlJV
        private Domain.Models.TblJournalVoucher _TblJournalVoucher;
        private IList<Domain.Models.TblJournalVoucher> _ListTblJournalVoucher;
        private String _Task = String.Empty;
        private String _ExcelFile;
        private DataTable _DtJVSource;
        private int _LoadingValue;
        private bool _CanDoTask;
        private IList<Domain.Views.qryAccountCodes> _ListqryAccountCodes;
        private IList<Domain.Views.vw_JournalVoucher> _ListJVForPosting;
        private IList<Domain.Models.TblJournalVoucher> _ListJVToBeApprovePost;
        private string _ReversalJV;
        private string _SelectedJV;
        private AutoCompleteStringCollection _UserSuggest;
        private DataTable _DtForExport;
        private DateTime _DateRangeFrom;
        private DateTime _DateRangeTo;
        private string _FilterSubClass;
        private string _FilterStatus;
        private string _FilterName;
        private IList<vw_JournalVoucher> _ListJVHistory;
        private IList<vw_JVHistory> _SelectedJVHistory;

        #endregion

        public pnlJV(Form owner) : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();

            _owner = owner;
            _owner.Text = this.Tag.ToString() + " - " + JVTabControl.SelectedTab.Tag.ToString();
            _utility = new Utility();
            _pnlJVPresenter = new pnlJVPresenter(this);

            dgv_Attachment.AutoGenerateColumns = false;
            dgv_CRTJVDetails.AutoGenerateColumns = false;
            dgv_JVPSTForPosting.AutoGenerateColumns = false;
            dgv_HistoryInfo.AutoGenerateColumns = false;

            cal_JVCalendar.LostFocus += cal_JVCalendar_LostFocus;
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            this.DefaultDisplay();
            this.RefreshReferences();}

        #region Function

        public void NewJVTab(bool posting)
        {
            pnl_JVHeaderSeperator.Visible = false;
            btn_JVHeaderBack.Visible = false;
            this.NewTab();

            if (posting)
            {
                JVTabControl.SelectedTab = Tab_JVPosting;
            }
        }

        public void LoadJV(String JVNo)
        {
            if (!String.IsNullOrWhiteSpace(JVNo))
            {
                _TblJournalVoucher = new Domain.Models.TblJournalVoucher { JVNo = JVNo };
                _Task = "LOAD JV";
                this.UseBackgroundWorker();
            }
        }

        private void LoadForPosting()
        {
            _Task = "LOAD FOR POSTING";
            this.UseBackgroundWorker();
        }

        private void DefaultDisplay()
        {
            _NewJV = false;
            _EditJV = false;
            _Task = String.Empty;
            _utility.Clear(pnl_CRTJVForm);
            _pnlJVPresenter.NewDtJVSource();

            lbl_CRTJVStatus.Visible = false;
            txt_CRTJVNo.ShowButton = true;
            txt_CRTJVReversal.ShowButton = false;

            this.EnableJV(false);
            this.EnableButtons(String.Empty);

            dgv_CRTJVDetails.Enabled = false;
            dgv_CRTJVDetails.ReadOnly = true;
            dgv_CRTJVDetails.AllowUserToAddRows = false;

            dgv_Attachment.Rows.Clear();
            dgv_Attachment.Refresh();
        }

        private void NewJV()
        {
            _NewJV = true;
            _EditJV = false;
            _Task = "NEW JV";
            _utility.Clear(pnl_CRTJVForm);
            _pnlJVPresenter.NewDtJVSource();

            lbl_CRTJVStatus.Visible = false;
            txt_CRTJVNo.ShowButton = false;
            txt_CRTJVReversal.ShowButton = false;
            txt_CRTJVDate.Text = DateTime.Now.ToString("MM/dd/yyyy");

            this.EnableJV(true);
            this.EnableButtons("NEW");

            dgv_CRTJVDetails.Enabled = true;
            dgv_CRTJVDetails.ReadOnly = false;
            dgv_CRTJVDetails.AllowUserToAddRows = true;

            dgv_Attachment.Rows.Clear();
            dgv_Attachment.Refresh();
        }

        private void EditJV()
        {
            _NewJV = false;
            _EditJV = true;
            _Task = "EDIT JV";

            lbl_CRTJVStatus.Visible = true;
            txt_CRTJVNo.ShowButton = false;
            txt_CRTJVReversal.ShowButton = false;

            this.EnableJV(true);
            this.EnableButtons("EDIT");

            dgv_CRTJVDetails.Enabled = true;
            dgv_CRTJVDetails.ReadOnly = false;
            dgv_CRTJVDetails.AllowUserToAddRows = true;
        }

        private void DeleteJV()
        {
            _Task = "DELETE JV";
            this.UseBackgroundWorker();
        }

        private void PostVoidJV(String Task)
        {
            _Task = Task.ToUpper() + " JV";
            this.UseBackgroundWorker();
        }

        private void ComputeDataGridViewTotal(object sender)
        {
            switch (((DataGridView)sender).Tag.ToString().ToUpper())
            {
                case "JV":

                    //_utility.AddSelectAllToDgv(dgv_CRTJVDetails, "EntrySelectAll");
                    lbl_CRTJVTotalDebit.Text = _utility.DgvComputeTotal(ref dgv_CRTJVDetails, "JV_Debit").ToString("N2");
                    lbl_CRTJVTotalCredit.Text = _utility.DgvComputeTotal(ref dgv_CRTJVDetails, "JV_Credit").ToString("N2");
                    lbl_CRTJVTotalRow.Text = "Total Rows : " + dgv_CRTJVDetails.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count();
                    break;

                case "POST":

                    _utility.AddSelectAllToDgv(dgv_JVPSTForPosting, "ForPostingSelectAll");
                    lbl_JVPSTForPostingRows.Text = "Total Rows : " + dgv_JVPSTForPosting.RowCount.ToString();
                    break;

                case "HISTORY": lbl_HistoryInfoCount.Text = "Total Rows : " + dgv_HistoryInfo.RowCount.ToString(); break;
            }

            ((DataGridView)sender).ClearSelection();
        }

        private void EnableButtons(String function)
        {
            switch (function.ToUpper())
            {
                case "NEW":
                case "EDIT":

                    btn_CRTJVOptAdd.Enabled = false;
                    btn_CRTJVOptEdit.Enabled = false;
                    btn_CRTJVOptDelete.Enabled = false;
                    btn_CRTJVOptSave.Enabled = true;
                    btn_CRTJVOptReversal.Enabled = false;
                    btn_CRTJVOptUpload.Enabled = true;
                    btn_CRTJVOptClear.Enabled = true;
                    btn_CRTJVOptCancel.Enabled = true;
                    btn_CRTJVOptPrint.Enabled = false;
                    break;

                case "LOAD":

                    btn_CRTJVOptAdd.Enabled = true;
                    btn_CRTJVOptEdit.Enabled = true;
                    btn_CRTJVOptDelete.Enabled = true;
                    btn_CRTJVOptSave.Enabled = false;
                    btn_CRTJVOptReversal.Enabled = false;
                    btn_CRTJVOptUpload.Enabled = false;
                    btn_CRTJVOptClear.Enabled = false;
                    btn_CRTJVOptCancel.Enabled = false;
                    btn_CRTJVOptPrint.Enabled = true;
                    break;

                default:

                    btn_CRTJVOptAdd.Enabled = true;
                    btn_CRTJVOptEdit.Enabled = false;
                    btn_CRTJVOptDelete.Enabled = false;
                    btn_CRTJVOptSave.Enabled = false;
                    btn_CRTJVOptReversal.Enabled = false;
                    btn_CRTJVOptUpload.Enabled = false;
                    btn_CRTJVOptClear.Enabled = false;
                    btn_CRTJVOptCancel.Enabled = false;
                    btn_CRTJVOptPrint.Enabled = false;
                    break;
            }

            btn_CRTJVOptRefresh.Enabled = true;
            this.CheckReversal();
        }

        private void EnableJV(Boolean enable)
        {
            foreach (Control _Ctrl in pnl_CRTJVFormPanel1.Controls.Cast<Control>().Where(a => a.Tag != "JVNo"))
            {
                _Ctrl.Enabled = enable;
            }
        }

        private void CheckReversal()
        {
            switch (_Task.ToUpper())
            {
                case "LOAD JV":

                    switch (String.IsNullOrWhiteSpace(_ReversalJV))
                    {
                        case true: 
                            lbl_CRTJVReversal.Visible = false;
                            txt_CRTJVReversal.Visible = false;
                            txt_CRTJVReversal.ShowButton = false;
                            
                            btn_CRTJVOptReversal.Enabled = _TblJournalVoucher.SubClass.ToUpper() == "ACCRUAL ENTRIES" ? true : false;

                            lbl_CRTJVReference.Location = new Point(440, 2);
                            txt_CRTJVReference.Location = new Point(619, 2);

                            lbl_CRTJVRemarks.Location = new Point(440, 30);
                            txt_CRTJVRemarks.Location = new Point(619, 30);
                            lbl_CRTJVRemarks.TextAlign = ContentAlignment.TopLeft;
                            lbl_CRTJVRemarks.Size = new Size(180, 58);
                            txt_CRTJVRemarks.Size = new Size(229, 58);
                            break;

                        case false:
                            lbl_CRTJVReversal.Visible = true;
                            txt_CRTJVReversal.Visible = true;
                            txt_CRTJVReversal.ShowButton = true;

                            lbl_CRTJVReversal.Location = new Point(440, 2);
                            txt_CRTJVReversal.Location = new Point(619, 2);

                            lbl_CRTJVReference.Location = new Point(440, 30);
                            txt_CRTJVReference.Location = new Point(619, 30);

                            lbl_CRTJVRemarks.Location = new Point(440, 58);
                            txt_CRTJVRemarks.Location = new Point(619, 58);
                            lbl_CRTJVRemarks.TextAlign = ContentAlignment.MiddleLeft;
                            lbl_CRTJVRemarks.Size = new Size(180, 29);
                            txt_CRTJVRemarks.Size = new Size(229, 29);
                            break;
                    }

                    break;

                default:
                    lbl_CRTJVReversal.Visible = false;
                    txt_CRTJVReversal.Visible = false;
                    txt_CRTJVReversal.ShowButton = false;

                    lbl_CRTJVReference.Location = new Point(440, 2);
                    txt_CRTJVReference.Location = new Point(619, 2);

                    lbl_CRTJVRemarks.Location = new Point(440, 30);
                    txt_CRTJVRemarks.Location = new Point(619, 30);
                    lbl_CRTJVRemarks.TextAlign = ContentAlignment.TopLeft;
                    lbl_CRTJVRemarks.Size = new Size(180, 58);
                    txt_CRTJVRemarks.Size = new Size(229, 58);
                    break;
            }
        }

        private void RefreshReferences()
        {
            _Task = "LOAD REFERENCE";
            this.UseBackgroundWorker();
        }

        private void LoadSelectedHistory(String EntryNo)
        {
            _Task = "LOAD HIST";
            _SelectedJV = EntryNo;
            this.UseBackgroundWorker();
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        #endregion

        #region Rules

        private Boolean CanLoadJV()
        {
            if (_NewJV)
            {
                if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | NEW", "You're currently creating a new journal voucher.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            if (_EditJV)
            {
                if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | EDIT", "You're currently editing a journal voucher.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            //_pnlJVPresenter.CanDoTask("VIEW");

            //if (_CanDoTask != true)
            //{
            //    return false;
            //}

            return true;
        }

        private Boolean CanCreateJV()
        {
            if (_NewJV)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | NEW", "You're already creating new journal voucher.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditJV)
            {
                if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | NEW", "You are currently editing " + txt_CRTJVNo.Text + "\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    return true;
                }

                return false;
            }

            return true;
        }

        private Boolean CanEditJV()
        {
            if (_NewJV)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | EDIT", "New Journal Voucher is still in process.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditJV)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | EDIT", "You're already editing " + txt_CRTJVNo.Text.ToUpper() + ".", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _pnlJVPresenter.CanDoTask("EDIT");

            if (_CanDoTask != true)
            {
                return false;
            }

            return true;
        }

        private Boolean CanDeleteJV()
        {
            _pnlJVPresenter.CanDoTask("VOID");

            if (_CanDoTask != true)
            {
                return false;
            }

            //String JVNo = txt_CRTJVNo.Text;

            if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | VOID", "Are you sure you want to void " + txt_CRTJVNo.Text + " ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            //if (_ConfirmDialog.ShowConfirmDialog(ref JVNo, frmDeleteBox.InputDialogType.Void) != DialogResult.Yes)
            //{
            //    return false;
            //}

            return true;
        }

        private Boolean CanSaveJV()
        {
            if (!_utility.isValidDate(txt_CRTJVDate.Text, "JOURNAL VOUCHER | SAVE")) { return false; }

            _TblJournalVoucher = new Domain.Models.TblJournalVoucher
            {
                JVNo = txt_CRTJVNo.Text,
                //JVDate = String.IsNullOrWhiteSpace(txt_CRTJVDate.Text) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(txt_CRTJVDate.Text),
                JVDate = Convert.ToDateTime(txt_CRTJVDate.Text),
                SubClass = cmb_CRTJVClass.Text,
                Reference = txt_CRTJVReference.Text.Trim(),
                Remarks = txt_CRTJVRemarks.Text.Trim(),
                Status = String.Empty,
                AuditUser = GlobalVar.TblUser.EmpCode,
                EditUser = GlobalVar.TblUser.EmpCode
            };

            _pnlJVPresenter.CanDoTask(_NewJV == true ? "NEW" : "UPDATE");

            if (_CanDoTask != true) { return false; }

            if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | SAVE", "Are you sure you want to save journal voucher ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanViewForPosting()
        {
            if (String.IsNullOrWhiteSpace(txt_PostDateFrom.Text) || String.IsNullOrWhiteSpace(txt_PostDateTo.Text))
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | POSTING", "Please indicate date range you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (!_utility.isValidDate(txt_PostDateFrom.Text, "JOURNAL VOUCHER | POSTING") || !_utility.isValidDate(txt_PostDateTo.Text, "JOURNAL VOUCHER | POSTING")) 
            {
                return false;
            }
            else if (Convert.ToDateTime(txt_PostDateFrom.Text) > Convert.ToDateTime(txt_PostDateTo.Text))
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | POSTING", "Date FROM should be less than Date TO.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (comboBox1.SelectedItem == null || String.IsNullOrWhiteSpace(comboBox1.Text))
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | POSTING", "Please select Sub-Class you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (comboBox2.SelectedItem == null || String.IsNullOrWhiteSpace(comboBox2.Text))
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | POSTING", "Please select status you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _DateRangeFrom = Convert.ToDateTime(txt_PostDateFrom.Text);
            _DateRangeTo = Convert.ToDateTime(txt_PostDateTo.Text);
            _FilterSubClass = comboBox1.Text.ToUpper();
            _FilterStatus = comboBox2.Text.ToUpper();

            return true;
        }

        private Boolean CanPostVoidJV(String _do, DataGridView _dgv)
        {
            if (_dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() <= 0)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | POSTING", "Please select Journal Voucher you want to " + _do.ToLower() + ".", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _ListJVToBeApprovePost = new List<TblJournalVoucher>();

            foreach (DataGridViewRow _JVrow in _dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true))
            {
                _TblJournalVoucher = new TblJournalVoucher
                {
                    JVNo = _JVrow.Cells["ForPosting_JVNo"].Value.ToString(),
                    Status = _JVrow.Cells["ForPosting_Status"].Value.ToString(),
                    EditUser = GlobalVar.TblUser.EmpCode
                };

                _ListJVToBeApprovePost.Add(_TblJournalVoucher);
                _pnlJVPresenter.CanDoTask(_do);

                if (_CanDoTask != true)
                {
                    return false;
                }
            }

            switch (_do.ToUpper())
            {
                case "POST":

                    if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | POST", "Are you sure you want to post selected items ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                    {
                        return false;
                    }

                    //if (_ConfirmDialog.ShowConfirmDialog(frmDeleteBox.InputDialogType.Post, "Are you sure you want to post selected items ?") != DialogResult.Yes)
                    //{
                    //    return false;
                    //}

                    break;

                case "VOID":

                    if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | VOID", "Are you sure you want to void selected items ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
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

        private Boolean CanAttachFile()
        {
            _ofd = new OpenFileDialog();
            _ofd.Filter = "All files (*.*)|*.*";

            if (_ofd.ShowDialog() == DialogResult.OK)
            {
                if (dgv_Attachment.Rows.Cast<DataGridViewRow>().Where(a => a.Cells["Doc_FilenamePath"].Value.ToString() == _ofd.FileName || a.Cells["Doc_Filename"].Value.ToString() == Path.GetFileName(_ofd.FileName)).Count() > 0)
                {
                    _MsgBox.NotifyInterface("JV | ATTACHMENT", Path.GetFileName(_ofd.FileName) + " was already attached.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                    return false;
                }
            }

            return true;
        }

        private Boolean CanViewAttachment()
        {
            if (dgv_Attachment.SelectedRows.Count <= 0)
            {
                _MsgBox.NotifyInterface("JV | ATTACHMENT", "Please select files you want to remove.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            return true;
        }

        private Boolean CanRemoveAttachment()
        {
            if (dgv_Attachment.SelectedRows.Count <= 0)
            {
                _MsgBox.NotifyInterface("JV | ATTACHMENT", "Please select an attachment you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            return true;
        }

        private Boolean CanUploadFile()
        {
            if (!_NewJV && !_EditJV)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | UPLOAD FILE", "You can only upload file when creating or editing Journal Voucher.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (dgv_CRTJVDetails.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).Count() > 0)
            {
                if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | UPLOAD FILE", "Uploading file will remove current entries.\nAre you sure you want to upload file ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            _ofd = new OpenFileDialog();
            _ofd.Filter = "All Microsoft Excel Files|*.xl*; *.xls; *.xlt; *.htm;";

            if (_ofd.ShowDialog() == DialogResult.OK)
            {
                _ExcelFile = _ofd.FileName;

                _pnlJVPresenter.CanDoTask("EXCEL");

                if (_CanDoTask != true)
                {
                    return false;
                }
            }
            else
            {
                return false;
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

                    if (!_dtChartOfAccount.AsEnumerable().Any(a => a["AccountCode"].ToString() == _DgvRow.Cells["JV_COA"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("JOURNAL VOUCHER | ADD ENTRY", "Please select valid Chart of Account you want to entry.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["JV_COA"].Value = _dtChartOfAccount.AsEnumerable().Where(a => a["AccountCode"].ToString() == _DgvRow.Cells["JV_COA"].Value.ToString()).Select(a => a["AccountCode"]).FirstOrDefault();
                        _DgvRow.Cells["JV_Description"].Value = _dtChartOfAccount.AsEnumerable().Where(a => a["AccountCode"].ToString() == _DgvRow.Cells["JV_COA"].Value.ToString()).Select(a => a["AccountDesc"]).FirstOrDefault();
                    }

                    break;

                case "DESCRIPTION":

                    if (!_dtChartOfAccount.AsEnumerable().Any(a => a["AccountDesc"].ToString() == _DgvRow.Cells["JV_Description"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("JOURNAL VOUCHER | ADD ENTRY", "Please select valid Chart of Account you want to entry.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["JV_COA"].Value = _dtChartOfAccount.AsEnumerable().Where(a => a["AccountDesc"].ToString() == _DgvRow.Cells["JV_Description"].Value.ToString()).Select(a => a["AccountCode"]).FirstOrDefault();
                        _DgvRow.Cells["JV_Description"].Value = _dtChartOfAccount.AsEnumerable().Where(a => a["AccountDesc"].ToString() == _DgvRow.Cells["JV_Description"].Value.ToString()).Select(a => a["AccountDesc"]).FirstOrDefault();
                    }

                    break;

                case "DEPARTMENT CODE":

                    if (!_ListqryAccountCodes.Any(a => a.DeptCode == _DgvRow.Cells["JV_Branch"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("JOURNAL VOUCHER | ADD ENTRY", "Please select Branch code.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["JV_Territory"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == _DgvRow.Cells["JV_Branch"].Value.ToString()).Select(a => a.TerritoryAcc).FirstOrDefault();
                        _DgvRow.Cells["JV_Region"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == _DgvRow.Cells["JV_Branch"].Value.ToString()).Select(a => a.DivisionAcc).FirstOrDefault();
                        _DgvRow.Cells["JV_Branch"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == _DgvRow.Cells["JV_Branch"].Value.ToString()).Select(a => a.DeptCode).FirstOrDefault();
                        _DgvRow.Cells["JV_BranchAcc"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == _DgvRow.Cells["JV_Branch"].Value.ToString()).Select(a => a.DeptAcc).FirstOrDefault();
                    }

                    break;

                case "DEBIT":
                case "CREDIT":

                    decimal _debit, _credit;
                    decimal.TryParse(_DgvRow.Cells["JV_Debit"].Value.ToString(), out _debit);
                    decimal.TryParse(_DgvRow.Cells["JV_Credit"].Value.ToString(), out _credit);

                    if (_debit <= 0 && _credit <= 0 || _debit != 0 && _credit != 0)
                    {
                        _MsgBox.NotifyInterface("JOURNAL VOUCHER | ADD ENTRY", "Invalid Debit and Credit are detected in row", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["JV_Debit"].Value = _debit.ToString("N2");
                        _DgvRow.Cells["JV_Credit"].Value = _credit.ToString("N2");
                    }

                    break;
            }

            return true;
        }

        private Boolean CanDeleteEntry()
        {
            //if (dgv_CRTJVDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["JV_Selection"].Value) == true).Count() <= 0)
            //{
            //    _MsgBox.NotifyInterface("JOURNAL VOUCHER | DELETE ENTRY", "Please select row(s) to remove.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
            //    return false;
            //}

            if (dgv_CRTJVDetails.SelectedRows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count() <= 0)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | DELETE ENTRY", "Please select row(s) to remove.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | DELETE ENTRY", "Are you sure you want to remove the selected row ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanViewEntryDetails(String SenderTag)
        {
            _TblJournalVoucher = new TblJournalVoucher();

            switch (SenderTag.ToUpper())
            {
                case "POST": if (dgv_JVPSTForPosting.SelectedRows.Count != 1)
                             { 
                                 _MsgBox.NotifyInterface("JOURNAL VOUCHER | VIEW DETAILS", "Please select or highlight one(1) Journal voucher you want to view details.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                                 return false;
                             } 
                             
                             _TblJournalVoucher.JVNo = dgv_JVPSTForPosting.SelectedRows[0].Cells["ForPosting_JVNo"].Value.ToString();
                             break;

                case "HISTORY": if (dgv_HistoryInfo.SelectedRows.Count != 1)
                                {
                                    _MsgBox.NotifyInterface("JOURNAL VOUCHER | VIEW DETAILS", "Please select or highlight one(1) Journal voucher you want to view details.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                                    return false; 
                                }

                                TblJournalVoucher.JVNo = dgv_HistoryInfo.SelectedRows[0].Cells["Col_HistJVNo"].Value.ToString();
                                break;

                default: _MsgBox.NotifyInterface("JOURNAL VOUCHER | VIEW DETAILS", "Unable to view details.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                         return false;
            }

            return true;
        }

        private Boolean CanPrint()
        {
            if (_NewJV)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | PRINT", "You're creating a new Journal Voucher.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditJV)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | PRINT", "Please save the Journal Voucher first before printing.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _utility.CreateFolder(_JVOutBox);

            return true;
        }

        private Boolean CanScheduleReversal()
        {
            if (_TblJournalVoucher.AuditUser != GlobalVar.TblEmployee.EmpCode)
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | REVERSAL", "Invalid action!\nOnly audit user can set up its reversal. " + _TblJournalVoucher.JVNo, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _pnlJVPresenter.CanDoTask("REVERSE");

            if (_CanDoTask != true)
            {
                return false;
            }

            return true;
        }

        private Boolean CanViewHistoryRange()
        {
            if (!_utility.isValidDate(txt_HistoryDateFrom.Text, "JOURNAL VOUCHER | HISTORY") ||
                !_utility.isValidDate(txt_HistoryDateTo.Text, "JOURNAL VOUCHER | HISTORY"))
            {
                return false;
            }
            else if (comboBox3.SelectedItem == null || String.IsNullOrWhiteSpace(comboBox3.Text))
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | HISTORY", "Please select Sub-Class you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (comboBox4.SelectedItem == null || String.IsNullOrWhiteSpace(comboBox4.Text))
            {
                _MsgBox.NotifyInterface("JOURNAL VOUCHER | HISTORY", "Please select name of user you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _DateRangeFrom = Convert.ToDateTime(txt_HistoryDateFrom.Text);
            _DateRangeTo = Convert.ToDateTime(txt_HistoryDateTo.Text);
            _FilterSubClass = comboBox3.Text;
            _FilterName = comboBox4.SelectedValue.ToString();
            return true;
        }

        #endregion

        #region Events & Methods

        #region CREATE JV

        private void btn_JVHeaderBack_Click(object sender, EventArgs e)
        {
            if (this.CanLoadJV())
            {
                this.swipe(false);
            }
        }

        private void btn_CRTJVOptAdd_Click(object sender, EventArgs e)
        {
            if (this.CanCreateJV())
            {
                this.NewJV();
            }
        }

        private void btn_CRTJVOptUpload_Click(object sender, EventArgs e)
        {
            if (this.CanUploadFile())
            {
                _Task = "UPLOAD EXCEL";
                this.UseBackgroundWorker();
            }
        }

        private void btn_CRTJVOptEdit_Click(object sender, EventArgs e)
        {
            if (this.CanEditJV())
            {
                this.EditJV();
            }
        }

        private void btn_CRTJVOptDelete_Click(object sender, EventArgs e)
        {
            if (this.CanDeleteJV())
            {
                this.DeleteJV();
            }
        }

        private void btn_CRTJVOptSave_Click(object sender, EventArgs e)
        {
            if (this.CanSaveJV())
            {
                this.UseBackgroundWorker();
            }
        }

        private void btn_CRTJVOptReversal_Click(object sender, EventArgs e)
        {
            if (this.CanScheduleReversal())
            {
                _Reverse.ReverseDialog(txt_CRTJVNo.Text, frmSchedReversal.ReverseSetUp.UPDATE);
                this.LoadJV(txt_CRTJVNo.Text);
            }
        }

        private void btn_CRTJVOptClear_Click(object sender, EventArgs e)
        {
            _utility.Clear(pnl_CRTJVForm);

            if (_EditJV)
            {
                txt_CRTJVNo.Text = _TblJournalVoucher.JVNo;
                cmb_CRTJVClass.Text = _TblJournalVoucher.SubClass;
            }
        }

        private void btn_CRTJVOptCancel_Click(object sender, EventArgs e)
        {
            if (this.CanLoadJV())
            {
                if (_NewJV)
                {
                    this.DefaultDisplay();
                }

                if (_EditJV)
                {
                    this.LoadJV(txt_CRTJVNo.Text);
                }
            }
        }

        private void btn_CRTJVOptPrint_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);

            PrintContextMenu.Show(ptLowerLeft);
        }

        private void btn_CRTJVOptRefresh_Click(object sender, EventArgs e)
        {
            this.RefreshReferences();
        }

        private void btn_CRTJVOptDownload_Click(object sender, EventArgs e)
        {
            //_utility.CreateFolder(Path.Combine(_JVOutBox, "Template Loader"));
            _utility.CreateFolder(_JVOutBox);

            //string[] FileNames = new string[] { GlobalVar.RefCompany.CompanyClass.ToUpper() == "CH" ? "JV_LOADER_CH" : "JV_LOADER" };
            _utility.Download_Template_Loader(new string[] { "JV_LOADER_TEST" }, _LoaderTemplate_Path, _JVOutBox + @"\", false);
            _ExcelFile = _JVOutBox + @"\JV_LOADER_TEST.xls";
            _pnlJVPresenter.DownloadLoader();
        }

        private void btn_CRTJVAttachment_Click(object sender, EventArgs e)
        {
            if (this.CanAttachFile())
            {
                dgv_Attachment.Rows.Add(_ofd.FileName, Path.GetFileName(_ofd.FileName));
            }
        }

        private void btn_CRTJVOptNote_Click(object sender, EventArgs e)
        {
            switch (dgv_CRTJVDetails.Columns["JV_Note"].Visible)
            {
                case true: dgv_CRTJVDetails.Columns["JV_Note"].Visible = false; break;

                case false: dgv_CRTJVDetails.Columns["JV_Note"].Visible = true; break;
            }
        }

        private void txt_CRTJVNo_ButtonClick(object sender, EventArgs e)
        {
            this.LookUp_KeyDown(sender, new KeyEventArgs(Keys.F2));
        }

        private void txt_CRTJVDate_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "JOURNAL VOUCHER | CREATE"))
            {
                Point ptLowerLeft = new Point(0, txt_CRTJVDate.Height);
                ptLowerLeft = txt_CRTJVDate.PointToScreen(ptLowerLeft);
                cal_JVCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_JVHeader.Height + JVTabSelector.Height + txt_CRTJVDate.Height)));
                cal_JVCalendar.Tag = txt_CRTJVDate.Tag.ToString();
                cal_JVCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_CRTJVDate.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_CRTJVDate.Text);
                cal_JVCalendar.Visible = true;
                this.ActiveControl = cal_JVCalendar;
            }
        }

        private void txt_CRTJVReversal_ButtonClick(object sender, EventArgs e)
        {
            _SelectedJV = txt_CRTJVReversal.Text;

            if (this.CanLoadJV())
            {
                this.LoadJV(_SelectedJV);
            }
        }

        private void txt_CRTJVRemarks_Enter(object sender, EventArgs e)
        {
            if (cmb_CRTJVClass.Text.ToUpper() == "CM/DM" && String.IsNullOrWhiteSpace(txt_CRTJVRemarks.Text))
            {
                txt_CRTJVRemarks.Text = "CMDM " + txt_CRTJVReference.Text;
            }
        }

        private void dgv_CRTJVDetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            _utility.AddIndexOnDgv(sender, e);
        }

        private void dgv_CRTJVDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox)
            {
                switch (dgv_CRTJVDetails.Columns[dgv_CRTJVDetails.CurrentCell.ColumnIndex].Name)
                {
                    case "JV_COA":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_dtChartOfAccount.AsEnumerable().Select(a => a["AccountCode"].ToString()).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Normal;
                        ((TextBox)e.Control).KeyPress += HandleNumeric;
                        ((TextBox)e.Control).KeyPress -= HandleCurrency;
                        break;

                    case "JV_Description":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_dtChartOfAccount.AsEnumerable().Select(a => a["AccountDesc"].ToString()).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Normal;
                        ((TextBox)e.Control).KeyPress -= HandleNumeric;
                        ((TextBox)e.Control).KeyPress -= HandleCurrency;
                        break;

                    case "JV_Branch":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_ListqryAccountCodes.Select(a => a.DeptCode).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).KeyPress -= HandleNumeric;
                        ((TextBox)e.Control).KeyPress -= HandleCurrency;
                        break;

                    case "JV_Debit":
                    case "JV_Credit": ((TextBox)e.Control).KeyPress += HandleCurrency; break;
                }
            }
        }

        private void dgv_CRTJVDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            switch (dgv_CRTJVDetails.Columns[e.ColumnIndex].Name)
            {
                //case "JV_COA":
                case "JV_Description":
                case "JV_Branch": dgv_CRTJVDetails.BeginEdit(true);
                    break;

                case "JV_Territory":
                case "JV_Region": SendKeys.Send("{TAB}"); break;
            }
        }

        private void dgv_CRTJVDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.CanAddEntry(dgv_CRTJVDetails.Rows[e.RowIndex], dgv_CRTJVDetails.CurrentCell.OwningColumn.HeaderText);
            this.ComputeDataGridViewTotal(sender);
        }

        #endregion

        #region POSTING

        private void btn_JVPSTOptSearch_Click(object sender, EventArgs e)
        {
            if (this.CanViewForPosting())
            {
                this.LoadForPosting();
            }
        }

        private void btn_JVPSTOptPost_Click(object sender, EventArgs e)
        {
            if (this.CanPostVoidJV("POST", dgv_JVPSTForPosting))
            {
                this.PostVoidJV("POST");
            }
        }

        private void btn_JVPSTOptVoid_Click(object sender, EventArgs e)
        {
            if (this.CanPostVoidJV("VOID", dgv_JVPSTForPosting))
            {
                this.PostVoidJV("VOID");
            }
        }

        private void btn_JVPSTOptExport_Click(object sender, EventArgs e)
        {
            _sfd = new SaveFileDialog();
            _sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
            _sfd.FilterIndex = 0;

            if (_sfd.ShowDialog() == DialogResult.OK)
            {
                _ExcelFile = _sfd.FileName;
                _Task = "EXPORT POST";
                DataView _dv = new DataView(((DataTable)dgv_JVPSTForPosting.DataSource), ((DataTable)dgv_JVPSTForPosting.DataSource).DefaultView.RowFilter, ((DataTable)dgv_JVPSTForPosting.DataSource).DefaultView.Sort, DataViewRowState.CurrentRows);
                _DtForExport = new DataTable();
                _DtForExport = _dv.ToTable();
                this.UseBackgroundWorker();
            }
        }

        private void txt_PostDateFrom_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "JOURNAL VOUCHER | POSTING"))
            {
                Point ptLowerLeft = new Point(0, txt_PostDateFrom.Height);
                ptLowerLeft = txt_PostDateFrom.PointToScreen(ptLowerLeft);
                cal_JVCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_JVHeader.Height + JVTabSelector.Height + txt_PostDateFrom.Height)));
                cal_JVCalendar.Tag = txt_PostDateFrom.Tag.ToString();
                cal_JVCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_PostDateFrom.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_PostDateFrom.Text);
                cal_JVCalendar.Visible = true;
                this.ActiveControl = cal_JVCalendar;
            }
        }

        private void txt_PostDateTo_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "JOURNAL VOUCHER | POSTING"))
            {
                Point ptLowerLeft = new Point(0, txt_PostDateTo.Height);
                ptLowerLeft = txt_PostDateTo.PointToScreen(ptLowerLeft);
                cal_JVCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_JVHeader.Height + JVTabSelector.Height + txt_PostDateTo.Height)));
                cal_JVCalendar.Tag = txt_PostDateTo.Tag.ToString();
                cal_JVCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_PostDateTo.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_PostDateTo.Text);
                cal_JVCalendar.Visible = true;
                this.ActiveControl = cal_JVCalendar;
            }
        }

        private void cmb_JVPSTForPostingName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_JVPSTForPostingName.SelectedItem != null)
            {
                _utility.MultipleFilterDGV(dgv_JVPSTForPosting, new List<string>() { "AuthorName", cmb_JVPSTForPostingFilter.SelectedValue.ToString() }, new List<string>() { cmb_JVPSTForPostingName.SelectedValue.ToString(), txt_JVPSTForPostingSearch.Text });
            }
        }

        #endregion

        #region HISTORY

        private void btn_HistoryOptView_Click(object sender, EventArgs e)
        {
            if (this.CanViewHistoryRange())
            {
                _Task = "HIST RANGE";
                this.UseBackgroundWorker();
            }
        }

        private void txt_HistoryDateFrom_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "JOURNAL VOUCHER | HISTORY"))
            {
                Point ptLowerLeft = new Point(0, txt_HistoryDateFrom.Height);
                ptLowerLeft = txt_HistoryDateFrom.PointToScreen(ptLowerLeft);
                cal_JVCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_JVHeader.Height + JVTabSelector.Height + txt_HistoryDateFrom.Height)));
                cal_JVCalendar.Tag = txt_HistoryDateFrom.Tag.ToString();
                cal_JVCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_HistoryDateFrom.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_HistoryDateFrom.Text);
                cal_JVCalendar.Visible = true;
                this.ActiveControl = cal_JVCalendar;
            }
        }

        private void txt_HistoryDateTo_ButtonClick(object sender, EventArgs e)
        {
            if (_utility.isValidDate(((MetroFramework.Controls.MetroTextBox)sender).Text, "JOURNAL VOUCHER | HISTORY"))
            {
                Point ptLowerLeft = new Point(0, txt_HistoryDateTo.Height);
                ptLowerLeft = txt_HistoryDateTo.PointToScreen(ptLowerLeft);
                cal_JVCalendar.Location = new Point((ptLowerLeft.X + 1), (ptLowerLeft.Y - (pnl_JVHeader.Height + JVTabSelector.Height + txt_HistoryDateTo.Height)));
                cal_JVCalendar.Tag = txt_CRTJVDate.Tag.ToString();
                cal_JVCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_HistoryDateTo.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_HistoryDateTo.Text);
                cal_JVCalendar.Visible = true;
                this.ActiveControl = cal_JVCalendar;
            }
        }

        private void dgv_HistoryInfo_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            _SelectedJV = dgv_HistoryInfo.SelectedRows[0].Cells["Col_HistJVNo"].Value.ToString();

            _pnlJVPresenter.LoadJVHistory();
            _frmLookUp = new frmLookUp(_utility.ToDataTable<vw_JVHistory>(_SelectedJVHistory), "", "JV History", new string[,] { { "JVNo", String.Empty } }, new int[] { 6, 8, 10, 12 });
            _frmLookUp.ShowDialog();
        }

        #endregion

        #region TextBox Method

        private void ShowClearButton(object sender, EventArgs e)
        {
            _utility.ShowTxtBoxClearButton(sender, e);
        }

        private void HandleDate(object sender, KeyPressEventArgs e)
        {
            _utility.ValidateKeyPress(ref e, Utility.State.Date, ((MetroFramework.Controls.MetroTextBox)sender));
        }

        private void HandleNumeric(object sender, KeyPressEventArgs e)
        {
            _utility.ValidateKeyPress(ref e, Utility.State.Numeric, ((TextBox)sender));
        }

        private void HandleCurrency(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != 3 && e.KeyChar != 22)
            {
                _utility.ValidateKeyPress(ref e, Utility.State.Float, ((TextBox)sender));
            }
        }

        private void ChangeToDecimal(object sender, EventArgs e)
        {
            _utility.txt_convertToDecimal_Leave(sender, e);
        }

        private void LookUp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.F2))
            {
                switch (((MetroFramework.Controls.MetroTextBox)sender).Tag.ToString().ToUpper())
                {
                    case "JVNO":

                        _pnlJVPresenter.LookUpJournalVoucher();

                        _frmLookUp = new frmLookUp(_utility.ToDataTable<TblJournalVoucher>(_ListTblJournalVoucher), "", "Journal Voucher Look Up", new String[,] { { "JVNo", "" } }, new int[] { 8, 9 });
                        _frmLookUp.ShowDialog();

                        if (_frmLookUp.getSelectedRow() != null)
                        {
                            switch (((MetroFramework.Controls.MetroTextBox)sender).Tag.ToString().ToUpper())
                            {
                                case "JVNO": _SelectedJV = _frmLookUp.getSelectedRow().Cells["JVNo"].Value.ToString();

                                    if (this.CanLoadJV())
                                    {
                                        this.LoadJV(_SelectedJV);
                                    }

                                    break;
                            }
                        }

                        break;
                }
            }
        }

        private void SearchInGrid_ButtonClick(object sender, EventArgs e)
        {
            this.SearchInGrid(sender, new KeyEventArgs(Keys.Enter));
        }

        private void SearchInGrid(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                switch (((MetroFramework.Controls.MetroTextBox)sender).Tag.ToString().ToUpper())
                {
                    case "POST": _utility.MultipleFilterDGV(dgv_JVPSTForPosting, new List<string>() { "AuthorName", cmb_JVPSTForPostingFilter.SelectedValue.ToString() }, new List<string>() { cmb_JVPSTForPostingName.SelectedValue.ToString(), txt_JVPSTForPostingSearch.Text }); break;

                    case "HISTORY": _utility.FilterDataGridView(dgv_HistoryInfo, txt_HistoryFilter.Text, cmb_HistoryFilter.SelectedValue.ToString()); break;
                }
            }
        }

        #endregion

        #region TabControls

        private void Tab_SizeChanged(object sender, EventArgs e)
        {
            lbl_CRTJVTotalDebit.Width = dgv_CRTJVDetails.Columns["JV_Debit"].Width;
            lbl_CRTJVTotalCredit.Width = dgv_CRTJVDetails.Columns["JV_Credit"].Width;

            border_HistoryFilter.Location = new Point((pnl_HistoryFilter.Width + 1) - (border_HistoryFilter.Width + txt_HistoryFilter.Width), 3);
            txt_HistoryFilter.Location = new Point(pnl_HistoryFilter.Width - txt_HistoryFilter.Width, 3);
            cmb_HistoryFilter.Location = new Point(border_HistoryFilter.Location.X + 3, 5);
        }

        private void JVTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage != Tab_CreateJV)
            {
                switch (this.CanLoadJV())
                {
                    case true: this.DefaultDisplay(); break;

                    case false: e.Cancel = true; return;
                }
            }

            switch (e.TabPage.Name)
            {
                case "Tab_JVPosting": txt_PostDateFrom.Text = DateTime.Now.ToString("MM/dd/yyyy");
                                      txt_PostDateTo.Text = DateTime.Now.ToString("MM/dd/yyyy");
                                      break;

                case "Tab_History": txt_HistoryDateFrom.Text = DateTime.Now.ToString("MM/dd/yyyy");
                                    txt_HistoryDateTo.Text = DateTime.Now.ToString("MM/dd/yyyy");
                                    break;
            }
        }

        private void JVTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + JVTabControl.SelectedTab.Tag.ToString();
        }
        
        #endregion

        #region DataGridView

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                switch (((DataGridView)sender).Tag.ToString().ToUpper())
                {
                    //case "JV":

                    //    _utility.CheckItemOnDgv(ref dgv_CRTJVDetails, e);

                    //    ((MaterialCheckBox)dgv_CRTJVDetails.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("EntrySelectAll").ToUpper()).FirstOrDefault()).Checked =
                    //        dgv_CRTJVDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["JV_Selection"].Value) == true).Count() == dgv_CRTJVDetails.RowCount;

                    //    break;

                    case "POST": _utility.CheckItemOnDgv(ref dgv_JVPSTForPosting, e);

                        ((MaterialCheckBox)dgv_JVPSTForPosting.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ForPostingSelectAll").ToUpper()).FirstOrDefault()).Checked =
                            dgv_JVPSTForPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["ForPosting_Selection"].Value) == true).Count() == dgv_JVPSTForPosting.RowCount;

                        break;
                }
            }
        }

        private void dataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (this.CanViewEntryDetails(((DataGridView)sender).Tag.ToString().ToUpper()) && e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                ((DataGridView)sender).Rows[e.RowIndex].Cells[e.ColumnIndex].GetType() != typeof(DataGridViewCheckBoxCell))
            {
                _NewTab = new frmNewTab();
                _NewTab.ShowJV(_TblJournalVoucher.JVNo, false);
            }
        }

        private void dataGridView_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            _utility.DgvPaintOnDots(sender, e);
            _utility.DgvChangeSortColor(sender, e);
        }

        private void dataGridView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            this.ComputeDataGridViewTotal(sender);
        }

        private void dataGridView_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.ComputeDataGridViewTotal(sender);
        }

        #endregion

        #region Context

        private void ContextMenu_Opening(object sender, CancelEventArgs e)
        {
            switch(((MaterialContextMenuStrip)sender).SourceControl.Tag.ToString().ToUpper())
            {
                case "JV":

                    if ((!_NewJV && !_EditJV) || dgv_CRTJVDetails.Rows.Cast<DataGridViewRow>().Where(a => a.Selected == true && a.IsNewRow == false).Count() <= 0) //dgv_CRTJVDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["JV_Selection"].Value) == true && a.IsNewRow == false).Count() <= 0
                    {
                        e.Cancel = true;
                    }

                    Context_AddEntry.Visible = dgv_CRTJVDetails.SelectedRows.Count == 1 ? true : false;
                    Context_DeleteEntry.Visible = true;
                    Context_ViewAttachment.Visible = false;
                    Context_RemoveAttachment.Visible = false;
                    Context_ViewNewTab.Visible = false;
                    Context_Post.Visible = false;
                    Context_Void.Visible = false;
                    Context_History.Visible = false;
                    break;

                case "ATTACHMENT":

                    if (dgv_Attachment.SelectedRows.Count <= 0)
                    {
                        e.Cancel = true;
                    }

                    Context_AddEntry.Visible = false;
                    Context_DeleteEntry.Visible = false;
                    Context_ViewAttachment.Visible = _Task.ToUpper() == "LOAD JV" ? true : false;
                    Context_RemoveAttachment.Visible = _Task.ToUpper() == "LOAD JV" ? false : true;
                    Context_ViewNewTab.Visible = false;
                    Context_Post.Visible = false;
                    Context_Void.Visible = false;
                    Context_History.Visible = false;
                    break;

                case "POST":

                    if (dgv_JVPSTForPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["ForPosting_Selection"].Value) == true).Count() <= 0)
                    {
                        e.Cancel = true;
                    }

                    Context_AddEntry.Visible = false;
                    Context_DeleteEntry.Visible = false;
                    Context_ViewAttachment.Visible = false;
                    Context_RemoveAttachment.Visible = false;
                    Context_ViewNewTab.Visible = true;
                    Context_Post.Visible = true;
                    Context_Void.Visible = true;
                    Context_History.Visible = false;
                    break;

                case "HISTORY":

                    if (dgv_HistoryInfo.RowCount <= 0 || dgv_HistoryInfo.SelectedRows.Count <= 0)
                    {
                        e.Cancel = true;
                    }

                    Context_AddEntry.Visible = false;
                    Context_DeleteEntry.Visible = false;
                    Context_ViewAttachment.Visible = false;
                    Context_RemoveAttachment.Visible = false;
                    Context_ViewNewTab.Visible = true;
                    Context_Post.Visible = false;
                    Context_Void.Visible = false;
                    Context_History.Visible = false;
                    break;
            }
        }

        private void Context_AddEntry_Click(object sender, EventArgs e)
        {
            if (_DtJVSource.Rows.Count > 0 && dgv_CRTJVDetails.SelectedRows.Count == 1)
            {
                DataRow _newDr = _DtJVSource.NewRow();
                int _insertAtIndex = dgv_CRTJVDetails.SelectedRows[0].Index + 1; //dgv_CRTJVDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["JV_Selection"].Value) == true).Select(a => a.Index).FirstOrDefault() + 1;
                _DtJVSource.Rows.InsertAt(_newDr, _insertAtIndex);
                dgv_CRTJVDetails.Rows[_insertAtIndex].Selected = true;
            }
        }

        private void Context_DeleteEntry_Click(object sender, EventArgs e)
        {
            if (this.CanDeleteEntry())
            {
                foreach(DataGridViewRow _row in dgv_CRTJVDetails.SelectedRows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false))
                {
                    dgv_CRTJVDetails.Rows.Remove(_row);
                }

                //_utility.RemoveSelectedInDgv(ref dgv_CRTJVDetails);
            }

        }

        private void Context_ViewAttachment_Click(object sender, EventArgs e)
        {
            if(this.CanViewAttachment())
            {
                _utility.ViewAttachment(ref dgv_Attachment, dgv_Attachment.SelectedRows[0].Index, _JVLocalPath);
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

        private void Context_ViewNewTab_Click(object sender, EventArgs e)
        {
            if (this.CanViewEntryDetails(((MaterialContextMenuStrip)((ToolStripMenuItem)sender).Owner).SourceControl.Tag.ToString().ToUpper()))
            {
                _NewTab = new frmNewTab();
                _NewTab.ShowJV(_TblJournalVoucher.JVNo, false);
            }
        }

        private void Context_History_Click(object sender, EventArgs e)
        {
            this.LoadSelectedHistory(dgv_HistoryInfo.SelectedRows[0].Cells["Col_HistJVNo"].Value.ToString());
        }

        private void Context_PrintJV_Click(object sender, EventArgs e)
        {
            if (this.CanPrint())
            {
                _ExcelFile = _JVOutBox + @"\" + _TblJournalVoucher.JVNo + "_" + DateTime.Now.ToString("MMddyyyy_hhmmss") + ".pdf";
                _Task = "PRINT JV";
                this.UseBackgroundWorker();
            }
        }

        private void Context_PrintDeptCode_Click(object sender, EventArgs e)
        {
            if (this.CanPrint())
            {
                _ExcelFile = _JVOutBox + @"\" + _TblJournalVoucher.JVNo + "_" + DateTime.Now.ToString("MMddyyyy_hhmmss") + ".pdf";
                _Task = "PRINT JV DEPT";
                this.UseBackgroundWorker();
            }
        }

        private void Context_GenerateJV_Click(object sender, EventArgs e)
        {
            if (this.CanPrint())
            {
                _ExcelFile = _JVOutBox + @"\" + _TblJournalVoucher.JVNo + "_" + DateTime.Now.ToString("MMddyyyy_hhmmss") + ".xls";
                _Task = "PRINT JV EXCEL";
                this.UseBackgroundWorker();
            }
        }

        private void Context_GenerateDeptCode_Click(object sender, EventArgs e)
        {
            if (this.CanPrint())
            {
                _ExcelFile = _JVOutBox + @"\" + _TblJournalVoucher.JVNo + "_" + DateTime.Now.ToString("MMddyyyy_hhmmss") + ".xls";
                _Task = "PRINT JV EXCEL DEPT";
                this.UseBackgroundWorker();
            }
        }

        #endregion

        #region Calendar

        private void cal_JVCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            switch (cal_JVCalendar.Tag.ToString().ToUpper())
            {
                case "JV": txt_CRTJVDate.Text = cal_JVCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "FROM": txt_HistoryDateFrom.Text = cal_JVCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "TO": txt_HistoryDateTo.Text = cal_JVCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "POSTTO": txt_PostDateTo.Text = cal_JVCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;
                    
                case "POSTFROM": txt_PostDateFrom.Text = cal_JVCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;
            }

            cal_JVCalendar.Visible = false;
        }

        private void cal_JVCalendar_LostFocus(object sender, EventArgs e)
        {
            cal_JVCalendar.Visible = false;
        }

        #endregion

        #endregion

        #region IpnlJV

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("JOURNAL VOUCHER", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("JOURNAL VOUCHER | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                }
            }

            _isSuccess = e.Success;
        }

        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public IList<Domain.Models.RefJVSubClass> RefJVSubClass
        {
            set 
            {
                _utility.InvokeComboBox(cmb_CRTJVClass, "SubClass", "SubClass", _utility.ToDataTable<RefJVSubClass>(value));

                value.Insert(0, new RefJVSubClass { SubClass = "ALL" });

                _utility.InvokeComboBox(comboBox1, "SubClass", "SubClass", _utility.ToDataTable<RefJVSubClass>(value));
                _utility.InvokeComboBox(comboBox3, "SubClass", "SubClass", _utility.ToDataTable<RefJVSubClass>(value)); 
            }
        }

        public IList<Domain.Models.TblChartOfAccounts> TblChartOfAccounts
        {
            set
            {
                _dtChartOfAccount = new DataTable();
                _dtChartOfAccount = _utility.ToDataTable<TblChartOfAccounts>(value);
                //_dtChartOfAccount.Columns.Add("Display", typeof(String), "AccountCode + ' - ' + AccountDesc");
            }
        }

        public IList<TblJournalVoucher> ListTblJournalVoucher
        {
            set { _ListTblJournalVoucher = value; }
        }

        public Domain.Models.TblJournalVoucher TblJournalVoucher
        {
            get { return _TblJournalVoucher; }
            set { _TblJournalVoucher = value; }
        }

        public String Task
        {
            get { return _Task; }
            set { _Task = value; }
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

        public DataTable DtJVSource
        {
            get { return _DtJVSource; }

            set
            {
                _DtJVSource = value;

                if (!dgv_CRTJVDetails.InvokeRequired)
                {
                    dgv_CRTJVDetails.DataSource = _DtJVSource;
                }
            }
        }

        public DataTable DtForExport
        {
            get { return _DtForExport; }
        }

        public String ExcelFile
        {
            get { return _ExcelFile; }
        }

        public bool CanDoTask
        {
            set { _CanDoTask = value; }
        }

        public IList<Domain.Views.qryAccountCodes> ListqryAccountCodes
        {
            set { _ListqryAccountCodes = value; }
        }

        public IList<Domain.Views.vw_JournalVoucher> ListJVForPosting
        {
            get { return _ListJVForPosting; }

            set { _ListJVForPosting = value; }
        }

        public IList<TblJournalVoucher> ListJVToBeApprovePost
        {
            get { return _ListJVToBeApprovePost; }
        }

        public TblUser TblUser
        {
            get { return GlobalVar.TblUser; }
        }

        public string SelectedJV
        {
            get { return _SelectedJV; }
        }

        public string ReversalJV
        {
            set { _ReversalJV = value; }
        }

        public string EntryTemplate
        {
            get { return ConfigurationManager.AppSettings.Get("Entry_Template"); }
        }

        public DateTime DateRangeFrom
        {
            get { return _DateRangeFrom; }
        }

        public DateTime DateRangeTo
        {
            get { return _DateRangeTo; }
        }

        public string FilterSubClass
        {
            get { return _FilterSubClass; }
        }

        public string FilterStatus
        {
            get { return _FilterStatus; }
        }

        public string FilterName
        {
            get { return _FilterName; }
        }

        public IList<vw_JournalVoucher> ListJVHistory
        {
            set { _ListJVHistory = value; }
        }

        public IList<qryUserFilter> ListJVUser
        {
            set
            {
                value.Insert(0, new qryUserFilter { EmpCode = "", DisplayName = "ALL" });
                _utility.InvokeComboBox(comboBox4, "DisplayName", "EmpCode", _utility.ToDataTable<qryUserFilter>(value));
            }
        }

        public IList<vw_JVHistory> SelectedJVHistory
        {
            set { _SelectedJVHistory = value; }
        }

        #endregion

        #region BackgroundWorker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                //CREATE JV
                case "LOAD REFERENCE": _pnlJVPresenter.LoadReferences();
                                       _utility.CreateFolders(new List<string>() { _JVServerPath, _JVLocalPath });
                                       break;

                case "LOAD JV": _pnlJVPresenter.LoadSelectedJournalVoucher(); break;

                case "UPLOAD EXCEL": _pnlJVPresenter.OpenExcelFile(); break;

                case "NEW JV": _pnlJVPresenter.SaveNewJV(); break;

                case "EDIT JV": _pnlJVPresenter.UpdateJV(); break;

                case "DELETE JV": _pnlJVPresenter.DeleteJV(); break;

                case "PRINT JV": _pnlJVPresenter.PrintJVEntry(); break;

                case "PRINT JV DEPT": _pnlJVPresenter.PrintJVEntryWithDept(); break;

                case "PRINT JV EXCEL": _pnlJVPresenter.GenerateJVEntryExcel(); break;

                case "PRINT JV EXCEL DEPT": _pnlJVPresenter.GenerateJVEntryExcelDept(); break;

                //POSTING
                case "LOAD FOR POSTING": _pnlJVPresenter.LoadPostingJournalVoucher(); break;

                case "POST JV": _pnlJVPresenter.PostJV(); break;

                case "VOID JV": _pnlJVPresenter.VoidJV(); break;

                case "EXPORT POST": _pnlJVPresenter.ExportToExcel(); break;

                //HISTORY
                case "HIST RANGE": _pnlJVPresenter.LoadHistoryRange(); break;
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
                    case "LOAD REFERENCE":

                        //DataGridViewComboBoxColumn COA = (DataGridViewComboBoxColumn)dgv_CRTJVDetails.Columns["JV_COA"];
                        //COA.DataSource = _dtChartOfAccount;
                        //COA.DisplayMember = "AccountCode";
                        //COA.ValueMember = "AccountCode";

                        //DataGridViewComboBoxColumn Description = (DataGridViewComboBoxColumn)dgv_CRTJVDetails.Columns["JV_Description"];
                        //Description.DataSource = _dtChartOfAccount;
                        //Description.DisplayMember = "AccountDesc";
                        //Description.ValueMember = "AccountCode";

                        //DataGridViewComboBoxColumn Branch = (DataGridViewComboBoxColumn)dgv_CRTJVDetails.Columns["JV_Branch"];
                        //Branch.DataSource = _ListqryAccountCodes;
                        //Branch.DisplayMember = "DeptCode";
                        //Branch.ValueMember = "DeptAcc";

                        cmb_HistoryFilter.DisplayMember = "Display";
                        cmb_HistoryFilter.ValueMember = "Value";
                        cmb_HistoryFilter.DataSource = dgv_HistoryInfo.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText) && a.HeaderText != "Date").Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();

                        if (!String.IsNullOrWhiteSpace(txt_CRTJVNo.Text) && !_NewJV && !_EditJV)
                        {
                            this.LoadJV(txt_CRTJVNo.Text);
                        }

                        break;

                    case "LOAD JV":

                        _NewJV = false;
                        _EditJV = false;

                        this.EnableJV(false);
                        this.EnableButtons("LOAD");

                        lbl_CRTJVStatus.Visible = true;
                        lbl_CRTJVStatus.Text = "STATUS : " + _TblJournalVoucher.Status;
                        txt_CRTJVNo.ShowButton = true;
                        txt_CRTJVNo.Text = _TblJournalVoucher.JVNo;
                        txt_CRTJVDate.Text = _TblJournalVoucher.JVDate.ToString("MM/dd/yyyy");
                        cmb_CRTJVClass.SelectedValue = _TblJournalVoucher.SubClass;
                        txt_CRTJVReversal.Text = _ReversalJV;
                        txt_CRTJVReference.Text = _TblJournalVoucher.Reference;
                        txt_CRTJVRemarks.Text = _TblJournalVoucher.Remarks;
                        dgv_CRTJVDetails.DataSource = _DtJVSource;
                        dgv_CRTJVDetails.ClearSelection();
                        dgv_CRTJVDetails.Enabled = true;
                        dgv_CRTJVDetails.ReadOnly = true;
                        dgv_CRTJVDetails.AllowUserToAddRows = false;
                        dgv_Attachment.Enabled = true;
                        dgv_Attachment.ClearSelection();

                        _utility.LookUpDocs(ref dgv_Attachment, _TblJournalVoucher.JVNo, _JVServerPath);
                        break;

                    case "PRINT JV":
                    case "PRINT JV DEPT":
                    case "PRINT JV EXCEL": 
                    case "PRINT JV EXCEL DEPT": System.Diagnostics.Process.Start(_ExcelFile);
                                                this.LoadJV(_TblJournalVoucher.JVNo); 
                                                break;

                    case "NEW JV":

                        if (_TblJournalVoucher.SubClass.ToUpper() == "ACCRUAL ENTRIES")
                        {
                            _Reverse.ReverseDialog(_TblJournalVoucher.JVNo, frmSchedReversal.ReverseSetUp.NEW);
                        }

                        _utility.Create_UploadDocs(ref dgv_Attachment, _TblJournalVoucher.JVNo, _JVServerPath);
                        this.LoadJV(_TblJournalVoucher.JVNo); break;

                    case "EDIT JV":
                        _utility.Update_UploadDocs(ref dgv_Attachment, _TblJournalVoucher.JVNo, _JVServerPath); 
                        this.LoadJV(_TblJournalVoucher.JVNo);break;

                    case "DELETE JV": this.DefaultDisplay(); break;

                    case "UPLOAD EXCEL":

                        txt_CRTJVReference.Text = Path.GetFileName(_ExcelFile);
                        dgv_CRTJVDetails.DataSource = _DtJVSource;

                        if (_NewJV) { _Task = "NEW JV"; }

                        else if (_EditJV) { _Task = "EDIT JV"; }

                        else { Task = String.Empty; }
                        break;

                    case "LOAD FOR POSTING":

                        dgv_JVPSTForPosting.DataSource = _utility.ToDataTable<Domain.Views.vw_JournalVoucher>(_ListJVForPosting);
                        dgv_JVPSTForPosting.ClearSelection();

                        cmb_JVPSTForPostingFilter.DisplayMember = "Display";
                        cmb_JVPSTForPostingFilter.ValueMember = "Value";
                        cmb_JVPSTForPostingFilter.DataSource = dgv_JVPSTForPosting.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText)).Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();

                        var _comboSource = _ListJVForPosting.Select(a => new { Display = a.AuthorName, Value = a.AuthorName }).Distinct().OrderBy(a => a.Display).ToList();
                        _comboSource.Insert(0, new { Display = "ALL", Value = ""});
                        cmb_JVPSTForPostingName.DisplayMember = "Display";
                        cmb_JVPSTForPostingName.ValueMember = "Value";
                        cmb_JVPSTForPostingName.DataSource = _comboSource;
                        break;

                    case "EXPORT POST":
                    case "POST JV":
                    case "VOID JV": this.LoadForPosting(); break;

                    case "HIST RANGE":
                    case "LOAD HIST": dgv_HistoryInfo.DataSource = _utility.ToDataTable<vw_JournalVoucher>(_ListJVHistory); break;
                }
            }
        }

        #endregion

    }
}
