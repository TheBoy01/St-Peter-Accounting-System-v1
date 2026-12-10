using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Utilities;
using SPASv1.Domain.Models;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.LookUps;

namespace SPASv1.Forms.AR
{
    public partial class frmSetEntry : Form, IfrmSetEntry
    {
        #region Variables

        private frmLoading _Loading;
        private frmLookUp _frmLookUp;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmDeleteBox _ConfirmDialog = new frmDeleteBox();
        private frmSetEntryPresenter _frmSetEntryPresenter;
        private Utility _utility;
        private String _Task;
        private int _LoadingValue;
        private bool _isSuccess;
        private IList<TblChartOfAccounts> _ListRefCOA;
        private IList<Domain.LookUps.qryDefaultEntry> _ListqryDefaultEntry;
        private Domain.Models.TblDefaultEntry _DebitEntry;
        private TblDefaultEntry _CreditEntry;
        private TblDefaultEntry _HFEntry;
        private string _SelectedEntryCode;
        private bool _hasHF;

        #endregion

        public frmSetEntry()
        {
            InitializeComponent();
            _utility = new Utility();
            _frmSetEntryPresenter = new frmSetEntryPresenter(this);

            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            this.DefaultDisplay();
            this.RefreshReference();
        }

        #region Interface

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("ENTRY", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("ENTRY | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                }
            }

            _isSuccess = e.Success;
        }

        public IList<Domain.Models.RefCMDMType> ListRefCMDMType
        {
            set { _utility.InvokeComboBox(cmb_CMDMType, "CMDMType", "CMDMTypeID", _utility.ToDataTable<RefCMDMType>(value)); }
        }

        public IList<Domain.Models.TblChartOfAccounts> ListRefCOA
        {
            set
            {
                _ListRefCOA = value;
                _utility.InvokeComboBox(cmb_Debit, "AccountDesc", "AccountCode", _utility.ToDataTable<TblChartOfAccounts>(_ListRefCOA));
                _utility.InvokeComboBox(cmb_Credit, "AccountDesc", "AccountCode", _utility.ToDataTable<TblChartOfAccounts>(_ListRefCOA));
            }
        }

        public IList<Domain.LookUps.qryDefaultEntry> ListqryDefaultEntry
        {
            set { _ListqryDefaultEntry = value; }
        }

        public Domain.Models.TblDefaultEntry DebitEntry
        {
            get { return _DebitEntry; }
            set { _DebitEntry = value; }
        }

        public TblDefaultEntry CreditEntry
        {
            get { return _CreditEntry; }
            set { _CreditEntry = value; }
        }

        public TblDefaultEntry HFEntry
        {
            get { return _HFEntry; }
            set { _HFEntry = value; }
        }

        public string SelectedEntryCode
        {
            get { return _SelectedEntryCode; }
            set { _SelectedEntryCode = value; }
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

        public bool hasHF
        {
            get { return _hasHF; }
            set { _hasHF = value; }
        }

        #endregion

        #region Function

        private void RefreshReference()
        {
            _Task = "REFERENCE";
            this.UseBackgroundWorker();
        }

        private void DefaultDisplay()
        {
            _Task = String.Empty;
            _utility.Clear(pnl_Input);
            _utility.EnableControl(false, new List<Control>() { pnl_Input });

            this.RemoveHF();
            this.EnableButtons();
        }

        private void LoadDefaultEntry(String DefaultCode)
        {
            _Task = "LOAD";
            _SelectedEntryCode = DefaultCode;
            this.UseBackgroundWorker();
        }

        private void NewDefaultEntry()
        {
            _Task = "NEW";
            _utility.Clear(pnl_Input);
            _utility.EnableControl(true, new List<Control> { pnl_Input });
            this.RemoveHF();
            this.EnableButtons();
        }

        private void EditDefaultEntry()
        {
            _Task = "EDIT";
            _utility.EnableControl(true, new List<Control> { pnl_Input });
            this.EnableButtons();
        }

        private void DeleteDefaultEntry()
        {
            _Task = "DELETE";
            this.UseBackgroundWorker();
        }

        private void SaveDefaultEntry()
        {
            _DebitEntry = new TblDefaultEntry()
            {
                DfltCode = txt_EntryCode.Text,
                CMDMType = cmb_CMDMType.SelectedValue.ToString(),
                DfltDesc = txt_EntryDesc.Text,
                DCMarker = "D",
                AccCode = txt_DebitCode.Text,
                AccDesc = cmb_Debit.Text,
                AuditUser = GlobalVar.TblUser.EmpCode,
                AuditDate = DateTime.Now,
                EditUser = GlobalVar.TblUser.EmpCode,
                EditDate = DateTime.Now
            };

            _CreditEntry = new TblDefaultEntry()
            {
                DfltCode = txt_EntryCode.Text,
                CMDMType = cmb_CMDMType.SelectedValue.ToString(),
                DfltDesc = txt_EntryDesc.Text,
                DCMarker = "C",
                AccCode = txt_CreditCode.Text,
                AccDesc = cmb_Credit.Text,
                AuditUser = GlobalVar.TblUser.EmpCode,
                AuditDate = DateTime.Now,
                EditUser = GlobalVar.TblUser.EmpCode,
                EditDate = DateTime.Now
            };

            if (_hasHF)
            {
                _HFEntry = new TblDefaultEntry()
                {
                    DfltCode = txt_EntryCode.Text,
                    CMDMType = cmb_CMDMType.SelectedValue.ToString(),
                    DfltDesc = txt_EntryDesc.Text,
                    DCMarker = "HF",
                    AccCode = txt_HandlingFeeCode.Text,
                    AccDesc = txt_HandlingFee.Text,
                    AuditUser = GlobalVar.TblUser.EmpCode,
                    AuditDate = DateTime.Now,
                    EditUser = GlobalVar.TblUser.EmpCode,
                    EditDate = DateTime.Now
                };
            }
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void AddHF()
        {
            _hasHF = true;
            this.Size = new Size(388, 409);
            pnl_Body.Size = new Size(384, 405);

            _utility.ControlVisibility(true, new List<Control>() { lbl_HandlingFee, txt_HandlingFee, lbl_HandlingFeeCode, txt_HandlingFeeCode });
            txt_HandlingFee.Text = _ListRefCOA.Where(a => a.AccountDesc == "Handling Fees").Select(a => a.AccountDesc).FirstOrDefault();
            txt_HandlingFeeCode.Text = _ListRefCOA.Where(a => a.AccountDesc == "Handling Fees").Select(a => a.AccountCode).FirstOrDefault();

            btn_AddHF.Text = "Remove Handling Fee";
            btn_AddHF.Location = new Point(9, 272);
        }

        private void RemoveHF()
        {
            _hasHF = false;
            this.Size = new Size(388, 357);
            pnl_Body.Size = new Size(384, 353);

            _utility.ControlVisibility(false, new List<Control>() { lbl_HandlingFee, txt_HandlingFee, lbl_HandlingFeeCode, txt_HandlingFeeCode });
            txt_HandlingFee.Text = String.Empty;
            txt_HandlingFeeCode.Text = String.Empty;

            btn_AddHF.Text = "Add Handling Fee";
            btn_AddHF.Location = new Point(9, 218);
        }

        private void EnableButtons()
        {
            btn_Search.Enabled = true;

            switch (_Task.ToUpper())
            {
                case "LOAD":
                    btn_New.Enabled = true;
                    btn_Edit.Enabled = true;
                    btn_Delete.Enabled = true;
                    btn_Save.Enabled = false;
                    break;
                    
                case "NEW":
                    btn_New.Enabled = false;
                    btn_Edit.Enabled = false;
                    btn_Delete.Enabled = false;
                    btn_Save.Enabled = true;
                    break;

                case "EDIT":
                    btn_New.Enabled = true;
                    btn_Edit.Enabled = false;
                    btn_Delete.Enabled = false;
                    btn_Save.Enabled = true;
                    break;

                default:
                    btn_New.Enabled = true;
                    btn_Edit.Enabled = false;
                    btn_Delete.Enabled = false;
                    btn_Save.Enabled = false;
                    break;
            }
        }

        #endregion

        #region Rules

        private Boolean CanLoad()
        {
            switch (_Task.ToUpper())
            {
                case "NEW":

                    if (_MsgBox.NotifyInterface("ENTRY | NEW", "You are currently creating new default entries.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                    {
                        return false;
                    }

                    break;

                case "EDIT":

                    if (_MsgBox.NotifyInterface("ENTRY | EDIT", "You are currently editing " + txt_EntryCode.Text + "\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                    {
                        return false;
                    }

                    break;
            }

            return true;
        }

        private Boolean CanCreate()
        {
            if (_Task.ToUpper() == "EDIT")
            {
                if (_MsgBox.NotifyInterface("ENTRY | EDIT", "You are currently editing " + txt_EntryCode.Text + "\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanEdit()
        {
            if (_Task.ToUpper() != "LOAD")
            {
                return false;
            }

            return true;
        }

        private Boolean CanDelete()
        {
            if (!String.IsNullOrWhiteSpace(txt_EntryCode.Text))
            {
                if (_ConfirmDialog.ShowConfirmDialog(ref _SelectedEntryCode, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
                {
                    return true;
                }
            }

            return false;
        }

        private Boolean CanSave()
        {
            if (cmb_CMDMType.SelectedItem == null)
            {
                _MsgBox.NotifyInterface("ENTRY | ERROR", "Please select CMDM Type.\nInvalid Action.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (String.IsNullOrWhiteSpace(txt_EntryDesc.Text))
            {
                _MsgBox.NotifyInterface("ENTRY | ERROR", "Please input description.\nInvalid Action.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            
            if (_DebitEntry == null)
            {
                _MsgBox.NotifyInterface("ENTRY | ERROR", "Missing Debit entry.\nInvalid Action.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_CreditEntry == null)
            {
                _MsgBox.NotifyInterface("ENTRY | ERROR", "Missing Credit entry.\nInvalid Action.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_hasHF == true && _HFEntry == null)
            {
                _MsgBox.NotifyInterface("ENTRY | ERROR", "Missing Handling fee.\nInvalid Action.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_MsgBox.NotifyInterface("ENTRY | SAVE", "Default entry will be saved.\nDo you want to continue ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        #endregion

        #region Backgroundworker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "REFERENCE": _frmSetEntryPresenter.LoadReferences(); break;

                case "LOAD": _frmSetEntryPresenter.LoadSelectedEntry(); break;

                case "NEW": _frmSetEntryPresenter.NewDefaultEntry(); break;

                case "EDIT": _frmSetEntryPresenter.UpdateDefaultEntry(); break;

                case "DELETE": _frmSetEntryPresenter.DeleteDefaultEntry(); break;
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
                        cmb_Debit.AutoCompleteSource = AutoCompleteSource.ListItems;
                        cmb_Credit.AutoCompleteSource = AutoCompleteSource.ListItems;
                        cmb_Debit.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cmb_Credit.AutoCompleteMode = AutoCompleteMode.Suggest;
                        break;

                    case "LOAD":
                        txt_EntryCode.Text = _DebitEntry.DfltCode;
                        cmb_CMDMType.SelectedValue = _DebitEntry.CMDMType;
                        txt_EntryDesc.Text = _DebitEntry.DfltDesc;
                        cmb_Debit.SelectedValue = _DebitEntry.AccCode;
                        cmb_Credit.SelectedValue = _CreditEntry.AccCode;

                        if (_hasHF)
                        {
                            this.AddHF();
                            txt_HandlingFee.Text = _HFEntry.AccDesc;
                            txt_HandlingFeeCode.Text = _HFEntry.AccCode;
                        }
                        else
                        {
                            this.RemoveHF();
                        }

                        _utility.EnableControl(false, new List<Control>() { pnl_Input });
                        this.EnableButtons();
                        break;

                    case "NEW": 
                    case "EDIT": this.LoadDefaultEntry(_SelectedEntryCode); break;

                    case "DELETE": this.DefaultDisplay(); break;
                }
            }
        }

        #endregion

        #region Events & Methods

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmb_Debit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(cmb_Debit.Text))
            {
                txt_DebitCode.Text = String.Empty;
            }
            else
            {
                txt_DebitCode.Text = cmb_Debit.SelectedValue.ToString();
            }
        }

        private void cmb_Credit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(cmb_Credit.Text))
            {
                txt_CreditCode.Text = String.Empty;
            }
            else
            {
                txt_CreditCode.Text = cmb_Credit.SelectedValue.ToString();
            }
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            _frmSetEntryPresenter.LookUpDefaultEntry();
            _frmLookUp = new frmLookUp(_utility.ToDataTable<qryDefaultEntry>(_ListqryDefaultEntry), "", "Entry Look Up"); //, new string[,] { { "CMDMNo", String.Empty } }, new int[] { }
            _frmLookUp.ShowDialog();

            if (_frmLookUp.getSelectedRow() != null)
            {
                if (this.CanLoad())
                {
                    this.LoadDefaultEntry(_frmLookUp.getSelectedRow().Cells["DfltCode"].Value.ToString());
                }
            }
        }

        private void btn_New_Click(object sender, EventArgs e)
        {
            if (this.CanCreate())
            {
                this.NewDefaultEntry();
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (this.CanEdit())
            {
                this.EditDefaultEntry();
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (this.CanDelete())
            {
                this.DeleteDefaultEntry();
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            this.SaveDefaultEntry();

            if (this.CanSave())
            {
                this.UseBackgroundWorker();
            }
        }

        private void btn_AddHF_Click(object sender, EventArgs e)
        {
            switch (_hasHF)
            {
                case true: this.RemoveHF(); break;

                case false: this.AddHF(); break;
            }
        }

        #endregion

    }
}
