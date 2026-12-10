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
using Transitions;
using System.IO;
using MetroFramework;
using SPASv1.Forms.ActionFrm;
using SPASv1.Presentation.Interfaces;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using MaterialSkin.Controls;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Data.OleDb;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using System.Configuration;
using SPASv1.Forms.AR;
using Uploadingv5.Repository.Connection;

namespace SPASv1.Forms.AP
{
    public partial class pnlPayment : pnlSlider, IPaymentView, IReport
    {

        #region Private Member Variables

        private string Transmittal_Template_ReportPath = ConfigurationManager.AppSettings.Get("Transmittal_Template_ReportPath");
        private string Transmittal_ReportPath = ConfigurationManager.AppSettings.Get("Transmittal_ReportPath");
        private string CWS_TextPath = ConfigurationManager.AppSettings.Get("CWS_TextPath");
        private string Transmittal_ImagePath = ConfigurationManager.AppSettings.Get("SIMP_Transmittal_BtnImage");
        private string SplitPayment_ImagePath = ConfigurationManager.AppSettings.Get("SplitPayment_BtnImage");
        private string Daily_Issued_Checks_Template = ConfigurationManager.AppSettings.Get("Daily_Issued_Checks_Template");
        private string Daily_Issued_Checks_SavePath = ConfigurationManager.AppSettings.Get("Daily_Issued_Checks_SavePath");
        private string PNBInstaPay_Template_ReportPath = ConfigurationManager.AppSettings.Get("PNBInstaPay_Template_ReportPath");

        private Form _owner;
        Utility _Utility;
        PaymentPresenter _PaymentPresenter;
        Encryption _Encryption;

        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;

        private DataTable _ICR_DT = new DataTable();
        private DataGridView dgv_SIMP = new DataGridView();

        private object objLookUp;
        private object LookUp_ShrtCt;
        private object objUpload;

        public int _SelectedPaymentType;
        private int _LoadingValue;
        private SaveFileDialog _sfd;

        private bool _success = true;
        private bool _isSuccess;
        private bool _CanUpdate;
        private bool _CanPost;
        private bool _IsMISPSelected;
        private bool _Posting_IsMISPSelected;
        private bool _CanCreate;
        private bool _CanPrint;
        private bool _CanSend;
        private bool _CanVoid;
        private bool _IsAuthorizedCN;

        private string _ICR_PaymentNo;
        private string _ExcelFile;
        private string _ListingInvoiceNo;
        private string _SelectedInvoiceNo;
        private string _InvoiceStat;
        private string _BatchNo;
        private string _PaymentNo;
        private string _SelectedPaymentNo;
        private string _SelectedBatchNo;
        private string _WindowName = string.Empty;
        private string _ReportName = string.Empty;
        private string _SelectionFormula = string.Empty;
        private string _Printing_BankCode;
        private string _RequestStat;
        private string _SIMP_SelectedVendorID;
        public string _PopPaymentInfo_PaymentNo;
        private string _Printing_selected_TOP_CompanyBankAccount;
        private string _SelectedBatchNo_SAMP;
        private string _CIBChecKNo;
        private string _RemarksCancellation;

        private StringBuilder _TextFile_Content;
        private List<string> _NotUploadedPayment;
        private List<string> _SelectedInvoiceInGrid;
        private List<string> _BatchNoList;


        private DateTime _PrintingPaymentDate;
        private DateTime _PaymentDate;

        private decimal _SelectedPayment_TotalAmount;

        DataTable _FormulaFields = new DataTable();
        DataTable _ParameterField = new DataTable();

        private IList<qryPaymentListingList> _qryPaymentListingList;
        private IList<RefPaymentType> _RefPaymentType;
        private IList<qryPostedInvoiceList> _qryPostedInvoiceList;
        private IList<qryPaymentPrintingList> _qryPaymentPrintingList;
        private IList<qryPaymentsList> _qryPaymentsList;
        private IList<qryPaymentsList> _qryPaymentsList_Copy;
        private IList<qryPaymentDtl_UBP> _qryPaymentDtl_UBP;
        private IList<qryPaymentsListByBatch> _qryPaymentsListByBatch;
        private IList<qryIssuedChequeList> _qryIssuedChequeList;
        IList<qryICRCheckNoList> _qryICRCheckNoList;
        private IList<qryPaymentTypeBankAccounts> _qryPaymentPrint_ByDate;
        private IList<qryPaymentInquiry> _qryPaymentInquiry;
        private IList<qryVendorIDAndName> _qryVendorInfo;
        private IList<qrySIMP> _qrySIMP_VendorList;
        private IList<qryPaymentPrintingList> _SelectedPaymentList_ForPrinting;
        private IList<qryPaymentCancellation> _qryPaymentCancellation;

        private qryListing _qryListing;
        private qryPaymentsTransactionCriteria _qryPaymentsTransactionCriteria;
        private qryPaymentPrinting _qryPaymentPrinting;
        private qryPaymentInquiryCriteria _qryPaymentInquiryCriteria;
        private qryICR_DailySummaryCriteria _qryICR_DailySummaryCriteria;
        private IList<qryICR_DailySummary> _qryICR_DailySummary;
        private qryPaymentCancelationCriteria _qryPaymentCancelationCriteria;
        private qryCNAuthorizationAccount _qryCNAuthorizationAccount; 

        private List<string> _SelectedPaymentList = new List<string>();
        private string _SelectedBatchNo_ForTransmittalRpt;
        //private IList<qryPaymentTypeBankAccounts> _qryCVFOP;

        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;
        private Excel.Range xlRange;

        private frmDeleteBox _frmDeleteBox = new frmDeleteBox();
        #endregion

        public pnlPayment(Form owner)
            : base(owner)
        {
            InitializeComponent();
            _owner = owner;
            this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();

            _owner.Text = this.Tag.ToString() + " - " + PaymentTabControl_Body.SelectedTab.Text.ToString();
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void pnlPayment_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _PaymentPresenter = new PaymentPresenter(this);
            LoadReferences();
            StartingState();
            HidePanel();
            CV_StartingState();
            //HidePanel();
            //HideICRPanel();
        }

        //private void dgv_CheckVoucherInfo_Resize(object sender, EventArgs e)
        //{
        //    lblCVTotal.Width = (dgv_CheckVoucherInfo.Columns[0].Width * 7) - (150);
        //    lblCVTotalAmount.Width = dgv_CheckVoucherInfo.Columns[0].Width;
        //}

        //private void dgv_CIBTransmittalInfo_Resize(object sender, EventArgs e)
        //{
        //    lblCIBTotal.Width = (dgv_CIBTransmittalInfo.Columns[0].Width * 7) - (150);
        //    lblCIBTotalAmount.Width = dgv_CIBTransmittalInfo.Columns[0].Width;
        //}

        //private void dgv_CWSInfo_Resize(object sender, EventArgs e)
        //{
        //    lblCWSTotal.Width = (dgv_CWSInfo.Columns[0].Width * 7) - (150);
        //    lblCWSTotalAmount.Width = dgv_CWSInfo.Columns[0].Width;
        //}

        //private void dgv_CancelPaymentList_Resize(object sender, EventArgs e)
        //{
        //    lblPCTotal.Width = (dgv_CancelPaymentList.Columns[0].Width * 7) - (150);
        //    lblPCTotalAmount.Width = dgv_CancelPaymentList.Columns[0].Width;
        //}

        private void ComputeDebitCredit(DataGridView _dgv, Label _debit, Label _credit, Label _rows, Label _tax)
        {
            Decimal _totaldeb = 0;
            Decimal _totalcre = 0;
            Decimal _totalTax = 0;

            foreach (DataGridViewRow _row in _dgv.Rows)
            {
                foreach (DataGridViewCell _cell in _row.Cells)
                {
                    if (_cell.Visible == true)
                    {
                        switch (_cell.OwningColumn.HeaderText)
                        {
                            case "Debit":
                                if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                                {
                                    _totaldeb += Convert.ToDecimal(_cell.Value);
                                    ;
                                }
                                break;


                            case "Credit":
                                if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                                {
                                    _totalcre += Convert.ToDecimal(_cell.Value);
                                }
                                break;

                            case "Tax":
                                if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                                {
                                    _totalTax += Convert.ToDecimal(_cell.Value);
                                }
                                break;
                        }
                    }
                }
            }

            _debit.Text = _totaldeb.ToString("N");
            _credit.Text = _totalcre.ToString("N");
            _rows.Text = _dgv.RowCount.ToString();
            _tax.Text = _totalTax.ToString("N");

            _dgv.ClearSelection();
        }

        private void LoadReferences()
        {
            _PaymentPresenter.readCompanyPaymentsBankAccounts();
            _PaymentPresenter.readClassIDs();
            _PaymentPresenter.readPaymentType();
            _PaymentPresenter.readCVFOP();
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

        private void BGWorker_LookUp_DoWork(object sender, DoWorkEventArgs e)
        {
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {
                    case "LISTING":
                        {
                            _PaymentPresenter.GetPaymentListingList();
                        }
                        break;

                    case "CV":
                        {
                            _PaymentPresenter.GetCVInvoiceList();
                        }
                        break;

                    case "SEARCH PAYMENT FOR PRINTING":
                        {
                            _PaymentPresenter.GetPaymentList();
                        }
                        break;
                    case "TRANSMITTAL":
                        {
                            _PaymentPresenter.GetTransmittalList();
                        }
                        break;

                    case "CWS":
                        {
                            _PaymentPresenter.GetCWSList();
                        }
                        break;
                    case "PAYMENTS LIST BY BATCH":
                        {
                            _PaymentPresenter.readPaymentListByBatch();
                        }
                        break;
                    case "PRINTINGPAYMENTDATE":
                        {
                            _PaymentPresenter.GetPrintingTOP_ByDate();
                        }
                        break;
                    case "PAYMENT INQUIRY":
                        {
                            _PaymentPresenter.GetPaymentInquiry();
                        }
                        break;

                    case "PRINTING BATCH LIST":
                        {
                            _PaymentPresenter.GetBatchList_ForPrinting();
                        }
                        break;

                    case "SEARCH PAYMENT FOR PAYMENT CANCELLATION":
                        {
                            _PaymentPresenter.GetPaymentList_PaymentCancellation();
                        }
                        break;
                }
            }
        }

        private void BGWorker_LookUp_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {

                    case "LISTING":
                        {
                            ShowPaymentListingList();
                        }
                        break;

                    case "CV":
                        {
                            ShowCVInvoiceList();
                        }
                        break;

                    case "SEARCH PAYMENT FOR PRINTING":
                        {
                            //Printing_dgvPaymentList.DataSource = null;
                            //switch (Printing_CmbTOP.Text)
                            //{
                            //    //case "ALL":
                            //    //    Printing_cmbBatchNo_From.DataSource = _qryPaymentPrintingList.Select(x => x.BatchNo).Distinct().ToList();
                            //    //    break;

                            //    default:
                            //        Printing_cmbBatchNo_From.DataSource = _qryPaymentPrintingList.Where(Details => Details.TypeOfPayment == Printing_CmbTOP.Text)
                            //                                                       .Select(x => x.BatchNo).Distinct().ToList();
                            //        Printing_cmbBatchNo_To.DataSource = _qryPaymentPrintingList.Where(Details => Details.TypeOfPayment == Printing_CmbTOP.Text)
                            //                                                      .Select(x => x.BatchNo).Distinct().ToList();
                            //        break;.
                            //}

                            //Printing_cmbBatchNo_From.SelectedIndex = -1;
                            DataTable dt = _Utility.ToDataTable<qryPaymentPrintingList>(_qryPaymentPrintingList);
                            Printing_dgvPaymentList.DataSource = dt;
                            int[] hide = new int[] { };
                            hide = new int[] 
                            {
                               0,9,10,11,12
                            };
                            _Utility.FormatDataGridView(ref Printing_dgvPaymentList, true, true, true, hide);
                            _Utility.AddSelectAllToDgv(Printing_dgvPaymentList, "ChkPaymentPrinting_Main");
                            _Loading.LoadingUpdate(100, "Finish");
                        }
                        break;

                    case "TRANSMITTAL":
                        {
                            ShowTransmittalPaymentList();
                        }
                        break;

                    case "CWS":
                        {
                            ShowCWSPaymentList();
                        }
                        break;
                    case "PRINTINGPAYMENTDATE":
                        {
                            Printing_CmbTOP.DataSource = _qryPaymentPrint_ByDate.OrderBy(x => x.PaymentType).OrderBy(x => x.PaymentType).ToList();
                            Printing_CmbTOP.ValueMember = "AccountNo";
                            Printing_CmbTOP.DisplayMember = "PaymentType";
                            Printing_CmbTOP.SelectedIndex = -1;
                            Printing_cmbBatchNo_From.DataSource = null;
                            Printing_cmbBatchNo_To.DataSource = null;
                            Printing_dgvPaymentList.DataSource = null;
                            _Loading.LoadingUpdate(100, "Finish");
                        }
                        break;
                    case "PAYMENT INQUIRY":
                        {
                            Inquiry_dgvPaymentList.DataSource = _Utility.ToDataTable<qryPaymentInquiry>(_qryPaymentInquiry);
                            Cursor.Current = Cursors.Default;
                            Inquiry_lblTotalPaymentAmount.Text = _qryPaymentInquiry.Sum(x => x.PaymentAmount).ToString("N");
                            Inquiry_lblTotalRows.Text = Convert.ToString(_qryPaymentInquiry.Count);
                            Inquiry_pnlTotalPayment.Visible = true;
                            _Loading.LoadingUpdate(100, "Finish");
                        }
                        break;
                    case "PRINTING BATCH LIST":
                        {
                            Printing_cmbBatchNo_From.DataSource = _BatchNoList.ToList();
                            Printing_cmbBatchNo_To.DataSource = _BatchNoList.ToList();
                            _Loading.LoadingUpdate(100, "Finish");
                        }
                        break;
                    case "SEARCH PAYMENT FOR PAYMENT CANCELLATION":
                        {
                            DataTable dt = _Utility.ToDataTable<qryPaymentCancellation>(_qryPaymentCancellation);
                            PC_dgvPaymentList.DataSource = dt;
                            if (_qryPaymentCancellation.Count <= 0)
                            {
                                if (PC_pnlCriteria.Height > 0)
                                {
                                    PanelAnimation.ShowAnimation(PC_pnlCriteria, 29);
                                }
                            }
                            Show_SearchAPVNo(ref PC_dgvPaymentList);
                            _Loading.LoadingUpdate(100, "Finish");
                        }
                        break;
                }
            }
        }

        public bool CanUpdate
        {
            get
            {
                return _CanUpdate;
            }
            set
            {
                _CanUpdate = value;
            }
        }

        public string EmpCode
        {
            get
            {
                return GlobalVar.TblEmployee.EmpCode;
            }
        }

        #region Listing

        public IList<RefPaymentRequestType> RefPaymentRequestType
        {
            set
            {
                RefPaymentRequestType _RefPaymentRequestType = new RefPaymentRequestType();
                _RefPaymentRequestType.RequestDesc = "ALL";
                _RefPaymentRequestType.RequestType = 0;
                value.Add(_RefPaymentRequestType);
                Listing_CmbClassID.DisplayMember = "RequestDesc";
                Listing_CmbClassID.ValueMember = "RequestType";
                Listing_CmbClassID.DataSource = value.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).OrderBy(x => x.RequestDesc).ToList();
                //Listing_CmbClassID.SelectedIndex = -1;
            }
        }

        public IList<qryPaymentTypeBankAccounts> qryPaymentTypeBankAccounts
        {
            set
            {
                Listing_cmbTOP.DataSource = value.OrderBy(x => x.PaymentType).ToList(); ;
                Listing_cmbTOP.ValueMember = "AccountNo";
                Listing_cmbTOP.DisplayMember = "PaymentType";

                //Listing_cmbTOP.SelectedIndex = -1;

                //Printing_CmbTOP.DataSource = value.OrderBy(x => x.PaymentType).OrderBy(x => x.PaymentType).ToList();
                //Printing_CmbTOP.ValueMember = "AccountNo";
                //Printing_CmbTOP.DisplayMember = "PaymentType";
                //Printing_CmbTOP.SelectedIndex = -1;

                qryPaymentTypeBankAccounts _qryPaymentTypeBankAccounts = new qryPaymentTypeBankAccounts();
                _qryPaymentTypeBankAccounts.PaymentType = "ALL";
                value.Add(_qryPaymentTypeBankAccounts);

                //Posting_cmbTOP.SelectedIndex = -1;

                Transmittal_cmbTOP.DataSource = value.Where(a => a.PaymentType.Contains("CIB") || a.PaymentType.Contains("ALL")).OrderBy(x => x.PaymentType).ToList();
                Transmittal_cmbTOP.ValueMember = "PaymentType";
                Transmittal_cmbTOP.DisplayMember = "PaymentType";
                //Transmittal_cmbTOP.SelectedIndex = -1;

                CWS_cmbTOP.DataSource = value.Where(a => a.PaymentType.Contains("CHECK WRITING") || a.PaymentType.Contains("ALL")).OrderBy(x => x.PaymentType).ToList();
                CWS_cmbTOP.ValueMember = "PaymentType";
                CWS_cmbTOP.DisplayMember = "PaymentType";

                Inquiry_cmbTOP.DataSource = value.OrderBy(x => x.PaymentType).ToList();
                Inquiry_cmbTOP.ValueMember = "AccountNo";
                Inquiry_cmbTOP.DisplayMember = "PaymentType";
                Inquiry_cmbTOP.SelectedIndex = 0;

                PC_cmbTOP.DataSource = value.OrderBy(x => x.PaymentType).ToList();
                PC_cmbTOP.ValueMember = "PaymentType";
                PC_cmbTOP.DisplayMember = "PaymentType";

                //ICR_cmbFOP.DataSource = value;
                //ICR_cmbFOP.ValueMember = "PaymentType";
                //ICR_cmbFOP.DisplayMember = "PaymentType";
                //ICR_cmbFOP.SelectedIndex = -1;
            }
        }


        private void StartingState()
        {
            Listing_btnRequestLookUp.Enabled = true;
            Listing_btnRequestRefresh.Enabled = true;
            //Listing_btnRequestPrint.Enabled = false;
            Listing_btnRequestSave.Enabled = false;

            _Utility.GetStartDateEndDate(ref Listing_InvoiceStartDate, ref Listing_InvoiceEndDate);
            _Utility.GetStartDateEndDate(ref CV_DTStartDate, ref CV_DTEndDate);
            _Utility.GetStartDateEndDate(ref Transmittal_dtpStartDate, ref Transmittal_dtpEndDate);
            _Utility.GetStartDateEndDate(ref CWS_dtpStartDate, ref CWS_dtpEndDate);

            CV_dtpPaymentDate.Value = DateTime.Today;
            Transmittal_dtpPaymentDate.Value = DateTime.Today;
            CWS_dtpPaymentDate.Value = DateTime.Today;
            PC_dtpStartDate.Value = DateTime.Today;
            PC_dtpEndDate.Value = DateTime.Today;
            //_Utility.GetStartDateEndDate(ref ICR_dtpStartDate, ref ICR_dtpEndDate);

            //CWS_dtpDateTimeToday.Value = DateTime.Now;
            //Transmittal_dtpDateToday.Value = DateTime.Now;

            CV_cmbSearch.SelectedIndex = 0;
            Transmittal_cmbSearch.SelectedIndex = 0;
            CWS_cmbSearch.SelectedIndex = 0;
            Listing_cmbSearch.SelectedIndex = 0;

            CV_cmbTypeOfPayment.DropDownWidth = _Utility.DropDownWidth(CV_cmbTypeOfPayment);
            Listing_cmbTOP.DropDownWidth = _Utility.DropDownWidth(Listing_cmbTOP);
            Transmittal_cmbTOP.DropDownWidth = _Utility.DropDownWidth(Transmittal_cmbTOP);
            CWS_cmbTOP.Width = _Utility.DropDownWidth(CWS_cmbTOP);
            Inquiry_cmbTOP.DropDownWidth = _Utility.DropDownWidth(Inquiry_cmbTOP);
            PC_cmbTOP.Width = _Utility.DropDownWidth(PC_cmbTOP);
        }

        private void Listing_btnRequestLookUp_Click(object sender, EventArgs e)
        {
            objLookUp = "LISTING";
            _Loading = new frmLoading(this);
            _Loading.Show();
            //if (!string.IsNullOrEmpty(Listing_CmbStatus.Text) && !string.IsNullOrEmpty(Listing_CmbClassID.Text))
            //{
            _qryListing = new qryListing();
            _qryListing.StartDate = Listing_InvoiceStartDate.Value.Date;
            _qryListing.EndDate = Listing_InvoiceEndDate.Value.Date;
            if (!string.IsNullOrEmpty(Listing_CmbClassID.Text))
            {
                _qryListing.ClassID = ""; //cause of refresh getting null
                if (Listing_CmbClassID.Text != "ALL")
                {
                    _qryListing.ClassID = Listing_CmbClassID.Text.ToUpper();
                }
            }
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return;
            }
            Cursor.Current = Cursors.WaitCursor;
            BGWorker_LookUp.RunWorkerAsync();
            //}
        }

        public IList<qryPaymentListingList> qryPaymentListingList
        {
            set { _qryPaymentListingList = value; }
        }

        private void Listing_dgvInvoiceListingFields_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref Listing_dgvInvoiceListingFields, e);
            ((MaterialSkin.Controls.MaterialCheckBox)Listing_dgvInvoiceListingFields.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkPaymentListing_Main").ToUpper()).FirstOrDefault()).Checked =
               Listing_dgvInvoiceListingFields.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == Listing_dgvInvoiceListingFields.RowCount;
        }

        private void Listing_dgvInvoiceListingFields_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            hide = new int[] 
                            {
                              7,8
                            };
            _Utility.FormatDataGridView(ref Listing_dgvInvoiceListingFields, true, true, true, hide);
            _Utility.AddSelectAllToDgv(Listing_dgvInvoiceListingFields, "ChkPaymentListing_Main");
            Listing_dgvInvoiceListingFields.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Listing_dgvInvoiceListingFields.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            Listing_dgvInvoiceListingFields.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Listing_dgvInvoiceListingFields_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(Listing_dgvInvoiceListingFields, "ChkPaymentListing_Main");
            if (Listing_pnlAPVSearch.Height > 0 && _qryPaymentListingList == null)
            {
                PanelAnimation.HideAnimation(Listing_pnlAPVSearch);
            }
        }

        private void ShowPaymentListingList()
        {
            //if (Listing_CmbClassID.Text == "ALL")
            //{
            //    _qryPaymentListingList = _qryPaymentListingList.Where(Details => Details.InvoiceDate.Date >= Listing_InvoiceStartDate.Value.Date
            //                                        && Details.InvoiceDate.Date <= Listing_InvoiceEndDate.Value.Date).ToList();
            //                                        //&& Details.Status == Listing_CmbStatus.Text).ToList();
            //}
            //else
            //{
            //    _qryPaymentListingList = _qryPaymentListingList.Where(Details => Details.InvoiceDate.Date >= Listing_InvoiceStartDate.Value.Date
            //                                        && Details.InvoiceDate.Date <= Listing_InvoiceEndDate.Value.Date
            //                                        && Details.ClassID == Convert.ToInt32(Listing_CmbClassID.SelectedValue)).ToList();
            //                                        //&& Details.Status == Listing_CmbStatus.Text).ToList();
            //}

            //if (_qryPaymentListingList.Count > 0)
            //{
            //DataTable dt = _Utility.ToDataTable<qryPaymentListingList>(_qryPaymentListingList);
            Listing_dgvInvoiceListingFields.DataSource = _Utility.ToDataTable<qryPaymentListingList>(_qryPaymentListingList);
            Show_SearchAPVNo(ref Listing_dgvInvoiceListingFields);
            _Loading.LoadingUpdate(100, "Finish");
            //}
        }

        public void HidePanel()
        {
            Listing_pnlChangeTOP.Height = 0;
            CV_pnlCheckDate.Height = 0;
            Transmittal_pnlCheckDate.Height = 0;
            CWS_pnlCheckDate.Height = 0;
            CV_pnlSearchAPVNo.Height = 0;
            Transmittal_pnlSearchAPVNo.Height = 0;
            CWS_pnlSearchAPVNo.Height = 0;
            Listing_pnlAPVSearch.Height = 0;
            PC_pnlCriteria.Height = 0;
        }

        private void CheckedInvoice(ref DataGridView dgv, DataGridViewCellEventArgs e)
        {
            Decimal _total = Convert.ToDecimal(lblTotalChecked.Text);
            int _SelectedRow = Convert.ToInt32(lblTotalInvoice.Text);

            if (e.ColumnIndex == dgv.Columns[0].Index)
            {
                DataGridViewRow rw = (DataGridViewRow)dgv.Rows[e.RowIndex];
                switch (Convert.ToBoolean(rw.Cells[0].Value))
                {
                    case true:
                        if (Listing_pnlChangeTOP.Height <= 0)
                        {
                            PanelAnimation.ShowAnimation(pnlTotalCheckedInvoice, 15);
                            PanelAnimation.ShowAnimation(Listing_pnlChangeTOP, 42);
                        }
                        EnableButtons();
                        //Listing_btnRequestLookUp.Enabled = false;
                        _total += Convert.ToDecimal(rw.Cells[5].Value);
                        _SelectedRow = _SelectedRow + 1;
                        break;

                    case false:
                        _total -= Convert.ToDecimal(rw.Cells[5].Value);
                        _SelectedRow = _SelectedRow - 1;
                        break;
                }
            }

            if (_total <= 0)
            {
                Listing_btnRequestLookUp.Enabled = true;
                PanelAnimation.HideAnimation(Listing_pnlChangeTOP);
                PanelAnimation.HideAnimation(pnlTotalCheckedInvoice);
                DisableButtons();
            }
            lblTotalChecked.Text = _total.ToString("N");
            lblTotalInvoice.Text = _SelectedRow.ToString();
        }

        private void Listing_dgvInvoiceListingFields_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            CheckedInvoice(ref Listing_dgvInvoiceListingFields, e);
        }

        public void EnableButtons()
        {
            Listing_btnRequestSave.Enabled = true;
            //Listing_btnRequestPrint.Enabled = true;
        }

        public void DisableButtons()
        {
            Listing_btnRequestSave.Enabled = false;
            //Listing_btnRequestPrint.Enabled = false;
        }

        private void Listing_btnRequestSave_Click(object sender, EventArgs e)
        {
            if (Listing_btnRequestSave.Enabled && !string.IsNullOrEmpty(Listing_cmbTOP.Text))
            {
                if (_MsgBox.NotifyInterface("Save", "Are you sure to Update?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {

                    bool fail = true;

                    for (int i = 0; i < Listing_dgvInvoiceListingFields.Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(Listing_dgvInvoiceListingFields.Rows[i].Cells[0].Value) == true)
                        {
                            _ListingInvoiceNo = Listing_dgvInvoiceListingFields.Rows[i].Cells["InvoiceNo"].Value.ToString();
                            _PaymentPresenter.CanUpdate();
                            switch (_CanUpdate)
                            {
                                case true:
                                    {
                                        _PaymentPresenter.UpdatePaymentListing();
                                        fail = false;
                                    }
                                    break;
                            }
                        }
                    }

                    if (!fail)
                    {
                        _MsgBox.NotifyInterface("Success", "Invoice Updated",
                       frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        _ListingInvoiceNo = string.Empty;
                        lblTotalChecked.Text = "0";
                        lblTotalInvoice.Text = "0";
                        DisableButtons();
                        PanelAnimation.HideAnimation(Listing_pnlChangeTOP);
                        Listing_btnRequestLookUp.Enabled = true;
                        Listing_btnRequestLookUp_Click(sender, e);
                    }
                }
            }
        }

        public int GetPaymentID(string PaymentDesc)
        {
            int paymentID = 0;
            foreach (RefPaymentType item in _RefPaymentType)
            {
                if (item.PaymentDesc == PaymentDesc)
                {
                    paymentID = item.PaymentID;
                    break;
                }
            }
            return paymentID;
        }

        public IList<RefPaymentType> RefPaymentType
        {
            set { _RefPaymentType = value; }
        }

        public string Listing_AccountNumber
        {
            get
            {
                string AcctNo = Listing_cmbTOP.SelectedValue.ToString();
                return AcctNo;
            }
        }

        public int Listing_PaymentTypeID
        {
            get
            {
                return GetPaymentID(Listing_cmbTOP.Text.Substring(0, Listing_cmbTOP.Text.IndexOf("-")).TrimEnd());
            }
        }

        public string ListingInvoiceNo
        {
            get { return _ListingInvoiceNo; }
        }

        private void Listing_btnRequestRefresh_Click(object sender, EventArgs e)
        {
            _ListingInvoiceNo = string.Empty;
            _qryPaymentListingList = null;
            if (Listing_pnlChangeTOP.Height > 0)
            {
                PanelAnimation.HideAnimation(Listing_pnlChangeTOP);
            }
            lblTotalChecked.Text = "0";
            lblTotalInvoice.Text = "0";
            _Utility.Clear(tab_Listing);
            _Utility.GetStartDateEndDate(ref Listing_InvoiceStartDate, ref Listing_InvoiceEndDate);
        }

        #endregion

        #region Check Voucher

        public IList<qryPaymentTypeBankAccounts> qryCVFOP
        {
            set
            {
                qryPaymentTypeBankAccounts _qryPaymentTypeBankAccounts = new qryPaymentTypeBankAccounts();
                _qryPaymentTypeBankAccounts.PaymentType = "ALL";
                value.Add(_qryPaymentTypeBankAccounts);
                CV_cmbTypeOfPayment.DataSource = value.OrderBy(x => x.PaymentType).ToList();
                CV_cmbTypeOfPayment.ValueMember = "AccountNo";
                CV_cmbTypeOfPayment.DisplayMember = "PaymentType";
                //CV_cmbTypeOfPayment.SelectedIndex = -1;
            }
        }

        public IList<qryPostedInvoiceList> qryCVInvoiceList
        {
            set { _qryPostedInvoiceList = value; }
        }

        public void ShowCVInvoiceList()
        {
            //_qryPostedInvoiceList = _qryPostedInvoiceList.Where(Details => Details.InvoiceDate.Date >= CV_DTStartDate.Value.Date
            //                                       && Details.InvoiceDate.Date <= CV_DTEndDate.Value.Date
            //                                       && Details.Status == "POSTED"
            //                                       && Details.TypeOfPayment == CV_cmbTypeOfPayment.Text).ToList();

            //if (_qryPaymentListingList.Count > 0)
            //{
            CV_dgvCVInvoiceList.Columns.Clear();
            CV_dgvCVInvoiceList.Refresh();
            DataTable dt = _Utility.ToDataTable<qryPostedInvoiceList>(_qryPostedInvoiceList);
            CV_dgvCVInvoiceList.DataSource = dt;
            Create_SIMP_Button(ref CV_dgvCVInvoiceList);
            //Create_SplitPayment_Button(ref CV_dgvCVInvoiceList);
            Show_SearchAPVNo(ref CV_dgvCVInvoiceList);
            CV_lblTotalRows.Text = _qryPostedInvoiceList.Count.ToString("N");
            CV_lblTotalAmount.Text = _qryPostedInvoiceList.Sum(a => a.AmountDue).ToString("N2");
            CV_lblTotalAmountSelected.Text = "0.00";
            CV_lblCountSelectedRow.Text = "0";
            _Loading.LoadingUpdate(100, "Finish");
            //if (_qryPostedInvoiceList.Count > 0)
            //{
            //    //CV_btnPrint.Enabled = true;
            //    CV_btnSave.Enabled = true;
            //}
        }

        private void CheckVoucher_dgvCV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref CV_dgvCVInvoiceList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)CV_dgvCVInvoiceList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkCVInvoice_Main").ToUpper()).FirstOrDefault()).Checked =
               CV_dgvCVInvoiceList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == CV_dgvCVInvoiceList.RowCount;

            switch (CV_dgvCVInvoiceList.Columns[e.ColumnIndex].HeaderText.ToUpper())
            {
                case "SIMP":
                    Show_SIMP_DialogBox(ref CV_dgvCVInvoiceList, e);
                    break;

                case "SPLIT PAYMENT":
                    //Show_SplitPayment_DialogBox(ref CV_dgvCVInvoiceList, e);
                    break;
            }
        }

        private void CheckVoucher_dgvCV_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            hide = new int[] 
                            {
                              8
                            };
            _Utility.FormatDataGridView(ref CV_dgvCVInvoiceList, true, true, true, hide);
            _Utility.AddSelectAllToDgv(CV_dgvCVInvoiceList, "ChkCVInvoice_Main");
            if (CV_pnlCheckDate.Height > 0)
            {
                PanelAnimation.HideAnimation(CV_pnlCheckDate);
            }
            CV_dgvCVInvoiceList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            CV_dgvCVInvoiceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            CV_dgvCVInvoiceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CheckVoucher_dgvCV_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(CV_dgvCVInvoiceList, "ChkCVInvoice_Main");
            if (CV_pnlCheckDate.Height > 0)
            {
                PanelAnimation.HideAnimation(CV_pnlCheckDate);
            }
        }

        private void CV_btnLookUp_Click(object sender, EventArgs e)
        {
            objLookUp = "CV";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _qryPaymentsTransactionCriteria = new qryPaymentsTransactionCriteria();
            _qryPaymentsTransactionCriteria.StartDate = CV_DTStartDate.Value.Date;
            _qryPaymentsTransactionCriteria.EndDate = CV_DTEndDate.Value.Date;
            _qryPaymentsTransactionCriteria.FormOfPayment = CV_cmbTypeOfPayment.Text;
            _qryPaymentsTransactionCriteria.VendorName = "";
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return;
            }

            BGWorker_LookUp.RunWorkerAsync();
        }

        private void CV_StartingState()
        {
            //CV_btnPrint.Enabled = false;
            //CV_btnSave.Enabled = false;
        }

        private void CV_btnSave_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(CV_dgvCVInvoiceList))
            {
                if (BGWorker_Upload_Print.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("Check Voucher", "Are you sure to SAVE selected Invoice?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _PaymentDate = CV_dtpPaymentDate.Value;
                    Cursor.Current = Cursors.WaitCursor;
                    GetSelectedInvoice(ref CV_dgvCVInvoiceList);
                    objUpload = "CREATE CV PAYMENT";
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    BGWorker_Upload_Print.RunWorkerAsync();
                }
            }
        }

        public string CVFOP
        {
            get { return CV_cmbTypeOfPayment.SelectedValue.ToString(); }
        }

        //public string CVStat
        //{
        //    get { return CV_cmbInvoiceStat.Text; }
        //}

        public string SelectedInvoiceNo
        {
            get { return _SelectedInvoiceNo; }
        }

        public bool CanPost
        {
            get
            {
                return _CanPost;
            }
            set
            {
                _CanPost = value; ;
            }
        }

        private void CV_btnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Clear(tab_CheckVoucher);
            _Utility.GetStartDateEndDate(ref CV_DTStartDate, ref CV_DTEndDate);
            Show_SearchAPVNo(ref CV_dgvCVInvoiceList);
            CV_lblTotalAmount.Text = "0.00";
            CV_lblTotalAmountSelected.Text = "0.00";
            CV_lblTotalRows.Text = "0";
            CV_lblCountSelectedRow.Text = "0";
        }

        public string InvoiceStat
        {
            get { return _InvoiceStat; }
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

        public string PaymentNo
        {
            get
            {
                return _PaymentNo;
            }
            set
            {
                _PaymentNo = value;
            }
        }

        #endregion

        #region Printing

        //public string Printing_AccountNumber
        //{
        //    get
        //    {
        //        string AcctNo = ;
        //        return AcctNo;
        //    }
        //}

        //public int Printing_PaymentTypeID
        //{
        //    get { return GetPaymentID(Printing_CmbTOP.Text.Substring(0, Printing_CmbTOP.Text.IndexOf("-")).TrimEnd()); }
        //} 

        public IList<qryPaymentPrintingList> qryPaymentPrintingList
        {
            set { _qryPaymentPrintingList = value; }
        }

        private void Printing_dgvPaymentList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref Printing_dgvPaymentList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)Printing_dgvPaymentList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkPaymentPrinting_Main").ToUpper()).FirstOrDefault()).Checked =
            Printing_dgvPaymentList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == Printing_dgvPaymentList.RowCount;
        }

        private void Printing_dgvPaymentList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            ComputeCheckedInvoice(ref Printing_dgvPaymentList, e);
        }

        private void ComputeCheckedInvoice(ref DataGridView dgv, DataGridViewCellEventArgs e)
        {
            Decimal _total = Convert.ToDecimal(Printing_lblTotalAmount.Text);
            int _SelectedRow = Convert.ToInt32(Printing_lblTotalRows.Text);

            if (e.ColumnIndex == dgv.Columns[0].Index)
            {
                DataGridViewRow rw = (DataGridViewRow)dgv.Rows[e.RowIndex];
                switch (Convert.ToBoolean(rw.Cells[0].Value))
                {
                    case true:
                        //PanelAnimation.ShowAnimation(pnlTotalCheckedInvoice, 15);

                        _total += Convert.ToDecimal(rw.Cells[6].Value);

                        _SelectedRow += 1;
                        break;

                    case false:
                        //PanelAnimation.ShowAnimation(pnlTotalCheckedInvoice, 15);

                        _total -= Convert.ToDecimal(rw.Cells[6].Value);

                        _SelectedRow -= 1;
                        break;
                }
            }

            Printing_lblTotalAmount.Text = _total.ToString("N");
            Printing_lblTotalRows.Text = _SelectedRow.ToString();

        }

        private void Printing_dgvPaymentList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

            //if (e.RowCount > 0 && !Printing_pnlDgvList.Visible)
            //{
            //    //Printing_dgvPaymentList.Columns[0].Width = 50;
            //    //Printing_dgvPaymentList.Columns[0].Resizable = DataGridViewTriState.False;
            //    //_Utility.AddSelectAllToDgv(Printing_dgvPaymentList, "ChkPaymentPrinting_Main");
            //    Printing_pnlDgvList.Visible=true;
            //}
        }

        private void Printing_dgvPaymentList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            //_Utility.AddSelectAllToDgv(Printing_dgvPaymentList, "ChkPaymentPrinting_Main");
            Printing_lblTotalAmount.Text = "0.00";
            Printing_lblTotalRows.Text = "0";
        }

        private void Get_SelectedPaymentList(string PaymentNumber)
        {
            foreach (qryPaymentPrintingList item in _qryPaymentPrintingList)
            {
                if (PaymentNumber == item.PaymentNumber)
                {
                    _SelectedPaymentList_ForPrinting.Add(item);
                    break;
                }
            }
        }

        private void Printing_btnPrint_Click(object sender, EventArgs e)
        {
            if (Printing_btnPrint.Enabled && _Utility.DgvHasChecked(Printing_dgvPaymentList))
            {
                if (_MsgBox.NotifyInterface("Printing", "Are you sure to Print selected Payment?",
                   frmMessageBox.NotifyInterfaceType.Question,
                   frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    _SelectedPaymentList_ForPrinting = new List<qryPaymentPrintingList>();
                    _Printing_selected_TOP_CompanyBankAccount = Printing_CmbTOP.SelectedValue.ToString();
                    _SelectedPayment_TotalAmount = 0.00M;

                    _PaymentPresenter.GetPrintingBankCode(); //<- Get The BANK CODE

                    bool _CreateReport = false;

                    for (int i = 0; i < Printing_dgvPaymentList.Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(Printing_dgvPaymentList.Rows[i].Cells[0].Value) == true)
                        {
                            Get_SelectedPaymentList(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString());
                            if (!string.IsNullOrEmpty(_SelectedPaymentNo))
                            {
                                _SelectedPaymentNo += ',' + Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString();
                            }
                            else
                            {
                                _SelectedPaymentNo = Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString();
                            }
                            _CreateReport = true;
                            _SelectedPaymentList.Add(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString());
                        }
                        // ',' + Printing_dgvPaymentList.Rows[i].Cells["BatchNo"].Value.ToString();
                    }

                    _SelectedPayment_TotalAmount = Printing_dgvPaymentList.Rows.Cast<DataGridViewRow>()
                .Sum(t => Convert.ToDecimal(t.Cells["PaymentAmount"].Value));

                    switch (GetPaymentID(Printing_CmbTOP.Text.Substring(0, Printing_CmbTOP.Text.IndexOf("-")).TrimEnd()))
                    {
                        case 1:
                            CWS_Print_TextFile();
                            break;

                        case 2:
                            Print_CIB_Reports();
                            break;

                        case 3:
                            PrintCheckAndVoucher(_CreateReport, sender, e);
                            break;
                    }
                }
            }
        }

        public void CreateTextFile_PNB(TextWriter tw)
        {
            //Header

            Decimal total = Printing_dgvPaymentList.Rows.Cast<DataGridViewRow>()
                .Sum(t => Convert.ToDecimal(t.Cells["PaymentAmount"].Value));

            string HF_Zero = string.Empty;
            int _Total_CheckedPayment = 0;
            _Total_CheckedPayment = Printing_dgvPaymentList.Rows.Cast<DataGridViewRow>()
                           .Where(c => Convert.ToBoolean(c.Cells[0].Value).Equals(true)).ToList().Count();
            string Header_TotalCHeckedROws = _Total_CheckedPayment.ToString().PadLeft(4, '0');

            tw.WriteLine("H" + DateTime.Now.ToString("MM/dd/yyyy") + Header_TotalCHeckedROws + HF_Zero.PadLeft(11 - Convert.ToInt32(total).ToString().ToCharArray().Count(), '0')
                        + Math.Round(total, 2));

            for (int i = 0; i < Printing_dgvPaymentList.Rows.Count; i++)
            {
                int DebitLackZeros = 0;
                int CreditLackZeros = 0;
                string CreditAcctCode = string.Empty;
                string CreditAcctDesc = string.Empty;
                decimal CreditAmount = 0;
                string DebitAcctCode = string.Empty;
                string DebitAcctDesc = string.Empty;
                decimal DebitAmount = 0;
                string PutZero = string.Empty;
                int LackZeros = 11 - Convert.ToInt32(Printing_dgvPaymentList.Rows[i].Cells["PaymentAmount"].Value).ToString().ToCharArray().Count();

                _PaymentNo = Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString();
                _PaymentPresenter.GetPaymentDtlByPaymentNoList();
                foreach (qryPaymentDtl_UBP item in _qryPaymentDtl_UBP)
                {
                    if (item.Credit <= 0)
                    {
                        DebitAcctCode = item.AccountCode;
                        DebitAcctDesc = item.AccountDesc;
                        DebitAmount = item.Debit;
                        DebitLackZeros = 11 - Convert.ToInt32(item.Debit).ToString().ToCharArray().Count();
                    }
                    else
                    {
                        CreditAcctCode = item.AccountCode;
                        CreditAcctDesc = item.AccountDesc;
                        CreditAmount = item.Credit;
                        CreditLackZeros = 11 - Convert.ToInt32(item.Credit).ToString().ToCharArray().Count();
                    }
                }

                if (Convert.ToBoolean(Printing_dgvPaymentList.Rows[i].Cells[0].Value) == true)
                {
                    //decimal.Round(Convert.ToDecimal(, MidpointRounding.AwayFromZero) 
                    //+ Printing_dgvPaymentList.Rows[i].Cells["Remarks"].Value.ToString());
                    tw.WriteLine("V" + Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString().Replace(@"-", string.Empty).PadLeft(10, '0') +
                                Convert.ToDateTime(Printing_dgvPaymentList.Rows[i].Cells["PaymentDate"].Value).ToString("MM/dd/yyy")
                                + PutZero.PadLeft(LackZeros, '0') +
                                 Math.Round(Convert.ToDecimal(Printing_dgvPaymentList.Rows[i].Cells["PaymentAmount"].Value.ToString()), 2)
                                 + "NOTCROSSED" + Convert.ToDateTime(Printing_dgvPaymentList.Rows[i].Cells["PaymentDate"].Value).ToString("MM/dd/yyy")
                                 + Printing_dgvPaymentList.Rows[i].Cells["CheckName"].Value.ToString().PadRight(150)
                                 + Printing_dgvPaymentList.Rows[i].Cells["Remarks"].Value.ToString());
                    tw.WriteLine("D" + Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString().Replace(@"-", string.Empty).PadLeft(10, '0')
                                 + "         " + Strings.Right(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString().Replace(@"-", string.Empty), 6)
                                 + Convert.ToDateTime(Printing_dgvPaymentList.Rows[i].Cells["PaymentDate"].Value).ToString("MM/dd/yyy")
                                 + PutZero.PadLeft(LackZeros, '0') +
                                 Math.Round(Convert.ToDecimal(Printing_dgvPaymentList.Rows[i].Cells["PaymentAmount"].Value.ToString()), 2)
                                 + "0" + "              " + DateTime.Now.ToString("MM/dd/yyyy") + "00000000000.00");
                    tw.WriteLine("J" + CreditAcctDesc.PadRight(50) + "C"
                                 + PutZero.PadLeft(CreditLackZeros, '0') +
                                 Math.Round(Convert.ToDecimal(CreditAmount.ToString()), 2)
                                 + ".                                                 GL");
                    tw.WriteLine("J" + DebitAcctDesc.PadRight(50) + "D"
                                 + PutZero.PadLeft(DebitLackZeros, '0') +
                                 Math.Round(Convert.ToDecimal(DebitAmount.ToString()), 2)
                                 + ".                                                 GL");
                }
            }
            //Footer
            tw.WriteLine("F" + Header_TotalCHeckedROws + HF_Zero.PadLeft(11 - Convert.ToInt32(total).ToString().ToCharArray().Count(), '0') + Math.Round(total, 2));
        }

        public void CreateTextFile_UBP(TextWriter tw)
        {
            for (int i = 0; i < Printing_dgvPaymentList.Rows.Count; i++)
            {
                if (Convert.ToBoolean(Printing_dgvPaymentList.Rows[i].Cells[0].Value) == true)
                {
                    //int PNLen = Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString().ToCharArray().Count();
                    //string PaymentNumber = PutZeros(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString(),17,true);

                    string Remarks = Printing_dgvPaymentList.Rows[i].Cells["InvoiceRemarks"].Value.ToString();
                    int TotalAmount = Convert.ToInt32(Printing_dgvPaymentList.Rows[i].Cells["PaymentAmount"].Value);
                    int LackZeros = 14 - TotalAmount.ToString().ToCharArray().Count();

                    int DebitLackZeros = 0;
                    int CreditLackZeros = 0;
                    string PutZero = string.Empty;
                    string CreditAcctCode = string.Empty;
                    string CreditAcctDesc = string.Empty;
                    decimal CreditAmount = 0;
                    string DebitAcctCode = string.Empty;
                    string DebitAcctDesc = string.Empty;
                    decimal DebitAmount = 0;

                    if (Remarks.ToCharArray().Count() < 10)
                    {
                        Remarks = Remarks.PadRight(10);
                    }
                    else
                    {
                        Remarks = Printing_dgvPaymentList.Rows[i].Cells["Remarks"].Value.ToString().Substring(0, 10);
                    }

                    _PaymentNo = Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString();
                    _PaymentPresenter.GetPaymentDtlByPaymentNoList();
                    foreach (qryPaymentDtl_UBP item in _qryPaymentDtl_UBP)
                    {
                        if (item.Credit <= 0)
                        {
                            DebitAcctCode = item.AccountCode;
                            DebitAcctDesc = item.AccountDesc;
                            DebitAmount = item.Debit;
                            DebitLackZeros = 12 - Convert.ToInt32(item.Debit).ToString().ToCharArray().Count();
                        }
                        else
                        {
                            CreditAcctCode = item.AccountCode;
                            CreditAcctDesc = item.AccountDesc;
                            CreditAmount = item.Credit;
                            CreditLackZeros = 12 - Convert.ToInt32(item.Credit).ToString().ToCharArray().Count();
                        }
                    }
                    tw.WriteLine(Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString().Replace(@"-", string.Empty).PadLeft(17, '0')
                                    + "    " + Printing_dgvPaymentList.Rows[i].Cells["CheckName"].Value.ToString().PadRight(51) + Remarks + "           " +
                                    Convert.ToDateTime(Printing_dgvPaymentList.Rows[i].Cells["PaymentDate"].Value).ToString("MM/dd/yyy") + PutZero.PadLeft(LackZeros, '0')
                                    + Math.Round(Convert.ToDecimal(Printing_dgvPaymentList.Rows[i].Cells["PaymentAmount"].Value.ToString()), 2));
                    tw.WriteLine("          " + CreditAcctCode.PadRight(39) + CreditAcctDesc.PadRight(51) + "C" + PutZero.PadLeft(CreditLackZeros, '0')
                                + Math.Round(CreditAmount, 2));
                    tw.WriteLine("          " + DebitAcctCode.PadRight(39) + DebitAcctDesc.PadRight(51) + "D" + PutZero.PadLeft(DebitLackZeros, '0')
                                + Math.Round(DebitAmount, 2));
                    tw.WriteLine("               " + Printing_dgvPaymentList.Rows[i].Cells["PaymentNumber"].Value.ToString().Replace(@"-", string.Empty).PadLeft(10, '0') +
                                    "           " + Convert.ToDateTime(Printing_dgvPaymentList.Rows[i].Cells["PaymentDate"].Value).ToString("MM/dd/yyy") +
                                    PutZero.PadLeft(LackZeros, '0') + Math.Round(Convert.ToDecimal(Printing_dgvPaymentList.Rows[i].Cells["PaymentAmount"].Value.ToString()), 2) +
                                    Printing_dgvPaymentList.Rows[i].Cells["Remarks"].Value.ToString());
                }
            }

        }

        public string CreateDirectory(string BankCode, string Path, decimal TotalAmount)
        {
            string FileName = string.Empty;

            string Date = DateTime.Today.Month + "-" + DateTime.Today.Day + "-" + DateTime.Today.Year;

            Path = Path + Date;
            if (!File.Exists(Path))
            {
                //File.Delete(BankCode);
                Directory.CreateDirectory(Path);
            }

            Path = Path + @"\" + BankCode;

            if (!File.Exists(Path))
            {
                Directory.CreateDirectory(Path);
            }

            if (Path.Contains("CWS"))
            {
                FileName = Path + @"\" + BankCode + "_" + GlobalVar.RefCompany.CompanyCode + "_CWS_" + Math.Round(TotalAmount, 2).ToString("N").Replace(".", "").Replace(",", "") + "_" + DateTime.Now.ToString("MMddyy_mmss");
            }
            else
            {
                FileName = Path + @"\" + BankCode + "_" + GlobalVar.RefCompany.CompanyCode + "_CIB_" + Math.Round(TotalAmount, 2).ToString("N").Replace(".", "").Replace(",", "") + "_" + DateTime.Now.ToString("MMddyy_mmss");
            }

            int Count = 0;
            string Orig_FileName = FileName;
            while (File.Exists(FileName + ".txt"))
            {
                Count = Count + 1;
                FileName = Orig_FileName + " - " + Count;
            }

            System.Diagnostics.Process.Start(Path);

            return FileName;
        }

        public void CWS_Print_TextFile()
        {
            if (BGWorker_Upload_Print.IsBusy)
            {
                BGWorker_Upload_Print.CancelAsync();
                return;
            }
            objUpload = "PRINT CWS TEXTFILE";
            _Loading = new frmLoading(this);
            _Loading.Show();
            BGWorker_Upload_Print.RunWorkerAsync();
        }

        public void PrintCheckAndVoucher(bool _CreateReport, object sender, EventArgs e)
        {
            switch (_CreateReport)
            {
                case true:
                    _PaymentPresenter.GetVoucherReport();
                    frmReportViewer VoucherReportViewer = new frmReportViewer(this);
                    VoucherReportViewer.Show();

                    _PaymentPresenter.GetCheckReport();
                    frmReportViewer CheckreportViewer = new frmReportViewer(this);
                    CheckreportViewer.Show();

                    _RequestStat = "PCHQ";
                    _PaymentPresenter.UpdateRequestStatByPaymentList();
                    _PaymentPresenter.UpdateIsPrinted();
                    _SelectedPaymentNo = string.Empty;
                    break;
            }

            _MsgBox.NotifyInterface("Success", "Check and Voucher Report Completed!",
                                    frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
        }

        public void Print_CIB_Reports()
        {
            if (BGWorker_Upload_Print.IsBusy)
            {
                BGWorker_Upload_Print.CancelAsync();
                return;
            }
            objUpload = "PRINT CIB";
            _Loading = new frmLoading(this);
            _Loading.Show();
            BGWorker_Upload_Print.RunWorkerAsync();

            _SelectedBatchNo_ForTransmittalRpt = string.Empty;
        }

        private void Printing_CmbTOP_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (BGWorker_LookUp.IsBusy)
            {
                return;
            }
            objLookUp = "PRINTING BATCH LIST";
            _qryPaymentPrinting = new qryPaymentPrinting();
            if (Printing_CmbTOP.Text == "ALL")
            {
                _qryPaymentPrinting.FormOfPayment = "";
            }
            else
            {
                _qryPaymentPrinting.FormOfPayment = Printing_CmbTOP.Text;
            }
            _qryPaymentPrinting.PaymentDate = Printing_DtpPaymentDate.Value;
            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            BGWorker_LookUp.RunWorkerAsync();
        }



        #endregion

        public string WindowName
        {
            get
            {
                return _WindowName;
            }
            set
            {
                _WindowName = value;
            }
        }

        public string ReportName
        {
            get
            {
                return _ReportName;
            }
            set
            {
                _ReportName = value;
            }
        }

        public string SelectionFormula
        {
            get
            {
                return _SelectionFormula;
            }
            set
            {
                _SelectionFormula = value;
            }
        }

        public DataTable FormulaFields
        {
            get
            {
                return _FormulaFields;
            }
            set
            {
                _FormulaFields = value;
            }
        }

        public string SelectedPaymentNo
        {
            get { return _SelectedPaymentNo; }
        }

        public string SelectedBatchNo_ForTransmittalRpt
        {
            get { return _SelectedBatchNo_ForTransmittalRpt; }
        }

        public TblEmployee _TblEmployee
        {
            get { return GlobalVar.TblEmployee; }
        }

        public RefCompany _RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public List<string> SelectedPaymentList
        {
            get { return _SelectedPaymentList; }
        }



        public List<qryPaymentsListByBatch> PaymentsListByBatch
        {
            set
            { //change data source to Grid.
                _qryPaymentsListByBatch = new List<qryPaymentsListByBatch>();
                _qryPaymentsListByBatch = value;
            }
        }

        public List<qryPaymentsList> qryPaymentsList
        {
            set
            {
                _qryPaymentsList = value;
            }
        }

        #region Transmittal

        private void Transmittal_btnLookUp_Click(object sender, EventArgs e)
        {
            Transmittal_dgvPaymentList.Columns.Clear();
            Transmittal_dgvPaymentList.Refresh();
            objLookUp = "TRANSMITTAL";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _qryPaymentsTransactionCriteria = new qryPaymentsTransactionCriteria();
            _qryPaymentsTransactionCriteria.StartDate = Transmittal_dtpStartDate.Value.Date;
            _qryPaymentsTransactionCriteria.EndDate = Transmittal_dtpEndDate.Value.Date;
            _qryPaymentsTransactionCriteria.FormOfPayment = Transmittal_cmbTOP.Text;
            _qryPaymentsTransactionCriteria.VendorName = Transmittal_txtVendorName.Text;
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return;
            }
            BGWorker_LookUp.RunWorkerAsync();
        }

        public void ShowTransmittalPaymentList()
        {

            //_qryPostedInvoiceList = _qryPostedInvoiceList.Where(Details => Details.InvoiceDate.Date >= Transmittal_dtpStartDate.Value.Date
            //                                       && Details.InvoiceDate.Date <= Transmittal_dtpEndDate.Value.Date
            //                                       && Details.TypeOfPayment == Transmittal_cmbTOP.Text).ToList();
            Transmittal_dgvPaymentList.Columns.Clear();
            Transmittal_dgvPaymentList.Refresh();
            DataTable dt = _Utility.ToDataTable<qryPostedInvoiceList>(_qryPostedInvoiceList);
            Transmittal_dgvPaymentList.DataSource = dt;
            Create_SIMP_Button(ref Transmittal_dgvPaymentList);
            Create_SplitPayment_Button(ref Transmittal_dgvPaymentList);
            Show_SearchAPVNo(ref Transmittal_dgvPaymentList);
            Transmittal_lblTotalRows.Text = _qryPostedInvoiceList.Count.ToString("N");
            Transmittal_lblTotalAmount.Text = _qryPostedInvoiceList.Sum(a => a.AmountDue).ToString("N2");
            Transmittal_lblTotalAmountSelected.Text = "0.00";
            Transmittal_lblCountSelectedRow.Text = "0";
            _Loading.LoadingUpdate(100, "Finish");
        }

        private void Create_SIMP_Button(ref DataGridView Dgv)
        {
            if (Dgv.Rows.Count > 0)
            {
                Image _btnImage = Image.FromFile(Transmittal_ImagePath);
                DataGridViewImageColumn dgvImageCol = new DataGridViewImageColumn();
                dgvImageCol.Image = _btnImage;
                dgvImageCol.ToolTipText = "Single Invoice Multiple Payment";
                dgvImageCol.Name = "SIMP";
                dgvImageCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

                Dgv.Columns.Add(dgvImageCol);
                Dgv.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Dgv.Columns[9].ToolTipText = "Single Invoice Multiple Payment";
                Dgv.Columns[9].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
        }

        private void Create_SplitPayment_Button(ref DataGridView Dgv)
        {
            if (Dgv.Rows.Count > 0)
            {
                Image _btnImage = Image.FromFile(SplitPayment_ImagePath);
                DataGridViewImageColumn dgvImageCol = new DataGridViewImageColumn();
                dgvImageCol.Image = _btnImage;
                dgvImageCol.ToolTipText = "Split Payment";
                dgvImageCol.Name = "Split Payment";
                dgvImageCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

                Dgv.Columns.Add(dgvImageCol);
                Dgv.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                Dgv.Columns[9].ToolTipText = "Split Payment";
            }
        }

        private void Transmittal_dgvPaymentList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            hide = new int[] 
                            {
                               8
                            };
            _Utility.FormatDataGridView(ref Transmittal_dgvPaymentList, true, true, true, hide);
            _Utility.AddSelectAllToDgv(Transmittal_dgvPaymentList, "ChkPaymentTransmittal_Main");
            if (Transmittal_pnlCheckDate.Height > 0)
            {
                PanelAnimation.HideAnimation(Transmittal_pnlCheckDate);
            }
            Transmittal_dgvPaymentList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Transmittal_dgvPaymentList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            Transmittal_dgvPaymentList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Transmittal_dgvPaymentList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref Transmittal_dgvPaymentList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)Transmittal_dgvPaymentList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkPaymentTransmittal_Main").ToUpper()).FirstOrDefault()).Checked =
               Transmittal_dgvPaymentList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == Transmittal_dgvPaymentList.RowCount;

            switch (Transmittal_dgvPaymentList.Columns[e.ColumnIndex].HeaderText.ToUpper())
            {
                case "SIMP":
                    Show_SIMP_DialogBox(ref Transmittal_dgvPaymentList, e);
                    break;

                case "SPLIT PAYMENT":
                    Show_SplitPayment_DialogBox(ref Transmittal_dgvPaymentList, e);
                    break;
            }
        }

        public void Show_SIMP_DialogBox(ref DataGridView dgv, DataGridViewCellEventArgs e)
        {
            string InvoiceNo = string.Empty;
            decimal TotalAMount = 0.00m;
            InvoiceNo = dgv.Rows[e.RowIndex].Cells["InvoiceNo"].Value.ToString();
            TotalAMount = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells["AmountDue"].Value.ToString());
            _SIMP_SelectedVendorID = dgv.Rows[e.RowIndex].Cells["VendorID"].Value.ToString();
            frmSIMP _Show_SIMP = new frmSIMP(InvoiceNo);
            _Show_SIMP.ShowDialog();

            if (_Show_SIMP.VendorList == null || _Show_SIMP.VendorList.Count <= 0)
            {
                return;
            }
            dgv.Rows.RemoveAt(e.RowIndex);
            _qrySIMP_VendorList = _Show_SIMP.VendorList.ToList();
            _SelectedBatchNo_SAMP = _Show_SIMP.Selected_BatchNo;
            _SelectedInvoiceNo = InvoiceNo;
            _Loading = new frmLoading(this);
            _Loading.Show();
            objUpload = "CREATE SAMP";
            if (BGWorker_Upload_Print.IsBusy)
            {
                BGWorker_Upload_Print.CancelAsync();
                return;
            }
            BGWorker_Upload_Print.RunWorkerAsync();
        }

        public void Show_SplitPayment_DialogBox(ref DataGridView dgv, DataGridViewCellEventArgs e)
        {
            string InvoiceNo = string.Empty;
            decimal TotalAMount = 0.00m;
            InvoiceNo = dgv.Rows[e.RowIndex].Cells["InvoiceNo"].Value.ToString();
            TotalAMount = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells["AmountDue"].Value.ToString());
            _SIMP_SelectedVendorID = dgv.Rows[e.RowIndex].Cells["VendorID"].Value.ToString();
            frmSplitPayment _FrmSplitPayment = new frmSplitPayment(InvoiceNo);
            _FrmSplitPayment.ShowDialog();

            if (_FrmSplitPayment.qrySplitPayment_List != null)
            {
                dgv.DataSource = null;
                dgv.Columns.Clear();
                dgv.Refresh();
            }
        }

        private void Transmittal_dgvPaymentList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(Transmittal_dgvPaymentList, "ChkPaymentTransmittal_Main");
            if (Transmittal_pnlCheckDate.Height > 0)
            {
                PanelAnimation.HideAnimation(Transmittal_pnlCheckDate);
            }
        }

        private void Transmittal_btnSave_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(Transmittal_dgvPaymentList))
            {
                if (BGWorker_Upload_Print.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("Transmittal", "Are you sure to SAVE selected Invoice?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _PaymentDate = Transmittal_dtpPaymentDate.Value;
                    Cursor.Current = Cursors.WaitCursor;
                    GetSelectedInvoice(ref Transmittal_dgvPaymentList);
                    objUpload = "CREATE TRANSMITTAL PAYMENT";

                    //Control[,] _Controls;

                    //System.Windows.Forms.Label lblUser = new System.Windows.Forms.Label();
                    //lblUser.Text = "Batch Reference No:";
                    //lblUser.AutoSize = true;

                    //MetroFramework.Controls.MetroTextBox txtUserName = new MetroFramework.Controls.MetroTextBox();
                    //txtUserName.Name = "txtBatchCheckNo";
                    //txtUserName.CharacterCasing = CharacterCasing.Upper;

                    //_Controls = new Control[,] { { lblUser, txtUserName } };


                    //frmInputBox _frmInputBox = new frmInputBox("CIB Batch Check No", ref _Controls);
                    //_frmInputBox.ShowDialog();

                    //_CIBChecKNo = _Controls[0, 1].Text;
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    BGWorker_Upload_Print.RunWorkerAsync();
                }
            }
        }

        public string TransmittalFOP
        {
            get { return Transmittal_cmbTOP.SelectedValue.ToString(); }
        }


        #endregion

        #region CWS

        private void CWS_btnLookUp_Click(object sender, EventArgs e)
        {
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return;
            }
            objLookUp = "CWS";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _qryPaymentsTransactionCriteria = new qryPaymentsTransactionCriteria();
            _qryPaymentsTransactionCriteria.StartDate = CWS_dtpStartDate.Value.Date;
            _qryPaymentsTransactionCriteria.EndDate = CWS_dtpEndDate.Value.Date;
            _qryPaymentsTransactionCriteria.FormOfPayment = CWS_cmbTOP.Text;
            _qryPaymentsTransactionCriteria.VendorName = "";

            BGWorker_LookUp.RunWorkerAsync();
        }

        private void ShowCWSPaymentList()
        {
            //if (_qryPaymentListingList.Count > 0)
            //{
            CWS_dgvPaymentsList.Columns.Clear();
            CWS_dgvPaymentsList.Refresh();
            DataTable dt = _Utility.ToDataTable<qryPostedInvoiceList>(_qryPostedInvoiceList.ToList());
            CWS_dgvPaymentsList.DataSource = dt;
            Create_SIMP_Button(ref CWS_dgvPaymentsList);
            //Create_SplitPayment_Button(ref CWS_dgvPaymentsList);
            Show_SearchAPVNo(ref CWS_dgvPaymentsList);
            CWS_lblTotalRows.Text = _qryPostedInvoiceList.Count.ToString("N");
            CWS_lblTotalAmount.Text = _qryPostedInvoiceList.Sum(a => a.AmountDue).ToString("N2");
            CWS_lblTotalAmountSelected.Text = "0.00";
            CWS_lblCountSelectedRows.Text = "0";
            _Loading.LoadingUpdate(100, "Finish");
            //if (_qryPostedInvoiceList.Count > 0)
            //{
            //    //CV_btnPrint.Enabled = true;
            //    //CV_btnSave.Enabled = true;
            //}
        }

        private void CWS_dgvPaymentsList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref CWS_dgvPaymentsList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)CWS_dgvPaymentsList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkPaymentCWS_Main").ToUpper()).FirstOrDefault()).Checked =
               CWS_dgvPaymentsList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == CWS_dgvPaymentsList.RowCount;

            switch (CWS_dgvPaymentsList.Columns[e.ColumnIndex].HeaderText.ToUpper())
            {
                case "SIMP":
                    Show_SIMP_DialogBox(ref CWS_dgvPaymentsList, e);
                    break;

                case "SPLIT PAYMENT":
                    //Show_SplitPayment_DialogBox(ref CWS_dgvPaymentsList, e);
                    break;
            }
        }

        private void CWS_dgvPaymentsList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            hide = new int[] 
                            {
                               8
                            };
            _Utility.FormatDataGridView(ref CWS_dgvPaymentsList, true, true, true, hide);
            _Utility.AddSelectAllToDgv(CWS_dgvPaymentsList, "ChkPaymentCWS_Main");
            if (CWS_pnlCheckDate.Height > 0)
            {
                PanelAnimation.HideAnimation(CWS_pnlCheckDate);
            }
            CWS_dgvPaymentsList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            CWS_dgvPaymentsList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            CWS_dgvPaymentsList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CWS_dgvPaymentsList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(Transmittal_dgvPaymentList, "ChkPaymentTransmittal_Main");
            if (CWS_pnlCheckDate.Height > 0)
            {
                PanelAnimation.HideAnimation(CWS_pnlCheckDate);
            }
        }

        private void CWS_btnSave_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(CWS_dgvPaymentsList))
            {
                if (BGWorker_Upload_Print.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("Check Writing System", "Are you sure to SAVE selected Invoice?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _PaymentDate = CWS_dtpPaymentDate.Value;
                    Cursor.Current = Cursors.WaitCursor;
                    GetSelectedInvoice(ref CWS_dgvPaymentsList);
                    objUpload = "CREATE CWS PAYMENT";
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    BGWorker_Upload_Print.RunWorkerAsync();
                }
            }
        }

        public string CWSTOP
        {
            get { return CWS_cmbTOP.SelectedValue.ToString(); }
        }

        #endregion

        private void Transmittal_btnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Clear(tab_Transmittal);
            _Utility.GetStartDateEndDate(ref Transmittal_dtpStartDate, ref Transmittal_dtpEndDate);
            Show_SearchAPVNo(ref Transmittal_dgvPaymentList);
            Transmittal_lblTotalAmount.Text = "0.00";
            Transmittal_lblTotalAmountSelected.Text = "0.00";
            Transmittal_lblTotalRows.Text = "0";
            Transmittal_lblCountSelectedRow.Text = "0";
        }

        private void CWS_btnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Clear(tab_CheckWritingSystem);
            _Utility.GetStartDateEndDate(ref CWS_dtpStartDate, ref CWS_dtpEndDate);
            Show_SearchAPVNo(ref CWS_dgvPaymentsList);
            CWS_lblTotalAmount.Text = "0.00";
            CWS_lblTotalAmountSelected.Text = "0.00";
            CWS_lblTotalRows.Text = "0";
            CWS_lblCountSelectedRows.Text = "0";
            //CWS_cmbTOP.SelectedIndex = -1;
            //CWS_dgvPaymentsList.DataSource = null;
            //CWS_dgvPaymentsList.Columns.Clear();
        }


        private void Printing_btnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Clear(tab_Printing);
            Printing_CmbTOP.DataSource = null;
            Printing_cmbBatchNo_To.DataSource = null;
            Printing_cmbBatchNo_From.DataSource = null;
        }

        public string PrintingBankCode
        {
            get { return _Printing_BankCode; }
            set { _Printing_BankCode = value; }
        }

        public string Printing_AccountNo
        {
            get { return Printing_CmbTOP.SelectedValue.ToString(); }
        }

        public int Printing_TOP
        {
            get { return GetPaymentID(Printing_CmbTOP.Text.Substring(0, Printing_CmbTOP.Text.IndexOf("-")).TrimEnd()); }
        }

        public List<qryPaymentDtl_UBP> qryPaymentDtl_UBP
        {
            set
            {
                _qryPaymentDtl_UBP = new List<qryPaymentDtl_UBP>();

                _qryPaymentDtl_UBP = value;
            }
        }

        public int SelectedPaymentType
        {
            get { return _SelectedPaymentType; }
        }

        public string SelectedBatchNo
        {
            get { return _SelectedBatchNo; }
        }

        #region ICR

        //private void ICR_cmbSearchBy_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    switch (ICR_cmbSearchBy.Text)
        //    {
        //        case "Payment Date":
        //            HideICRPanel();
        //            PanelAnimation.ShowAnimation(ICR_pnlSearchByDate, 32);
        //            break;  
        //        case "FOP":
        //            HideICRPanel();
        //            ICR_pnlSearchByFOP.Dock = DockStyle.Top;
        //            PanelAnimation.ShowAnimation(ICR_pnlSearchByFOP, 32);
        //            ICR_cmbFOP.CreateControl();
        //            ICR_cmbFOP.SelectedIndex = -1;
        //            break;

        //        //case "FOP":
        //        //    HidePanel();
        //        //    pnlSearchByDate.Dock = DockStyle.Top;
        //        //    PanelAnimation.ShowAnimation(pnlSearchByDate, 35);
        //        //    break;
        //    }
        //}  

        #endregion

        public string RequestStat
        {
            get
            {
                return _RequestStat;
            }
        }

        private void chkMISP_CheckedChanged(object sender, EventArgs e)
        {

        }

        public bool IsMISPSelected
        {
            get
            {
                return _IsMISPSelected;
            }
        }


        public bool Posting_IsMISPSelected
        {
            get { return _Posting_IsMISPSelected; }
        }

        public string LookUp_LoadingMessage
        {
            set { BGWorker_LookUp.ReportProgress(_LoadingValue, value); }
        }

        public int LookUp_LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        private void BGWorker_LookUp_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (objLookUp.ToString().ToUpper())
            {
                //case "LISTING": 
                //case "CV":
                //case "CWS":
                //case "TRANSMITTAL":
                //case "PRINTINGPAYMENTDATE":
                //case "PAYMENT INQUIRY":
                //case "VENDOR INFORMATION":
                default:

                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                    break;

                //_Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                //break;

                //default:
                //    lbl_Loading.Text = Convert.ToString(e.ProgressPercentage);
                //    lblBatchUploadStat.Text = Convert.ToString(e.UserState + " " + e.ProgressPercentage + "%");
                //    break;

            }
        }

        public qryListing qryListing
        {
            get { return _qryListing; }
        }

        public qryPaymentsTransactionCriteria qryPaymentsTransactionCriteria
        {
            get { return _qryPaymentsTransactionCriteria; }
        }

        public qryPaymentPrinting qryPaymentPrinting
        {
            get { return _qryPaymentPrinting; }
        }

        private void Printing_DtpPaymentDate_CloseUp(object sender, EventArgs e)
        {
            if (!BGWorker_LookUp.IsBusy)
            {
                objLookUp = "PrintingPaymentDate";
                _PrintingPaymentDate = Printing_DtpPaymentDate.Value.Date;
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                BGWorker_LookUp.RunWorkerAsync();
            }
        }

        public DateTime Printing_PaymentDate
        {
            get
            {
                return _PrintingPaymentDate;
            }
        }

        public IList<qryPaymentTypeBankAccounts> qryPaymentPrint_ByDate
        {
            set
            {
                _qryPaymentPrint_ByDate = value;
            }
        }

        private void Printing_btnSearch_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(Printing_CmbTOP.Text) || string.IsNullOrEmpty(Printing_cmbBatchNo_From.Text))
            {
                return;
            }

            if (BGWorker_LookUp.IsBusy)
            {
                return;
            }
            _qryPaymentPrinting = new qryPaymentPrinting();
            if (Printing_CmbTOP.Text == "ALL")
            {
                _qryPaymentPrinting.FormOfPayment = "";
            }
            else
            {
                _qryPaymentPrinting.FormOfPayment = Printing_CmbTOP.Text;
            }
            _qryPaymentPrinting.PaymentDate = Printing_DtpPaymentDate.Value;
            _qryPaymentPrinting.BatchNo_From = Printing_cmbBatchNo_From.Text;
            _qryPaymentPrinting.BatchNo_To = Printing_cmbBatchNo_To.Text;
            objLookUp = "SEARCH PAYMENT FOR PRINTING";
            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            BGWorker_LookUp.RunWorkerAsync();

            //DataTable dt = _Utility.ToDataTable<qryPaymentPrintingList>(_qryPaymentPrintingList.Where(Details => Details.BatchNo == Printing_cmbBatchNo.Text).ToList());
            ////Printing_dgvPaymentList.DataSource = dt;
            //IList<qryPaymentPrintingList> New__qryPaymentPrintingList = new List<qryPaymentPrintingList>();
            //foreach (qryPaymentPrintingList Details in _qryPaymentPrintingList)
            //{
            //    //string _BatchNo = Details.BatchNo.Replace('-','0');

            //    int BatchNo = Convert.ToInt32(Details.BatchNo.Split('-'));
            //    int FromBatch = Convert.ToInt32(Printing_cmbBatchNo_From.Text.Split('-'));
            //    if (BatchNo >= FromBatch)
            //    {

            //    }
            //}
        }

        private void Inquiry_btnSearch_Click(object sender, EventArgs e)
        {
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return;
            }
            objLookUp = "PAYMENT INQUIRY";
            _qryPaymentInquiryCriteria = new qryPaymentInquiryCriteria();
            _qryPaymentInquiryCriteria.PaymentNo = Inquiry_txtPaymentNo.Text;
            _qryPaymentInquiryCriteria.APVNo = Inquiry_txtAPVNo.Text;
            _qryPaymentInquiryCriteria.PayeeFN = Inquiry_txtPayeeFName.Text;
            _qryPaymentInquiryCriteria.PayeeLN = Inquiry_txtPayeeLName.Text;
            _qryPaymentInquiryCriteria.Remarks = Inquiry_txtRemarks.Text;
            _qryPaymentInquiryCriteria.CheckNo = Inquiry_txtCheckNo.Text;
            switch (Inquiry_cmbTOP.Text)
            {
                case null:

                    break;

                case "ALL":

                    break;
            }
            if (Inquiry_cmbTOP.Text == "ALL")
            {
                _qryPaymentInquiryCriteria.TypeOfPayment = "";
            }
            else
            {
                _qryPaymentInquiryCriteria.TypeOfPayment = Inquiry_cmbTOP.Text;
            }

            //switch (Inquiry_cmbStatus.Text)
            //{ 
            //    case "DELETED":
            //        _qryPaymentInquiryCriteria.PaymentStatus = "VOID";
            //        break;

            //    case null:
            //    case "":
            //    case " ":
            //    case "ALL":
            //        _qryPaymentInquiryCriteria.PaymentStatus = "";
            //        break;

            //    default:
            _qryPaymentInquiryCriteria.PaymentStatus = Inquiry_cmbStatus.Text;
            //        break;
            //}

            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            BGWorker_LookUp.RunWorkerAsync();
        }

        public qryPaymentInquiryCriteria qryPaymentInquiryCriteria
        {
            get
            {
                return _qryPaymentInquiryCriteria;
            }
        }

        public IList<qryPaymentInquiry> qryPaymentInquiry_List
        {
            set
            {
                _qryPaymentInquiry = new List<qryPaymentInquiry>();
                _qryPaymentInquiry = value.ToList();
            }
        }

        private void Inquiry_dgvPaymentList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            //hide = new int[] 
            //                {
            //                   8,9 
            //                };
            _Utility.FormatDataGridView(ref Inquiry_dgvPaymentList, false, true, true, hide);
            Inquiry_dgvPaymentList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Inquiry_dgvPaymentList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            Inquiry_dgvPaymentList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Inquiry_btnRefresh_Click(object sender, EventArgs e)
        {
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
            }
            _Utility.Clear(pnlPaymentInquiry_main);
            Inquiry_pnlTotalPayment.Visible = false;
        }



        public IList<qryVendorIDAndName> qryVendorInfo
        {
            set
            {
                _qryVendorInfo = new List<qryVendorIDAndName>();
                _qryVendorInfo = value.ToList();
            }
        }

        public IList<qrySIMP> qrySIMP_VendorList
        {
            get
            {
                return _qrySIMP_VendorList.ToList();
            }
        }

        private void BGWorker_Upload_DoWork(object sender, DoWorkEventArgs e)
        {
            if (objUpload != null && !string.IsNullOrEmpty(objUpload.ToString()))
            {
                switch (objUpload.ToString().ToUpper())
                {
                    case "PRINT EXCEL DAILY SUMMARY ICR":
                        {
                            _PaymentPresenter.GetDailySummaryICR();
                            _PaymentPresenter.CanPrint_Summary();
                            if (_CanPrint)
                            {
                                _PaymentPresenter.CreateDailySummaryICR_ExcelFile();
                            }
                        }
                        break;

                    case "CREATE SAMP": //SINGLE APV MULTIPLE PAYMENT
                        {
                            _PaymentPresenter.CanCreate_SAMP();
                            if (_CanCreate)
                            {
                                _PaymentPresenter.CreateSAMP();
                            }
                        }
                        break;

                    case "CREATE MISP PAYMENT": //MULTIPLE APV SINGLE PAYMENT
                        {
                            _PaymentPresenter.CanCreate_MISP();
                            if (_CanCreate)
                            {
                                _PaymentPresenter.Create_MISP();
                            }
                        }
                        break;

                    case "CREATE TRANSMITTAL PAYMENT":
                        {
                            _PaymentPresenter.CanCreate_Transmittal();
                            if (_CanCreate)
                            {
                                _PaymentPresenter.Create_Payment_HDR_Dtl();
                            }
                        }
                        break;

                    case "CREATE CV PAYMENT":
                        {
                            _PaymentPresenter.CanCreate_Payment_CV();
                            if (_CanCreate)
                            {
                                _PaymentPresenter.Create_Payment_HDR_Dtl();
                            }
                        }
                        break;

                    case "CREATE CWS PAYMENT":
                        {
                            _PaymentPresenter.CanCreate_Payment_CWS();
                            if (_CanCreate)
                            {
                                _PaymentPresenter.Create_Payment_HDR_Dtl();
                            }
                        }
                        break;

                    case "PRINT CWS TEXTFILE":
                        {
                            _PaymentPresenter.CanPrint_CWS_TextFile();
                            if (_CanPrint)
                            {
                                switch (_Printing_BankCode)
                                {
                                    case "BDO":
                                        {
                                            _PaymentPresenter.CreateTextFile_CWS_BDO();
                                        }
                                        break;

                                    case "UBP":
                                        {
                                            _PaymentPresenter.CreateTextFile_CWS_UBP();
                                        }
                                        break;

                                    case "PNB":
                                        {
                                            _PaymentPresenter.CreateTextFile_CWS_PNB();
                                        }
                                        break;
                                    case "MBTC":
                                        {
                                            _PaymentPresenter.CreateTextFile_CWS_MBTC();
                                        }
                                        break;
                                }
                                _PaymentPresenter.CreatePrintedPayment();
                            }
                        }
                        break;

                    case "PRINT CIB":
                        {
                            _PaymentPresenter.CanPrint_CIB_Report();
                            if (_CanPrint)
                            {
                                _PaymentPresenter.Create_CIB_ExcelReport();
                                //_PaymentPresenter.Create_CIB_PNBInstaPay();
                                _PaymentPresenter.CreateExcelPesoNet();
                                switch (_Printing_BankCode)
                                {
                                    case "BDO":
                                        {
                                            _PaymentPresenter.Create_CIB_BDO_TextFile();
                                        }
                                        break;

                                    case "UBP":
                                        {
                                            _PaymentPresenter.Create_CIB_UBP_TextFile();
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                    //case "SEND CREDIT ADVICE EMAIL":
                    //    {
                    //        _PaymentPresenter.Can_SendEmail();
                    //        if (_CanSend)
                    //        {
                    //            _PaymentPresenter.Send_CreditAdvice_Email();
                    //        }
                    //    }
                    //    break;

                    case "VOID PAYMENT":
                        {
                            _PaymentPresenter.CanVoid();
                            if (_CanVoid)
                            {
                                _PaymentPresenter.VoidPayment();
                            }
                        }
                        break;
                }
            }
        }

        private void BGWorker_Upload_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (objUpload.ToString().ToUpper())
            {
                //case "CREATE SIMP":
                //case "CREATE MISP PAYMENT":
                //case "CREATE CV PAYMENT":
                //case "CREATE TRANSMITTAL PAYMENT":
                //case "CREATE CWS PAYMENT":
                //case "PRINT CWS TEXTFILE":


                //    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                //    break;

                //_Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                //break;

                default:
                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
                    //lbl_Loading.Text = Convert.ToString(e.ProgressPercentage);
                    //lblBatchUploadStat.Text = Convert.ToString(e.UserState + " " + e.ProgressPercentage + "%");
                    break;

            }
        }

        private void BGWorker_Upload_RunWorkerCompleted_1(object sender, RunWorkerCompletedEventArgs e)
        {
            if (objUpload != null && !string.IsNullOrEmpty(objUpload.ToString()))
            {
                switch (objUpload.ToString().ToUpper())
                {
                    case "CREATE SAMP":
                        {

                            if (!_CanCreate)
                            {
                                _Loading.LoadingUpdate(100, "SAMP Failed");
                            }
                            else
                            {
                                _Utility.ShowMsgBox_WithBatchNo(_BatchNo);
                            }
                        }
                        break;

                    case "CREATE CV PAYMENT":
                        {
                            _Loading.LoadingUpdate(100, "Saving Finish");
                            if (!_success && !_CanCreate)
                            {
                                //CV_dgvCVInvoiceList.DataSource = null;
                                //CV_dgvCVInvoiceList.Rows.Clear();
                                //CV_dgvCVInvoiceList.Refresh();
                                _Utility.Clear(tab_CheckVoucher);
                                return;
                            }
                            _Utility.ShowMsgBox_WithBatchNo(_BatchNo);
                            CV_btnLookUp_Click(sender, e);

                        }
                        break;
                    case "CREATE TRANSMITTAL PAYMENT":
                        {
                            _Loading.LoadingUpdate(100, "Saving Finish");
                            if (!_success && !_CanCreate)
                            {
                                //Transmittal_dgvPaymentList.DataSource = null;
                                //Transmittal_dgvPaymentList.Rows.Clear();
                                //Transmittal_dgvPaymentList.Refresh();
                                _Utility.Clear(Transmittal_dgvPaymentList);
                                return;
                            }
                            _Utility.ShowMsgBox_WithBatchNo(_BatchNo);
                            Transmittal_btnLookUp_Click(sender, e);
                        }
                        break;
                    case "CREATE CWS PAYMENT":
                        {
                            _Loading.LoadingUpdate(100, "Saving Finish");
                            if (!_success && !_CanCreate)
                            {
                                //CWS_dgvPaymentsList.DataSource = null;
                                //CWS_dgvPaymentsList.Rows.Clear();
                                //CWS_dgvPaymentsList.Refresh();
                                _Utility.Clear(CWS_dgvPaymentsList);
                                return;
                            }

                            _Utility.ShowMsgBox_WithBatchNo(_BatchNo);
                            CWS_btnLookUp_Click(sender, e);
                        }
                        break;

                    case "CREATE MISP PAYMENT":
                        {
                            if (_CanCreate)
                            {
                                _MsgBox.NotifyInterface("Success", "MISP Successfully Created!",
                               frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                            }
                            _Loading.LoadingUpdate(100, "Finish");
                        }
                        break;

                    case "PRINT CWS TEXTFILE":
                        {
                            if (_CanPrint)
                            {
                                string FileName = string.Empty;
                                try
                                {
                                    FileName = CreateDirectory(_Printing_BankCode, CWS_TextPath, _SelectedPayment_TotalAmount);
                                    File.Create(FileName + ".txt").Dispose();
                                    using (TextWriter tw = new StreamWriter(FileName + ".txt"))
                                    {
                                        tw.WriteLine(_TextFile_Content);
                                    }

                                    _PaymentPresenter.UpdateIsPrinted();
                                    _MsgBox.NotifyInterface("Success", "TextFile Generated succesfully!",
                                                   frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                                }
                                catch (Exception Ex)
                                {
                                    _MsgBox.NotifyInterface("Creating Text File Error", Ex.Message,
                                                frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                                }
                            }
                            Printing_btnRefresh_Click(sender, e);
                        }
                        break;

                    case "PRINT CIB":
                        {
                            if (_CanPrint)
                            {
                                string FileName = string.Empty;
                                try
                                {
                                    _SelectedBatchNo_ForTransmittalRpt = string.Empty;
                                    _SelectedPaymentNo = string.Empty;
                                    FileName = CreateDirectory(_Printing_BankCode, Transmittal_ReportPath, _SelectedPayment_TotalAmount);
                                    File.Create(FileName + ".txt").Dispose();
                                    using (TextWriter tw = new StreamWriter(FileName + ".txt"))
                                    {
                                        tw.WriteLine(_TextFile_Content);
                                    }
                                    _SelectedBatchNo_ForTransmittalRpt = string.Join(",", _SelectedPaymentList_ForPrinting
                                    .Select(r => r.BatchNo).Distinct().ToList());

                                    // _SelectedPaymentNo = string.Join(",", _SelectedPaymentList_ForPrinting
                                    //.Select(r => r.PaymentNumber).ToList());

                                    _PaymentPresenter.GetTransmittalReport();
                                    frmReportViewer TransmittalReportViewer = new frmReportViewer(this);
                                    TransmittalReportViewer.Show();

                                    _SelectedPaymentNo = string.Join(",", _SelectedPaymentList_ForPrinting
                                   .Select(r => r.PaymentNumber).ToList());
                                    _PaymentPresenter.GetTransmittalVoucherReport();
                                    frmReportViewer VoucherReportViewer = new frmReportViewer(this);
                                    VoucherReportViewer.Show();
                                    _PaymentPresenter.UpdateIsPrinted();
                                    //Printing_CmbTOP_SelectionChangeCommitted(Sender, e);   

                                    //_MsgBox.NotifyInterface("Success", "CIB Reports Created!",
                                    //               frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                                }
                                catch (Exception Ex)
                                {
                                    _MsgBox.NotifyInterface("CIB Creating Report Error", Ex.Message,
                                                frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                                }
                            }
                            Printing_btnRefresh_Click(sender, e);
                        }
                        break;

                    case "VOID PAYMENT":
                        {
                            if (_CanVoid)
                            {
                                _MsgBox.NotifyInterface("Void Success", "Payment Successfully Voided",
                               frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                                PC_btnLookUp_Click(sender, e);
                            }
                        }
                        break;

                    case "PRINT EXCEL DAILY SUMMARY ICR":
                        {
                            if (_CanPrint)
                            {
                                _MsgBox.NotifyInterface("ICR Success", "ICR Successfully Created",
                             frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);

                            }
                            _Loading.LoadingUpdate(100, "");
                        }
                        break;
                }
            }

            //_Loading.LoadingUpdate(100, "");
        }

        public string Upload_LoadingMessage
        {
            set { BGWorker_Upload_Print.ReportProgress(_LoadingValue, value); }
        }

        public int Upload_LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public List<string> SelectedInvoiceInGrid
        {
            get
            {
                return _SelectedInvoiceInGrid;
            }
        }

        private void GetSelectedInvoice(ref DataGridView dgv)
        {
            _SelectedInvoiceInGrid = new List<string>();
            switch (dgv.Tag.ToString().ToUpper())
            {
                case "CHECKVOUCHER":
                    foreach (DataGridViewRow item in CV_dgvCVInvoiceList.Rows)
                    {
                        if (Convert.ToBoolean(item.Cells[0].Value) == true && item.Visible == true)
                        {
                            _SelectedInvoiceInGrid.Add(CV_dgvCVInvoiceList.Rows[item.Index].Cells["InvoiceNo"].Value.ToString());
                        }
                    }
                    break;

                case "TRANSMITTAL":
                    foreach (DataGridViewRow item in Transmittal_dgvPaymentList.Rows)
                    {
                        if (Convert.ToBoolean(item.Cells[0].Value) == true && item.Visible == true)
                        {
                            _SelectedInvoiceInGrid.Add(Transmittal_dgvPaymentList.Rows[item.Index].Cells["InvoiceNo"].Value.ToString());
                        }
                    }
                    break;

                case "CWS":
                    foreach (DataGridViewRow item in CWS_dgvPaymentsList.Rows)
                    {
                        if (Convert.ToBoolean(item.Cells[0].Value) == true && item.Visible == true)
                        {
                            _SelectedInvoiceInGrid.Add(CWS_dgvPaymentsList.Rows[item.Index].Cells["InvoiceNo"].Value.ToString());
                        }
                    }
                    break;
            }
        }

        private void CV_btnSaveMISP_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(CV_dgvCVInvoiceList))
            {
                if (BGWorker_Upload_Print.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("Multiple APV/Invoice Single Payment", "Are you sure to SAVE as MISP all selected Invoice?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _PaymentDate = CV_dtpPaymentDate.Value;
                    Cursor.Current = Cursors.WaitCursor;
                    GetSelectedInvoice(ref CV_dgvCVInvoiceList);
                    Create_MISP();
                }
            }
        }

        public void Create_MISP()
        {
            objUpload = "CREATE MISP PAYMENT";
            _Loading = new frmLoading(this);
            _Loading.Show();
            BGWorker_Upload_Print.RunWorkerAsync();
        }

        public bool CanCreate
        {
            set
            {
                _CanCreate = value;
            }
        }

        private void Transmittal_btnSaveMISP_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(Transmittal_dgvPaymentList))
            {
                if (BGWorker_Upload_Print.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("Multiple APV/Invoice Single Payment", "Are you sure to SAVE as MISP all selected Invoice?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _PaymentDate = Transmittal_dtpPaymentDate.Value;
                    Cursor.Current = Cursors.WaitCursor;
                    GetSelectedInvoice(ref Transmittal_dgvPaymentList);
                    Create_MISP();
                }
            }
        }

        private void CWS_btnSaveMISP_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(CWS_dgvPaymentsList))
            {
                if (BGWorker_Upload_Print.IsBusy)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("Multiple APV/Invoice Single Payment", "Are you sure to SAVE as MISP all selected Invoice?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _PaymentDate = CWS_dtpPaymentDate.Value;
                    Cursor.Current = Cursors.WaitCursor;
                    GetSelectedInvoice(ref CWS_dgvPaymentsList);
                    Create_MISP();
                }
            }
        }

        private void Inquiry_chkMISP_CheckedChanged(object sender, EventArgs e)
        {
            _Utility.Clear(Inquiry_pnlCriteria);
            _Utility.Clear(Inquiry_dgvPaymentList);
            //switch (Inquiry_chkMISP.Checked)
            //{
            //    case true:

            //        _IsMISPSelected = true;

            //        break;

            //    case false:

            //        _IsMISPSelected = false;

            //        break;

            //}
        }

        public string SIMPVendorID
        {
            get
            {
                return _SIMP_SelectedVendorID;
            }
        }

        public bool CanPrint
        {
            set { _CanPrint = value; }
        }

        public IList<qryPaymentPrintingList> SelectedPaymentList_ForPrinting
        {
            get { return _SelectedPaymentList_ForPrinting; }
        }

        public StringBuilder TextFile_Content
        {
            set
            {
                _TextFile_Content = new StringBuilder();
                _TextFile_Content = value;
            }
        }

        public string _Transmittal_ReportPath
        {
            get
            { return Transmittal_ReportPath; }
        }

        public string _Transmittal_ReportPath_Template
        {
            get
            {
                return Transmittal_Template_ReportPath;
            }
        }

        public string _PNBInstaPay_Template_ReportPath
        {
            get
            {
                return PNBInstaPay_Template_ReportPath;
            }
        }

        public string Printing_selected_TOP_CompanyBankAccount
        {
            get
            {
                return _Printing_selected_TOP_CompanyBankAccount;
            }
        }

        public void Show_CheckDate(ref DataGridView dgv, Panel pnlCheckDate, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgv.Columns[0].Index)
            {
                DataGridViewRow rw = (DataGridViewRow)dgv.Rows[e.RowIndex];
                switch (Convert.ToBoolean(rw.Cells[0].Value))
                {
                    case true:
                        if (pnlCheckDate.Height <= 0)
                        {
                            PanelAnimation.ShowAnimation(pnlCheckDate, 37);
                        }
                        break;

                    case false:
                        if (dgv.Rows.Cast<DataGridViewRow>()
                            .Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() <= 0)
                        {
                            PanelAnimation.HideAnimation(pnlCheckDate);
                        }
                        break;
                }
            }
        }

        private void CV_dgvCVInvoiceList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            Show_CheckDate(ref CV_dgvCVInvoiceList, CV_pnlCheckDate, e);
            SumSelectedAPV(ref CV_dgvCVInvoiceList, e, ref CV_lblTotalAmountSelected, 6, CV_lblCountSelectedRow);
        }

        private void Transmittal_dgvPaymentList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            Show_CheckDate(ref Transmittal_dgvPaymentList, Transmittal_pnlCheckDate, e);
            SumSelectedAPV(ref Transmittal_dgvPaymentList, e, ref Transmittal_lblTotalAmountSelected, 6, Transmittal_lblCountSelectedRow);
        }

        private void CWS_dgvPaymentsList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            Show_CheckDate(ref CWS_dgvPaymentsList, CWS_pnlCheckDate, e);
            SumSelectedAPV(ref CWS_dgvPaymentsList, e, ref CWS_lblTotalAmountSelected, 6, CWS_lblCountSelectedRows);
        }

        public DateTime PaymentDate
        {
            get { return _PaymentDate; }
        }

        public string Selected_BatchNo_SAMP
        {
            get { return _SelectedBatchNo_SAMP; }
        }

        private void Show_SearchAPVNo(ref DataGridView dgv)
        {
            if (dgv.Rows.Count > 1)
            {
                switch (dgv.Name)
                {
                    case "CV_dgvCVInvoiceList":
                        PanelAnimation.ShowAnimation(CV_pnlSearchAPVNo, 36);
                        break;

                    case "Transmittal_dgvPaymentList":
                        PanelAnimation.ShowAnimation(Transmittal_pnlSearchAPVNo, 36);
                        break;

                    case "CWS_dgvPaymentsList":
                        PanelAnimation.ShowAnimation(CWS_pnlSearchAPVNo, 36);
                        break;
                    case "Listing_dgvInvoiceListingFields":
                        PanelAnimation.ShowAnimation(Listing_pnlAPVSearch, 36);
                        break;
                    case "PC_dgvPaymentList":
                        PanelAnimation.ShowAnimation(PC_pnlCriteria, 34);
                        break;
                }
            }
            else
            {
                switch (dgv.Name)
                {
                    case "CV_dgvCVInvoiceList":
                        if (CV_pnlSearchAPVNo.Height > 1)
                        {
                            PanelAnimation.HideAnimation(CV_pnlSearchAPVNo);
                            CV_txtAPVNo.Text = "";
                        }
                        break;

                    case "Transmittal_dgvPaymentList":
                        if (Transmittal_pnlSearchAPVNo.Height > 1)
                        {
                            PanelAnimation.HideAnimation(Transmittal_pnlSearchAPVNo);
                            Transmittal_txtAPVNo.Text = "";
                        }
                        break;

                    case "CWS_dgvPaymentsList":
                        if (CWS_pnlSearchAPVNo.Height > 1)
                        {
                            PanelAnimation.HideAnimation(CWS_pnlSearchAPVNo);
                            CWS_txtAPVNo.Text = "";
                        }
                        break;

                    case "PC_dgvPaymentList":
                        if (PC_pnlCriteria.Height > 1)
                        {
                            PanelAnimation.HideAnimation(PC_pnlCriteria);
                            PC_txtSearchInGrid.Text = "";
                        }
                        break;
                }
            }
        }

        public void Search_APVNo(ref MetroFramework.Controls.MetroComboBox Cmb, ref MetroFramework.Controls.MetroTextBox Txt, ref DataGridView dgv)
        {
            if (!string.IsNullOrEmpty(Txt.Text) && !string.IsNullOrWhiteSpace(Txt.Text))
            {
                bool done = false;

                if (dgv.Name == "PC_dgvPaymentList")
                {
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        switch (Cmb.Text.ToUpper())
                        {
                            case "PAYMENT NO.":
                                if (row.Cells[1].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[1, row.Index];
                                    done = true;
                                    break;
                                }
                                break;

                            case "APV NO.":
                                if (row.Cells[2].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[2, row.Index];
                                    done = true;
                                    break;
                                }
                                break;

                            case "PAYMENT DATE":
                                if (row.Cells[3].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[3, row.Index];
                                    done = true;
                                    break;
                                }
                                break;

                            case "REMARKS":
                                if (row.Cells[4].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[4, row.Index];
                                    done = true;
                                    break;
                                }
                                break;

                            case "VENDOR NAME":
                                if (row.Cells[5].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[5, row.Index];
                                    done = true;
                                    break;
                                }
                                break;

                            case "AMOUNT":

                                if (row.Cells[6].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[6, row.Index];
                                    done = true;
                                    break;
                                }
                                break;

                            case "PAYMENT STATUS":
                                if (row.Cells[7].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[7, row.Index];
                                    done = true;
                                    break;
                                }
                                break;
                        }
                        if (done)
                        {
                            break;
                        }
                    }
                    return;
                }

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    switch (Cmb.Text.ToUpper())
                    {
                        case "APV NO.":
                            if (row.Cells[1].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                            {
                                dgv.CurrentCell = dgv[1, row.Index];
                                done = true;
                                break;
                            }
                            break;

                        case "APV DATE":
                            if (row.Cells[2].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                            {
                                dgv.CurrentCell = dgv[2, row.Index];
                                done = true;
                                break;
                            }
                            break;

                        case "REMARKS":
                            if (dgv.Name == "Listing_dgvInvoiceListingFields")
                            {
                                if (row.Cells[8].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[8, row.Index];
                                    done = true;
                                    break;
                                }
                            }
                            else
                            {
                                if (row.Cells[5].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[5, row.Index];
                                    done = true;
                                    break;
                                }
                            }
                            break;

                        case "TYPE OF PAYMENT":
                            if (dgv.Name == "Listing_dgvInvoiceListingFields")
                            {
                                if (row.Cells[5].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[5, row.Index];
                                    done = true;
                                    break;
                                }
                            }
                            else
                            {
                                if (row.Cells[7].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[7, row.Index];
                                    done = true;
                                    break;
                                }
                            }
                            break;

                        case "CHECKNAME":
                            if (row.Cells[8].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                            {
                                dgv.CurrentCell = dgv[8, row.Index];
                                done = true;
                                break;
                            }
                            break;

                        case "NOTE":
                            if (row.Cells[9].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                            {
                                dgv.CurrentCell = dgv[9, row.Index];
                                done = true;
                                break;
                            }
                            break;

                        case "AMOUNT":
                            if (dgv.Name == "Listing_dgvInvoiceListingFields")
                            {
                                if (row.Cells[4].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[4, row.Index];
                                    done = true;
                                    break;
                                }
                            }
                            else
                            {
                                if (row.Cells[6].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                                {
                                    dgv.CurrentCell = dgv[6, row.Index];
                                    done = true;
                                    break;
                                }
                            }

                            break;

                        case "PAYEE NAME":
                            if (row.Cells[3].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                            {
                                dgv.CurrentCell = dgv[3, row.Index];
                                done = true;
                                break;
                            }
                            break;
                        case "REASON":
                            if (row.Cells[10].Value.ToString().ToUpper().Contains(Txt.Text.ToUpper()))
                            {
                                dgv.CurrentCell = dgv[10, row.Index];
                                done = true;
                                break;
                            }
                            break;
                    }
                    if (done)
                    {
                        break;
                    }
                }
            }
        }

        private void CWS_txtAPVNo_TextChanged(object sender, EventArgs e)
        {
            Search_APVNo(ref CWS_cmbSearch, ref CWS_txtAPVNo, ref CWS_dgvPaymentsList);
        }

        private void CV_txtAPVNo_TextChanged(object sender, EventArgs e)
        {
            Search_APVNo(ref CV_cmbSearch, ref CV_txtAPVNo, ref CV_dgvCVInvoiceList);
        }

        private void Transmittal_txtAPVNo_TextChanged(object sender, EventArgs e)
        {
            Search_APVNo(ref Transmittal_cmbSearch, ref Transmittal_txtAPVNo, ref Transmittal_dgvPaymentList);
        }

        private void btnSendEmail_Click(object sender, EventArgs e)
        {
            //if (BGWorker_Upload_Print.IsBusy && !_Utility.DgvHasChecked(Printing_dgvPaymentList))
            //{
            //    BGWorker_Upload_Print.CancelAsync();
            //    return;
            //}
            //_SelectedPaymentList = Printing_dgvPaymentList.Rows.OfType<DataGridViewRow>()
            //                 .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
            //                 .Select(r => r.Cells["PaymentNumber"].Value.ToString())
            //                 .ToList();
            //objUpload = "SEND CREDIT ADVICE EMAIL";
            //_Loading = new frmLoading(this);
            //_Loading.Show();
            //BGWorker_Upload_Print.RunWorkerAsync();
        }

        public bool CanSend_Email
        {
            set { _CanSend = value; }
        }

        private void Listing_txtSearchAPV_TextChanged(object sender, EventArgs e)
        {
            Search_APVNo(ref Listing_cmbSearch, ref Listing_txtSearchAPV, ref Listing_dgvInvoiceListingFields);
        }

        public List<string> BatchNo_List
        {
            set
            {
                _BatchNoList = new List<string>();
                _BatchNoList = value.ToList();
            }
        }

        private void DailySummary_btnExportExcel_Click(object sender, EventArgs e)
        {
            if (BGWorker_Upload_Print.IsBusy)
            {
                return;
            }

            _sfd = new SaveFileDialog();
            _sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
            _sfd.FilterIndex = 0;

            if (_sfd.ShowDialog() == DialogResult.OK)
            {
                _ExcelFile = _sfd.FileName;
                _qryICR_DailySummaryCriteria = new qryICR_DailySummaryCriteria();
                _qryICR_DailySummaryCriteria.AccountNo = DailySummary_cmbAccountNo.Text;
                _qryICR_DailySummaryCriteria.StartDate = DailySummary_dtpStartDate.Value;
                _qryICR_DailySummaryCriteria.EndDate = DailySummary_dtpEndDate.Value;
                _qryICR_DailySummaryCriteria.PaymentStatus = DailySummary_cmbStatus.Text;
                _qryICR_DailySummaryCriteria.WithBranchExpense = DailySummary_chkBranchExp.Checked;
                _qryICR_DailySummaryCriteria.DateType = DailySummary_cmbDateType.Text.ToUpper();
                objUpload = "PRINT EXCEL DAILY SUMMARY ICR";
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGWorker_Upload_Print.RunWorkerAsync();
            }
        }

        public IList<qryICR_DailySummary> qryICR_DailySummary
        {
            get
            {
                return _qryICR_DailySummary;
            }
            set
            {
                _qryICR_DailySummary = value.ToList();
            }
        }

        public qryICR_DailySummaryCriteria qryICR_DailySummaryCriteria
        {
            get { return _qryICR_DailySummaryCriteria; }
        }

        public string DailyICRSummary_Template_Report_Path
        {
            get { return Daily_Issued_Checks_Template; }
        }

        public string DailyICRSummary_SavePath
        {
            get { return Daily_Issued_Checks_SavePath; }
        }

        private void PC_btnLookUp_Click(object sender, EventArgs e)
        {
            if (BGWorker_LookUp.IsBusy)
            {
                BGWorker_LookUp.CancelAsync();
                return;
            }
            _qryPaymentCancelationCriteria = new qryPaymentCancelationCriteria();
            _qryPaymentCancelationCriteria.StartDate = PC_dtpStartDate.Value;
            _qryPaymentCancelationCriteria.EndDate = PC_dtpEndDate.Value;
            if (PC_cmbTOP.Text == "ALL")
            {
                _qryPaymentCancelationCriteria.TypeOfPayment = "";
            }
            else
            {
                _qryPaymentCancelationCriteria.TypeOfPayment = PC_cmbTOP.Text;
            }
            objLookUp = "SEARCH PAYMENT FOR PAYMENT CANCELLATION";
            _Loading = new frmLoading(this);
            _Loading.Show();
            BGWorker_LookUp.RunWorkerAsync();
        }

        public qryPaymentCancelationCriteria qryPaymentCancelationCriteria
        {
            get { return _qryPaymentCancelationCriteria; }
        }


        public IList<qryPaymentCancellation> qryPaymentCancellation
        {
            set
            {
                _qryPaymentCancellation = new List<qryPaymentCancellation>();
                _qryPaymentCancellation = value;
            }
        }

        private void PC_btnVoid_Click(object sender, EventArgs e)
        {
            if (!_Utility.DgvHasChecked(PC_dgvPaymentList))
            {
                return;
            }

            if (BGWorker_Upload_Print.IsBusy && !_Utility.DgvHasChecked(PC_dgvPaymentList))
            {
                BGWorker_Upload_Print.CancelAsync();
                return;
            }

            if (_MsgBox.NotifyInterface("VOID", "Are you sure to VOID this Payment?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                string _Void = "Void Selected Payment";
                //_frmDeleteBox = new frmDeleteBox();
                //if (_frmDeleteBox.ShowConfirmDialog(ref _Void,frmDeleteBox.InputDialogType.Void) == DialogResult.Yes)
                //{
                if (GlobalVar.RefCompany.CompanyName.Contains("TEST"))
                {
                    frmCancelRemarks _frmCancelRemarks = new frmCancelRemarks();
                    _frmCancelRemarks.ShowDialog();
                    if (!_frmCancelRemarks.CanCreate)
                    {
                        return;
                    }
                    _RemarksCancellation = _frmCancelRemarks.Remarks;
                }

                _SelectedPaymentList = PC_dgvPaymentList.Rows.OfType<DataGridViewRow>()
                                 .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                 .Select(r => r.Cells["PaymentNumber"].Value.ToString())
                                 .ToList();
                objUpload = "VOID PAYMENT";
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGWorker_Upload_Print.RunWorkerAsync();
                //}
            }
        }

        private void PC_btnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Clear(PaymentCancellationPanel);
            if (PC_pnlCriteria.Height > 0)
            {
                PanelAnimation.HideAnimation(PC_pnlCriteria);
            }
            Show_SearchAPVNo(ref PC_dgvPaymentList);
        }

        private void PC_dgvPaymentList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            _Utility.FormatDataGridView(ref PC_dgvPaymentList, true, true, true);
            _Utility.AddSelectAllToDgv(PC_dgvPaymentList, "ChkPaymentCancellation_Main");
        }

        private void PC_dgvPaymentList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(PC_dgvPaymentList, "ChkPaymentCancellation_Main");
        }

        private void PC_dgvPaymentList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref PC_dgvPaymentList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)PC_dgvPaymentList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkPaymentCancellation_Main").ToUpper()).FirstOrDefault()).Checked =
               PC_dgvPaymentList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == PC_dgvPaymentList.RowCount;
        }

        private void PC_txtSearchInGrid_TextChanged(object sender, EventArgs e)
        {
            //Search_APVNo(ref PC_cmbSearchInGrid, ref PC_txtSearchInGrid, ref PC_dgvPaymentList);
            _Utility.DynamicFilterDgv(PC_dgvPaymentList, PC_txtSearchInGrid.Text);
        }

        public bool CanVoid
        {
            set { _CanVoid = value; }
        }

        private void SumSelectedAPV(ref DataGridView dgv, DataGridViewCellEventArgs e, ref Label lblSumSelected, int AmountRow, Label lblSelectedRows)
        {
            Decimal _total = Convert.ToDecimal(lblSumSelected.Text);

            if (e.ColumnIndex == dgv.Columns[0].Index)
            {
                DataGridViewRow rw = (DataGridViewRow)dgv.Rows[e.RowIndex];
                switch (Convert.ToBoolean(rw.Cells[0].Value))
                {
                    case true:
                        //Listing_btnRequestLookUp.Enabled = false;
                        _total += Convert.ToDecimal(rw.Cells[AmountRow].Value);
                        break;

                    case false:
                        _total -= Convert.ToDecimal(rw.Cells[AmountRow].Value);
                        break;
                }
            }

            if (_total <= 0)
            {
                lblSumSelected.Text = "0.00";
            }
            lblSumSelected.Text = _total.ToString("N2");
            lblSelectedRows.Text = dgv.Rows.OfType<DataGridViewRow>()
                             .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                             .Count().ToString();
        }




        public DataTable ParameterFields
        {
            get
            {
                return _ParameterField;
            }
            set
            {
                _ParameterField = value;
            }
        }

        private void PaymentTabControl_Body_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + PaymentTabControl_Body.SelectedTab.Text.ToString();
        }


        public void Show_Payment_NewTab()
        {
            this.NewTab();
            btnbk1.Visible = false;
            pnlSeperator.Visible = false;
        }

        private void Inquiry_dgvPaymentList_DoubleClick(object sender, EventArgs e)
        {
            Show_PopPaymentInfo();
        }

        private void Inquiry_dgvPaymentList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                try
                {
                    if (e.RowIndex >= 0)
                    {
                        Inquiry_dgvPaymentList.CurrentCell = Inquiry_dgvPaymentList.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        Inquiry_dgvPaymentList.Rows[e.RowIndex].Selected = true;
                        Inquiry_dgvPaymentList.Focus();

                        _PopPaymentInfo_PaymentNo = Inquiry_dgvPaymentList.Rows[e.RowIndex].Cells["PaymentNumber"].Value.ToString();
                        // _ViewSelectedRequestNo = dgv_RequestPosting.Rows[e.RowIndex].Cells["RequestNo"].Value.ToString();
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        public void Show_PopPaymentInfo()
        {
            if (!string.IsNullOrEmpty(_PopPaymentInfo_PaymentNo))
            {
                frmPopPaymentInfo _frmPopPaymentInfo = new frmPopPaymentInfo(_PopPaymentInfo_PaymentNo);
                _frmPopPaymentInfo.ShowDialog();
            }
        }

        private void Printing_txtSearchInGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            {
                _Utility.DynamicFilterDgv(Printing_dgvPaymentList, Printing_txtSearchInGrid.Text);
            }
        }

        public string CIBCheckNo
        {
            get { return _CIBChecKNo; }
        }

        private void DailySummary_chkBranchExp_CheckStateChanged(object sender, EventArgs e)
        {
            if (DailySummary_chkBranchExp.Checked.Equals(true))
            {
                if (_MsgBox.NotifyInterface("Branch Expense", "Displaying branch expense may impact fetching speed. Are you certain you wish to proceed?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo).Equals(DialogResult.No))
                {
                    DailySummary_chkBranchExp.Checked = false;
                }
            }
        }

        public string ExcelFile
        {
            get { return _ExcelFile; }
        }

        public string RemarksCancellation
        {
            get { return _RemarksCancellation; }
        }

    }
}
