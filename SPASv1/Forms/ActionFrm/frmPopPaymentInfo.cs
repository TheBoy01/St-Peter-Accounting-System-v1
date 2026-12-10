using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Presentation.Interfaces;
using SPASv1.Utilities;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Views;
using SPASv1.Forms.AR;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmPopPaymentInfo : Form, IPopPaymentInfoView
    {
        #region Private Member Variables

        private int _LoadingValue;

        private bool _success = true;
        private bool _isSuccess;

        private string _PaymentNumber;

        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;

        private qryPopPaymentInfoHdr _qryPopPaymentInfoHdr;
        private IList<qryPopPaymentInfoDtl> _qryPopPaymentInfoDtl;

        Utility _Utility;
        PopPaymentPresenter _PopPaymentPresenter;

        #endregion
        public frmPopPaymentInfo(string PaymentNumber)
        {
            InitializeComponent();
            _PaymentNumber = string.Empty;
            _PaymentNumber = PaymentNumber;
            CenterForm();
            SetMaximumSize();
        }

        private void frmPopPaymentInfo_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _PopPaymentPresenter = new PopPaymentPresenter(this);

            if (!BGWorker.IsBusy)
            {
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGWorker.RunWorkerAsync();
            }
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

        public string PaymentNumber
        {
            get { return _PaymentNumber; }
        }

        public qryPopPaymentInfoHdr qryPopPaymentInfoHdr
        {
            set 
            {
                _qryPopPaymentInfoHdr = new qryPopPaymentInfoHdr();
                _qryPopPaymentInfoHdr = value;
            }
        }

        public IList<qryPopPaymentInfoDtl> qryPopPaymentInfoDtl
        {
            set 
            {
                _qryPopPaymentInfoDtl = new List<qryPopPaymentInfoDtl>();
                _qryPopPaymentInfoDtl = value.ToList();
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

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            _PopPaymentPresenter.GetPaymentHdrInfo();
            _PopPaymentPresenter.GetPaymentDtlInfo(); 
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (_qryPopPaymentInfoHdr != null && !string.IsNullOrEmpty(_qryPopPaymentInfoHdr.PaymentNumber))
            {
                txtPaymentNo.Text = _qryPopPaymentInfoHdr.PaymentNumber;
                txtPaymentDate.Value = _qryPopPaymentInfoHdr.PaymentDate;
                txtTypeOfPayment.Text = _qryPopPaymentInfoHdr.TypeOfPayment;
                txtVendorName.Text = _qryPopPaymentInfoHdr.VendorName;
                txtRemarks.Text = _qryPopPaymentInfoHdr.Remarks;
                switch (_qryPopPaymentInfoHdr.Status)
                {
                    case "VOID":
                        txtStatus.Text = "DELETED";
                        break;

                    default:
                        txtStatus.Text = _qryPopPaymentInfoHdr.Status;
                        break;
                }
               
                txtCheckNo.Text = _qryPopPaymentInfoHdr.CheckNo;
                txtCheckName.Text = _qryPopPaymentInfoHdr.CheckName;
                txtAmount.Text = _qryPopPaymentInfoHdr.Amount.ToString("N2");

                if (_qryPopPaymentInfoDtl != null && _qryPopPaymentInfoDtl.Count > 0)
                {
                    dgv_PaymentDetails.Rows.Clear();
                    dgv_PaymentDetails.DataSource = null;
                    foreach (qryPopPaymentInfoDtl item in _qryPopPaymentInfoDtl)
                    {
                        dgv_PaymentDetails.Rows.Add
                           (
                            item.AccountCode,
                            item.AccountDesc,
                            item.TerritoryCode,
                            item.DivisionCode,
                            item.Department,
                            item.Debit.ToString("N2"),
                            item.Credit.ToString("N2")
                           );
                    }
                }
            }

            _Loading.LoadingUpdate(100,"Fetching Finish");
        }

        public int BGWorker_Percentage
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public string BGWorker_Report_Message
        {
            set { BGWorker.ReportProgress(_LoadingValue, value); }
        }

        private void dgv_PaymentDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            dgv_PaymentDetails.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv_PaymentDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dgv_PaymentDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            lblTotalCredit.Text = _Utility.DgvComputeTotal(ref dgv_PaymentDetails, "Credit").ToString("N2");
            lblTotalDebit.Text = _Utility.DgvComputeTotal(ref dgv_PaymentDetails, "Debit").ToString("N2");
            lblTotalRowCount.Text = "Total Rows: " + Convert.ToString(dgv_PaymentDetails.Rows.Count);
            Footer_TotalResizing();
        }

        public void Footer_TotalResizing()
        {
            lblTotalDebit.Width = dgv_PaymentDetails.Columns["Debit"].Width + 20;
            lblTotalCredit.Width = dgv_PaymentDetails.Columns["Credit"].Width + 20;
            //lblTotal.Width = dgv_InvoiceDetails.Columns["Description"].Width + dgv_InvoiceDetails.Columns["Dept"].Width
            //                 + dgv_InvoiceDetails.Columns["Div"].Width; //Description Ter Div
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
