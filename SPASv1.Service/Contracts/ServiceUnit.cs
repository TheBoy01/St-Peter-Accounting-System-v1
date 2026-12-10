using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace SPASv1.Service.Contracts
{
    public class ServiceUnit
    {
        private LogInService _LogInService;
        private COAService _COAService;
        private VendorService _VendorService;
        private PaymentRequestService _PaymentRequestService;
        private CollectionService _CollectionService;
        private AuthorizationService _AuthorizationService;
        private InvoiceService _InvoiceService;
        private CMDMService _CMDMService;
        private JVService _JVService;
        private PaymentService _PaymentService;
        private WitholdingTaxReportService _WitholdingTaxReportService;
        private GLService _GLService;
        private SIMPService _SIMPService;
        private MISPService _MISPService;
        private CustomerService _CustomerService;
        private PaymentMaintenanceService _PaymentMaintenanceService;
        private BankMaintenanceService _BankMaintenanceService;
        private BIRReportService _BIRReportService;
        private ChequeAssignService _ChequeAssignService;
        private TFWithdrawalRptService _APVSummaryReportService;
        private BankReconService _BankReconService;
        private ProductionService _ProductionService;

        public ServiceUnit()
        {

        }

        public ProductionService ProductionService
        {
            get
            {
                if (_ProductionService == null)
                {
                    _ProductionService = new ProductionService();
                }

                return _ProductionService;
            }
        }

        public BankReconService BankReconService
        {
            get
            {
                if (_BankReconService == null)
                {
                    _BankReconService = new BankReconService();
                }

                return _BankReconService;
            }
        }

        public TFWithdrawalRptService APVSummaryReportService
        {
            get
            {
                if (_APVSummaryReportService == null)
                {
                    _APVSummaryReportService = new TFWithdrawalRptService();
                }

                return _APVSummaryReportService;
            }
        }

        public ChequeAssignService ChequeAssignService
        {
            get
            {
                if (_ChequeAssignService == null)
                {
                    this._ChequeAssignService = new ChequeAssignService();
                }

                return _ChequeAssignService;
            }
        }

        public BIRReportService BIRReportService
        {
            get
            {
                if (_BIRReportService == null)
                {
                    this._BIRReportService = new BIRReportService();
                }

                return _BIRReportService;
            }
        }


        public BankMaintenanceService BankMaintenanceService
        {
            get
            {
                if (_BankMaintenanceService == null)
                {
                    this._BankMaintenanceService = new BankMaintenanceService();
                }

                return _BankMaintenanceService;
            }
        }

        public PaymentMaintenanceService PaymentMaintenanceService
        {
            get
            {
                if (_PaymentMaintenanceService == null)
                {
                    this._PaymentMaintenanceService = new PaymentMaintenanceService();
                }

                return _PaymentMaintenanceService;
            }
        }

        public CustomerService CustomerService
        {
            get
            {
                if (_CustomerService == null)
                {
                    this._CustomerService = new CustomerService();
                }

                return _CustomerService;
            }
        }

        public MISPService MISPService
        {
            get
            {
                if (_MISPService == null)
                {
                    this._MISPService = new MISPService();
                }
                return _MISPService;
            }
        }

        public SIMPService SIMPService
        {
            get
            {
                if (_SIMPService == null)
                {
                    this._SIMPService = new SIMPService();
                }

                return _SIMPService;
            }
        }

        public GLService GLService
        {
            get
            {
                if (_GLService == null)
                {
                    this._GLService = new GLService();
                }

                return _GLService;
            }
        }

        public WitholdingTaxReportService WitholdingTaxReportService
        {
            get
            {
                if (_WitholdingTaxReportService == null)
                {
                    this._WitholdingTaxReportService = new WitholdingTaxReportService();
                }

                return _WitholdingTaxReportService;
            }
        }

        public PaymentService PaymentService
        {
            get
            {
                if (_PaymentService == null)
                {
                    this._PaymentService = new PaymentService();
                }

                return _PaymentService;
            }
        }

        public JVService JVService
        {
            get
            {
                if (_JVService == null)
                {
                    this._JVService = new JVService();
                }

                return _JVService;
            }
        }

        public CMDMService CMDMService
        {
            get
            {
                if (_CMDMService == null)
                {
                    this._CMDMService = new CMDMService();
                }

                return _CMDMService;
            }
        }

        public InvoiceService InvoiceService
        {
            get
            {
                if (_InvoiceService == null)
                {
                    this._InvoiceService = new InvoiceService();
                }
                return _InvoiceService;
            }
        }

        public AuthorizationService AuthorizationService
        {
            get
            {
                if (_AuthorizationService == null)
                {
                    this._AuthorizationService = new AuthorizationService();
                }
                return _AuthorizationService;
            }
        }

        public CollectionService CollectionService
        {
            get
            {
                if (_CollectionService == null)
                {
                    this._CollectionService = new CollectionService();
                }
                return _CollectionService;
            }
        }

        public PaymentRequestService PaymentRequestService
        {
            get 
            {
                if (_PaymentRequestService == null)
                {
                    this._PaymentRequestService = new PaymentRequestService();
                }
                return _PaymentRequestService;
            }
        }

        public LogInService LogInService
        {
            get
            {
                if (_LogInService == null)
                {
                    this._LogInService = new LogInService();
                }
                return _LogInService;
            }
        }

        public COAService COAService
        {
            get
            {
                if (_COAService == null)
                {
                    this._COAService = new COAService();
                }
                return _COAService;

            }
        }

        public VendorService VendorService
        {
            get 
            {
                if (_VendorService == null)
                {
                    this._VendorService = new VendorService();
                }
                return _VendorService;
            }
        }

    }
}
