using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroFramework.Forms;
using MetroPanelSlide.Panels;
using SPASv1.Forms.AR;
using MetroPanelSlide.Forms.AR;
using SPASv1.Forms.AP;
using SPASv1.Panels;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmNewTab : MetroForm
    {
        public frmNewTab()
        {
            InitializeComponent();
        }

        public void ShowAR(int? RefNo, bool isProd, bool posting)
        {
            this.Show();
            pnlProduction _f = new pnlProduction(this);
            _f.ARNewTab(isProd, posting);

            if (RefNo != null)
            {
                switch (isProd)
                {
                    case true: _f.LoadProduction(Convert.ToInt32(RefNo)); break;

                    case false: _f.LoadCollection(Convert.ToInt32(RefNo)); break;
                }
            }
        }

        public void ShowCollection(String RefNo, bool posting)
        {
            this.Show();
            pnlCollection _f = new pnlCollection(this);
            _f.CollectionNewTab(posting);

            if (!String.IsNullOrWhiteSpace(RefNo))
            {
                _f.ViewCollection(RefNo);
            }
        }

        public void ShowCMDM(String CMDMNo, bool posting)
        {
            this.Show();
            pnlCMDM _f = new pnlCMDM(this);
            _f.CMDMNewTab(posting);

            if (!String.IsNullOrWhiteSpace(CMDMNo))
            {
                _f.LoadCMDM(CMDMNo);
            }

        }

        public void ShowJV(String JVNo, bool posting)
        {
            this.Show();
            pnlJV _f = new pnlJV(this);
            _f.NewJVTab(posting);

            if (!String.IsNullOrWhiteSpace(JVNo))
            {
                _f.LoadJV(JVNo);
            }
        }

        public void ShowCMDMReport()
        {
            this.Show();
            pnlAdvancesReport _f = new pnlAdvancesReport(this);
            _f.AdvancesNewTab();
        }

        public void ShowGL()
        {
            this.Show();
            pnlGL _f = new pnlGL(this);
            _f.GLNewTab();
        }

        public void ShowPaymentRequest(string ReferenceNo)
        {
            this.Show();
            pnlPaymentRequest _f = new pnlPaymentRequest(this);
            if (string.IsNullOrEmpty(ReferenceNo))
            {
                _f.Show_PaymentRequest_NewTab();
                return;
            }
            _f.Show_PaymentRequest_AuthorizationNewTab(ReferenceNo);

            //_f.GLNewTab();
        }

        public void ShowAPV(string ReferenceNo, string TransactionType)
        {
            this.Show();
            pnlInvoice _f = new pnlInvoice(this);
            switch (TransactionType)
            {
                case "SINGLE PR TO APV":
                    _f.GetInvoiceInfoByRequestNo(ReferenceNo);
                    break;

                case "PR BATCH UPLOAD TO APV":
                    _f.ShowPRUploadedBatchByFileName(ReferenceNo);
                    break;

                //case "NEW TAB":
                //    _f.APV_NewTab();
                //    break;

                case "APV - BATCH UPLOAD":
                case "APV - PAYMENT REQUEST":
                    _f.APV_NewTab_ForPosting(ReferenceNo);
                    break;

                case "ROP":
                    _f.ShowROPPop(ReferenceNo);
                    break;
                case "EROP":
                    _f.ShowEROPPop(ReferenceNo);
                    break;
                case "CSP":
                    _f.ShowCSPPop(ReferenceNo);
                    break;
                case "CSV":
                    _f.ShowCSVPop(ReferenceNo);
                    break;
                case "CSV2":
                    _f.ShowCSVFinancePop(ReferenceNo);
                    break;
                case "CAB/ECAB/ADB":
                    _f.ShowCabEcabPop(ReferenceNo);
                    break;
                case "USB":
                    _f.ShowUSBPop(ReferenceNo);
                    break;
                case "PAYROLL":
                    _f.ShowPayrollPop(ReferenceNo);
                    break;
                case "PAYMENT TO SUPPLIER":
                    _f.ShowPaymentToSupplierPop(ReferenceNo);
                    break;
                case "ESTORE PAYOUT":
                    _f.ShowEstorePayoutPop(ReferenceNo,TransactionType);
                    break;

                default:
                    _f.APV_NewTab(ReferenceNo);
                    break;
            }
            //_f.GLNewTab();
        }

        public void ShowPayment(string Reference)
        {
            this.Show();
            pnlPayment _Payment = new pnlPayment(this);
            pnlPaymentMaintenance _f = new pnlPaymentMaintenance(this);
            if (string.IsNullOrEmpty(Reference))
            {
                _Payment.Show_Payment_NewTab();
                return;
            }
            _f.Show_PaymentMaintenance_PostingNewTab(Reference);
        }

        public void ShowPaymentMaintenance()
        {
            this.Show();
            pnlPaymentMaintenance _f = new pnlPaymentMaintenance(this);
            _f.Show_PaymentMaintenance_NewTab();
        }

        public void ShowMaintenance()
        {
            this.Show();
            pnlMaintenance _f = new pnlMaintenance(this);
            _f.Show_Maintenance_NewTab();
        }

        public void ShowPDC()
        {
            this.Show();
            pnlPDC _f = new pnlPDC(this);
            _f.Show_PDC_NewTab();
        }

        public void ShowVendor()
        {
            this.Show();
            pnlVendor _f = new pnlVendor(this);
            _f.Show_Vendor_NewTab();
        }

        public void ShowCOA()
        {
            this.Show();
            pnlCOA _f = new pnlCOA(this);
            _f.Show_COA_NewTab();
        }

        public void ShowBankmaintenance()
        {
            this.Show();
            pnlPLIBankMaintMainPanel _f = new pnlPLIBankMaintMainPanel(this);
            _f.Show_Bank_NewTab();
        }

        public void ShowROP()
        {
            this.Show();

        }

    }
}
