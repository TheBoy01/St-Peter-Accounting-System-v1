using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using SPASv1.Domain.Models;
using System.Data.Entity.Infrastructure;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Context
{
    public class DBContext :DbContext
    {
        public DBContext()
        {
        }

        public DbSet<RefModulePayType> RefModulePayType { get; set; }
        public DbSet<TblAttachment> TblAttachment { get; set; }
        public DbSet<TblChartOfAccounts> TblChartOfAccounts { get; set; }
        public DbSet<TblChartOfAccountsTerritory> TblChartOfAccountsTerritory { get; set; }
        public DbSet<TblChartOfAccountsDivision> TblChartOfAccountsDivision { get; set; }
        public DbSet<TblChartOfAccountsDepartment> TblChartOfAccountsDepartment { get; set; }
        public DbSet<TblVendor> TblVendor { get; set; }
        public DbSet<TblVendorAddress> TblVendorAddress { get; set; }
        public DbSet<TblVendorBankAccount> TblVendorBankAccount { get; set; }
        public DbSet<RefCompany> RefCompany { get; set; }
        public DbSet<RefCategory> RefCategory { get; set; }
        public DbSet<RefBankAcctType> RefBankAcctType { get; set; }
        public DbSet<RefBank> RefBank { get; set; }
        //public DbSet<RefBankCurrency> RefBankCurrency { get; set; }
        public DbSet<RefSignatories> RefSignatories { get; set; }
        public DbSet<RefGLOption> RefGLOption { get; set; }
        public DbSet<RefGLOption_COA> RefGLOption_COA { get; set; }
        public DbSet<RefGLOption_SourceType> RefGLOption_SourceType { get; set; }
        public DbSet<RefGLOption_Output> RefGLOption_Output { get; set; }
        public DbSet<RefProductionType> RefProductionType { get; set; }
        public DbSet<RefProdDocType> RefProdDocType { get; set; }
        //public DbSet<RefBranch> RefBranch { get; set; }
        public DbSet<TblPaymentRequestHdr> TblPaymentRequestHdr { get; set; }
        public DbSet<TblPaymentRequestDtl> TblPaymentRequestDtl { get; set; }
        public DbSet<RefPaymentRequestType> RefPaymentRequestType { get; set; }
        public DbSet<RefGLSourceType> RefGLSourceType { get; set; }
        public DbSet<TblCMDM> TblCMDM { get; set; }
        public DbSet<TblDefaultEntry> TblDefaultEntry { get; set; }
        public DbSet<TblHistory> TblHistory { get; set; }
        public DbSet<TblJournalVoucher> TblJournalVoucher { get; set; }
        public DbSet<TblJVReversal> TblJVReversal { get; set; }
        public DbSet<TblEntry> TblEntry { get; set; }
        public DbSet<TblBatchUploadInvoiceHdr> TblBatchUploadInvoiceHdr { get; set; }
        public DbSet<TblCheckNameAuthorization> TblCheckNameAuthorization { get; set; }
        public DbSet<TblCustomer> TblCustomer { get; set; }
        public DbSet<TblCollection> TblCollection { get; set; }
        public DbSet<TblAuthorizationHdr> TblAuthorizationHdr { get; set; }
        public DbSet<TblInvoiceHdr> TblInvoiceHdr { get; set; }
        public DbSet<TblInvoiceDtl> TblInvoiceDtl { get; set; }
        public DbSet<tblPaymentHdr> tblPaymentHdr { get; set; }
        public DbSet<TblMISP> TblMISP { get; set; }

        public DbSet<RefBatchNo> RefBatchNo { get; set; }
        public DbSet<TblCollectionDtl> TblCollectionDtl { get; set; }
        public DbSet<TblCollectionHdr> TblCollectionHdr { get; set; }
        public DbSet<TblProductionBatch> TblProductionBatch { get; set; }
        public DbSet<TblProductionHdr> TblProductionHdr { get; set; }
        public DbSet<TblProductionDtl> TblProductionDtl { get; set; }
        public DbSet<TblProdCollectionHdr> TblProdCollectionHdr { get; set; }
        public DbSet<TblProdCollectionDtl> TblProdCollectionDtl { get; set; }
        public DbSet<TblGeneralLedger> TblGeneralLedger { get; set; }

        public DbSet<TblCarboncopyemail> TblCarboncopyemail { get; set; }
        public DbSet<TblCreditAdviceEmail> TblCreditAdviceEmail { get; set; }
        public DbSet<TblVendorContact> TblVendorContact { get; set; }
        public DbSet<TblPayrollHdr> TblPayrollHdr { get; set; }
        public DbSet<TblCSPHdr> TblCSPHdr { get; set; }
        public DbSet<TblCSPDtl> TblCSPDtl { get; set; }

        public DbSet<TblInvoiceVendorAddress> TblInvoiceVendorAddress { get; set; }

        public DbSet<TblPDC> TblPDC { get; set; }

        public DbSet<TblPrintedPayment> TblPrintedPayment { get; set; }
        public DbSet<TblPrepaymentExpense> TblPrepaymentExpense { get; set; }

        public DbSet<TblDataSourceHdr> TblDataSourceHdr { get; set; }
        public DbSet<TblAssignCheck> TblAssignCheck { get; set; }

        public DbSet<TblBankReconHdr> TblBankReconHdr { get; set; }
        public DbSet<TblBankReconDtl> TblBankRecon { get; set; }

        public DbSet<TblChkHistory> TblChkHistory { get; set; }

        public DbSet<RefBankReconCols> RefBankReconCols { get; set; }
        public DbSet<TblROPNo> TblROPNo { get; set; }
        public DbSet<TblAPIStatus> TblAPIStatus { get; set; }
        public DbSet<RefPREmailList> RefPREmailList { get; set; }
        public DbSet<TblRequestError> TblRequestError { get; set; }
        public DbSet<TblAdviseHistory> TblAdviseHistory { get; set; }

        public DbSet<RefBranchEmail> RefBranchEmail { get; set; }
        public DbSet<RefClassIDDesc> RefClassIDDesc { get; set; }

        public DbSet<TblPREmailHistory> TblPREmailHistory { get; set; }

        public DbSet<RefAccountingBooks> RefAccountingBooks { get; set; }
        public DbSet<RefaccountingDate> RefaccountingDate { get; set; }
        public DbSet<RefAccountingRptType> RefAccountingRptType { get; set; }

        public DbSet<TblAPVBalance> TblAPVBalance { get; set; }

        public DbSet<TblSplitPayment> TblSplitPayment { get; set; }
        public DbSet<TblUnreconciled> TblUnreconciled { get; set; }

        public DbSet<RefReconClassID> RefReconClassID { get; set; }
        public DbSet<RefUnsuccessfulCC> RefUnsuccessfulCC { get; set; }

        public DbSet<TblUploadedCollectionReport> TblUploadedCollectionReport { get; set; }
        public DbSet<TblCheckTracking> TblCheckTracking { get; set; }
        //public DbSet<TblUpdatedChequeNo> TblUpdatedChequeNo { get; set; }

        //public DbSet<TblPrintedWitheldTax> TblPrintedWitheldTax { get; set; }
        //public DbSet<RefCompany> RefCompany { get; set; }

        public DbSet<vw_Production> vw_Production { get; set; }
        public DbSet<vw_ProdCollection> vw_ProdCollection { get; set; }
        public DbSet<vw_JournalVoucher> vw_JournalVoucher { get; set; }

        public DbSet<RefISCombiAcct> RefISCombiAcct { get; set; }

        public DbSet<RefCSPCompDeduction> RefCSPCompDeduction { get; set; }
        //public DbSet<RefQADetails> RefQADetails { get; set; }

        public DbSet<vw_JVHistory> vw_JVHistory { get; set; }
        public DbSet<vw_CMDM> vw_CMDM { get; set; }
        public DbSet<vw_GroupAccount> vw_GroupAccount { get; set; }

        public DbSet<RefGroupAccount> RefGroupAccount { get; set; }
        public DbSet<RefGroupAccountType> RefGroupAccountType { get; set; }

        public DbSet<TblCancellationRemarks> TblCancellationRemarks { get; set; }

        //public DbSet<RefQADetails> RefQADetails { get; set; }


        protected override void OnModelCreating(DbModelBuilder dbmodelBuilder)
        {
            Database.SetInitializer<DBContext>(null);
            base.OnModelCreating(dbmodelBuilder);
            dbmodelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            
            dbmodelBuilder.Entity<TblDashboardAccess>().HasKey(t => new { t.TrxType });
            dbmodelBuilder.Entity<RefModulePayType>().HasKey(t => new { t.RequestType });
            dbmodelBuilder.Entity<TblUploadedCollectionReport>().HasKey(t => new { t.PaymentNo });
            dbmodelBuilder.Entity<RefProdDocType>().HasKey(t => new { t.DocumentID });
            dbmodelBuilder.Entity<RefProductionType>().HasKey(t => new { t.ProdID });
            dbmodelBuilder.Entity<RefGLOption>().HasKey(t => new { t.TemplateCode });
            dbmodelBuilder.Entity<RefGLOption_COA>().HasKey(t => new { t.TemplateCode, t.AccountCode, t.AccountDesc });
            dbmodelBuilder.Entity<RefGLOption_SourceType>().HasKey(t => new { t.TemplateCode, t.SourceType, t.Description });
            dbmodelBuilder.Entity<RefGLOption_Output>().HasKey(t => new { t.TemplateCode, t.GLColumn });
            dbmodelBuilder.Entity<TblRequestError>().HasKey(t => new { t.ReferenceNo });
            dbmodelBuilder.Entity<RefPREmailList>().HasKey(t => new { t.Email });
            dbmodelBuilder.Entity<TblBankReconDtl>().HasKey(t => new { t.BankReconNo });
            dbmodelBuilder.Entity<TblCustomer>().HasKey(t => new { t.CustomerID });
            dbmodelBuilder.Entity<TblCheckNameAuthorization>().HasKey(t => new { t.AuthNo });
            dbmodelBuilder.Entity<TblAttachment>().HasKey(t => new { t.Filename });
            dbmodelBuilder.Entity<TblChartOfAccounts>().HasKey(t => new { t.AccountCode });
            dbmodelBuilder.Entity<TblChartOfAccountsTerritory>().HasKey(t => new { t.AccountCode });
            dbmodelBuilder.Entity<TblChartOfAccountsDivision>().HasKey(t => new { t.AccountCode });
            dbmodelBuilder.Entity<TblChartOfAccountsDepartment>().HasKey(t => new { t.AccountCode });
            dbmodelBuilder.Entity<TblVendor>().HasKey(t => new { t.VendorID });
            dbmodelBuilder.Entity<TblVendorAddress>().HasKey(t => new { t.AddressID });
            dbmodelBuilder.Entity<TblVendorATC>().HasKey(t => new {t.VendorID,t.ATC});
            dbmodelBuilder.Entity<TblVendorBankAccount>().HasKey(t => new {t.VendorBankID});
            dbmodelBuilder.Entity<TblVendorBankAccount>().HasKey(t => new { t.VendorID });
            dbmodelBuilder.Entity<TblPaymentRequestHdr>().HasKey(t => new { t.RequestNo });
            dbmodelBuilder.Entity<TblPaymentRequestDtl>().HasKey(t => new { t.RequestDtlNo });
            dbmodelBuilder.Entity<TblAuthorizationHdr>().HasKey(t => new { t.RefNo });
            dbmodelBuilder.Entity<TblCollection>().HasKey(t => new { t.Idx });
            dbmodelBuilder.Entity<TblCollectionHdr>().HasKey(t => new { t.RefNo });
            dbmodelBuilder.Entity<TblCollectionDtl>().HasKey(t => new { t.DetailID });
            dbmodelBuilder.Entity<TblInvoiceHdr>().HasKey(t => new { t.InvoiceNo });
            dbmodelBuilder.Entity<TblInvoiceDtl>().HasKey(t => new { t.InvoiceDtlNo });
            dbmodelBuilder.Entity<tblPaymentHdr>().HasKey(t => new { t.PaymentNumber });
            dbmodelBuilder.Entity<tblPaymentDtl>().HasKey(t => new { t.PaymentDtlNo });
            dbmodelBuilder.Entity<tblPaymentDtl>().HasKey(t => new { t.PaymentNumber });
            dbmodelBuilder.Entity<TblCMDM>().HasKey(t => new { t.CMDMNo });
            dbmodelBuilder.Entity<TblDefaultEntry>().HasKey(t => new { t.DfltCode });
            dbmodelBuilder.Entity<TblJournalVoucher>().HasKey(t => new { t.JVNo });
            dbmodelBuilder.Entity<TblJVReversal>().HasKey(t => new { t.JVNo });
            dbmodelBuilder.Entity<TblEntry>().HasKey(t => new { t.EntryID });
            dbmodelBuilder.Entity<TblHistory>().HasKey(t => new { t.HistoryID });
            dbmodelBuilder.Entity<RefGLSourceType>().HasKey(t => new { t.SourceType });
            dbmodelBuilder.Entity<RefPaymentRequestType>().HasKey(t => new { t.RequestType });
            dbmodelBuilder.Entity<RefCompany>().HasKey(t => new { t.CompanyCode });
            dbmodelBuilder.Entity<RefCategory>().HasKey(t => new { t.Category });
            dbmodelBuilder.Entity<RefBankAcctType>().HasKey(t => new { t.AcctType });
            dbmodelBuilder.Entity<RefBank>().HasKey(t => new { t.BankCode });
            dbmodelBuilder.Entity<RefBatchNo>().HasKey(t => new { t.SourceDoc, t.ReportYear });
            //dbmodelBuilder.Entity<RefBranch>().HasKey(t => new { t.BranchCode });
            dbmodelBuilder.Entity<RefSignatories>().HasKey(t => new { t.ReportName });
            dbmodelBuilder.Entity<TblProductionBatch>().HasKey(t => new { t.BatchID });
            dbmodelBuilder.Entity<TblProductionHdr>().HasKey(t => new { t.ReferenceNo });
            dbmodelBuilder.Entity<TblProductionDtl>().HasKey(t => new { t.EntryID });
            dbmodelBuilder.Entity<TblProdCollectionHdr>().HasKey(t => new { t.ReferenceNo });
            dbmodelBuilder.Entity<TblProdCollectionDtl>().HasKey(t => new { t.EntryID });


            dbmodelBuilder.Entity<TblProdCollectionHdr>().Property(x => x.Amount).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblProdCollectionDtl>().Property(x => x.Debit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblProdCollectionDtl>().Property(x => x.Credit).HasPrecision(18, 4);

            dbmodelBuilder.Entity<TblCollectionDtl>().Property(x => x.Debit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblCollectionDtl>().Property(x => x.Credit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblCollection>().Property(x => x.Debit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblCollection>().Property(x => x.Credit).HasPrecision(18, 4); 
            dbmodelBuilder.Entity<TblInvoiceHdr>().Property(x => x.AmountDue).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblInvoiceHdr>().Property(x => x.Disbursement).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblInvoiceDtl>().Property(x => x.Credit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblInvoiceDtl>().Property(x => x.Debit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<tblPaymentHdr>().Property(x => x.PaymentAmount).HasPrecision(18, 4);
            dbmodelBuilder.Entity<tblPaymentDtl>().Property(x => x.Debit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<tblPaymentDtl>().Property(x => x.Credit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblCollectionDtl>().Property(x => x.Debit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblCollectionDtl>().Property(x => x.Debit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblCSPHdr>().Property(x => x.AmountDue).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblCSPDtl>().Property(x => x.Credit).HasPrecision(18, 4);
            dbmodelBuilder.Entity<TblCSPDtl>().Property(x => x.Debit).HasPrecision(18, 4);

            dbmodelBuilder.Entity<TblBatchUploadInvoiceHdr>().HasKey(t => new { t.BatchNo });
            dbmodelBuilder.Entity<TblBatchUploadInvoiceHdr>().HasKey(t => new { t.InvoiceNo });
            dbmodelBuilder.Entity<TblGeneralLedger>().HasKey(t => new { t.JournalNo });
            dbmodelBuilder.Entity<tblPaymentHdr>().HasKey(t => new { t.PaymentNumber });
            dbmodelBuilder.Entity<TblMISP>().HasKey(t => new { t.MasterInvoiceNo });
            dbmodelBuilder.Entity<TblMISP>().HasKey(t => new { t.InvoiceNo });
            dbmodelBuilder.Entity<TblPDC>().HasKey(t => new { t.PaymentNumber });

            dbmodelBuilder.Entity<TblCarboncopyemail>().HasKey(t => new { t.Email });
            dbmodelBuilder.Entity<TblCreditAdviceEmail>().HasKey(t => new { t.Email_User });
            dbmodelBuilder.Entity<TblVendorContact>().HasKey(t => new { t.VendorID });
            dbmodelBuilder.Entity<TblVendorContact>().HasKey(t => new { t.Vendor_EmailAddress });
            dbmodelBuilder.Entity<TblVendorContact>().HasKey(t => new { t.Vendor_ContactNo });
            dbmodelBuilder.Entity<TblPayrollHdr>().HasKey(t => new { t.PayrollNo });
            dbmodelBuilder.Entity<TblCSPHdr>().HasKey(t => new { t.BillingNo });
            dbmodelBuilder.Entity<TblCSPDtl>().HasKey(t => new { t.Idx });
            dbmodelBuilder.Entity<RefAPDeductionList>().HasKey(t => new { t.AccountCode });

            dbmodelBuilder.Entity<TblInvoiceVendorAddress>().HasKey(t => new { t.InvoiceNo });
            dbmodelBuilder.Entity<TblPrintedPayment>().HasKey(t => new { t.PaymentNumber });
            dbmodelBuilder.Entity<TblPrepaymentExpense>().HasKey(t => new { t.APVNo });

            dbmodelBuilder.Entity<TblDataSourceHdr>().HasKey(t => new { t.BatchName });
            dbmodelBuilder.Entity<TblDataSourceHdr>().HasKey(t => new { t.ReferenceNo });

            dbmodelBuilder.Entity<RefPNBInstapayBank>().HasKey(t => new { t.BankValue });
            dbmodelBuilder.Entity<TblAssignCheck>().HasKey(t => new { t.ControlNo});

            dbmodelBuilder.Entity<TblBankReconHdr>().HasKey(t => new { t.BankReconNo});
            dbmodelBuilder.Entity<TblBankReconDtl>().HasKey(t => new { t.BankReconNo });
            dbmodelBuilder.Entity<TblBankReconDtl>().HasKey(t => new { t.CheckNo });

            dbmodelBuilder.Entity<TblChkHistory>().HasKey(t => new { t.ChkHistoryID });

            dbmodelBuilder.Entity<RefBankReconCols>().HasKey(t => new { t.BankCode });
            dbmodelBuilder.Entity<TblROPNo>().HasKey(t => new { t.ROPReferenceNo});
            dbmodelBuilder.Entity<TblROPNo>().HasKey(t => new { t.ROPNo });
            dbmodelBuilder.Entity<TblAPIStatus>().HasKey(t => new { t.ROPReferenceNo });
            dbmodelBuilder.Entity<TblAPIStatus>().HasKey(t => new { t.RopNo });

            dbmodelBuilder.Entity<TblAdviseHistory>().HasKey(t => new { t.Idx });

            dbmodelBuilder.Entity<RefBranchEmail>().HasKey(t => new { t.BranchCode });
            dbmodelBuilder.Entity<RefClassIDDesc>().HasKey(t => new { t.ClassID });

            dbmodelBuilder.Entity<TblPREmailHistory>().HasKey(t => new { t.Idx });

            dbmodelBuilder.Entity<RefaccountingDate>().HasKey(t => new { t.TrxDateName});
            dbmodelBuilder.Entity<RefAccountingBooks>().HasKey(t => new { t.BookTypeID });
            dbmodelBuilder.Entity<RefAccountingRptType>().HasKey(t => new { t.Idx });

            dbmodelBuilder.Entity<TblAPVBalance>().HasKey(t => new { t.APVNo });

            dbmodelBuilder.Entity<TblSplitPayment>().HasKey(t => new { t.Idx });
            dbmodelBuilder.Entity<TblUnreconciled>().HasKey(t => new { t.BankReconNo });

            dbmodelBuilder.Entity<RefReconClassID>().HasKey(t => new { t.RequestType });
            dbmodelBuilder.Entity<RefUnsuccessfulCC>().HasKey(t => new { t.Email });
            dbmodelBuilder.Entity<vw_Production>().HasKey(t => new { t.ReferenceNo });
            dbmodelBuilder.Entity<vw_ProdCollection>().HasKey(t => new { t.ReferenceNo });
            dbmodelBuilder.Entity<vw_JournalVoucher>().HasKey(t => new { t.JVNo });

            dbmodelBuilder.Entity<TblCheckTracking>().HasKey(t => new { t.PaymentNo });
            dbmodelBuilder.Entity<RefISCombiAcct>().HasKey(t => new { t.Idx });

            dbmodelBuilder.Entity<RefCSPCompDeduction>().HasKey(t => new { t.CompanyCode });
            dbmodelBuilder.Entity<vw_JVHistory>().HasKey(t => new { t.HistoryID });
            dbmodelBuilder.Entity<vw_CMDM>().HasKey(t => new { t.CMDMNo }); 
            dbmodelBuilder.Entity<vw_GroupAccount>().HasKey(t => new { t.AccountCode });

            dbmodelBuilder.Entity<RefGroupAccount>().HasKey(t => new { t.GrpCode, t.GrpType });
            dbmodelBuilder.Entity<RefGroupAccountType>().HasKey(t => new { t.Idx });

            dbmodelBuilder.Entity<RefBankAssignment>().HasKey(t => new { t.AccountNo });
            dbmodelBuilder.Entity<RefBankAssignment>().HasKey(t => new { t.DeptCode });

            dbmodelBuilder.Entity<TblCancellationRemarks>().HasKey(t => new { t.Idx });
            //dbmodelBuilder.Entity<TblUpdatedChequeNo>()
            //.HasNoKey()
            //.ToView("StudentView");
            //dbmodelBuilder.Entity<RefQADetails>().HasKey(t => new { t.Idx });
        }
    }
}
