using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Utilities;
using SPASv1.Forms.AR;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Views;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmISBranch : Form, IfrmISBranchView
    {
        private string _Task;
        private frmLoading _Loading;
        private bool _success;
        private bool _isSuccess;
        private bool _CanSelect; 

        Utility _Utility;
        frmISBranchPresenter _frmISBranchPresenter;

        private IList<qryISBranch> _qryISBranch_List;
        private IList<qryISBranch_Division> _qryISBranch_Division_List;
        private IList<qryISBranch_Territory> _qryISBranch_Territory_List;
        private int[] hide = new int[] { };

        private List<qryISBranch> _SelectedBranchList;

        private frmMessageBox _MsgBox = new frmMessageBox();

        public frmISBranch()
        {
            InitializeComponent();
        }

        private void frmISBranch_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _frmISBranchPresenter = new frmISBranchPresenter(this);
            LoadReferences();
            StartingState();
        }

        private void StartingState()
        {
            btnSearchBranch.Visible = false;
        }

        private void LoadReferences()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();
            if (!BGWorker.IsBusy)
            {
                _Task = "LOAD REFERENCES";
                BGWorker.RunWorkerAsync();
            }
        }

        private void cmbSearchBy_TextChanged(object sender, EventArgs e)
        {
            _Task = "BY " + cmbSearchBy.Text.ToUpper();
            btnSearchBranch.Visible = false;
            _Utility.Remove_SelecAllInDgv(ref dgvBranchList, "DgvChkBranch");
            _Utility.Remove_SelecAllInDgv(ref dgvDivTer, "DgvChkDivTer");
            dgvBranchList.DataSource = null;
            //dgvBranchList.Refresh();
            dgvDivTer.DataSource = null;
            dgvDivTer.Refresh(); 

            switch (cmbSearchBy.Text.ToUpper())
            {
                case "BRANCH":
                    List<qryISBranch_Branches> _qryISBranch_Branches_List = new List<qryISBranch_Branches>();
                    _qryISBranch_Branches_List.AddRange(_qryISBranch_List.Select(x => new qryISBranch_Branches() { BranchDesc = x.BranchDesc, BranchAcctCode= x.BranchCode }).OrderBy(a => a.BranchDesc).ToList());
                    
                    dgvBranchList.DataSource = _Utility.ToDataTable<qryISBranch_Branches>(_qryISBranch_Branches_List.ToList());
                     hide = new int[] 
                                    {
                                       1 
                                    };
                    _Utility.FormatDataGridView(ref dgvBranchList, true, true, true, hide);
                    _Utility.AddSelectAllToDgv(dgvBranchList, "DgvChkBranch");
                    break;

                case "DIVISION":
                    btnSearchBranch.Visible = true;
                    
                    dgvDivTer.DataSource = _Utility.ToDataTable<qryISBranch_Division>(_qryISBranch_Division_List.ToList());
                    
                    hide = new int[] 
                                    {
                                       1 
                                    };
                    _Utility.FormatDataGridView(ref dgvDivTer, true, true, true, hide);
                    _Utility.AddSelectAllToDgv(dgvDivTer, "DgvChkDivTer");
                    break;

                case "TERRITORY":
                    btnSearchBranch.Visible = true;
                    
                    dgvDivTer.DataSource = _Utility.ToDataTable<qryISBranch_Territory>(_qryISBranch_Territory_List.ToList());
                   
                    hide = new int[] 
                                    {
                                       1 
                                    };
                    _Utility.FormatDataGridView(ref dgvDivTer, true, true, true, hide);
                    _Utility.AddSelectAllToDgv(dgvDivTer, "DgvChkDivTer");
                    break;
            }
            
             
        }
                                                                    
        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "LOAD REFERENCES":

                    _frmISBranchPresenter.GetBranchesList();

                    break;
            }
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                default:

                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                    break;
            }
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "LOAD REFERENCES":

                    

                    break;
            }

            _Loading.LoadingUpdate(100, "Fetching Finish");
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



        public IList<qryISBranch> qryISBranch_List
        {
            set 
            {
                _qryISBranch_List = new List<qryISBranch>();
                _qryISBranch_List = value.ToList();
            }
        }

        private void dgvBranchList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref dgvBranchList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)dgvBranchList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("DgvChkBranch").ToUpper()).FirstOrDefault()).Checked =
               dgvBranchList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == dgvBranchList.RowCount;
        }

        private void dgvDivTer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref dgvDivTer, e);
            ((MaterialSkin.Controls.MaterialCheckBox)dgvDivTer.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("DgvChkDivTer").ToUpper()).FirstOrDefault()).Checked =
               dgvDivTer.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == dgvDivTer.RowCount;
        }

        private void dgvBranchList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            dgvBranchList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvBranchList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dgvBranchList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvDivTer_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            dgvDivTer.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvDivTer.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dgvDivTer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnSearchBranch_Click(object sender, EventArgs e)
        {
            dgvBranchList.DataSource = null;
            dgvBranchList.Refresh();
            List<qryISBranch_Branches> _qryISBranch_Branches_List = new List<qryISBranch_Branches>();
            var _SelectedList = dgvDivTer.Rows.OfType<DataGridViewRow>()
                                      .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                      .Select(r => r.Cells[2].Value.ToString())
                                      .ToList();

            switch (cmbSearchBy.Text.ToUpper())
            {
                case "DIVISION":
                    _qryISBranch_Branches_List.AddRange(_qryISBranch_List.Where(x => _SelectedList.Any(s => s == x.DivisionCode)).
                        Select(x => new qryISBranch_Branches() { BranchDesc = x.BranchDesc, BranchAcctCode = x.BranchCode }).OrderBy(a => a.BranchDesc).ToList());
                    break;

                case "TERRITORY":
                    _qryISBranch_Branches_List.AddRange(_qryISBranch_List.Where(x => _SelectedList.Any( s => s == x.TerritoryCode)).
                        Select(x => new qryISBranch_Branches() { BranchDesc = x.BranchDesc, BranchAcctCode = x.BranchCode }).OrderBy(a => a.BranchDesc).ToList());
                    break;
            }
            
           
            dgvBranchList.DataSource = _Utility.ToDataTable<qryISBranch_Branches>(_qryISBranch_Branches_List.ToList());
            hide = new int[] 
                                    {
                                       1 
                                    };
            _Utility.FormatDataGridView(ref dgvBranchList, true, true, true, hide);
            _Utility.AddSelectAllToDgv(dgvBranchList, "DgvChkBranch");
        }

        public IList<qryISBranch_Division> qryISBranch_Division_List
        {
            set 
            {
                _qryISBranch_Division_List = new List<qryISBranch_Division>();
                _qryISBranch_Division_List = value.ToList();
            }
        }

        public IList<qryISBranch_Territory> qryISBranch_Territory_List
        {
            set
            {
                _qryISBranch_Territory_List = new List<qryISBranch_Territory>();
                _qryISBranch_Territory_List = value.ToList();
            }
        }

        public List<qryISBranch> BranchCodeList
        {
            get
            {
                return _SelectedBranchList.ToList();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            _SelectedBranchList = new List<qryISBranch>();
            _SelectedBranchList = _qryISBranch_List.Where(x => dgvBranchList.Rows.OfType<DataGridViewRow>()
                                    .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                    .Select(r => r.Cells[2].Value.ToString())
                                    .ToList().Contains(x.BranchCode)).Select( a => new qryISBranch() { BranchAcctCode = a.BranchAcctCode, BranchDesc = a.BranchDesc,BranchCode = a.BranchCode, 
                                                                                                       DivisionDesc = a.DivisionDesc, DivisionAcctCode = a.DivisionAcctCode,DivisionCode = a.DivisionCode, 
                                                                                                       TerritoryDesc = a.TerritoryDesc,TerritoryCode = a.TerritoryCode,TerritoryAcctCode = a.TerritoryAcctCode}).ToList();
                //dgvBranchList.Rows.OfType<DataGridViewRow>()
                //                    .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                //                    .Select(r => r.Cells[2].Value.ToString())
                //                    .ToList();

            _frmISBranchPresenter.CanSelect();
            if (_CanSelect)
            {
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public bool CanSelect
        {
            get
            {
                return _CanSelect;
            }
            set
            {
                _CanSelect = value;
            }
        }

        public List<qryISBranch> SelectedBranchList
        {
            get { return _SelectedBranchList; }
        }
    }
}
