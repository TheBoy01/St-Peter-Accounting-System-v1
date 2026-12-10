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
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Views;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.LookUps;
using System.Collections;
using SPASv1.Domain.Models;
using Uploadingv5.Repository.Connection;
using SPASv1.Forms.AR;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmSIMP : Form , ISAMPView
    {
        //private IList<qryVendorIDAndName> _VendorList;
        private decimal _APV_Total_Amount;
        Utility _Utility;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private IList<qrySIMP> _qrySIMP_VendorList;
        SAMPPresenter _SAMPPresenter;
        private List<string> _BatchNoList;
        private frmLoading _Loading;
        private int _LoadingValue;

        private string _APVNo;

        public frmSIMP(string InvoiceNo)
        {
            InitializeComponent();
            //_VendorList = new List<qryVendorIDAndName>();
            //_VendorList = VendorList.ToList();
            //_APV_Total_Amount = Amount;
            CenterForm();
            SetMaximumSize();
            _APVNo = InvoiceNo;
        }

        private void frmSIMP_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _SAMPPresenter = new SAMPPresenter(this);                                                           
            if (!BGWorker.IsBusy)
            {
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGWorker.RunWorkerAsync();
            }
        }

        public void StartingState()
        {
            //_Utility.FormatDataGridView(ref dgv_SIMP, false, true, true);
            dgv_SIMP.ReadOnly = false;
            lblAPVTotalAMount.Text = _APV_Total_Amount.ToString("N"); 
            _BatchNoList.Add("NEW");
            _BatchNoList.Sort();
            _BatchNoList.Reverse();
            SAMP_cmbBatchNo.DataSource = _BatchNoList;

        }

        //public AutoCompleteStringCollection CollectVendor()
        //{
        //    AutoCompleteStringCollection DataCollection_VendorList_TextBox = new AutoCompleteStringCollection();
        //    foreach (qryVendorIDAndName item in _VendorList)
        //    {
        //        DataCollection_VendorList_TextBox.Add(item.VendorName);
        //    }
        //    return DataCollection_VendorList_TextBox;
        //}

        private void dgv_SIMP_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgv_SIMP.CurrentCell != null)
            {
                switch (dgv_SIMP.CurrentCell.ColumnIndex)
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
                                txtAmount.KeyPress +=  Amount_KeyPress;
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

        private void dgv_SIMP_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow _DgvRow = dgv_SIMP.Rows[e.RowIndex];
            string ColHeader = dgv_SIMP.CurrentCell.OwningColumn.Name;
            Label tax = new Label();
            if (_DgvRow.IsNewRow)
            {
                return;
            }
            Cursor.Current = Cursors.WaitCursor;
            switch (ColHeader.ToUpper())
            {
                //case "VENDORNAME":
                //    //string Account = ;
                //    if (_DgvRow.Cells["VendorName"].Value != null )
                //    {
                //        if (string.IsNullOrWhiteSpace(_DgvRow.Cells["VendorName"].Value.ToString()))
                //        {
                //            return;
                //        }
                //        _DgvRow.Cells["VendorID"].Value = Get_VendorIDByVendorName(_DgvRow.Cells["VendorName"].Value.ToString().ToUpper());
                //    }
                //    else
                //    {
                //        _DgvRow.Cells["VendorID"].Value = "";
                //        _DgvRow.Cells["Amount"].Value = "0.00";
                //    }

                //    break;

                case "AMOUNT":
                    if (_DgvRow.Cells["Amount"].Value != null)
                    {
                        _DgvRow.Cells["Amount"].Value = _DgvRow.Cells["Amount"].Value.ToString().Trim();
                        if (string.IsNullOrEmpty(_DgvRow.Cells["Amount"].Value.ToString()) && string.IsNullOrWhiteSpace(_DgvRow.Cells["Amount"].Value.ToString()))
                        {
                            return;
                        }
                        decimal _GridAmountTotal = Convert.ToDecimal(dgv_SIMP.Rows.Cast<DataGridViewRow>().Where(t => t.Index != e.RowIndex && t.Cells["Amount"].Value != "")
                            .Sum(t => Convert.ToDecimal(t.Cells["Amount"].Value)));
                        if (Convert.ToDecimal(_DgvRow.Cells["Amount"].Value) + Convert.ToDecimal(_GridAmountTotal)
                             > Convert.ToDecimal(lblAPVTotalAMount.Text))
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
                    lblInputTotal.Text = dgv_SIMP.Rows.Cast<DataGridViewRow>().Where(t => t.Cells["Amount"].Value != "").Sum(t => Convert.ToDecimal(t.Cells["Amount"].Value)).ToString("N");

                    break;
            }
            Cursor.Current = Cursors.Default;
        }

        //public string Get_VendorIDByVendorName(string VendorName)
        //{
        //    string VendorID = "";

        //    foreach (qryVendorIDAndName item in _VendorList)
        //    {
        //        if (item.VendorName == VendorName)
        //        {
        //            VendorID = item.VendorID;
        //        }
        //    }

        //    return VendorID;
        //}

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

        private void btnOK_Click(object sender, EventArgs e)
        {
            _qrySIMP_VendorList = new List<qrySIMP>();
            bool _Result = true;
            if (dgv_SIMP.Rows.Count > 0)
            {
                for (int i = 0; i < dgv_SIMP.Rows.Count; i++)
                {  
                    //if (dgv_SIMP.Rows[i].Cells["CheckName"].Value != null)
                    //{
                    //    if (string.IsNullOrWhiteSpace(dgv_SIMP.Rows[i].Cells["CheckName"].Value.ToString()))
                    //    {
                    //        //Invalid Payee/Vendor Name
                    //        _Result = false;
                    //        _MsgBox.NotifyInterface("Invalid", "Invalid Entered Check Name",
                    //                  frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    //        break;
                    //    }
                    //}
                    //if (dgv_SIMP.Rows[i].Cells["Amount"].Value != null)
                    //{
                    //    if (string.IsNullOrWhiteSpace(dgv_SIMP.Rows[i].Cells["VendorID"].Value.ToString()))
                    //    {
                    //        Invalid Payee/Vendor Name
                    //        _Result = false;
                    //        _MsgBox.NotifyInterface("Invalid", "Invalid Entered Amount",
                    //                  frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    //        break;
                    //    }
                    //}
                    //else
                    //{
                    //    _Result = false;
                    //    _MsgBox.NotifyInterface("Invalid", "Invalid Entered Payee/Vendor Name",
                    //                frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    //    break;
                    //}

                    //if (dgv_SIMP.Rows[i].Cells["Amount"].Value == null)
                    //{
                    //    //if (string.IsNullOrWhiteSpace(dgv_SIMP.Rows[i].Cells["Amount"].Value.ToString()))
                    //    //{
                    //        //Invalid Amount
                    //        //_Result = false;
                    //        //_MsgBox.NotifyInterface("Invalid", "Invalid Entered Amount",
                    //                 //frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    //        break;
                    //    //}
                    //}
                    ////else
                    //{
                    //    _Result = false;
                    //    _MsgBox.NotifyInterface("Invalid", "Invalid Entered Amount",
                    //                frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    //    break;
                    //}

                    if (lblAPVTotalAMount.Text != lblInputTotal.Text)
                    {
                        //Unequal Total Amount
                        _Result = false;
                        _MsgBox.NotifyInterface("Unable to Proceed", "Selected APV Amount not equal",
                                     frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                    }
                }
                if (_Result)
                {
                    GetRecords();
                    this.Close();
                }
            }
        }

        public void GetRecords()
        {
            _qrySIMP_VendorList.Clear();
            qrySIMP _qrySIMP_Vendor;
            foreach (DataGridViewRow item in dgv_SIMP.Rows)
            {
                _qrySIMP_Vendor = new qrySIMP();

                if (item.Cells["CheckName"].Value == null)
                {
                    _qrySIMP_Vendor.CheckName = "";
                }
                else
                {
                    _qrySIMP_Vendor.CheckName = item.Cells["CheckName"].Value.ToString();
                }
                if (item.Cells["Amount"].Value != null)
                {
                    _qrySIMP_Vendor.Amount = Convert.ToDecimal(item.Cells["Amount"].Value.ToString());
                    _qrySIMP_Vendor.PaymentDate = Convert.ToDateTime(item.Cells["PaymentDate"].Value);
                    _qrySIMP_VendorList.Add(_qrySIMP_Vendor);
                }
            }
        }

        public IList<qrySIMP> VendorList
        {
            get { return _qrySIMP_VendorList; }
        }

        public string Selected_BatchNo
        {
            get { return SAMP_cmbBatchNo.Text; }
        }

        private void btnNo_Click(object sender, EventArgs e)
        {

        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dgv_SIMP.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgv_SIMP.SelectedRows)
                {
                    if (row.Cells["CheckName"].Value != null || row.Cells["Amount"].Value != null || row.Cells["PaymentDate"].Value != null )
                    {
                        dgv_SIMP.Rows.Remove(row);
                        lblInputTotal.Text = dgv_SIMP.Rows.Cast<DataGridViewRow>().Where(t => t.Cells["Amount"].Value != "").Sum(t => Convert.ToDecimal(t.Cells["Amount"].Value)).ToString("N");
                    }
                }
            }
        }
        
        public List<string> BatchNoList
        {
            set 
            {
                _BatchNoList = new List<string>();
                _BatchNoList = value.ToList();
            }
        }

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            _SAMPPresenter.GetAPVDisbursementAmount();
            _SAMPPresenter.GetBatchNoList();
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //if (_BatchNoList.Count > 1)
            //{
                this.StartingState(); 
            //}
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

        public decimal APV_Total_Amount
        {
            set { _APV_Total_Amount = value; }
        }

        public string APVNo
        {
            get 
            {
                return _APVNo;
            }
        }

    }
}
