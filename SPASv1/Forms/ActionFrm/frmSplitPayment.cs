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
using SPASv1.Domain.Views;
using SPASv1.Presentation.Presenters;
using SPASv1.Presentation.Interfaces;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmSplitPayment : Form, ISplitPaymentView
    {
        private string _APVNo;

        Utility _Utility;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private IList<qrySplitPayment> _qrySplitPayment;
        SplitPaymentPresenter _SplitPaymentPresenter;
        private List<string> _BatchNoList;
        private frmLoading _Loading;
        private IList<qrySplitPayment> _qrySplitPayment_List;

        private int _LoadingValue;
        private string _Task;
        private bool _isSuccess;
        private bool _CanCreate;
        private decimal _APVAmount;
        private decimal _APVBalance;
        private string _BatchNo;

        public frmSplitPayment(string APVNo)
        {
            InitializeComponent();
            _APVNo = APVNo;
            CenterForm();
            SetMaximumSize();
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSplitPayment_Load(object sender, EventArgs e)
        {
            this.StartingState();
            if (!BGWorker.IsBusy)
            {
                _Task = "Load Reference";
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGWorker.RunWorkerAsync();
            }
        }

        public void StartingState()
        {
            SP_dgvPaymentlist.ReadOnly = false;
            _Utility = new Utility();
            _SplitPaymentPresenter = new SplitPaymentPresenter(this);
        }


        private void SetMaximumSize()
        {
            System.Drawing.Rectangle workingRectangle = Screen.GetWorkingArea(this);//Screen.PrimaryScreen.WorkingArea;

            int ScreenWidth = workingRectangle.Width;
            int ScreenHeight = workingRectangle.Height;

            //this.Size = new Size(ScreenWidth - (ScreenWidth / 3), this.Height);// = ScreenWidth - 100;
            this.Size = new Size(ScreenWidth - (ScreenWidth / 5), ScreenHeight - 150);
        }

        public void CenterForm()
        {
            System.Drawing.Rectangle workingRectangle = Screen.GetWorkingArea(this);//Screen.PrimaryScreen.WorkingArea;

            this.Location = new System.Drawing.Point(1, 1);

            int ScreenWidth = workingRectangle.Width;
            int ScreenHeight = workingRectangle.Height;

            this.Left = (ScreenWidth / 2) - (this.Width / 2);
            this.Top = (ScreenHeight / 2) - (this.Height / 2);
        }

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "LOAD REFERENCE":
                    _SplitPaymentPresenter.LoadReference();
                    break;
                case "CREATE SPLIT PAYMENT":
                    _SplitPaymentPresenter.CanCreate();
                    if (_CanCreate)
                    {
                        _SplitPaymentPresenter.Create();
                    }
                    break;
                default:
                    break;
            }
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "LOAD REFERENCE":

                    _BatchNoList.Add("NEW");
                    _BatchNoList.Sort();
                    _BatchNoList.Reverse();
                    SP_cmbBatchNo.DataSource = _BatchNoList;
                    SP_lblAPVTotalAMount.Text = _APVAmount.ToString("N");
                    SP_lblAPVBalance.Text = _APVBalance.ToString("N");
                    break;

                case "CREATE SPLIT PAYMENT":

                    if (_CanCreate)
                    {
                        _Utility.ShowMsgBox_WithBatchNo(_BatchNo);
                        this.Close();
                    }

                    break;

                default:
                    break;
            }
            _Loading.LoadingUpdate(100,"Finish");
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
         
        public List<string> BatchNoList
        {
            set 
            {
                _BatchNoList = new List<string>();
                _BatchNoList = value.ToList();
            }
        }

        public int BGWorker_Percentage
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

        public string BGWorker_Report_Message
        {
            set { BGWorker.ReportProgress(_LoadingValue, value); }
        }


        public decimal APVTotalAmountDue
        {
            get
            {
                return _APVAmount;
            }
            set
            {
                _APVAmount = value;
            }
        }
         
        public string APVNo
        {
            get { return _APVNo; }
        }

        private void SP_btnOK_Click(object sender, EventArgs e)
        {
            _qrySplitPayment_List = new List<qrySplitPayment>();
            //if (SP_dgvPaymentlist.Rows.Count <= 0)
            //{
            //    return;
            //}
            _qrySplitPayment_List = SP_dgvPaymentlist.Rows.Cast<DataGridViewRow>().Where(a => a.Cells["Amount"].Value != null)
                                                                                  .Select(a => new qrySplitPayment()
                                                                                          { 
                                                                                              Amount = Convert.ToDecimal(a.Cells["Amount"].Value),
                                                                                              PaymentDate = Convert.ToDateTime(a.Cells["PaymentDate"].Value)
                                                                                          }).ToList();
            if (!BGWorker.IsBusy)
            {
                switch (SP_cmbBatchNo.Text)
                {
                    case "NEW":
                        _BatchNo = "NEW";
                        break;
                    default:
                        _BatchNo = SP_cmbBatchNo.Text;
                        break;
                }
                _Task = "Create Split Payment";
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGWorker.RunWorkerAsync();
            }
        } 

        public IList<qrySplitPayment> qrySplitPayment_List
        {
            get { return _qrySplitPayment_List; }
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
            get { return GlobalVar.TblUser.EmpCode; }
        }

        private void SP_dgvPaymentlist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow _DgvRow = SP_dgvPaymentlist.Rows[e.RowIndex];
            string ColHeader = SP_dgvPaymentlist.CurrentCell.OwningColumn.Name;
            Label tax = new Label();
            if (_DgvRow.IsNewRow)
            {
                return;
            }
            Cursor.Current = Cursors.WaitCursor;
            switch (ColHeader.ToUpper())
            {
                case "AMOUNT":
                    if (_DgvRow.Cells["Amount"].Value != null)
                    {
                        _DgvRow.Cells["Amount"].Value = _DgvRow.Cells["Amount"].Value.ToString().Trim();
                        if (string.IsNullOrEmpty(_DgvRow.Cells["Amount"].Value.ToString()) && string.IsNullOrWhiteSpace(_DgvRow.Cells["Amount"].Value.ToString()))
                        {
                            return;
                        }
                        decimal _GridAmountTotal = Convert.ToDecimal(SP_dgvPaymentlist.Rows.Cast<DataGridViewRow>().Where(t => t.Index != e.RowIndex && t.Cells["Amount"].Value != "")
                            .Sum(t => Convert.ToDecimal(t.Cells["Amount"].Value)));
                        if (Convert.ToDecimal(_DgvRow.Cells["Amount"].Value) + Convert.ToDecimal(_GridAmountTotal)
                             > Convert.ToDecimal(SP_lblAPVTotalAMount.Text)) 
                        {
                            _MsgBox.NotifyInterface("Invalid", "Entered amount has higher value than the amount expected",
                                    frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                            _DgvRow.Cells["Amount"].Value = "";
                        }
                        else
                        {
                            _DgvRow.Cells["Amount"].Value = string.Format("{0:#,0.00}", Convert.ToDecimal(_DgvRow.Cells["Amount"].Value.ToString()));
                            if (_DgvRow.Cells["PaymentDate"].Value == null)
                            {
                                _DgvRow.Cells["PaymentDate"].Value = DateTime.Now.Date;
                            }
                        }
                    }
                    else
                    {
                        _DgvRow.Cells["Amount"].Value = "0.00";
                    }
                    SP_lblInputTotal.Text = SP_dgvPaymentlist.Rows.Cast<DataGridViewRow>().Where(t => t.Cells["Amount"].Value != "").Sum(t => Convert.ToDecimal(t.Cells["Amount"].Value)).ToString("N");

                    break;
            }
        }

        private void SP_dgvPaymentlist_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (SP_dgvPaymentlist.CurrentCell != null)
            {
                switch (SP_dgvPaymentlist.CurrentCell.ColumnIndex)
                {
                    //case 1:
                    //    TextBox TextBox = (TextBox)e.Control;
                    //    if (TextBox != null)
                    //    {
                    //        TextBox.KeyPress -= Amount_KeyPress;
                    //        TextBox.CharacterCasing = CharacterCasing.Upper;
                    //        TextBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    //        TextBox.AutoCompleteCustomSource = CollectVendor();
                    //        TextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    //    }
                    //    break;

                    case 2:
                        {
                            TextBox txtAmount = e.Control as TextBox;

                            if (txtAmount != null)
                            {
                                txtAmount.KeyPress += Amount_KeyPress;
                            }
                        }

                        break;

                    default:
                        //TextBox prodCode = e.Control as TextBox;
                        //if (prodCode != null)
                        //{
                        //    prodCode.AutoCompleteMode = AutoCompleteMode.None;
                        //}
                        break;
                }
            }
        }

        private void Amount_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, (sender as TextBox));
        }

        public decimal APVBalance
        {
            set { _APVBalance = value; }
        }


        public string BatchNo
        {
            get
            {
                return _BatchNo;
            }
            set
            {
                _BatchNo = value;
            }
        }

    }
}
