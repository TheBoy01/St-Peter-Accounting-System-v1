using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Utilities;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Forms.ActionFrm;
using System.IO;

namespace SPASv1.Forms.AR
{
    public partial class frmCMDMUpload : Form, IfrmCMDMUpload
    {
        #region Variable

        private pnlCMDM _pnlCMDM;
        private Utility _Utility;
        private frmCMDMUploadPresenter _presenter;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;
        private bool _CanDoTask;
        private bool _uploadXLS;
        private bool _isSuccess;
        private OpenFileDialog _ofd;
        private string _Filename;
        private int _LoadingValue;
        private string _Task;
        private IList<Domain.LookUps.qryUploadCMDM> _ListHeader;
        private IList<Domain.LookUps.qryUploadCMDMEntry> _ListEntry;
        private DataTable _DtHeader;
        private DataTable _DtEntry;
        private IList<Domain.Views.qryMatch> _ListRefMatch;
        private DataRow _newdatarow;
        private IList<Domain.Views.qryAccountCodes> _ListRefBranchAcc;
        private IList<Domain.LookUps.qryCustomerLookUp> _ListRefCustomer;
        private string _CMDMType;
        private string _OldReference;
        private CurrencyManager _cm;

        #endregion

        public frmCMDMUpload(pnlCMDM sender)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();

            _pnlCMDM = sender;
            _Utility = new Utility();
            _presenter = new frmCMDMUploadPresenter(this);

            dgv_Header.AutoGenerateColumns = false;
            dgv_Header.AllowUserToAddRows = false;
            dgv_Header.ReadOnly = true;

            dgv_Entry.AutoGenerateColumns = false;
            dgv_Entry.AllowUserToAddRows = false;
            dgv_Entry.ReadOnly = true;

            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            this.CMDMUploadTabControl_Selecting(CMDMUploadTabControl, new TabControlCancelEventArgs(CMDMUploadTabControl.SelectedTab, CMDMUploadTabControl.SelectedIndex, false, TabControlAction.Selecting));
        }

        #region Function

        private void RefreshReference()
        {
            _Task = "REFERENCE";

            this.UseBackgroundWorker();
        }

        private void Upload()
        {
            _Task = "UPLOAD";

            this.UseBackgroundWorker();
        }

        private void Save()
        {
            _Task = "SAVE";

            this.UseBackgroundWorker();
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void ComputeDataGridView(DataGridView dgv)
        {
            switch (dgv.Tag.ToString().ToUpper())
            {
                case "HEADER": _Utility.AddSelectAllToDgv(dgv, "HeaderSelectAll");
                    lbl_HdrTotalRows.Text = "Total Rows : " + dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count(); 
                    break;

                case "ENTRY": _Utility.AddSelectAllToDgv(dgv, "EntrySelectAll");
                    lbl_EntryTotalRows.Text = "Total Rows : " + dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count();
                    lbl_EntryDebit.Text = _Utility.DgvComputeTotal(ref dgv, "entry_Debit").ToString("N2");
                    lbl_EntryCredit.Text = _Utility.DgvComputeTotal(ref dgv, "entry_Credit").ToString("N2");
                    break;
            }
        }

        private void ValidateCellValue(DataGridViewRow dgvRow, String ColumnHeader)
        {
            if (dgvRow.IsNewRow == false)
            {
                switch (ColumnHeader)
                {
                    case "hdr_ReferenceNo":

                        if (String.IsNullOrWhiteSpace(dgvRow.Cells[ColumnHeader].Value.ToString()) || 
                            dgv_Header.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false && a.Cells["hdr_ReferenceNo"].Value.ToString() == dgvRow.Cells[ColumnHeader].Value.ToString()).Count() > 1) //_DtHeader.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == currentCell.Value.ToString()).Count() > 0
                        {
                            _MsgBox.NotifyInterface("CMDM | INVALID", "Invalid or used reference.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                            dgvRow.Cells[ColumnHeader].Value = " ";
                        }
                        else
                        {
                            _DtEntry.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _OldReference).ToList().ForEach(b => { b["ReferenceNo"] = dgvRow.Cells[ColumnHeader].Value.ToString(); });
                        }

                        break;

                    //case "hdr_Remarks":
                    //case "hdr_Advances":
                    //case "hdr_Settlement":

                    //    if (String.IsNullOrWhiteSpace(dgvRow.Cells[ColumnHeader].Value.ToString()))
                    //    {
                    //        _MsgBox.NotifyInterface("CMDM | INVALID", "Empty value detected!", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    //    }

                    //    break;

                    case "hdr_EmpName":

                        if (_ListRefCustomer.Where(a => a.CustomerID == dgvRow.Cells[ColumnHeader].Value.ToString()).Count() <= 0)
                        {
                            _MsgBox.NotifyInterface("CMDM | INVALID", "Invalid employee selected.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        }
                        else
                        {
                            dgvRow.Cells["hdr_Type"].Value = _CMDMType;
                            dgvRow.Cells["hdr_Branch"].Value = _ListRefCustomer.Where(a => a.CustomerID == dgv_Header.CurrentCell.Value.ToString()).Select(a => a.BranchCode).FirstOrDefault();
                        }

                        break;

                    case "hdr_Amount":
                    case "hdr_HF":

                        decimal _amount, _handling;
                        decimal.TryParse(dgvRow.Cells["hdr_Amount"].Value.ToString(), out _amount);
                        decimal.TryParse(dgvRow.Cells["hdr_HF"].Value.ToString(), out _handling);

                        if (_amount <= 0)
                        {
                            _amount = 0;
                            dgvRow.Cells["hdr_Amount"].Value = _amount.ToString("N2");
                            dgvRow.Cells["hdr_HF"].Value = _handling.ToString("N2");
                            _MsgBox.NotifyInterface("CMDM | INVALID", "Invalid Amount.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        }
                        else if (_handling < 0 || _handling > _amount)
                        {
                            _handling = 0;
                            dgvRow.Cells["hdr_Amount"].Value = _amount.ToString("N2");
                            dgvRow.Cells["hdr_HF"].Value = _handling.ToString("N2");
                            _MsgBox.NotifyInterface("CMDM | INVALID", "Handling Fee should not be less than 0 not greater than the AMOUNT.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        }

                        this.ComputeDataGridView(dgv_Header);
                        break;

                    case "entry_Debit":
                    case "entry_Credit":

                        decimal _debit, _credit;
                        decimal.TryParse(dgvRow.Cells["entry_Debit"].Value.ToString(), out _debit);
                        decimal.TryParse(dgvRow.Cells["entry_Credit"].Value.ToString(), out _credit);

                        if (_debit < 0 || _credit < 0)
                        {
                            _MsgBox.NotifyInterface("CMDM | INVALID", "Debit and Credit should not be less than 0.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                            dgvRow.Cells["entry_Debit"].Value = 0;
                            dgvRow.Cells["entry_Credit"].Value = 0;
                        }
                        else if (_debit > 0 && _credit > 0)
                        {
                            _MsgBox.NotifyInterface("CMDM | INVALID", "One of either Debit or Credit in this entry should be 0.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);

                            switch (ColumnHeader)
                            {
                                case "entry_Debit":
                                    dgvRow.Cells["entry_Debit"].Value = 0;
                                    dgvRow.Cells["entry_Credit"].Value = _credit;
                                    break;
                                case "entry_Credit":
                                    dgvRow.Cells["entry_Debit"].Value = _debit;
                                    dgvRow.Cells["entry_Credit"].Value = 0;
                                    break;
                            }
                        }

                        this.ComputeDataGridView(dgv_Entry);
                        break;
                }
            }
        }

        #endregion

        #region Rules

        public Boolean CanCloseForm()
        {
            if (_uploadXLS)
            {
                if (_MsgBox.NotifyInterface("CMDM | UPLOAD", Path.GetFileName(_Filename) + " is currently selected and not yet saved.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        public Boolean CanUpload()
        {
            if (_uploadXLS)
            {
                if (_MsgBox.NotifyInterface("CMDM | UPLOAD", Path.GetFileName(_Filename) + " is currently selected, uploading new excel file will remove datas from the current selected file.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            _ofd = new OpenFileDialog();
            _ofd.Filter = "Excel Files|*.xls;*.xlsx";

            if (_ofd.ShowDialog() == DialogResult.OK)
            {
                _Filename = _ofd.FileName;
                _presenter.CanDoTask("UPLOAD");

                return _CanDoTask;
            }
            else
            {
                return false;
            }
        }

        public Boolean CanSave()
        {
            _presenter.CanDoTask("SAVE");

            return _CanDoTask;
        }

        public Boolean CanViewCMDM()
        {
            if (_uploadXLS)
            {
                return false;
            }

            if (dgv_Header.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["hdr_Selection"].Value) == true).Count() != 1)
            {
                _MsgBox.NotifyInterface("CMDM | ERROR", "Please select one(1) CMDM you want to view.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            return true;
        }

        #endregion

        #region Interface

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

        public string AuditUser
        {
            get { return GlobalVar.TblUser.EmpCode; }
        }

        public string Filename
        {
            get { return _Filename; }
        }

        public string LoadingMessage
        {
            set { backgroundWorker1.ReportProgress(_LoadingValue, value); }
        }

        public int LoadingValue
        {
            get { return _LoadingValue; }

            set { _LoadingValue = value; }
        }

        public bool CanDoTask
        {
            set { _CanDoTask = value; }
        }

        public IList<Domain.LookUps.qryCustomerLookUp> ListRefCustomer
        {
            set 
            {
                _ListRefCustomer = value;
                DataGridViewComboBoxColumn _RefCustomer = (DataGridViewComboBoxColumn)dgv_Header.Columns["hdr_EmpName"];
                _RefCustomer.DataSource = value;
                _RefCustomer.DisplayMember = "FullName";
                _RefCustomer.ValueMember = "CustomerID";
            }
        }

        public IList<Domain.Views.qryAccountCodes> ListRefBranchAcc
        {
            set
            {
                _ListRefBranchAcc = value;
                DataGridViewComboBoxColumn _RefBranch = (DataGridViewComboBoxColumn)dgv_Entry.Columns["entry_BranchCode"];
                _RefBranch.DataSource = value;
                _RefBranch.DisplayMember = "DeptCode";
                _RefBranch.ValueMember = "DeptAcc";
            }
        }

        public IList<Domain.Models.RefCMDMAdvancesType> ListRefAdvances
        {
            set
            {
                DataGridViewComboBoxColumn _RefAdvances = (DataGridViewComboBoxColumn)dgv_Header.Columns["hdr_Advances"];
                _RefAdvances.DataSource = value;
                _RefAdvances.DisplayMember = "AdvancesType";
                _RefAdvances.ValueMember = "AdvancesType";
            }
        }

        public IList<Domain.Models.RefCMDMSettlement> ListRefSettlement
        {
            set
            {
                DataGridViewComboBoxColumn _RefSettlement = (DataGridViewComboBoxColumn)dgv_Header.Columns["hdr_Settlement"];
                _RefSettlement.DataSource = value;
                _RefSettlement.DisplayMember = "SettlementOption";
                _RefSettlement.ValueMember = "SettlementOption";
            }
        }

        public IList<Domain.Views.qryMatch> ListRefMatch
        {
            set { _ListRefMatch = value; }
        }

        public IList<Domain.Models.TblChartOfAccounts> ListRefCOA
        {
            set
            {
                DataGridViewComboBoxColumn _RefAccCode = (DataGridViewComboBoxColumn)dgv_Entry.Columns["entry_AccCode"];
                _RefAccCode.DataSource = value;
                _RefAccCode.DisplayMember = "AccountCode";
                _RefAccCode.ValueMember = "AccountCode";

                DataGridViewComboBoxColumn _RefAccDesc = (DataGridViewComboBoxColumn)dgv_Entry.Columns["entry_AccDesc"];
                _RefAccDesc.DataSource = value;
                _RefAccDesc.DisplayMember = "AccountDesc";
                _RefAccDesc.ValueMember = "AccountCode";
            }
        }

        public IList<Domain.LookUps.qryUploadCMDM> ListHeader
        {
            get { return _ListHeader; }

            set
            {
                _ListHeader = value;
                _DtHeader = new DataTable();
                _DtHeader = _Utility.ToDataTable<Domain.LookUps.qryUploadCMDM>(_ListHeader);
                _Utility.InvokeDgv(dgv_Header, _DtHeader);
                _CMDMType = _DtHeader.AsEnumerable().Select(a => a["CMDMType"].ToString()).FirstOrDefault();

                DataGridViewComboBoxColumn _ReferenceNo = (DataGridViewComboBoxColumn)dgv_Entry.Columns["entry_ReferenceNo"];
                _ReferenceNo.DataSource = _DtHeader;
                _ReferenceNo.DisplayMember = "ReferenceNo";
                _ReferenceNo.ValueMember = "ReferenceNo";

                switch (dgv_Header.InvokeRequired)
                {
                    case true: 
                        dgv_Header.Invoke(new Action(() => dgv_Header.Columns["hdr_Match"].Visible = value.Select(a => a.CMDMType).Distinct().FirstOrDefault().ToString().ToUpper() == "DM" ? false : true)); 
                        dgv_Header.Invoke(new Action(() => dgv_Header.Columns["hdr_HF"].Visible = value.Select(a => a.CMDMType).Distinct().FirstOrDefault().ToString().ToUpper() == "CM" ? false : true)); 
                        break;

                    case false: 
                        dgv_Header.Columns["hdr_Match"].Visible = value.Select(a => a.CMDMType).Distinct().FirstOrDefault().ToString().ToUpper() == "DM" ? false : true; 
                        dgv_Header.Columns["hdr_HF"].Visible = value.Select(a => a.CMDMType).Distinct().FirstOrDefault().ToString().ToUpper() == "CM" ? false : true; 
                        break;
                }
            }
        }

        public IList<Domain.LookUps.qryUploadCMDMEntry> ListEntry
        {
            set
            {
                _ListEntry = value;
                _DtEntry = new DataTable();
                _DtEntry = _Utility.ToDataTable<Domain.LookUps.qryUploadCMDMEntry>(_ListEntry);
                _Utility.InvokeDgv(dgv_Entry, _DtEntry);
            }
        }

        public DataTable DtHeader
        {
            get { return _DtHeader; }

            set { _DtHeader = value; }
        }

        public DataTable DtEntry
        {
            get { return _DtEntry; }

            set { _DtEntry = value; }
        }

        #endregion

        #region Methods

        private void frmCMDMUpload_Load(object sender, EventArgs e)
        {
            this.btn_UploadOptOpenFile_Click(null, null);
        }

        private void frmCMDMUpload_FormClosed(object sender, FormClosedEventArgs e)
        {
            _pnlCMDM.EnableButtons("UPLOAD");
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            if (this.CanCloseForm())
            {
                this.Close();
            }
        }

        private void btn_UploadOptOpenFile_Click(object sender, EventArgs e)
        {
            if (this.CanUpload())
            {
                this.Upload();
            }
        }

        private void btn_UploadOptSave_Click(object sender, EventArgs e)
        {
            if (this.CanSave())
            {
                this.Save();
            }
        }

        private void btn_UploadOptRefresh_Click(object sender, EventArgs e)
        {
            this.RefreshReference();
        }

        private void txt_Box_KeyPressNumber(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, (TextBox)sender);
        }

        private void dgv_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            _Utility.AddIndexOnDgv(sender, e);
        }

        private void dgv_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            this.ComputeDataGridView((DataGridView)sender);
        }

        private void dgv_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.ComputeDataGridView((DataGridView)sender);
        }

        private void dgv_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            switch (((DataGridView)sender).Columns[e.ColumnIndex].Name)
            {
                //case "hdr_TrxDate":
                //case "hdr_ReferenceNo":
                //case "hdr_EmpName":
                //case "hdr_Remarks":
                //case "hdr_Advances":
                //case "hdr_Settlement":
                //case "hdr_Match":
                //case "hdr_Amount":
                //case "hdr_HF":
                //case "entry_ReferenceNo":
                //case "entry_AccCode":
                //case "entry_AccDesc":
                //case "entry_Debit":
                //case "entry_Credit": ((DataGridView)sender).BeginEdit(true); break;

                case "hdr_CMDMNo":
                case "hdr_Type":
                case "hdr_EmpCode":
                case "hdr_Branch":
                case "entry_CMDMNo": SendKeys.Send("{TAB}");
                    break;
            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            switch (((DataGridView)sender).Tag.ToString().ToUpper())
            {
                case "HEADER": _Utility.CheckItemOnDgv(ref dgv_Header, e);
                    _Utility.CheckDgvIfSelectedAll(dgv_Header, "hdr_Selection", "HeaderSelectAll");
                    break;

                case "ENTRY": _Utility.CheckItemOnDgv(ref dgv_Entry, e);
                    _Utility.CheckDgvIfSelectedAll(dgv_Entry, "entry_Selection", "EntrySelectAll");
                    break;
            }
        }

        private void dgv_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is ComboBox)
            {
                ComboBox _cmb = (ComboBox)e.Control;

                if (_cmb != null)
                {
                    //_cmb.ItemHeight = 17;
                    _cmb.DropDownHeight = 150;
                    //_cmb.MaxDropDownItems = 10;
                    //_cmb.FlatStyle = FlatStyle.Flat;
                    _cmb.DropDownStyle = ComboBoxStyle.DropDown;
                    _cmb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    _cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
            else if (e.Control is TextBox)
            {
                switch (((DataGridView)sender).CurrentCell.OwningColumn.Name.ToString())
                {
                    case "hdr_Amount":
                    case "hdr_HF":
                    case "entry_Debit":
                    case "entry_Credit": ((TextBox)e.Control).KeyPress += txt_Box_KeyPressNumber; break;

                    default: ((TextBox)e.Control).KeyPress -= txt_Box_KeyPressNumber; break;
                }
            }
        }

        private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //this.ValidateCellValue(dgv_Header.Rows[e.RowIndex], dgv_Header.CurrentCell.OwningColumn.Name);
        }

        private void dgv_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
            this.ValidateCellValue(((DataGridView)sender).Rows[e.RowIndex], ((DataGridView)sender).CurrentCell.OwningColumn.Name);
        }

        private void dgv_Header_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgv_Header.Rows[e.RowIndex].IsNewRow == false && dgv_Header.Columns[e.ColumnIndex].Name == "hdr_ReferenceNo")
            {
                _OldReference = "";
                _OldReference = dgv_Header[e.ColumnIndex, e.RowIndex].Value.ToString();
            }
        }

        private void dgv_Header_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            switch (dgv_Header.CurrentCell.OwningColumn.Name)
            {
                case "hdr_TrxDate": _MsgBox.NotifyInterface("CMDM | INVALID", "Invalid date.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK); break;
            }
        }
         
        private void UploadMenuStrip_Opening(object sender, CancelEventArgs e)
        {
            switch (UploadMenuStrip.SourceControl.Name)
            {
                case "dgv_Header":

                    if (_Utility.CountSelectedOnDgv(ref dgv_Header) <= 0)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        switch (_Task.ToUpper())
                        {
                            case "UPLOAD": Context_AddRow.Visible = _Utility.CountSelectedOnDgv(ref dgv_Header) == 1 ? true : false;
                                Context_DeleteRow.Visible = true;
                                Context_ViewCMDM.Visible = false;
                                break;

                            case "SAVE": Context_AddRow.Visible = false;
                                Context_DeleteRow.Visible = false;
                                Context_ViewCMDM.Visible = true;
                                break;
                        }
                    }

                    break;

                case "dgv_Entry":

                    if (_Utility.CountSelectedOnDgv(ref dgv_Entry) <= 0)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        switch (_Task.ToUpper())
                        {
                            case "UPLOAD": Context_AddRow.Visible = _Utility.CountSelectedOnDgv(ref dgv_Entry) == 1 ? true : false;
                                Context_DeleteRow.Visible = true;
                                Context_ViewCMDM.Visible = false;
                                break;

                            case "SAVE": Context_AddRow.Visible = false;
                                Context_DeleteRow.Visible = false;
                                Context_ViewCMDM.Visible = false;
                                break;
                        }
                    }

                    break;
            }
        }

        private void Context_AddRow_Click(object sender, EventArgs e)
        {
            switch (UploadMenuStrip.SourceControl.Name)
            {
                case "dgv_Header":
                    _Utility.AddNewRowOnDgv(ref dgv_Header, DtHeader);
                    this.dgv_CellContentClick(dgv_Header, new DataGridViewCellEventArgs(dgv_Header.Columns["hdr_Selection"].Index, dgv_Header.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["hdr_Selection"].Value) == true).Select(a => a.Index).FirstOrDefault()));
                    break;

                case "dgv_Entry": _Utility.AddNewRowOnDgv(ref dgv_Entry, DtEntry);
                    this.dgv_CellContentClick(dgv_Entry, new DataGridViewCellEventArgs(dgv_Entry.Columns["entry_Selection"].Index, dgv_Entry.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["entry_Selection"].Value) == true).Select(a => a.Index).FirstOrDefault()));
                    break;
            }
        }

        private void Context_DeleteRow_Click(object sender, EventArgs e)
        {
            switch (UploadMenuStrip.SourceControl.Name)
            {
                case "dgv_Header":

                    foreach (String _ref in dgv_Header.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["hdr_Selection"].Value) == true).Select(a => a.Cells["hdr_ReferenceNo"].Value.ToString()))
                    {
                        foreach (DataGridViewRow _entry in dgv_Entry.Rows.Cast<DataGridViewRow>().Where(b => b.IsNewRow == false && b.Cells["entry_ReferenceNo"].Value.ToString() == _ref))
                        {
                            _entry.Cells["entry_Selection"].Value = true;
                        }
                    }
                    
                    _Utility.RemoveSelectedInDgv(ref dgv_Header);
                    _Utility.RemoveSelectedInDgv(ref dgv_Entry);
                    break;

                case "dgv_Entry": _Utility.RemoveSelectedInDgv(ref dgv_Entry); break;
            }
        }

        private void Context_ViewCMDM_Click(object sender, EventArgs e)
        {
            if (this.CanViewCMDM())
            {
                _pnlCMDM.LoadCMDM(dgv_Header.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["hdr_Selection"].Value) == true).Select(a => a.Cells["hdr_CMDMNo"].Value.ToString()).FirstOrDefault());
            }
        }

        private void CMDMUploadTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == Tab_Header)
            {
                cmb_UploadSearchFilter.DataSource = dgv_Header.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText)).Select(a => new { Display = a.HeaderText, Value = a.Name }).ToList();
                cmb_UploadSearchFilter.DisplayMember = "Display";
                cmb_UploadSearchFilter.ValueMember = "Value";
                cmb_UploadSearchFilter.SelectedIndex = -1;
                txt_UploadSearchFilter.Text = "";
            }
            else if (e.TabPage == Tab_Entry)
            {
                cmb_UploadSearchFilter.DataSource = dgv_Entry.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText)).Select(a => new { Display = a.HeaderText, Value = a.Name }).ToList();
                cmb_UploadSearchFilter.DisplayMember = "Display";
                cmb_UploadSearchFilter.ValueMember = "Value";
                cmb_UploadSearchFilter.SelectedIndex = -1;
                txt_UploadSearchFilter.Text = "";

                DataGridViewComboBoxColumn _ReferenceNo = (DataGridViewComboBoxColumn)dgv_Entry.Columns["entry_ReferenceNo"];
                _ReferenceNo.DataSource = _DtHeader;
                _ReferenceNo.DisplayMember = "ReferenceNo";
                _ReferenceNo.ValueMember = "ReferenceNo";
            }
        }

        #endregion

        #region BackgroundWorker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "REFERENCE": _presenter.LoadReferences(); break;

                case "UPLOAD": _presenter.UploadExcel(); break;

                case "SAVE": _presenter.SaveUpload(); break;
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
                    case "REFERENCE":
                        this.CMDMUploadTabControl_Selecting(CMDMUploadTabControl, new TabControlCancelEventArgs(CMDMUploadTabControl.SelectedTab, CMDMUploadTabControl.SelectedIndex, false, TabControlAction.Selecting));
                        _Loading.LoadingUpdate(100, "Loading References 100 %");
                        break;

                    case "UPLOAD": _uploadXLS = true;
                        dgv_Header.ReadOnly = false;
                        dgv_Header.AllowUserToAddRows = true;

                        dgv_Entry.ReadOnly = false;
                        dgv_Entry.AllowUserToAddRows = true;

                        btn_UploadOptSave.Enabled = true;
                        break;

                    case "SAVE": _uploadXLS = false;
                        dgv_Header.ReadOnly = true;
                        dgv_Header.AllowUserToAddRows = false;

                        dgv_Entry.ReadOnly = true;
                        dgv_Entry.AllowUserToAddRows = false;

                        btn_UploadOptSave.Enabled = false;
                        break;
                }
            }
        }

        #endregion

        private void txt_UploadSearchFilter_KeyDown(object sender, KeyEventArgs e)
        {
            switch (CMDMUploadTabControl.SelectedTab.Name)
            {
                case "Tab_Header":

                    if (dgv_Header.DataSource != null && e.KeyCode.Equals(Keys.Enter) && cmb_UploadSearchFilter.SelectedItem != null)
                    {
                        //_Utility.FilterDataGridView(dgv_Header, txt_UploadSearchFilter.Text, cmb_UploadSearchFilter.SelectedValue.ToString());
                        this.FilterGrid(dgv_Header, txt_UploadSearchFilter.Text, cmb_UploadSearchFilter.SelectedValue.ToString());
                    }

                    break;

                case "Tab_Entry":

                    if (dgv_Entry.DataSource != null && e.KeyCode.Equals(Keys.Enter) && cmb_UploadSearchFilter.SelectedItem != null)
                    {
                        //_Utility.FilterDataGridView(dgv_Entry, txt_UploadSearchFilter.Text, cmb_UploadSearchFilter.SelectedValue.ToString());
                        this.FilterGrid(dgv_Entry, txt_UploadSearchFilter.Text, cmb_UploadSearchFilter.SelectedValue.ToString());
                    }

                    break;
            }


        }

        private void txt_UploadSearchFilter_ButtonClick(object sender, EventArgs e)
        {
            this.txt_UploadSearchFilter_KeyDown(sender, new KeyEventArgs(Keys.Enter));
        }

        private void FilterGrid(DataGridView dgv, String FilterBy, String ColumnToFilter)
        {
            _cm = (CurrencyManager)BindingContext[dgv.DataSource];
            _cm.SuspendBinding();

            foreach (DataGridViewRow _row in dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false))
            {
                if (String.IsNullOrWhiteSpace(FilterBy))
                {
                    _row.Visible = true;
                }
                else
                {
                    if (_row.Cells[ColumnToFilter].Value.ToString() == FilterBy)
                    {
                        _row.Visible = true;
                    }
                    else
                    {
                        _row.Visible = false;
                    }
                }
            }

            _cm.ResumeBinding();
        }

    }
}
