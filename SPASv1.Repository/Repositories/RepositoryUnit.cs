using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repositories.RefRepo;
using SPASv1.Repository.Repositories;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories.TblRepo;
using SPASv1.Domain.Models;

namespace SPASv1.Repository.Repositories
{
    public class RepositoryUnit
    {
        private RefGLOptionRepository _RefGLOptionRepository;
        private RefCompanyRepository _RefCompanyRepository;
        private RefBankRepository _RefBankRepository;
        private RefCMDMTypeRepository _RefCMDMTypeRepository;
        private RefCMDMAdvancesTypeRepository _RefCMDMAdvancesTypeRepository;
        private RefCMDMSettlementRepository _RefCMDMSettlementRepository;
        private RefJVSubClassRepository _RefJVSubClassRepository;
        private RefVendorRepository _RefVendorRepository;
        private RefAddressRepository _RefAddressRepository;
        private RefZipcodeRepository _RefZipcodeRepository;
        private RefPaymentRequestTypeRepository _RefPaymentRequestTypeRepository;
        private RefPaymentRequestStatusRepository _RefPaymentRequestStatusRepository;
        private RefDepartmentRepository _RefDepartmentRepository;
        private RefATCRepository _RefATCRepository;
        private RefATCTypeRepository _RefATCTypeRepository;
        private RefTypeRepository _RefTypeRepository;
        private RefCategoryRepository _RefCategoryRepository;
        private RefNormalBalanceRepository _RefNormalBalanceRepository;
        private RefInvoiceTypeRepository _RefInvoiceTypeRepository;
        private RefPaymentTypeRepository _RefPaymentTypeRepository;
        private RefAccountMapRepository _RefAccountMapRepository;
        private RefAccountingRptOutputRepository _RefAccountingRptOutputRepository;
        private RefBatchNoRepository _RefBatchNoRepository;
        private RefBankAccountRepository _RefBankAccountRepository;
        private RefBranchRepository _RefBranchRepository;
        private RefPaymentRequestPurposeRepository _RefPaymentRequestPurposeRepository;
        private RefCompanyMainRepository _RefCompanyMainRepository;
        private RefBankCurrencyRepository _RefBankCurrencyRepository;
        private RefBankBranchRepository _RefBankBranchRepository;
        private RefFundTypeRepository _RefFundTypeRepository;
        private RefSignatoriesRepository _RefSignatoriesRepository;
        private RefAPDeductionListRepository _RefAPDeductionListRepository;
        private RefAcctMapSetupRepository _RefAcctMapSetupRepository;
        private RefProdDocTypeRepository _RefProdDocTypeRepository;
        private RefProductionTypeRepository _RefProductionTypeRepository;
        private RefGLSourceTypeRepository _RefGLSourceTypeRepository;
        private RefGroupAccountRepository _RefGroupAccountRepository;


        private TblAttachmentRepository _TblAttachmentRepository;
        private TblUserRepository _TblUserRepository;
        private TblEmployeeRepository _TblEmployeeRepository;
        private TblCOARepository _TblCOARepository;
        private TblVendorRepository _TblVendorRepository;
        private TblVendorAddressRepository _TblVendorAddressRepository;
        private TblVendorATCRepository _TblVendorATCRepository;
        private TblVendorBankAccountRepository _TblVendorBankAccountRepository;
        private TblPaymentRequestHdrRepository _TblPaymentRequestHdrRepository;
        private TblPaymentRequestDtlRepository _TblPaymentRequestDtlRepository;
        private TblCMDMRepository _TblCMDMRepository;
        private TblJournalVoucherRepository _TblJournalVoucherRepository;
        private TblJVReversalRepository _TblJVReversalRepository;
        private TblDefaultEntryRepository _TblDefaultEntryRepository;
        private TblEntryRepository _TblEntryRepository;
        private TblHistoryRepository _TblHistoryRepository;

        private TblChartOfAccountsTerritoryRepository _TblChartOfAccountsTerritoryRepository;
        private TblChartOfAccountsDivisionRepository _TblChartOfAccountsDivisionRepository;
        private TblChartOfAccountsDepartmentRepository _TblChartOfAccountsDepartmentRepository;
        private TblProductionBatchRepository _TblProductionBatchRepository;
        private TblProductionHdrRepository _TblProductionHdrRepository;
        private TblProductionDtlRepository _TblProductionDtlRepository;
        private TblProdCollectionHdrRepository _TblProdCollectionHdrRepository;
        private TblProdCollectionDtlRepository _TblProdCollectionDtlRepository;
        private TblCollectionRepository _TblCollectionRepository;
        private TblCustomerRepository _TblCustomerRepository;
        private TblAuthorizationHdrRepository _TblAuthorizationHdrRepository;
        private TblCollectionHdrRepository _TblCollectionHdrRepository;
        private TblCollectionDtlRepository _TblCollectionDtlRepository;
        private TblInvoiceHdrRepository _TblInvoiceHdrRepository;
        private TblInvoiceDtlRepository _TblInvoiceDtlRepository;
        private TblGeneralLedgerRepository _TblGeneralLedgerRepository;
        private TblBatchUploadInvoiceHdrRepository _TblBatchUploadInvoiceHdrRepository;
        private TblPaymentHdrRepository _TblPaymentHdrRepository;
        private TblPaymentDtlRepository _TblPaymentDtlRepository;
        private TblAsignatoryRepository _TblAsignatoryRepository;
        private TblAuthorizeUserRepository _TblAuthorizeUserRepository;
        private TblCheckNameAuthorizationRepository _TblCheckNameAuthorizationRepository;
        private TblPrintedWitheldTaxRepository _TblPrintedWitheldTaxRepository;
        private TblMISPRepository _TblMISPRepository;

        private TblCarboncopyemailRepository _TblCarboncopyemailRepository;
        private TblCreditAdviceEmailRepository _TblCreditAdviceEmailRepository;
        private TblVendorContactRepository _TblVendorContactRepository;

        private TblPayrollHdrRepository _TblPayrollHdrRepository;
        private TblPayrollDtlRepository _TblPayrollDtlRepository;

        private TblInvoiceVendorAddressRepository _TblInvoiceVendorAddressRepository;

        private FileUploadRepository _FileUploadRepository;

        private TblUploadedPRBatchRepository _TblUploadedPRBatchRepository;

        private RefServerDateRepository _RefServerDateRepository;

        private VwDashboardRepository _VwDashboardRepository;
        private VwJournalVoucherRepository _VwJournalVoucherRepository;

        private TblTrialBalanceRepository _TblTrialBalanceRepository;
        private RefBalanceSheetHdrRepository _RefBalanceSheetHdrRepository;
        private RefBalanceSheetDtlRepository _RefBalanceSheetDtlRepository;
        private RefGroupCodeRepository _RefGroupCodeRepository;
        private RefIncomeStatementHdrRepository _RefIncomeStatementHdrRepository;
        private RefIncomeStatementDtlRepository _RefIncomeStatementDtlRepository;

        private RefBankReconColsRepository _RefBankReconColsRepository;

        private TblUserAccessRepository _TblUserAccessRepository;

        private TblPDCRepository _TblPDCRepository;
        private TblPrintedPaymentRepository _TblPrintedPaymentRepository;
        private TblUpdatedChequeNoRepository _TblUpdatedChequeNoRepository;
        private TblCSPHdrRepository _TblCSPHdrRepository;
        private TblCSPDtlRepository _TblCSPDtlRepository;

        private TblPrepaymentExpenseRepository _TblPrepaymentExpenseRepository;
        private TblDataSourceHdrRepository _TblDataSourceHdrRepository;

        private RefPNBInstapayBankRepository _RefPNBInstapayBankRepository;

        private TblAssignCheckRepository _TblAssignCheckRepository;

        private TblBankReconHdrRepository _TblBankReconHdrRepository;
        private TblBankReconDtlRepository _TblBankReconDtlRepository;

        private RefFreezeStateRepository _RefFreezeStateRepository;

        private TblOnEditingAPVRepository _TblOnEditingAPVRepository;
        private TblOnPostingAPVRepository _TblOnPostingAPVRepository;

        private TblChkHistoryRepository _TblChkHistoryRepository;

        private TblDatasourceDtlRepository _TblDatasourceDtlRepository;

        private TblCompanyAccessRepository _TblCompanyAccessRepository;
        private TblROPNoRepository _TblROPNoRepository;
        private TblAPIStatusRepository _TblAPIStatusRepository;
        private RefPREmailListRepository _RefPREmailListRepository;

        private TblRequestErrorRepository _TblRequestErrorRepository;

        private TblAdviseHistoryRepository _TblAdviseHistoryRepository;
        private RefBranchEmailRepository _RefBranchEmailRepository;
        private RefClassIDDescRepository _RefClassIDDescRepository;

        private RefPREmailNotifyRepository _RefPREmailNotifyRepository;

        private TblPREmailHistoryRepository _TblPREmailHistoryRepository;

        private RefaccountingDateRepository _RefaccountingDateRepository;
        private RefAccountingBooksRepository _RefAccountingBooksRepository;
        private RefAccountingRptTypeRepository _RefAccountingRptTypeRepository;

        private TblAPVBalanceRepository _TblAPVBalanceRepository;

        private TblSplitPaymentRepository _TblSplitPaymentRepository;

        private RefRptISBranchHdrRepository _RefRptISBranchHdrRepository;
        private RefRptISBranchDtlRepository _RefrptISBranchDtlRepository;
        private TblTrialBalance_ISBranchRepository _TblTrialBalance_ISBranchRepository;

        private refLifeplanDirectoryRepository _refLifeplanDirectoryRepository;
        private TblUnreconciledRepository _TblUnreconciledRepository;
        private RefReconClassIDRepository _RefReconClassIDRepository;
        private TblROPCheckRepository _TblROPCheckRepository;
        private RefUnsuccessfulCCRepository _RefUnsuccessfulCCRepository;
        private RefOutsideServerRepository _RefOutsideServerRepository;
        private TblUploadedCollectionReportRepository _TblUploadedCollectionReportRepository;
        private RefCOAPaymentRepository _RefCOAPaymentRepository;
        private RefModulePayTypeRepository _RefModulePayTypeRepository;
        private TblCheckTrackingRepository _TblCheckTrackingRepository;

        private RefISCombiAcctRepository _RefISCombiAcctRepository;
        private RefDisbursementAccountRepository _RefDisbursementAccountRepository;

        private RefBankAssignmentRepository _RefBankAssignmentRepository;
        private RefBankAssignClassIDRepository _RefBankAssignClassIDRepository;

        private TblDashboardAccessRepository _TblDashboardAccessRepository;

        private RefCSPCompDeductionRepository _RefCSPCompDeductionRepository;
        private TblCancellationRemarksRepository _TblCancellationRemarksRepository;
         
        public RepositoryUnit()
        {

        }

        #region Property

        public RefGroupAccountRepository RefGroupAccountRepository
        {
            get
            {
                if (_RefGroupAccountRepository == null)
                {
                    _RefGroupAccountRepository = new RefGroupAccountRepository();
                }

                return _RefGroupAccountRepository;
            }
        }


        public VwJournalVoucherRepository VwJournalVoucherRepository
        {
            get 
            {
                if (_VwJournalVoucherRepository == null)
                {
                    _VwJournalVoucherRepository = new VwJournalVoucherRepository();
                }
                return _VwJournalVoucherRepository;
            }
        }

        public RefCSPCompDeductionRepository RefCSPCompDeductionRepository
        {
            get
            {
                if (_RefCSPCompDeductionRepository == null)
                {
                    _RefCSPCompDeductionRepository = new RefCSPCompDeductionRepository();
                }
                return _RefCSPCompDeductionRepository;
            }
        }

        public TblDashboardAccessRepository TblDashboardAccessRepository
        {
            get
            {
                if (_TblDashboardAccessRepository == null)
                {
                    _TblDashboardAccessRepository = new TblDashboardAccessRepository();
                }
                return _TblDashboardAccessRepository;
            }
        }

        public RefBankAssignClassIDRepository RefBankAssignClassIDRepository
        {
            get
            {
                if (_RefBankAssignClassIDRepository == null)
                {
                    _RefBankAssignClassIDRepository = new RefBankAssignClassIDRepository();
                }
                return _RefBankAssignClassIDRepository;
            }
        }

        public RefBankAssignmentRepository RefBankAssignmentRepository
        {
            get
            {
                if (_RefBankAssignmentRepository == null)
                {
                    _RefBankAssignmentRepository = new RefBankAssignmentRepository();
                }
                return _RefBankAssignmentRepository;
            }
        }

        public RefDisbursementAccountRepository RefDisbursementAccountRepository
        {
            get
            {
                if (_RefDisbursementAccountRepository == null)
                {
                    _RefDisbursementAccountRepository = new RefDisbursementAccountRepository();
                }
                return _RefDisbursementAccountRepository;
            }
        }

        public RefAccountingRptOutputRepository RefAccountingRptOutputRepository
        {
            get
            {
                if (_RefAccountingRptOutputRepository == null)
                {
                    _RefAccountingRptOutputRepository = new RefAccountingRptOutputRepository();
                }

                return _RefAccountingRptOutputRepository;
            }
        }

        public RefISCombiAcctRepository RefISCombiAcctRepository
        {
            get 
            {
                if (_RefISCombiAcctRepository == null)
                {
                    _RefISCombiAcctRepository = new RefISCombiAcctRepository();
                }
                return _RefISCombiAcctRepository;
            }
        }

        public TblCheckTrackingRepository TblCheckTrackingRepository
        {
            get
            {
                if (_TblCheckTrackingRepository == null)
                {
                    _TblCheckTrackingRepository = new TblCheckTrackingRepository();
                }
                return _TblCheckTrackingRepository;
            }
        }

        public RefModulePayTypeRepository RefModulePayTypeRepository
        {
            get
            {
                if (_RefModulePayTypeRepository == null)
                {
                    _RefModulePayTypeRepository = new RefModulePayTypeRepository();
                }
                return _RefModulePayTypeRepository;
            }
        }

        public RefCOAPaymentRepository RefCOAPaymentRepository
        {
            get
            {
                if (_RefCOAPaymentRepository == null)
                {
                    _RefCOAPaymentRepository = new RefCOAPaymentRepository();
                }
                return _RefCOAPaymentRepository;
            }
        }

        public TblUploadedCollectionReportRepository TblUploadedCollectionReportRepository
        {
            get
            {
                if (_TblUploadedCollectionReportRepository == null)
                {
                    _TblUploadedCollectionReportRepository = new TblUploadedCollectionReportRepository();
                }
                return _TblUploadedCollectionReportRepository;
            }
        }

        public RefOutsideServerRepository RefOutsideServerRepository
        {
            get
            {
                if (_RefOutsideServerRepository == null)
                {
                    _RefOutsideServerRepository = new RefOutsideServerRepository();
                }
                return _RefOutsideServerRepository;
            }
        }

        public RefUnsuccessfulCCRepository RefUnsuccessfulCCRepository
        {
            get
            {
                if (_RefUnsuccessfulCCRepository == null)
                {
                    _RefUnsuccessfulCCRepository = new RefUnsuccessfulCCRepository();
                }
                return _RefUnsuccessfulCCRepository;
            }
        }

        public TblROPCheckRepository TblROPCheckRepository
        {
            get
            {
                if (_TblROPCheckRepository == null)
                {
                    _TblROPCheckRepository = new TblROPCheckRepository();
                }
                return _TblROPCheckRepository;
            }
        }

        public RefReconClassIDRepository RefReconClassIDRepository
        {
            get
            {
                if (_RefReconClassIDRepository == null)
                {
                    _RefReconClassIDRepository = new RefReconClassIDRepository();
                }

                return _RefReconClassIDRepository;
            }
        }

        public TblUnreconciledRepository TblUnreconciledRepository
        {
            get
            {
                if (_TblUnreconciledRepository == null)
                {
                    _TblUnreconciledRepository = new TblUnreconciledRepository();
                }

                return _TblUnreconciledRepository;
            }
        }

        public refLifeplanDirectoryRepository refLifeplanDirectoryRepository
        {
            get
            {
                if (_refLifeplanDirectoryRepository == null)
                {
                    _refLifeplanDirectoryRepository = new refLifeplanDirectoryRepository();
                }

                return _refLifeplanDirectoryRepository;
            }
        }

        public RefProdDocTypeRepository RefProdDocTypeRepository
        {
            get
            {
                if (_RefProdDocTypeRepository == null)
                {
                    _RefProdDocTypeRepository = new RefProdDocTypeRepository();
                }

                return _RefProdDocTypeRepository;
            }
        }

        public TblProductionBatchRepository TblProductionBatchRepository
        {
            get
            {
                if (_TblProductionBatchRepository == null)
                {
                    _TblProductionBatchRepository = new TblProductionBatchRepository();
                }

                return _TblProductionBatchRepository;
            }
        }

        public TblProductionHdrRepository TblProductionHdrRepository
        {
            get
            {
                if (_TblProductionHdrRepository == null)
                {
                    _TblProductionHdrRepository = new TblProductionHdrRepository();
                }

                return _TblProductionHdrRepository;
            }
        }

        public TblProductionDtlRepository TblProductionDtlRepository
        {
            get
            {
                if (_TblProductionDtlRepository == null)
                {
                    _TblProductionDtlRepository = new TblProductionDtlRepository();
                }

                return _TblProductionDtlRepository;
            }
        }

        public TblProdCollectionHdrRepository TblProdCollectionHdrRepository
        {
            get
            {
                if (_TblProdCollectionHdrRepository == null)
                {
                    _TblProdCollectionHdrRepository = new TblProdCollectionHdrRepository();
                }

                return _TblProdCollectionHdrRepository;
            }
        }

        public TblProdCollectionDtlRepository TblProdCollectionDtlRepository
        {
            get
            {
                if (_TblProdCollectionDtlRepository == null)
                {
                    _TblProdCollectionDtlRepository = new TblProdCollectionDtlRepository();
                }

                return _TblProdCollectionDtlRepository;
            }
        }

        public RefProductionTypeRepository RefProductionTypeRepository
        {
            get
            {
                if (_RefProductionTypeRepository == null)
                {
                   this._RefProductionTypeRepository = new RefProductionTypeRepository();
                }

                return _RefProductionTypeRepository;
            }
        }

        public TblTrialBalance_ISBranchRepository TblTrialBalance_ISBranchRepository
        {
            get
            {
                if (_TblTrialBalance_ISBranchRepository == null)
                {
                    this._TblTrialBalance_ISBranchRepository = new TblTrialBalance_ISBranchRepository();
                }
                return _TblTrialBalance_ISBranchRepository;
            }
        }

        public RefRptISBranchDtlRepository RefrptISBranchDtlRepository
        {
            get
            {
                if (_RefrptISBranchDtlRepository == null)
                {
                    this._RefrptISBranchDtlRepository = new RefRptISBranchDtlRepository();
                }

                return _RefrptISBranchDtlRepository;
            }
        }

        public RefRptISBranchHdrRepository RefRptISBranchHdrRepository
        {
            get
            {
                if (_RefRptISBranchHdrRepository == null)
                {
                    this._RefRptISBranchHdrRepository = new RefRptISBranchHdrRepository();
                }

                return _RefRptISBranchHdrRepository;
            }
        }

        public TblSplitPaymentRepository TblSplitPaymentRepository
        { 
            get
            {
                if (_TblSplitPaymentRepository == null)
                {
                    this._TblSplitPaymentRepository = new TblSplitPaymentRepository();
                }

                return _TblSplitPaymentRepository;
            }
        }

        public TblAPVBalanceRepository TblAPVBalanceRepository
        {
            get
            {
                if (_TblAPVBalanceRepository == null)
                {
                    this._TblAPVBalanceRepository = new TblAPVBalanceRepository();
                }

                return _TblAPVBalanceRepository;
            }
        }

        public RefGLOptionRepository RefGLOptionRepository
        {
            get
            {
                if (_RefGLOptionRepository == null)
                {
                    this._RefGLOptionRepository = new RefGLOptionRepository();
                }

                return _RefGLOptionRepository;
            }
        }

        public RefAccountingRptTypeRepository RefAccountingRptTypeRepository
        {
            get
            {
                if (_RefAccountingRptTypeRepository == null)
                {
                    this._RefAccountingRptTypeRepository = new RefAccountingRptTypeRepository();
                }

                return _RefAccountingRptTypeRepository;
            }
        }

        public RefAccountingBooksRepository RefAccountingBooksRepository
        {
            get
            {
                if (_RefAccountingBooksRepository == null)
                {
                    this._RefAccountingBooksRepository = new RefAccountingBooksRepository();
                }

                return _RefAccountingBooksRepository;
            }
        }

        public RefaccountingDateRepository RefaccountingDateRepository
        {
            get
            {
                if (_RefaccountingDateRepository == null)
                {
                    this._RefaccountingDateRepository = new RefaccountingDateRepository();
                }

                return _RefaccountingDateRepository;
            }
        }

        public TblPREmailHistoryRepository TblPREmailHistoryRepository
        {
            get
            {
                if (_TblPREmailHistoryRepository == null)
                {
                    this._TblPREmailHistoryRepository = new TblPREmailHistoryRepository();
                }

                return _TblPREmailHistoryRepository;
            }
        }

        public RefPREmailNotifyRepository RefPREmailNotifyRepository
        {
            get
            {
                if (_RefPREmailNotifyRepository == null)
                {
                    this._RefPREmailNotifyRepository = new RefPREmailNotifyRepository();
                }

                return _RefPREmailNotifyRepository;
            }
        }

        public TblAdviseHistoryRepository TblAdviseHistoryRepository
        {
            get
            {
                if (_TblAdviseHistoryRepository == null)
                {
                    this._TblAdviseHistoryRepository = new TblAdviseHistoryRepository();
                }

                return _TblAdviseHistoryRepository;
            }
        }

        public RefBranchEmailRepository RefBranchEmailRepository
        {
            get
            {
                if (_RefBranchEmailRepository == null)
                {
                    this._RefBranchEmailRepository = new RefBranchEmailRepository();
                }

                return _RefBranchEmailRepository;
            }
        }

        public RefClassIDDescRepository RefClassIDDescRepository
        {
            get
            {
                if (_RefClassIDDescRepository == null)
                {
                    this._RefClassIDDescRepository = new RefClassIDDescRepository();
                }

                return _RefClassIDDescRepository;
            }
        }

        public TblRequestErrorRepository TblRequestErrorRepository
        {
            get
            {
                if (_TblRequestErrorRepository == null)
                {
                    this._TblRequestErrorRepository = new TblRequestErrorRepository();
                }

                return _TblRequestErrorRepository;
            }
        }

        public RefPREmailListRepository RefPREmailListRepository
        {
            get
            {
                if (_RefPREmailListRepository == null)
                {
                    this._RefPREmailListRepository = new RefPREmailListRepository();
                }

                return _RefPREmailListRepository;
            }
        }

        public TblAPIStatusRepository TblAPIStatusRepository
        {
            get
            {
                if (_TblAPIStatusRepository == null)
                {
                    this._TblAPIStatusRepository = new TblAPIStatusRepository();
                }

                return _TblAPIStatusRepository;
            }
        }

        public TblROPNoRepository TblROPNoRepository
        {
            get
            {
                if (_TblROPNoRepository == null)
                {
                    this._TblROPNoRepository = new TblROPNoRepository();
                }

                return _TblROPNoRepository;
            }
        }

        public TblCompanyAccessRepository TblCompanyAccessRepository
        {
            get
            {
                if (_TblCompanyAccessRepository == null)
                {
                    this._TblCompanyAccessRepository = new TblCompanyAccessRepository();
                }

                return _TblCompanyAccessRepository;
            }
        }

        public TblDatasourceDtlRepository TblDatasourceDtlRepository
        {
            get
            {
                if (_TblDatasourceDtlRepository == null)
                {
                    this._TblDatasourceDtlRepository = new TblDatasourceDtlRepository();
                }

                return _TblDatasourceDtlRepository;
            }
        }

        public RefBankReconColsRepository RefBankReconColsRepository
        {
            get
            {
                if (_RefBankReconColsRepository == null)
                {
                    this._RefBankReconColsRepository = new RefBankReconColsRepository();
                }

                return _RefBankReconColsRepository;
            }
        }

        public TblChkHistoryRepository TblChkHistoryRepository
        {
            get
            {
                if (_TblChkHistoryRepository == null)
                {
                    this._TblChkHistoryRepository = new TblChkHistoryRepository();
                }

                return _TblChkHistoryRepository;
            }
        }

        public TblOnPostingAPVRepository TblOnPostingAPVRepository
        {
            get
            {
                if (_TblOnPostingAPVRepository == null)
                {
                    this._TblOnPostingAPVRepository = new TblOnPostingAPVRepository();
                }

                return _TblOnPostingAPVRepository;
            }
        }

        public TblOnEditingAPVRepository TblOnEditingAPVRepository
        {
            get
            {
                if (_TblOnEditingAPVRepository == null)
                {
                    this._TblOnEditingAPVRepository = new TblOnEditingAPVRepository();
                }

                return _TblOnEditingAPVRepository;
            }
        }

        public RefFreezeStateRepository RefFreezeStateRepository
        {
            get
            {
                if (_RefFreezeStateRepository == null)
                {
                    this._RefFreezeStateRepository = new RefFreezeStateRepository();
                }

                return _RefFreezeStateRepository;
            }
        }

        public TblBankReconHdrRepository TblBankReconHdrRepository
        {
            get
            {
                if (_TblBankReconHdrRepository == null)
                {
                    this._TblBankReconHdrRepository = new TblBankReconHdrRepository();
                }

                return _TblBankReconHdrRepository;
            }
        }

        public TblBankReconDtlRepository TblBankReconDtlRepository
        {
            get
            {
                if (_TblBankReconDtlRepository == null)
                {
                    this._TblBankReconDtlRepository = new TblBankReconDtlRepository();
                }

                return _TblBankReconDtlRepository;
            }
        }

        public TblAssignCheckRepository TblAssignCheckRepository
        {
            get
            {
                if (_TblAssignCheckRepository == null)
                {
                    this._TblAssignCheckRepository = new TblAssignCheckRepository();
                }

                return _TblAssignCheckRepository;
            }
        }

        public RefPNBInstapayBankRepository RefPNBInstapayBankRepository
        {
            get
            {
                if (_RefPNBInstapayBankRepository == null)
                {
                    this._RefPNBInstapayBankRepository = new RefPNBInstapayBankRepository();
                }

                return _RefPNBInstapayBankRepository;
            }
        }

        public TblDataSourceHdrRepository TblDataSourceHdrRepository
        {
            get
            {
                if (_TblDataSourceHdrRepository == null)
                {
                    this._TblDataSourceHdrRepository = new TblDataSourceHdrRepository();
                }

                return _TblDataSourceHdrRepository;
            }
        }

        public TblPrepaymentExpenseRepository TblPrepaymentExpenseRepository
        {
            get
            {
                if (_TblPrepaymentExpenseRepository == null)
                {
                    this._TblPrepaymentExpenseRepository = new TblPrepaymentExpenseRepository();
                }

                return _TblPrepaymentExpenseRepository;
            }
        }

        public TblCSPDtlRepository TblCSPDtlRepository
        {
            get
            {
                if (_TblCSPDtlRepository == null)
                {
                    this._TblCSPDtlRepository = new TblCSPDtlRepository();
                }

                return _TblCSPDtlRepository;
            }
        }

        public TblCSPHdrRepository TblCSPHdrRepository
        {
            get
            {
                if (_TblCSPHdrRepository == null)
                {
                    this._TblCSPHdrRepository = new TblCSPHdrRepository();
                }

                return _TblCSPHdrRepository;
            }
        }

        public TblUpdatedChequeNoRepository TblUpdatedChequeNoRepository
        {
            get
            {
                if (_TblUpdatedChequeNoRepository == null)
                {
                    this._TblUpdatedChequeNoRepository = new TblUpdatedChequeNoRepository();
                }

                return _TblUpdatedChequeNoRepository;
            }
        }

        public TblPrintedPaymentRepository TblPrintedPaymentRepository
        {
            get
            {
                if (_TblPrintedPaymentRepository == null)
                {
                    this._TblPrintedPaymentRepository = new TblPrintedPaymentRepository();
                }

                return _TblPrintedPaymentRepository;
            }
        }

        public TblPDCRepository TblPDCRepository
        {
            get
            {
                if (_TblPDCRepository == null)
                {
                    this._TblPDCRepository = new TblPDCRepository();
                }

                return _TblPDCRepository;
            }
        }

        public TblInvoiceVendorAddressRepository TblInvoiceVendorAddressRepository
        {
            get
            {
                if (_TblInvoiceVendorAddressRepository == null)
                {
                    this._TblInvoiceVendorAddressRepository = new TblInvoiceVendorAddressRepository();
                }

                return _TblInvoiceVendorAddressRepository;
            }
        }

        public TblUserAccessRepository TblUserAccessRepository
        {
            get
            {
                if (_TblUserAccessRepository == null)
                {
                    this._TblUserAccessRepository = new TblUserAccessRepository();
                }

                return _TblUserAccessRepository;
            }
        }

        public RefIncomeStatementDtlRepository RefIncomeStatementDtlRepository
        {
            get
            {
                if (_RefIncomeStatementDtlRepository == null)
                {
                    this._RefIncomeStatementDtlRepository = new RefIncomeStatementDtlRepository();
                }

                return _RefIncomeStatementDtlRepository;
            }
        }

        public RefIncomeStatementHdrRepository RefIncomeStatementHdrRepository
        {
            get
            {
                if (_RefIncomeStatementHdrRepository == null)
                {
                    this._RefIncomeStatementHdrRepository = new RefIncomeStatementHdrRepository();
                }

                return _RefIncomeStatementHdrRepository;
            }
        }


        public RefGroupCodeRepository RefGroupCodeRepository
        {
            get
            {
                if (_RefGroupCodeRepository == null)
                {
                    this._RefGroupCodeRepository = new RefGroupCodeRepository();
                }

                return _RefGroupCodeRepository;
            }
        }

        public RefBalanceSheetDtlRepository RefBalanceSheetDtlRepository
        {
            get
            {
                if (_RefBalanceSheetDtlRepository == null)
                {
                    this._RefBalanceSheetDtlRepository = new RefBalanceSheetDtlRepository();
                }

                return _RefBalanceSheetDtlRepository;
            }
        }

        public RefBalanceSheetHdrRepository RefBalanceSheetHdrRepository
        {
            get
            {
                if (_RefBalanceSheetHdrRepository == null)
                {
                    this._RefBalanceSheetHdrRepository = new RefBalanceSheetHdrRepository();
                }

                return _RefBalanceSheetHdrRepository;
            }
        }

        public TblTrialBalanceRepository TblTrialBalanceRepository
        {
            get
            {
                if (_TblTrialBalanceRepository == null)
                {
                    this._TblTrialBalanceRepository = new TblTrialBalanceRepository();
                }

                return _TblTrialBalanceRepository;
            }
        }

        public VwDashboardRepository VwDashboardRepository
        {
            get
            {
                if (_VwDashboardRepository == null)
                {
                    this._VwDashboardRepository = new VwDashboardRepository();
                }

                return _VwDashboardRepository;
            }
        }

        public RefServerDateRepository RefServerDateRepository
        {
            get
            {
                if (_RefServerDateRepository == null)
                {
                    this._RefServerDateRepository = new RefServerDateRepository();
                }

                return _RefServerDateRepository;
            }
        }

        public TblUploadedPRBatchRepository TblUploadedPRBatchRepository
        {
            get
            {
                if (_TblUploadedPRBatchRepository == null)
                {
                    this._TblUploadedPRBatchRepository = new TblUploadedPRBatchRepository();
                }

                return _TblUploadedPRBatchRepository;
            }
        }

        public RefAPDeductionListRepository RefAPDeductionListRepository
        {
            get
            {
                if (_RefAPDeductionListRepository == null)
                {
                    this._RefAPDeductionListRepository = new RefAPDeductionListRepository();
                }

                return _RefAPDeductionListRepository;
            }
        }

        public TblPayrollDtlRepository TblPayrollDtlRepository
        {
            get
            {
                if (_TblPayrollDtlRepository == null)
                {
                    this._TblPayrollDtlRepository = new TblPayrollDtlRepository();
                }

                return _TblPayrollDtlRepository;
            }
        }

        public TblPayrollHdrRepository TblPayrollHdrRepository
        {
            get
            {
                if (_TblPayrollHdrRepository == null)
                {
                    this._TblPayrollHdrRepository = new TblPayrollHdrRepository();
                }

                return _TblPayrollHdrRepository;
            }
        }

        public RefSignatoriesRepository RefSignatoriesRepository
        {
            get
            {
                if (_RefSignatoriesRepository == null)
                {
                    this._RefSignatoriesRepository = new RefSignatoriesRepository();
                }

                return _RefSignatoriesRepository;
            }
        }

        public RefFundTypeRepository RefFundTypeRepository
        {
            get
            {
                if (_RefFundTypeRepository == null)
                {
                    this._RefFundTypeRepository = new RefFundTypeRepository();
                }

                return _RefFundTypeRepository;
            }
        }

        public RefBankBranchRepository RefBankBranchRepository
        {
            get
            {
                if (_RefBankBranchRepository == null)
                {
                    this._RefBankBranchRepository = new RefBankBranchRepository();
                }

                return _RefBankBranchRepository;
            }
        }

        public RefBankCurrencyRepository RefBankCurrencyRepository
        {
            get
            {
                if (_RefBankCurrencyRepository == null)
                {
                    this._RefBankCurrencyRepository = new RefBankCurrencyRepository();
                }

                return _RefBankCurrencyRepository;
            }
        }

        public TblVendorContactRepository TblVendorContactRepository
        {
            get
            {
                if (_TblVendorContactRepository == null)
                {
                    this._TblVendorContactRepository = new TblVendorContactRepository();
                }

                return _TblVendorContactRepository;
            }
        }

        public TblCreditAdviceEmailRepository TblCreditAdviceEmailRepository
        {
            get
            {
                if (_TblCreditAdviceEmailRepository == null)
                {
                    this._TblCreditAdviceEmailRepository = new TblCreditAdviceEmailRepository();
                }

                return _TblCreditAdviceEmailRepository;
            }
        }

        public TblCarboncopyemailRepository TblCarboncopyemailRepository
        {
            get
            {
                if (_TblCarboncopyemailRepository == null)
                {
                    this._TblCarboncopyemailRepository = new TblCarboncopyemailRepository();
                }

                return _TblCarboncopyemailRepository;
            }
        }

        public TblDefaultEntryRepository TblDefaultEntryRepository
        {
            get
            {
                if (_TblDefaultEntryRepository == null)
                {
                    this._TblDefaultEntryRepository = new TblDefaultEntryRepository();
                }

                return _TblDefaultEntryRepository;
            }
        }

        public RefCompanyMainRepository RefCompanyMainRepository
        {
            get
            {
                if (_RefCompanyMainRepository == null)
                {
                    this._RefCompanyMainRepository = new RefCompanyMainRepository();
                }

                return _RefCompanyMainRepository;
            }
        }

        public RefAcctMapSetupRepository RefAcctMapSetupRepository
        {
            get
            {
                if (_RefAcctMapSetupRepository == null)
                {
                    this._RefAcctMapSetupRepository = new RefAcctMapSetupRepository();
                }

                return _RefAcctMapSetupRepository;
            }
        }


        public RefGLSourceTypeRepository RefGLSourceTypeRepository
        {
            get
            {
                if (_RefGLSourceTypeRepository == null)
                {
                    this._RefGLSourceTypeRepository = new RefGLSourceTypeRepository();
                }

                return _RefGLSourceTypeRepository;
            }
        }


        public TblCustomerRepository TblCustomer
        {
            get
            {
                if (_TblCustomerRepository == null)
                {
                    this._TblCustomerRepository = new TblCustomerRepository();
                }

                return _TblCustomerRepository;
            }
        }

        public TblMISPRepository TblMISPRepository
        {
            get
            {
                if (_TblMISPRepository == null)
                {
                    this._TblMISPRepository = new TblMISPRepository();
                }
                return _TblMISPRepository;
            }
        }

        public TblPrintedWitheldTaxRepository TblPrintedWitheldTaxRepository
        {
            get
            {
                if (_TblPrintedWitheldTaxRepository == null)
                {
                    this._TblPrintedWitheldTaxRepository = new TblPrintedWitheldTaxRepository();
                }
                return _TblPrintedWitheldTaxRepository;
            }
        }

        public TblCheckNameAuthorizationRepository TblCheckNameAuthorizationRepository
        {
            get
            {
                if (_TblCheckNameAuthorizationRepository == null)
                {
                    this._TblCheckNameAuthorizationRepository = new TblCheckNameAuthorizationRepository();
                }
                return _TblCheckNameAuthorizationRepository;
            }
        }

        public TblAuthorizeUserRepository TblAuthorizeUserRepository
        {
            get
            {
                if (_TblAuthorizeUserRepository == null)
                {
                    this._TblAuthorizeUserRepository = new TblAuthorizeUserRepository();
                }

                return _TblAuthorizeUserRepository;
            }
        }

        public TblAsignatoryRepository TblAsignatoryRepository
        {
            get
            {
                if (_TblAsignatoryRepository == null)
                {
                    this._TblAsignatoryRepository = new TblAsignatoryRepository();
                }

                return _TblAsignatoryRepository;
            }
        }

        public RefPaymentRequestPurposeRepository RefPaymentRequestPurposeRepository
        {
            get
            {
                if (_RefPaymentRequestPurposeRepository == null)
                {
                    this._RefPaymentRequestPurposeRepository = new RefPaymentRequestPurposeRepository();
                }

                return _RefPaymentRequestPurposeRepository;
            }
        }

        public TblJVReversalRepository TblJVReversalRepository
        {
            get
            {
                if (_TblJVReversalRepository == null)
                {
                    this._TblJVReversalRepository = new TblJVReversalRepository();
                }

                return _TblJVReversalRepository;
            }
        }

        public TblAttachmentRepository TblAttachmentRepository
        {
            get
            {
                if (_TblAttachmentRepository == null)
                {
                    this._TblAttachmentRepository = new TblAttachmentRepository();
                }

                return _TblAttachmentRepository;
            }
        }

        public TblHistoryRepository TblHistoryRepository
        {
            get
            {
                if (_TblHistoryRepository == null) 
                {
                    this._TblHistoryRepository = new TblHistoryRepository();
                }

                return _TblHistoryRepository;
            }
        }

        public TblPaymentDtlRepository TblPaymentDtlRepository
        {
            get
            {
                if (_TblPaymentDtlRepository == null)
                {
                    this._TblPaymentDtlRepository = new TblPaymentDtlRepository();
                }

                return _TblPaymentDtlRepository;
            }
        }

        public TblPaymentHdrRepository TblPaymentHdrRepository
        {
            get
            {
                if (_TblPaymentHdrRepository == null)
                {
                    this._TblPaymentHdrRepository = new TblPaymentHdrRepository();
                }

                return _TblPaymentHdrRepository;
            }
        }

        public TblEntryRepository TblEntryRepository
        {
            get
            {
                if (_TblEntryRepository == null)
                {
                    this._TblEntryRepository = new TblEntryRepository();
                }

                return _TblEntryRepository;
            }
        }

        public TblBatchUploadInvoiceHdrRepository TblBatchUploadInvoiceHdrRepository
        {
            get
            {
                if (_TblBatchUploadInvoiceHdrRepository == null)
                {
                    this._TblBatchUploadInvoiceHdrRepository = new TblBatchUploadInvoiceHdrRepository();
                }

                return _TblBatchUploadInvoiceHdrRepository;
            }
        }

        public RefBranchRepository RefBranchRepository
        {
            get
            {
                if (_RefBranchRepository == null)
                {
                    this._RefBranchRepository = new RefBranchRepository();
                }

                return _RefBranchRepository;
            }
        }

        public TblJournalVoucherRepository TblJournalVoucherRepository
        {
            get
            {
                if (_TblJournalVoucherRepository == null)
                {
                    this._TblJournalVoucherRepository = new TblJournalVoucherRepository();
                }

                return _TblJournalVoucherRepository;
            }
        }

        public RefJVSubClassRepository RefJVSubClassRepository
        {
            get
            {
                if (_RefJVSubClassRepository == null)
                {
                    this._RefJVSubClassRepository = new RefJVSubClassRepository();
                }

                return _RefJVSubClassRepository;
            }
        }

        public RefCMDMTypeRepository RefCMDMTypeRepository
        {
            get
            {
                if (_RefCMDMTypeRepository == null)
                {
                    this._RefCMDMTypeRepository = new RefCMDMTypeRepository();
                }

                return _RefCMDMTypeRepository;
            }
        }

        public RefCMDMAdvancesTypeRepository RefCMDMAdvancesTypeRepository
        {
            get
            {
                if (_RefCMDMAdvancesTypeRepository == null)
                {
                    this._RefCMDMAdvancesTypeRepository = new RefCMDMAdvancesTypeRepository();
                }

                return _RefCMDMAdvancesTypeRepository;
            }
        }

        public RefCMDMSettlementRepository RefCMDMSettlementRepository
        {
            get
            {
                if (_RefCMDMSettlementRepository == null)
                {
                    this._RefCMDMSettlementRepository = new RefCMDMSettlementRepository();
                }

                return _RefCMDMSettlementRepository;
            }
        }

        public TblCMDMRepository TblCMDMRepository
        {
            get
            {
                if (_TblCMDMRepository == null)
                {
                    this._TblCMDMRepository = new TblCMDMRepository();
                }

                return _TblCMDMRepository;
            }
        }

        public RefBankAccountRepository RefBankAccountRepository
        {
            get
            {
                if (_RefBankAccountRepository == null)
                {
                    this._RefBankAccountRepository = new RefBankAccountRepository();
                }
                return _RefBankAccountRepository;
            }
        }

        public TblGeneralLedgerRepository TblGeneralLedgerRepository
        {
            get
            {
                if (_TblGeneralLedgerRepository == null)
                {
                    this._TblGeneralLedgerRepository = new TblGeneralLedgerRepository();
                }
                return _TblGeneralLedgerRepository;
            }
        }

        public FileUploadRepository FileUploadRepository
        {
            get
            {
                if (_FileUploadRepository == null)
                {
                    this._FileUploadRepository = new FileUploadRepository();
                }
                return _FileUploadRepository;
            }
        }

        public TblInvoiceDtlRepository TblInvoiceDtlRepository
        {
            get
            {
                if (_TblInvoiceDtlRepository == null)
                {
                    this._TblInvoiceDtlRepository = new TblInvoiceDtlRepository();
                }
                return _TblInvoiceDtlRepository;
            }
        }

        public TblInvoiceHdrRepository TblInvoiceHdrRepository
        {
            get
            {
                if (_TblInvoiceHdrRepository == null)
                {
                    this._TblInvoiceHdrRepository = new TblInvoiceHdrRepository();
                }
                return _TblInvoiceHdrRepository;
            }
        }

        public RefAccountMapRepository RefAccountMapRepository
        {
            get
            {
                if (_RefAccountMapRepository == null)
                {
                    this._RefAccountMapRepository = new RefAccountMapRepository();
                }
                return _RefAccountMapRepository;
            }
        }

        public RefInvoiceTypeRepository RefInvoiceTypeRepository
        {
            get
            {
                if (_RefInvoiceTypeRepository == null)
                {
                    this._RefInvoiceTypeRepository = new RefInvoiceTypeRepository();
                }
                return _RefInvoiceTypeRepository;
            }
        }

        public RefPaymentTypeRepository RefPaymentTypeRepository
        {
            get
            {
                if (_RefPaymentTypeRepository == null)
                {
                    this._RefPaymentTypeRepository = new RefPaymentTypeRepository();
                }
                return _RefPaymentTypeRepository;
            }
        }

        public TblCollectionDtlRepository TblCollectionDtlRepository
        {
            get
            {
                if (_TblCollectionDtlRepository == null)
                {
                    this._TblCollectionDtlRepository = new TblCollectionDtlRepository();
                }
                return _TblCollectionDtlRepository;
            }
        }


        public RefBatchNoRepository RefBatchNoRepository
        {
            get
            {
                if (_RefBatchNoRepository == null)
                {
                    this._RefBatchNoRepository = new RefBatchNoRepository();
                }
                return _RefBatchNoRepository;
            }
        }


        public TblAuthorizationHdrRepository TblAuthorizationHdrRepository
        {
            get
            {
                if (_TblAuthorizationHdrRepository == null)
                {
                    this._TblAuthorizationHdrRepository = new TblAuthorizationHdrRepository();
                }
                return _TblAuthorizationHdrRepository;
            }
        }


        public TblCollectionHdrRepository TblCollectionHdrRepository
        {
            get
            {
                if (_TblCollectionHdrRepository == null)
                {
                    this._TblCollectionHdrRepository = new TblCollectionHdrRepository();
                }
                return _TblCollectionHdrRepository;
            }
        }


        public RefNormalBalanceRepository RefNormalBalanceRepository
        {
            get
            {
                if (_RefNormalBalanceRepository == null)
                {
                    this._RefNormalBalanceRepository = new RefNormalBalanceRepository();
                }
                return _RefNormalBalanceRepository;
            }
        }

        public RefCategoryRepository RefCategoryRepository
        {
            get
            {
                if (_RefCategoryRepository == null)
                {
                    this._RefCategoryRepository = new RefCategoryRepository();
                }
                return _RefCategoryRepository;
            }
        }

        public RefTypeRepository RefTypeRepository
        {
            get
            {
                if (_RefTypeRepository == null)
                {
                    this._RefTypeRepository = new RefTypeRepository();
                }
                return _RefTypeRepository;
            }
        }

        public TblChartOfAccountsDepartmentRepository TblChartOfAccountsDepartmentRepository
        {
            get
            {
                if (_TblChartOfAccountsDepartmentRepository == null)
                {
                    this._TblChartOfAccountsDepartmentRepository = new TblChartOfAccountsDepartmentRepository();
                }
                return _TblChartOfAccountsDepartmentRepository;
            }
        }

        public TblChartOfAccountsDivisionRepository TblChartOfAccountsDivisionRepository
        {
            get
            {
                if (_TblChartOfAccountsDivisionRepository == null)
                {
                    this._TblChartOfAccountsDivisionRepository = new TblChartOfAccountsDivisionRepository();
                }
                return _TblChartOfAccountsDivisionRepository;
            }
        }

        public TblChartOfAccountsTerritoryRepository TblChartOfAccountsTerritoryRepository
        {
            get
            {
                if (_TblChartOfAccountsTerritoryRepository == null)
                {
                    this._TblChartOfAccountsTerritoryRepository = new TblChartOfAccountsTerritoryRepository();
                }
                return _TblChartOfAccountsTerritoryRepository;
            }
        }

        public RefATCTypeRepository RefATCTypeRepository
        {
            get
            {
                if (_RefATCTypeRepository == null)
                {
                    this._RefATCTypeRepository = new RefATCTypeRepository();
                }
                return _RefATCTypeRepository;
            }
        }

        public RefATCRepository RefATCRepository
        {
            get
            {
                if (_RefATCRepository == null)
                {
                    this._RefATCRepository = new RefATCRepository();
                }
                return _RefATCRepository;
            }
        }


        public TblCollectionRepository TblCollectionRepository
        {
            get
            {
                if (_TblCollectionRepository == null)
                {
                    this._TblCollectionRepository = new TblCollectionRepository();
                }
                return _TblCollectionRepository;
            }
        }


        public RefPaymentRequestStatusRepository RefPaymentRequestStatusRepository
        {
            get
            {
                if (_RefPaymentRequestStatusRepository == null)
                {
                    this._RefPaymentRequestStatusRepository = new RefPaymentRequestStatusRepository();
                }
                return _RefPaymentRequestStatusRepository;
            }
        }

        public TblPaymentRequestDtlRepository TblPaymentRequestDtlRepository
        {
            get
            {
                if (_TblPaymentRequestDtlRepository == null)
                {
                    this._TblPaymentRequestDtlRepository = new TblPaymentRequestDtlRepository();
                }
                return _TblPaymentRequestDtlRepository;
            }
        }

        public TblPaymentRequestHdrRepository TblPaymentRequestHdrRepository
        {
            get
            {
                if (_TblPaymentRequestHdrRepository == null)
                {
                    this._TblPaymentRequestHdrRepository = new TblPaymentRequestHdrRepository();
                }
                return _TblPaymentRequestHdrRepository;
            }
        }

        public RefDepartmentRepository RefDepartmentRepository
        {
            get
            {
                if (_RefDepartmentRepository == null)
                {
                    this._RefDepartmentRepository = new RefDepartmentRepository();
                }
                return _RefDepartmentRepository;
            }
        }

        public RefPaymentRequestTypeRepository RefPaymentRequestTypeRepository
        {
            get
            {
                if (_RefPaymentRequestTypeRepository == null)
                {
                    this._RefPaymentRequestTypeRepository = new RefPaymentRequestTypeRepository();
                }
                return _RefPaymentRequestTypeRepository;
            }
        }

        public TblEmployeeRepository TblEmployeeRepository
        {
            get
            {
                if (_TblEmployeeRepository == null)
                {
                    this._TblEmployeeRepository = new TblEmployeeRepository();
                }
                return _TblEmployeeRepository;
            }
        }
        public TblUserRepository TblUserRepository
        {
            get
            {
                if (_TblUserRepository == null)
                {
                    this._TblUserRepository = new TblUserRepository();
                }
                return _TblUserRepository;
            }
        }

        public RefCompanyRepository RefCompanyRepository
        {
            get
            {
                if (_RefCompanyRepository == null)
                {
                    this._RefCompanyRepository = new RefCompanyRepository();
                }
                return _RefCompanyRepository;
            }
        }
        public TblCOARepository TblCOARepository
        {
            get
            {
                if (_TblCOARepository == null)
                {
                    this._TblCOARepository = new TblCOARepository();
                }
                return _TblCOARepository;
            }
        }
        public TblVendorRepository TblVendorRepository
        {
            get
            {
                if (_TblVendorRepository == null)
                {
                    this._TblVendorRepository = new TblVendorRepository();
                }
                return _TblVendorRepository;
            }
        }
        public RefBankRepository RefBankRepository
        {
            get
            {
                if (_RefBankRepository == null)
                {
                    this._RefBankRepository = new RefBankRepository();
                }
                return _RefBankRepository;
            }
        }
        public RefVendorRepository RefVendorRepository
        {
            get
            {
                if (_RefVendorRepository == null)
                {
                    this._RefVendorRepository = new RefVendorRepository();
                }
                return _RefVendorRepository;
            }
        }
        public RefAddressRepository RefAddressRepository
        {
            get
            {
                if (_RefAddressRepository == null)
                {
                    this._RefAddressRepository = new RefAddressRepository();
                }
                return _RefAddressRepository;
            }
        }
        public RefZipcodeRepository RefZipcodeRepository
        {
            get
            {
                if (_RefZipcodeRepository == null)
                {
                    this._RefZipcodeRepository = new RefZipcodeRepository();
                }
                return _RefZipcodeRepository;
            }
        }

        public TblVendorAddressRepository TblVendorAddressRepository
        {
            get
            {
                if (_TblVendorAddressRepository == null)
                {
                    this._TblVendorAddressRepository = new TblVendorAddressRepository();
                }
                return _TblVendorAddressRepository;
            }
        }

        public TblVendorATCRepository TblVendorATCRepository
        {
            get
            {
                if (_TblVendorATCRepository == null)
                {
                    this._TblVendorATCRepository = new TblVendorATCRepository();
                }
                return _TblVendorATCRepository;
            }
        }

        public TblVendorBankAccountRepository TblVendorBankAccountRepository
        {
            get
            {
                if (_TblVendorBankAccountRepository == null)
                {
                    this._TblVendorBankAccountRepository = new TblVendorBankAccountRepository();
                }
                return _TblVendorBankAccountRepository;
            }
        }

        public TblCancellationRemarksRepository TblCancellationRemarksRepository
        {
            get
            {
                if (_TblCancellationRemarksRepository == null)
                {
                    this._TblCancellationRemarksRepository = new TblCancellationRemarksRepository();
                }
                return _TblCancellationRemarksRepository;
            }
        }
         

        #endregion
         
        //public void TblVendorATCRepository(string VendorID)
        //{
        //    throw new NotImplementedException();
        //}
       
    }
}
