using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Utilities;
using SPASv1.Presentation.Presenters;
using SPASv1.Presentation.Interfaces;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using SPASv1.Domain.Models;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmPopPrepayment : Form, IfrmPopPrepayment
    {
        private Utility _utility;
        private InvoicePresenter _presenter;
        private List<TblChartOfAccountsDepartment> _qryDepartmentCOALookUpList;
        private List<qryCOALookUp> _qryCOALookUpList;
        private TblPrepaymentExpense _TblPrepaymentExpense;

        private bool _success;
        private bool _isSuccess;
        private string _APVNo;

        private frmMessageBox _MsgBox = new frmMessageBox();

        public frmPopPrepayment(string APVNo)
        {
            InitializeComponent();
            _utility = new Utility();
            _presenter = new InvoicePresenter(this);
            _APVNo = APVNo;
            if (!string.IsNullOrEmpty(_APVNo))
            {
                _presenter.GetSelectedAccount();
            }
        }

        private void frmPopPrepayment_Load(object sender, EventArgs e)
        {
            _utility = new Utility();
            _presenter = new InvoicePresenter(this);
            _presenter.LoadPrepaymentReferences();

            if (_TblPrepaymentExpense != null && !string.IsNullOrEmpty(_APVNo))
            {
                int BranchRow = PopPrep_dgvBranchDetails.Rows.Cast<DataGridViewRow>()
                          .Where(c => c.Cells[1].Value.Equals(_TblPrepaymentExpense.BranchAcctCode)).Select(a => a.Index).FirstOrDefault();
                int AcctRow = PopPrep_dgvAccountDetails.Rows.Cast<DataGridViewRow>()
                              .Where(c => c.Cells[1].Value.Equals(_TblPrepaymentExpense.ExpenseAcctCode)).Select(a => a.Index).FirstOrDefault();

                DataGridViewRow rw1 = (DataGridViewRow)PopPrep_dgvBranchDetails.Rows[BranchRow];
                rw1.Cells[0].Value = true;
                DataGridViewRow rw2 = (DataGridViewRow)PopPrep_dgvAccountDetails.Rows[AcctRow];
                rw2.Cells[0].Value = true;
            }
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

        public IList<TblChartOfAccountsDepartment> qryDepartmentCOALookUpList
        {
            get
            {
                return _qryDepartmentCOALookUpList.ToList();
            }
            set
            {
                _qryDepartmentCOALookUpList = value.ToList();
                PopPrep_dgvBranchDetails.DataSource = _utility.ToDataTable<TblChartOfAccountsDepartment>(_qryDepartmentCOALookUpList.OrderBy(a => a.DeptDesc).ToList());
            }
        }

        public IList<qryCOALookUp> qryCOALookUpList
        {
            get
            {
                return _qryCOALookUpList.ToList();
            }
            set
            {
                _qryCOALookUpList = value.ToList();
                PopPrep_dgvAccountDetails.DataSource = _utility.ToDataTable<qryCOALookUp>(_qryCOALookUpList.OrderBy(a => a.AccountDesc).ToList());
            }
        }

        private void PopPrep_dgvBranchDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            hide = new int[] 
                            {
                              0,1,2,4,5,6,7,8,9,10,11
                            };
            _utility.FormatDataGridView(ref PopPrep_dgvBranchDetails, true, true, true, hide);
        }

        private void PopPrep_dgvAccountDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            hide = new int[] 
                            {
                              0,2,3,4,5,6
                            };
            _utility.FormatDataGridView(ref PopPrep_dgvAccountDetails, true, true, true, hide);
        }

        private void PopPrep_dgvBranchDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _utility.CheckItemOnDgv(ref PopPrep_dgvBranchDetails, e);
            if (e.ColumnIndex == PopPrep_dgvBranchDetails.Columns[0].Index)
            {
                int SelectedRow = PopPrep_dgvBranchDetails.Rows.Cast<DataGridViewRow>()
                               .Where(c => Convert.ToBoolean(c.Cells[0].Value).Equals(true)).ToList().Count;
                if (SelectedRow > 1)
                {
                    _utility.UnCheckItemOnDgv(ref PopPrep_dgvBranchDetails, e);
                    _MsgBox.NotifyInterface("Failed to select", "Unable to select more than 1 Branch.",
                       frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                }
            }
        }

        private void PopPrep_dgvAccountDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _utility.CheckItemOnDgv(ref PopPrep_dgvAccountDetails, e);
            if (e.ColumnIndex == PopPrep_dgvAccountDetails.Columns[0].Index)
            {
                int SelectedRow = PopPrep_dgvAccountDetails.Rows.Cast<DataGridViewRow>()
                               .Where(c => Convert.ToBoolean(c.Cells[0].Value).Equals(true)).ToList().Count;
                if (SelectedRow > 1)
                {
                    _utility.UnCheckItemOnDgv(ref PopPrep_dgvAccountDetails, e);
                    _MsgBox.NotifyInterface("Failed to select", "Unable to select more than 1 Account.",
                       frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                }
            }
        }

        private void PopPrep_txtBranch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter) || e.KeyCode.Equals(Keys.F2))
            {
                _utility.DynamicFilterDgv(PopPrep_dgvBranchDetails, PopPrep_txtBranch.Text);
            }
        }

        private void PopPrep_txtAccount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter) || e.KeyCode.Equals(Keys.F2))
            {
                _utility.DynamicFilterDgv(PopPrep_dgvAccountDetails, PopPrep_txtAccount.Text);
            }
        }

        private void PopPrep_btn_Ok_Click(object sender, EventArgs e)
        {
            if (_utility.DgvHasChecked(PopPrep_dgvBranchDetails) && _utility.DgvHasChecked(PopPrep_dgvAccountDetails))
            {
                this.DialogResult = DialogResult.OK;
            }
        }

        private void PopPrep_btn_Cancel_Click(object sender, EventArgs e)
        {
            //PopPrep_dgvBranchDetails.Rows.Cast<DataGridViewRow>().Where(c => Convert.ToBoolean(c.Cells[0].Value)).Select(a => a.Cells[1].Value.ToString()).ToArray()
            this.DialogResult = DialogResult.Cancel;
        }

        public TblPrepaymentExpense GetSelectedAccounts
        {
            get
            {
                return new TblPrepaymentExpense 
                { 
                    APVNo = _APVNo, 
                    BranchAcctCode = PopPrep_dgvBranchDetails.Rows.Cast<DataGridViewRow>().Where(c => Convert.ToBoolean(c.Cells[0].Value)).Select(a => a.Cells[1].Value.ToString()).FirstOrDefault(),
                    ExpenseAcctCode = PopPrep_dgvAccountDetails.Rows.Cast<DataGridViewRow>().Where(c => Convert.ToBoolean(c.Cells[0].Value)).Select(a => a.Cells[1].Value.ToString()).FirstOrDefault(),
                    BranchAcctDesc = _qryDepartmentCOALookUpList.Where(a => a.AccountCode.Equals(PopPrep_dgvBranchDetails.Rows.Cast<DataGridViewRow>().Where(c => Convert.ToBoolean(c.Cells[0].Value)).Select(cell => cell.Cells[1].Value.ToString()).FirstOrDefault().ToString())).Select(a => a.DeptDesc).FirstOrDefault(),
                    ExpenseAcctDesc = _qryCOALookUpList.Where(a => a.AccountCode.Equals(PopPrep_dgvAccountDetails.Rows.Cast<DataGridViewRow>().Where(c => Convert.ToBoolean(c.Cells[0].Value)).Select(cell => cell.Cells[1].Value.ToString()).FirstOrDefault())).Select(a => a.AccountDesc).FirstOrDefault()
                };
                //return PopPrep_dgvBranchDetails.Rows.Cast<DataGridViewRow>().Where(c => Convert.ToBoolean(c.Cells[0].Value)).Select(a => a.Cells[1].Value.ToString()).ToList();
            }
        }

        //public List<string> GetSelectedAccount
        //{
        //    get
        //    {
        //        return PopPrep_dgvAccountDetails.Rows.Cast<DataGridViewRow>().Where(c => Convert.ToBoolean(c.Cells[0].Value)).Select(a => a.Cells[1].Value.ToString()).ToList();
        //    }
        //}

        public TblPrepaymentExpense TblPrepaymentExpense
        {
            get { return _TblPrepaymentExpense; }
            set { _TblPrepaymentExpense = value; }
        }

        public string SelectedAPVNo
        {
            get { return _APVNo; }
        }
    }
}
