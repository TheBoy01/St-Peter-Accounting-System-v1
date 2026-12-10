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
using MetroFramework.Forms;
using SPASv1.Domain.Views;
using SPASv1.Forms.AR;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.Models;
using MaterialSkin.Controls;
using System.Globalization;
using System.IO;

namespace MetroPanelSlide.Forms.AR
{
    public partial class pnlCollection : pnlSlider, ICollectionView
    {
        #region Variables

        private Form _owner;
        private Utility _utility;
        private frmLookUp _frmLookUp;
        private frmLoading _Loading;
        private CollectionPresenter _Presenter;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmDeleteBox _ConfirmDialog = new frmDeleteBox();
        private OpenFileDialog _ofd;

        private Boolean _isSuccess;
        private Boolean _NewCollection;
        private Boolean _EditCollection;

        private String _Task;
        private String _ExcelFile;
        private int _LoadingValue;
        private DataTable _DtCollectionDtl;
        private DataTable _dtChartOfAccount;
        private IList<qryAccountCodes> _ListqryAccountCodes;
        private SPASv1.Domain.Models.TblCollectionHdr _TblCollectionHdr;
        private IList<qryCollectionView> _ListqryCollectionView;
        private bool _CanDoTask;
        private string _SelectedRefNo;
        private IList<SPASv1.Domain.Models.TblCollectionHdr> _ListCollectionToBeApprovePost;
        private frmNewTab _NewTab;

        #endregion

        public pnlCollection(Form owner)
            : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();

            _owner = owner;
            _owner.Text = this.Tag.ToString() + " - " + tabControl_Body.SelectedTab.Tag.ToString();
            _utility = new Utility();
            _Presenter = new CollectionPresenter(this);

            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            dgv_CollectionDetails.AutoGenerateColumns = false;
            dgv_PSTForPosting.AutoGenerateColumns = false;

            //var _trxWeekSource = new[]
            //{
            //    new {Display = "1", Value = "1"},
            //    new {Display = "2", Value = "2"},
            //    new {Display = "3", Value = "3"},
            //    new {Display = "4", Value = "4"}
            //};

            //cmb_CollectionTrxWeek.DisplayMember = "Display";
            //cmb_CollectionTrxWeek.ValueMember = "Value";
            //cmb_CollectionTrxWeek.DataSource = _trxWeekSource;

            this.DefaultDisplay();
            this.LoadDgvReference();
        }

        private void pnlCollection_Load(object sender, EventArgs e)
        {
            
        }

        #region Function

        public void CollectionNewTab(bool posting)
        {
            metroPanel2.Visible = false;
            btnbk1.Visible = false;
            this.NewTab();

            if (posting)
            {
                tabControl_Body.SelectedTab = Tab_Posting;
            }
        }

        private void LoadDgvReference()
        {
            _Task = "LOAD REFERENCE";
            this.UseBackgroundworker();
        }

        private void EnableButtons(String _function)
        {
            switch (_function.ToUpper())
            {
                case "NEW":
                case "EDIT":

                    btn_CollectOptAdd.Enabled = false;
                    btn_CollectOptUpload.Enabled = true;
                    btn_CollectOptEdit.Enabled = false;
                    btn_CollectOptDelete.Enabled = false;
                    btn_CollectOptSave.Enabled = true;
                    btn_CollectOptCancel.Enabled = true;
                    btn_CollectOptPrint.Enabled = false;
                    btn_CollectOptNote.Enabled = true;
                    break;

                case "VIEW":

                    btn_CollectOptAdd.Enabled = true;
                    btn_CollectOptUpload.Enabled = false;
                    btn_CollectOptEdit.Enabled = true;
                    btn_CollectOptDelete.Enabled = true;
                    btn_CollectOptSave.Enabled = false;
                    btn_CollectOptCancel.Enabled = false;
                    btn_CollectOptPrint.Enabled = true;
                    btn_CollectOptNote.Enabled = true;
                    break;

                default:

                    btn_CollectOptAdd.Enabled = true;
                    btn_CollectOptUpload.Enabled = false;
                    btn_CollectOptEdit.Enabled = false;
                    btn_CollectOptDelete.Enabled = false;
                    btn_CollectOptSave.Enabled = false;
                    btn_CollectOptCancel.Enabled = false;
                    btn_CollectOptPrint.Enabled = false;
                    btn_CollectOptNote.Enabled = false;
                    break;
            }
        }

        private void DefaultDisplay()
        {
            this.EnableButtons(String.Empty);

            _NewCollection = false;
            _EditCollection = false;
            _Task = String.Empty;

            txt_CollectionReferenceNo.ShowButton = true;
            txt_CollectionReferenceNo.Text = String.Empty;
            txt_CollectionFilename.Text = String.Empty;
            date_CollectionTrxMonth.Value = DateTime.Now;
            lbl_CollectionTrxWeekCount.Text = String.Empty;
            lbl_CollectionStatus.Visible = false;

            date_CollectionTrxMonth.Enabled = false;
            dgv_CollectionDetails.Enabled = false;
            dgv_CollectionDetails.ReadOnly = true;
            dgv_CollectionDetails.DataSource = null;
            dgv_CollectionDetails.AllowUserToAddRows = false;
        }

        private void NewCollection()
        {
            this.EnableButtons("NEW");

            _NewCollection = true;
            _EditCollection = false;
            _Task = "NEW COLLECTION";
            _Presenter.NewDgvCollection();

            txt_CollectionReferenceNo.ShowButton = false;
            txt_CollectionReferenceNo.Text = String.Empty;
            txt_CollectionFilename.Text = String.Empty;
            lbl_CollectionTrxWeekCount.Text = String.Empty;
            date_CollectionTrxMonth.Value = DateTime.Now;
            lbl_CollectionStatus.Visible = false;

            date_CollectionTrxMonth.Enabled = true;
            dgv_CollectionDetails.Enabled = true;
            dgv_CollectionDetails.ReadOnly = false;
            dgv_CollectionDetails.AllowUserToAddRows = true;
        }

        private void EditCollection()
        {
            this.EnableButtons("EDIT");

            _NewCollection = false;
            _EditCollection = true;
            _Task = "EDIT COLLECTION";

            date_CollectionTrxMonth.Enabled = true;
            dgv_CollectionDetails.Enabled = true;
            dgv_CollectionDetails.ReadOnly = false;
            dgv_CollectionDetails.AllowUserToAddRows = true;
        }

        public void ViewCollection(String RefNo)
        {
            if (!String.IsNullOrWhiteSpace(RefNo))
            {
                _NewCollection = false;
                _EditCollection = false;
                _Task = "VIEW COLLECTION";
                _TblCollectionHdr = new TblCollectionHdr
                {
                    RefNo = RefNo
                };

                date_CollectionTrxMonth.Enabled = false;
                dgv_CollectionDetails.Enabled = true;
                dgv_CollectionDetails.ReadOnly = true;
                dgv_CollectionDetails.DataSource = null;
                dgv_CollectionDetails.AllowUserToAddRows = false;

                this.EnableButtons("VIEW");
                this.UseBackgroundworker();
            }
        }

        private void LoadForPosting()
        {
            _Task = "LOAD POSTING";
            this.UseBackgroundworker();
        }

        private void PostVoid(String Task)
        {
            _Task = Task.ToUpper() + " BATCH";
            this.UseBackgroundworker();
        }

        private void UseBackgroundworker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void ComputeDataGridView(object sender)
        {
            switch (((DataGridView)sender).Tag.ToString().ToUpper())
            {
                case "COLLECTION":

                    _utility.AddSelectAllToDgv(dgv_CollectionDetails, "CollectionSelectAll");
                    lbl_CollectTotalDebit.Text = _utility.DgvComputeTotal(ref dgv_CollectionDetails, "Collect_Debit").ToString("N2");
                    lbl_CollectTotalCredit.Text = _utility.DgvComputeTotal(ref dgv_CollectionDetails, "Collect_Credit").ToString("N2");
                    lbl_CollectTotalRow.Text = "Total Rows : " + dgv_CollectionDetails.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count();

                    lbl_CollectTotalAmount.Width = dgv_CollectionDetails.Columns["Collect_Debit"].Width;
                    lbl_CollectTotalDebit.Width = dgv_CollectionDetails.Columns["Collect_Debit"].Width;
                    lbl_CollectTotalCredit.Width = dgv_CollectionDetails.Columns["Collect_Credit"].Width;
                    break;

                case "POST":

                    _utility.AddSelectAllToDgv(dgv_PSTForPosting, "ForPostingSelectAll");
                    lbl_PSTForPostingRows.Text = "Total Rows : " + dgv_PSTForPosting.RowCount.ToString();
                    break;
            }
        }

        #endregion

        #region Rules

        private Boolean CanCancelTask()
        {
            if (_NewCollection)
            {
                if (_MsgBox.NotifyInterface("COLLECTION | NEW", "You're currently creating a new collection.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            if (_EditCollection)
            {
                if (_MsgBox.NotifyInterface("COLLECTION | EDIT", "You're currently editing a collection.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanView(String RefNo)
        {
            _CanDoTask = this.CanCancelTask();

            if (_CanDoTask != true)
            {
                return false;
            }

            _SelectedRefNo = RefNo;
            _Presenter.CanDoTask("VIEW");

            if (_CanDoTask != true)
            {
                return false;
            }

            return true;
        }

        private Boolean CanCreateNew()
        {
            if (_NewCollection)
            {
                _MsgBox.NotifyInterface("COLLECTION | NEW", "You're already creating new collection.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditCollection)
            {
                if (_MsgBox.NotifyInterface("COLLECTION | NEW", "You are currently editing " + txt_CollectionReferenceNo.Text + "\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    return true;
                }
            }

            return true;
        }

        private Boolean CanUploadExcel()
        {
            if (!_NewCollection && !_EditCollection)
            {
                _MsgBox.NotifyInterface("COLLECTION | UPLOAD FILE", "You can only upload file when creating or editing collection.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (dgv_CollectionDetails.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).Count() > 0)
            {
                if (_MsgBox.NotifyInterface("COLLECTION | UPLOAD FILE", "Uploading file will remove current entries.\nAre you sure you want to upload file ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            _ofd = new OpenFileDialog();
            _ofd.Filter = "All Microsoft Excel Files|*.xl*; *.xls; *.xlt; *.htm;";

            if (_ofd.ShowDialog() == DialogResult.OK)
            {
                _ExcelFile = _ofd.FileName;
                _Presenter.CanDoTask("EXCEL");

                if (_CanDoTask != true)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

            txt_CollectionFilename.Text = Path.GetFileNameWithoutExtension(_ExcelFile);
            return true;
        }

        private Boolean CanEdit()
        {
            if (_NewCollection)
            {
                _MsgBox.NotifyInterface("COLLECTION | EDIT", "New collection is still in process.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditCollection)
            {
                _MsgBox.NotifyInterface("COLLECTION | EDIT", "You're already editing " + txt_CollectionReferenceNo.Text.ToUpper() + ".", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _SelectedRefNo = txt_CollectionReferenceNo.Text;
            _Presenter.CanDoTask("EDIT");

            if (_CanDoTask != true)
            {
                return false;
            }

            return true;
        }

        private Boolean CanVoid()
        {
            _SelectedRefNo = txt_CollectionReferenceNo.Text;
            _Presenter.CanDoTask("VOID");

            if (_CanDoTask != true)
            {
                return false;
            }

            if (_MsgBox.NotifyInterface("COLLECTION | VOID", "Are you sure you want to void " + txt_CollectionReferenceNo.Text + " ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanSave()
        {
            if (date_CollectionTrxMonth.Value == null)
            {
                _MsgBox.NotifyInterface("COLLECTION", "Please select trx month.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (String.IsNullOrWhiteSpace(lbl_CollectionTrxWeekCount.Text))
            {
                _MsgBox.NotifyInterface("COLLECTION", "Missing trx week.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _TblCollectionHdr = new TblCollectionHdr
            {
                RefNo = txt_CollectionReferenceNo.Text,
                Filename = txt_CollectionFilename.Text,
                TrxDate = date_CollectionTrxMonth.Value,
                TrxWeek = Convert.ToInt32(lbl_CollectionTrxWeekCount.Text),
                TrxMonth = date_CollectionTrxMonth.Value.ToString("MMMyy").ToUpper(),
                AuditUser = GlobalVar.TblUser.EmpCode,
                EditUser = GlobalVar.TblUser.EmpCode
            };

            _Presenter.CanDoTask(_NewCollection == true ? "NEW" : "UPDATE");

            if (_CanDoTask != true)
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
                case "TRANSACTION DATE":

                    DateTime result = new DateTime();

                    if (String.IsNullOrWhiteSpace(_DgvRow.Cells["Collect_TrxDate"].Value.ToString()) ||
                        DateTime.TryParse(_DgvRow.Cells["Collect_TrxDate"].Value.ToString(), out result) != true || result.Year == DateTime.Now.AddYears(1).Year || result.Year <= DateTime.Now.AddYears(-2).Year)
                    {
                        _MsgBox.NotifyInterface("COLLECTION  | ADD ENTRY", "Please input valid transaction date.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }

                    break;

                case "REMARKS":

                    if (String.IsNullOrWhiteSpace(_DgvRow.Cells["Collect_Remarks"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("COLLECTION  | ADD ENTRY", "Please input remarks.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }

                    break;

                case "COA":

                    if (!_dtChartOfAccount.AsEnumerable().Any(a => a["AccountCode"].ToString() == _DgvRow.Cells["Collect_COA"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("COLLECTION  | ADD ENTRY", "Please select a Chart of Account you want to entry.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["Collect_COA"].Value = _dtChartOfAccount.AsEnumerable().Where(a => a["AccountCode"].ToString() == _DgvRow.Cells["Collect_COA"].Value.ToString()).Select(a => a["AccountCode"].ToString()).FirstOrDefault();
                        _DgvRow.Cells["Collect_Description"].Value = _dtChartOfAccount.AsEnumerable().Where(a => a["AccountCode"].ToString() == _DgvRow.Cells["Collect_COA"].Value.ToString()).Select(a => a["AccountCode"].ToString()).FirstOrDefault();
                    }

                    break;

                case "DESCRIPTION":

                    if (!_dtChartOfAccount.AsEnumerable().Any(a => a["AccountCode"].ToString() == _DgvRow.Cells["Collect_Description"].Value.ToString()))
                    {
                        _MsgBox.NotifyInterface("COLLECTION  | ADD ENTRY", "Please select a Chart of Account you want to entry.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["Collect_COA"].Value = _dtChartOfAccount.AsEnumerable().Where(a => a["AccountCode"].ToString() == _DgvRow.Cells["Collect_Description"].Value.ToString()).Select(a => a["AccountCode"].ToString()).FirstOrDefault();
                        _DgvRow.Cells["Collect_Description"].Value = _dtChartOfAccount.AsEnumerable().Where(a => a["AccountCode"].ToString() == _DgvRow.Cells["Collect_Description"].Value.ToString()).Select(a => a["AccountCode"].ToString()).FirstOrDefault();
                    }

                    break;

                case "BRANCH CODE":

                    if (!_ListqryAccountCodes.Any(a => a.DeptAcc.ToUpper() == _DgvRow.Cells["Collect_Branch"].Value.ToString().ToUpper()))
                    {
                        _MsgBox.NotifyInterface("COLLECTION | ADD ENTRY", "Please select Branch.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["Collect_Territory"].Value = _ListqryAccountCodes.Where(a => a.DeptAcc.ToUpper() == _DgvRow.Cells["Collect_Branch"].Value.ToString().ToUpper()).Select(a => a.TerritoryAcc).FirstOrDefault();
                        _DgvRow.Cells["Collect_Region"].Value = _ListqryAccountCodes.Where(a => a.DeptAcc.ToUpper() == _DgvRow.Cells["Collect_Branch"].Value.ToString().ToUpper()).Select(a => a.DivisionAcc).FirstOrDefault();
                        _DgvRow.Cells["Collect_Branch"].Value = _ListqryAccountCodes.Where(a => a.DeptAcc.ToUpper() == _DgvRow.Cells["Collect_Branch"].Value.ToString().ToUpper()).Select(a => a.DeptAcc).FirstOrDefault();
                    }

                    break;

                case "DEBIT":
                case "CREDIT":

                    decimal _debit, _credit;
                    decimal.TryParse(_DgvRow.Cells["Collect_Debit"].Value.ToString(), out _debit);
                    decimal.TryParse(_DgvRow.Cells["Collect_Credit"].Value.ToString(), out _credit);

                    if (_debit <= 0 && _credit <= 0)
                    {
                        _MsgBox.NotifyInterface("COLLECTION | ADD ENTRY", "Debit and Credit are detected equal to 0 in row " + (_DgvRow.Index + 1).ToString() + ".", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }
                    else
                    {
                        _DgvRow.Cells["Collect_Debit"].Value = _debit.ToString("N4");
                        _DgvRow.Cells["Collect_Credit"].Value = _credit.ToString("N4");

                        this.ComputeDataGridView(dgv_CollectionDetails);
                    }

                    break;

                default: return false;
            }

            return true;
        }

        private Boolean CanRemoveEntry()
        {
            if (dgv_CollectionDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["Collect_Selection"].Value) == true).Count() <= 0)
            {
                _MsgBox.NotifyInterface("COLLECTION | REMOVE ENTRY", "Please select row(s) to remove.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_MsgBox.NotifyInterface("COLLECTION | REMOVE ENTRY", "Are you sure you want to remove the selected row ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanPostVoid(String _do, DataGridView _dgv)
        {
            if (_dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() <= 0)
            {
                _MsgBox.NotifyInterface("COLLECTION | POSTING", "Please select batch you want to " + _do.ToLower() + ".", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _ListCollectionToBeApprovePost = new List<TblCollectionHdr>();

            foreach (DataGridViewRow _row in _dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true))
            {
                _TblCollectionHdr = new TblCollectionHdr
                {
                    RefNo = _row.Cells[1].Value.ToString(),
                    EditUser = GlobalVar.TblUser.EmpCode
                };

                _SelectedRefNo = _TblCollectionHdr.RefNo;
                _ListCollectionToBeApprovePost.Add(_TblCollectionHdr);
                _Presenter.CanDoTask(_do);

                if (_CanDoTask != true)
                {
                    return false;
                }
            }

            switch (_do.ToUpper())
            {
                case "POST":

                    if (_MsgBox.NotifyInterface("COLLECTION | POST", "Are you sure you want to post selected items ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                    {
                        return false;
                    }

                    break;

                case "VOID":

                    if (_MsgBox.NotifyInterface("COLLECTION | VOID", "Are you sure you want to void selected items ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                    {
                        return false;
                    }

                    break;
            }

            return true;
        }

        private Boolean CanViewBatchDetails(ToolStripMenuItem sender)
        {
            switch (((MaterialContextMenuStrip)sender.Owner).SourceControl.Tag.ToString().ToUpper())
            {
                case "POST":

                    if (dgv_PSTForPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["ForPosting_Selection"].Value) == true).Count() <= 0)
                    {
                        _MsgBox.NotifyInterface("COLLECTION | VIEW BATCH", "Please select one(1) Batch you want to view details.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        return false;
                    }

                    _SelectedRefNo = dgv_PSTForPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["ForPosting_Selection"].Value) == true).Select(a => a.Cells["ForPosting_RefNo"].Value.ToString()).FirstOrDefault();
                    break;


                default: _MsgBox.NotifyInterface("COLLECTION | VIEW BATCH", "Unable to view details.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    return false;
            }

            return true;
        }

        private Boolean CanViewBatchDetails()
        {
            if (dgv_PSTForPosting.SelectedRows.Count != 1)
            {
                _MsgBox.NotifyInterface("COLLECTION | VIEW BATCH", "Please highlight one(1) Batch you want to view details.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (dgv_PSTForPosting.SelectedRows[0].Index < 0) { return false; }

            _SelectedRefNo = dgv_PSTForPosting.SelectedRows[0].Cells["ForPosting_RefNo"].Value.ToString();
            return true;
        }

        #endregion

        #region Options

        private void btn_CollectOptAdd_Click(object sender, EventArgs e)
        {
            if (this.CanCreateNew())
            {
                this.NewCollection();
            }
        }

        private void btn_CollectOptUpload_Click(object sender, EventArgs e)
        {
            if (this.CanUploadExcel())
            {
                _Task = "UPLOAD EXCEL";

                this.UseBackgroundworker();
            }
        }

        private void btn_CollectOptEdit_Click(object sender, EventArgs e)
        {
            if (this.CanEdit())
            {
                this.EditCollection();
            }
        }

        private void btn_CollectOptDelete_Click(object sender, EventArgs e)
        {
            if (this.CanVoid())
            {
                _Task = "VOID COLLECTION";
                _TblCollectionHdr.EditUser = GlobalVar.TblUser.EmpCode;
                this.UseBackgroundworker();
            }
        }

        private void btn_CollectOptSave_Click(object sender, EventArgs e)
        {
            if (this.CanSave())
            {
                this.UseBackgroundworker();
            }
        }

        private void btn_CollectOptCancel_Click(object sender, EventArgs e)
        {
            if (this.CanCancelTask())
            {
                if (_NewCollection)
                {
                    this.DefaultDisplay();
                }

                if (_EditCollection)
                {
                    this.ViewCollection(txt_CollectionReferenceNo.Text);
                }
            }
        }

        private void btn_CollectOptPrint_Click(object sender, EventArgs e)
        {

        }

        private void btn_PostOptPost_Click(object sender, EventArgs e)
        {
            if (this.CanPostVoid("POST", dgv_PSTForPosting))
            {
                this.PostVoid("POST");
            }
        }

        private void btn_PostOptVoid_Click(object sender, EventArgs e)
        {
            if (this.CanPostVoid("VOID", dgv_PSTForPosting))
            {
                this.PostVoid("VOID");
            }
        }

        private void btn_PostOptRefresh_Click(object sender, EventArgs e)
        {
            this.LoadForPosting();
        }

        #endregion

        #region Events

        private void btnbk1_Click(object sender, EventArgs e)
        {
            if (this.CanCancelTask())
            {
                this.swipe(false);
            }
        }

        private void HandleCurrency(object sender, KeyPressEventArgs e)
        {
            TextBox _textBox = (TextBox)sender;
            _utility.ValidateKeyPress(ref e, Utility.State.Float, _textBox);
        }

        private void tabControl_Body_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage != Tab_Collection)
            {
                switch (this.CanCancelTask())
                {
                    case true: this.DefaultDisplay(); break;

                    case false: e.Cancel = true; break;
                }
            }
        }

        private void tabControl_Body_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + tabControl_Body.SelectedTab.Tag.ToString();

            switch (tabControl_Body.SelectedTab.Name)
            {
                case "Tab_Posting": 
                    
                    this.LoadForPosting();

                    border_PSTForPostingFilter.Location = new Point((pnl_PSTForPostingHeader.Width + 1) - (border_PSTForPostingFilter.Width + txt_PSTForPostingSearch.Width), 3);
                    txt_PSTForPostingSearch.Location = new Point(pnl_PSTForPostingHeader.Width - txt_PSTForPostingSearch.Width, 3);
                    cmb_PSTForPostingFilter.Location = new Point(border_PSTForPostingFilter.Location.X + 3, 5);
                    break;

                default: break;
            }
        }

        private void LookUp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.F2))
            {
                _Presenter.LookUpCollection();

                _frmLookUp = new frmLookUp(_utility.ToDataTable<qryCollectionView>(_ListqryCollectionView), "", "Collection Look Up", new String[,] { { "RefNo", String.Empty } }, new int[] { 6, 7 });
                _frmLookUp.ShowDialog();

                if (_frmLookUp.getSelectedRow() != null)
                {
                    if (this.CanView(_frmLookUp.getSelectedRow().Cells["RefNo"].Value.ToString()))
                    {
                        this.ViewCollection(_frmLookUp.getSelectedRow().Cells["RefNo"].Value.ToString());
                    }
                }
            }
        }

        private void SearchInGrid(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                switch (((MetroFramework.Controls.MetroTextBox)sender).Tag.ToString().ToUpper())
                {
                    case "POST": _utility.FilterDataGridView(dgv_PSTForPosting, txt_PSTForPostingSearch.Text, cmb_PSTForPostingFilter.SelectedValue.ToString());
                        break;
                }
            }
        }

        private void SearchInGrid_ButtonClick(object sender, EventArgs e)
        {
            this.SearchInGrid(sender, new KeyEventArgs(Keys.Enter));
        }

        private void DataGridViewRowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            this.ComputeDataGridView(sender);
        }

        private void DataGridViewRowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.ComputeDataGridView(sender);
        }

        private void DataGridViewCellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            switch (((DataGridView)sender).Tag.ToString().ToUpper())
            {
                case "COLLECTION":

                    _utility.CheckItemOnDgv(ref dgv_CollectionDetails, e);

                    ((MaterialCheckBox)dgv_CollectionDetails.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("CollectionSelectAll").ToUpper()).FirstOrDefault()).Checked =
                        dgv_CollectionDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["Collect_Selection"].Value) == true).Count() == dgv_CollectionDetails.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).Count();
                    break;

                case "POST":

                    _utility.CheckItemOnDgv(ref dgv_PSTForPosting, e);

                    ((MaterialCheckBox)dgv_PSTForPosting.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ForPostingSelectAll").ToUpper()).FirstOrDefault()).Checked =
                        dgv_PSTForPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["ForPosting_Selection"].Value) == true).Count() == dgv_PSTForPosting.RowCount;
                    break;
            }
        }

        private void dgv_CollectionDetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            _utility.AddIndexOnDgv(sender, e);
        }

        private void dgv_CollectionDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            switch (dgv_CollectionDetails.Columns[e.ColumnIndex].Name)
            {
                case "Collect_TrxDate":
                case "Collect_COA":
                case "Collect_Description":
                case "Collect_Branch": dgv_CollectionDetails.BeginEdit(true); break;

                case "Collect_Territory":
                case "Collect_Region": SendKeys.Send("{TAB}"); break;
            }
        }

        private void dgv_CollectionDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.CanAddEntry(dgv_CollectionDetails.Rows[e.RowIndex], dgv_CollectionDetails.CurrentCell.OwningColumn.HeaderText.ToUpper());
        }

        private void dgv_CollectionDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is ComboBox)
            {
                ComboBox _cmb = (ComboBox)e.Control;

                if (_cmb != null)
                {
                    _cmb.ItemHeight = 17;
                    _cmb.DropDownHeight = 150;
                    _cmb.MaxDropDownItems = 10;
                    _cmb.FlatStyle = FlatStyle.Flat;
                    _cmb.DropDownStyle = ComboBoxStyle.DropDown;
                    _cmb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    _cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
            else if (e.Control is TextBox)
            {
                if (dgv_CollectionDetails.CurrentCell.ColumnIndex == dgv_CollectionDetails.Columns["Collect_Debit"].Index || dgv_CollectionDetails.CurrentCell.ColumnIndex == dgv_CollectionDetails.Columns["Collect_Credit"].Index)
                {
                    ((TextBox)e.Control).KeyPress += HandleCurrency;
                }
            }
        }

        private void dgv_PSTForPosting_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (this.CanViewBatchDetails())
            {
                _NewTab = new frmNewTab();
                _NewTab.ShowCollection(_SelectedRefNo, false);
            }
        }

        private void DataGridViewContextMenu_Opening(object sender, CancelEventArgs e)
        {
            switch (((MaterialContextMenuStrip)sender).SourceControl.Tag.ToString().ToUpper())
            {
                case "COLLECTION":

                    if (!_NewCollection && !_EditCollection || dgv_CollectionDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["Collect_Selection"].Value) == true && a.IsNewRow == false).Count() <= 0)
                    {
                        e.Cancel = true;
                    }

                    Context_AddEntry.Visible = true;
                    Context_DeleteEntry.Visible = true;
                    Context_ViewDetails.Visible = false;
                    Context_NewTab.Visible = false;
                    Context_Post.Visible = false;
                    Context_Void.Visible = false;
                    break;

                case "POST":

                    if (dgv_PSTForPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["ForPosting_Selection"].Value) == true).Count() <= 0)
                    {
                        e.Cancel = true;
                    }

                    Context_AddEntry.Visible = false;
                    Context_DeleteEntry.Visible = false;
                    Context_ViewDetails.Visible = false;
                    Context_NewTab.Visible = false;
                    Context_Post.Visible = true;
                    Context_Void.Visible = true;
                    break;
            }
        }

        private void Context_AddEntry_Click(object sender, EventArgs e)
        {
            if (_DtCollectionDtl.Rows.Count > 0)
            {
                DataRow _newdatarow = _DtCollectionDtl.NewRow();
                int _insertAtIndex = dgv_CollectionDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["Collect_Selection"].Value) == true).Select(a => a.Index).FirstOrDefault() + 1;
                _DtCollectionDtl.Rows.InsertAt(_newdatarow, _insertAtIndex);
                dgv_CollectionDetails.Rows[_insertAtIndex].Selected = true;
            }
        }

        private void Context_DeleteEntry_Click(object sender, EventArgs e)
        {
            if (this.CanRemoveEntry())
            {
                _utility.RemoveSelectedInDgv(ref dgv_CollectionDetails);
            }
        }

        private void Context_ViewDetails_Click(object sender, EventArgs e)
        {
            if (this.CanViewBatchDetails(((ToolStripMenuItem)sender)))
            {
                this.ViewCollection(_SelectedRefNo);
            }
        }

        private void Context_NewTab_Click(object sender, EventArgs e)
        {
            if (this.CanViewBatchDetails(((ToolStripMenuItem)sender)))
            {
                _NewTab = new frmNewTab();
                _NewTab.ShowCollection(_SelectedRefNo, false);
            }
        }

        #endregion

        #region Backgroundworker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "LOAD REFERENCE": _Presenter.LoadDgvReference(); break;

                case "UPLOAD EXCEL": _Presenter.UploadCollection(); break;

                case "NEW COLLECTION": _Presenter.SaveCollection(); break;

                case "EDIT COLLECTION": _Presenter.EditCollection(); break;

                case "VIEW COLLECTION": _Presenter.ViewCollection(); break;

                case "VOID COLLECTION": _Presenter.VoidCollection(); break;

                case "LOAD POSTING": _Presenter.ListCollection(); break;

                case "VOID BATCH": _Presenter.VoidBatch(); break;

                case "POST BATCH": _Presenter.PostBatch(); break;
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

                        DataGridViewComboBoxColumn COA = (DataGridViewComboBoxColumn)dgv_CollectionDetails.Columns["Collect_COA"];
                        COA.DataSource = _dtChartOfAccount;
                        COA.DisplayMember = "AccountCode";
                        COA.ValueMember = "AccountCode";

                        DataGridViewComboBoxColumn Description = (DataGridViewComboBoxColumn)dgv_CollectionDetails.Columns["Collect_Description"];
                        Description.DataSource = _dtChartOfAccount;
                        Description.DisplayMember = "AccountDesc";
                        Description.ValueMember = "AccountCode";

                        DataGridViewComboBoxColumn Branch = (DataGridViewComboBoxColumn)dgv_CollectionDetails.Columns["Collect_Branch"];
                        Branch.DataSource = _ListqryAccountCodes;
                        Branch.DisplayMember = "DeptCode";
                        Branch.ValueMember = "DeptAcc";
                        break;

                    case "UPLOAD EXCEL": dgv_CollectionDetails.DataSource = _DtCollectionDtl;
                        dgv_CollectionDetails.Columns["Collect_Debit"].DefaultCellStyle.Format = "N2";
                        dgv_CollectionDetails.Columns["Collect_Credit"].DefaultCellStyle.Format = "N2";
                        dgv_CollectionDetails.Refresh();

                        if (_NewCollection)
                        {
                            _Task = "NEW COLLECTION";
                        }
                        else if (_EditCollection)
                        {
                            _Task = "EDIT COLLECTION";
                        }
                        
                        break;

                    case "NEW COLLECTION":
                    case "EDIT COLLECTION": this.ViewCollection(_TblCollectionHdr.RefNo); break;

                    case "VIEW COLLECTION":

                        tabControl_Body.SelectedTab = Tab_Collection;
                        txt_CollectionReferenceNo.ShowButton = true;
                        txt_CollectionReferenceNo.Text = _TblCollectionHdr.RefNo;
                        //lbl_CollectionTrxWeekCount.Text = _TblCollectionHdr.TrxWeek.ToString();
                        //date_CollectionTrxMonth.Value = DateTime.ParseExact(_TblCollectionHdr.TrxMonth, "MMMyy", new CultureInfo("en-US"));
                        lbl_CollectionStatus.Visible = true;
                        lbl_CollectionStatus.Text = "STATUS : " + _TblCollectionHdr.Status;
                        date_CollectionTrxMonth.Value = _TblCollectionHdr.TrxDate;
                        dgv_CollectionDetails.DataSource = _DtCollectionDtl;
                        dgv_CollectionDetails.ClearSelection();
                        break;

                    case "VOID COLLECTION": this.DefaultDisplay(); break;

                    case "LOAD POSTING":

                        dgv_PSTForPosting.DataSource = _utility.ToDataTable<qryCollectionView>(_ListqryCollectionView.Where(a => a.Status.ToUpper() == "PENDING").ToList());
                        dgv_PSTForPosting.ClearSelection();

                        cmb_PSTForPostingFilter.DisplayMember = "Display";
                        cmb_PSTForPostingFilter.ValueMember = "Value";
                        cmb_PSTForPostingFilter.DataSource = dgv_PSTForPosting.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText)).Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();
                        break;

                    case "POST BATCH":
                    case "VOID BATCH": this.LoadForPosting(); break;
                }
            }
        }

        #endregion

        #region ICollectionView

        public void GetMessage(object sender, SPASv1.Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("COLLECTIONS", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("COLLECTIONS | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                }
            }

            _isSuccess = e.Success;
        }

        public int LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public string LoadingMessage
        {
            set { backgroundWorker1.ReportProgress(_LoadingValue, value); }
        }

        public string ExcelFile
        {
            get { return _ExcelFile; }
        }

        public DataTable DtCollectionDtl
        {
            get { return _DtCollectionDtl; }
            set
            {
                _DtCollectionDtl = value;

                if (!dgv_CollectionDetails.InvokeRequired)
                {
                    dgv_CollectionDetails.DataSource = _DtCollectionDtl;
                }
            }
        }

        public IList<qryAccountCodes> ListqryAccountCodes
        {
            set { _ListqryAccountCodes = value; }
        }

        public IList<qryCollectionView> ListqryCollectionView
        {
            set { _ListqryCollectionView = value; }
        }

        public IList<TblChartOfAccounts> ListTblChartOfAccounts
        {
            set
            {
                _dtChartOfAccount = new DataTable();
                _dtChartOfAccount = _utility.ToDataTable<TblChartOfAccounts>(value);
                //_dtChartOfAccount.Columns.Add("Display", typeof(String), "AccountCode + ' - ' + AccountDesc");
            }
        }

        public TblCollectionHdr TblCollectionHdr
        {
            get { return _TblCollectionHdr; }
            set { _TblCollectionHdr = value; }
        }

        public bool CanDoTask
        {
            set { _CanDoTask = value; }
        }

        public string SelectedRefNo
        {
            get { return _SelectedRefNo; }
        }

        public IList<TblCollectionHdr> ListCollectionToBeApprovePost
        {
            get { return _ListCollectionToBeApprovePost; }
        }

        public TblUser TblUser
        {
            get { return GlobalVar.TblUser; }
        }

        #endregion

        private void date_CollectionTrxMonth_ValueChanged(object sender, EventArgs e)
        {
            int _selecteddate = date_CollectionTrxMonth.Value.Date.Day;

            if (_selecteddate >= 1 && _selecteddate <= 5)
            {
                lbl_CollectionTrxWeekCount.Text = "1";
                date_CollectionTrxMonth.Value = new DateTime(date_CollectionTrxMonth.Value.Year, date_CollectionTrxMonth.Value.Month, 5);
            }
            else if (_selecteddate >= 6 && _selecteddate <= 12)
            {
                lbl_CollectionTrxWeekCount.Text = "2";
                date_CollectionTrxMonth.Value = new DateTime(date_CollectionTrxMonth.Value.Year, date_CollectionTrxMonth.Value.Month, 12);
            }
            else if (_selecteddate >= 13 && _selecteddate <= 21)
            {
                lbl_CollectionTrxWeekCount.Text = "3";
                date_CollectionTrxMonth.Value = new DateTime(date_CollectionTrxMonth.Value.Year, date_CollectionTrxMonth.Value.Month, 21);
            }
            else if (_selecteddate >= 22 && _selecteddate <= DateTime.DaysInMonth(date_CollectionTrxMonth.Value.Year, date_CollectionTrxMonth.Value.Month))
            {
                lbl_CollectionTrxWeekCount.Text = "4";
                date_CollectionTrxMonth.Value = new DateTime(date_CollectionTrxMonth.Value.Year, date_CollectionTrxMonth.Value.Month, DateTime.DaysInMonth(date_CollectionTrxMonth.Value.Year, date_CollectionTrxMonth.Value.Month));
            }
            else
            {
                lbl_CollectionTrxWeekCount.Text = "";
            }
        }

        private void dgv_CollectionDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgv_CollectionDetails.Columns["Collect_Debit"].Index)
            {
                e.CellStyle.Format = "N2";
            }
        }

        public DateTime SelectedTrxDate
        {
            get { return date_CollectionTrxMonth.Value; }
        }

        private void btn_CollectOptNote_Click(object sender, EventArgs e)
        {
            switch (dgv_CollectionDetails.Columns["Collect_Note"].Visible)
            {
                case true : dgv_CollectionDetails.Columns["Collect_Note"].Visible = false; break;

                case false: dgv_CollectionDetails.Columns["Collect_Note"].Visible = true; break;
            }
        }

        private void txt_CollectionReferenceNo_ButtonClick(object sender, EventArgs e)
        {
            this.LookUp_KeyDown(sender, new KeyEventArgs(Keys.F2));
        }

        public int SelectedTrxWeek
        {
            get { return String.IsNullOrWhiteSpace(lbl_CollectionTrxWeekCount.Text) ? 0 : Convert.ToInt32(lbl_CollectionTrxWeekCount.Text); }
        }



        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }
    }
}
