using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Threading;
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblPaymentHdrRepository : IRepository<tblPaymentHdr>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<tblPaymentHdr> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblPaymentHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<tblPaymentHdr>();
        }

        #endregion

        public void GetInterval()
        {
            sb = new StringBuilder();
            int Interval = 0;
            sb.Append("exec sp_GetInterval");
            using (_compContext = new DBContext())
            {
                Interval = _compContext.Database.SqlQuery<int>(sb.ToString()).SingleOrDefault();
            }
            Thread.Sleep(Interval);
        }

        public string GenerateBatchNo()
        {
            string YearMonth = "BN" + DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");
            //Get Interval para maiwasan ang same Key
            //GetInterval();
            //end of interval

            sb = new StringBuilder();
            sb.Append("select top 1 right(BatchNo,4) as NewBatchNo from tblPaymentHdr where left(BatchNo,7)= '" + YearMonth + "' order by NewBatchNo desc;");
            string latestBatchNo = string.Empty;


            using (_compContext = new DBContext())
            {
                latestBatchNo = _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestBatchNo != null) //meron data
            {
                int NewBatchNo = int.Parse(latestBatchNo) + 1;
                return YearMonth + "-" + NewBatchNo.ToString().PadLeft(4, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "0001";
            }
        }

        public string GeneratePaymentNo()
        {
            //Get Interval para maiwasan ang same Key
            //GetInterval();
            //end of interval

            //string YearMonth = DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            // UNCOMMENT THIS TO MAKE GENERATE OF PAYMENT NUMBER MAGING 10 CHARS
            //string PaymentVoucher = "PV";

            //sb = new StringBuilder();
            //sb.Append("select top 1 right(PaymentNumber,8) as NewPaymentNo from tblPaymentHdr where left(PaymentNumber,2)= '" + PaymentVoucher + "' order by NewPaymentNo desc;");
            ////sb.Append("select top 1 right(PaymentNumber,8) as NewPaymentNo from tblPaymentHdr where left(PaymentNumber,2)= '" + PaymentVoucher + "' and LEN(PaymentNumber) >=14 order by NewPaymentNo desc;");
            //string latestBatchNo = string.Empty;

            //using (_compContext = new DBContext())
            //{
            //    latestBatchNo = _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            //}

            //if (latestBatchNo != null) //meron data
            //{
            //    int NewBatchNo = int.Parse(latestBatchNo) + 1;
            //    //return YearMonth + "-" + NewBatchNo.ToString().PadLeft(6, '0');
            //    return PaymentVoucher + NewBatchNo.ToString().PadLeft(8, '0');
            //}
            //else //wala
            //{
            //    //return YearMonth + "-" + "000001";
            //    return PaymentVoucher + "00000001";
            //}

            //string PaymentVoucher = "";

            sb = new StringBuilder();
            //sb.Append("select top 1 right(PaymentNumber,10) as NewPaymentNo from tblPaymentHdr where left(PaymentNumber,2)= '" + PaymentVoucher + "' and LEN(PaymentNumber)>=14 order by NewPaymentNo desc;");
            sb.Append("select top 1 right(PaymentNumber,10) as NewPaymentNo from tblPaymentHdr order by NewPaymentNo desc;");

            string latestBatchNo = string.Empty;

            using (_compContext = new DBContext())
            {
                latestBatchNo = _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestBatchNo != null) //meron data
            {
                int NewBatchNo = int.Parse(latestBatchNo.Replace("PV", "")) + 1;
                //return YearMonth + "-" + NewBatchNo.ToString().PadLeft(6, '0');
                return NewBatchNo.ToString().PadLeft(10, '0');
            }
            else //wala
            {
                //return YearMonth + "-" + "000001";
                return "0000000001";
            }
        }

        public void Create(tblPaymentHdr entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public tblPaymentHdr Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public void Update(tblPaymentHdr entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public void CreateCVPaymentHdr(DateTime CheckDate, string _BatchNo,
                                ref string _PaymentNo, string _EmpCode, string _InvoiceNo, string _CIBCheckNo)
        {
            bool _Created = false;
            while (!_Created)
            {
                try
                {
                    _PaymentNo = string.Empty;
                    _PaymentNo = GeneratePaymentNo();
                    sb = new StringBuilder();
                    sb.Append("exec sp_CreatePaymentHdr '" + CheckDate + "','" + _BatchNo + "','" + _PaymentNo + "','" + _EmpCode + "','" + _InvoiceNo + "', '" + _CIBCheckNo + "'");

                    using (var _context = new DBContext())
                    {
                        _context.Database.ExecuteSqlCommand(sb.ToString());
                    }
                    _Created = true;
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("Violation of PRIMARY KEY"))
                    {
                        continue;
                    }
                    throw ex;
                }
            }
        }

        public IList<qryPaymentsList> GetPaymentList(qryPaymentMaintenanceCriteria _qryPaymentMaintenanceCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentsListForPosting '" + _qryPaymentMaintenanceCriteria.StarDate + "','" + _qryPaymentMaintenanceCriteria.EndDate + "','" + _qryPaymentMaintenanceCriteria.FOP + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentsList>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentsList> GetPaymentList_MISP(qryPaymentMaintenanceCriteria _qryPaymentMaintenanceCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentsListForPosting_MISP '" + _qryPaymentMaintenanceCriteria.StarDate + "','" + _qryPaymentMaintenanceCriteria.EndDate + "','" + _qryPaymentMaintenanceCriteria.PaymentNo + "','" + _qryPaymentMaintenanceCriteria.FOP + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentsList>(sb.ToString()).ToList();
            }
        }

        public void UpdateIsPrinted(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Update TblPaymentHdr set IsPrinted=1 where PaymentNumber='" + PaymentNumber + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public List<qryPaymentsListByBatch> readPaymentListByBatch()
        {
            sb = new StringBuilder();
            sb.Append("select ");
            sb.Append("a.BatchNo, ");
            sb.Append("count(a.PaymentNumber) as TotalNoOfTransactions, ");
            sb.Append("sum(a.paymentamount) TotalAmount ");
            sb.Append("from ");
            sb.Append("TblPaymentHdr a ");
            sb.Append("where a.PaymentStatus='PAID' ");
            sb.Append("group by ");
            sb.Append("a.batchno");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentsListByBatch>(sb.ToString()).ToList();
            }
        }

        public List<qryPaymentsList> readPaymentsList()
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentsListWithPymntType");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentsList>(sb.ToString()).ToList();
            }
        }

        public List<qryPaymentsList> MISP_readPaymentsList()
        {
            sb = new StringBuilder();
            sb.Append("exec sp_MISP_GetPaymentsListForPosting");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentsList>(sb.ToString()).ToList();
            }
        }

        public string GetPaymentNo(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("select b.PaymentNumber from  TblInvoiceHdr a ");
            sb.Append("inner join tblpaymenthdr b on a.InvoiceNo=b.InvoiceNo ");
            sb.Append("where a.ReferenceNo='" + RequestNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<string> GetPaymentNoListByBatchNo(string BatchNo)
        {
            sb = new StringBuilder();
            sb.Append("select PaymentNumber from tblpaymenthdr where BatchNo='" + BatchNo + "' and PaymentStatus='PAID'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public IList<qryIssuedChequeList> GetICList()
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetIssuedChequeList");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryIssuedChequeList>(sb.ToString()).ToList();
            }
        }

        public string CheckPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentNumber from TblPaymentHdr where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckPaymentNo_TrackingNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 PaymentNumber from TblPaymentHdr where PaymentNumber like '%" + PaymentNo + "%' order by PaymentNumber desc ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckPaymentStatByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentStatus from TblPaymentHdr where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateCheckNoByPaymentNumber(string PaymentNo, string CheckNo, string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("Update tblPaymentHdr set CheckNo='" + CheckNo + "' where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public List<string> ReadPaymentBatchNoList()
        {
            sb = new StringBuilder();
            sb.Append("select distinct BatchNo from TblPaymentHdr where PaymentStatus='PAID'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public string GetTop1AuditUserByBatchNo(string BatchNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 AuditUser from TblPaymentHdr where BatchNo='" + BatchNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public DateTime GetTop1AuditDateByBatchNo(string BatchNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 AuditDate from TblPaymentHdr where BatchNo='" + BatchNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }

        public void SIMP_CreatePaymentHdr(string _BatchNo, string _PaymentNo, string _EmpCode, string _InvoiceNo, string _NewCheckName, DateTime _PaymentDate, string _VendorID, decimal AmountDue)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_SIMP_CreatePaymentHdr '" + _BatchNo + "','" + _PaymentNo + "','" + _EmpCode + "','" + _InvoiceNo + "','" + _NewCheckName.Replace("'", "''") + "','" + _PaymentDate + "','" + _VendorID + "','" + AmountDue + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string CheckPaymentNoByInvoiceNo(string invoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 PaymentNumber from tblPaymentHdr where InvoiceNo='" + invoiceNo + "' and PaymentStatus != 'VOID' order by AuditDate desc");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<string> GetPaymentNoListByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentNumber from tblPaymentHdr where InvoiceNo='" + InvoiceNo + "' and PaymentStatus != 'VOID' order by AuditDate desc");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentPrintingList> GetMISP_PaymentList(qryPaymentPrinting _qryPaymentPrinting, DateTime _PaymentDate)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_Get_MISP_PaymentList_Printing '" + _qryPaymentPrinting.FormOfPayment + "','" + _PaymentDate + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentPrintingList>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentTypeBankAccounts> GetPrintingTOP_ByDate_MISP(DateTime PaymentDate)
        {
            sb = new StringBuilder();
            //sb.Append("exec sp_Get_MISP_PaymentList_Printing '" + PaymentDate + "'");
            sb.Append("select ");
            sb.Append("distinct  ");
            sb.Append("e.PaymentDesc + ' - ' + (select c.BankCode + ':' + RIGHT(c.AccountNo,3) + ':' + d.BranchDesc from RefBankAccount c ");
            sb.Append("INNER JOIN refbankbranch d on c.BranchCode=d.BranchCode where c.AccountNo=a.AccountNo and c.PaymentType=e.PaymentDesc )as [PaymentType],  ");
            sb.Append("c.AccountNo  ");
            sb.Append("from TblPaymentHdr a ");
            sb.Append("Inner join TblInvoiceHdr b on  b.InvoiceNo=(select top 1 InvoiceNo from TblMISP where MasterInvoiceNo=a.InvoiceNo) ");
            sb.Append("Inner join RefBankAccount c on a.AccountNo=c.AccountNo  ");
            sb.Append("Inner join RefBankBranch d on c.BranchCode=d.BranchCode  ");
            sb.Append("Inner Join RefPaymentType e on b.PaymentType = e.PaymentID  ");
            sb.Append("where ");
            sb.Append("CAST(a.PaymentDate as Date)= '" + PaymentDate + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentTypeBankAccounts>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentTypeBankAccounts> GetPrintingTOP_ByDate(DateTime PaymentDate)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentPrinting_TOPandBatchNo '" + PaymentDate + "'");
            //sb.Append("select  distinct ");
            //sb.Append("PaymentType.PaymentDesc + ' - ' + BankACcount.BankCode + ':' + right(Payment.AccountNo,3) ");
            //sb.Append("+ ':' + BankBranch.BranchDesc  as [PaymentType], ");
            //sb.Append("BankACcount.AccountNo ");
            //sb.Append("from TblPaymentHdr Payment ");
            //sb.Append("Inner Join TblVendor Payee on Payment.VendorID=Payee.VendorID ");
            //sb.Append("Left Join TblInvoiceHdr APV on APV.InvoiceNo=(select top 1 InvoiceNo from TblMISP where MasterInvoiceNo=Payment.InvoiceNo) ");
            //sb.Append("OR APV.InvoiceNo=Payment.InvoiceNo ");
            //sb.Append("Inner join RefBankAccount BankACcount on Payment.AccountNo=BankACcount.AccountNo  ");
            //sb.Append("Inner join RefBankBranch BankBranch on BankACcount.BranchCode=BankBranch.BranchCode  ");
            //sb.Append("Inner Join RefPaymentType PaymentType on APV.PaymentType = PaymentType.PaymentID ");
            //sb.Append("where ");
            //sb.Append("CAST(Payment.PaymentDate as Date)= '" + PaymentDate + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentTypeBankAccounts>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentTypeBankAccounts> GetFOPListByDate(qryPaymentMaintenanceCriteria qryPaymentMaintenanceCriteria)
        {
            sb = new StringBuilder();
            //sb.Append("exec sp_Get_MISP_PaymentList_Printing '" + PaymentDate + "'");
            //sb.Append("select  distinct e.PaymentDesc + ' - ' ");
            //sb.Append("+ (select c.BankCode + ':' + RIGHT(c.AccountNo,3) + ':' + d.BranchDesc ");
            //sb.Append("from RefBankAccount c INNER JOIN refbankbranch d on c.BranchCode=d.BranchCode where c.AccountNo=a.AccountNo ");
            //sb.Append("and c.PaymentType=e.PaymentDesc )as [PaymentType], ");
            //sb.Append("c.AccountNo ");
            //sb.Append("from ");
            //sb.Append("TblPaymentHdr a ");
            //sb.Append("Inner join ");
            //sb.Append("TblInvoiceHdr b on a.InvoiceNo=b.InvoiceNo ");
            //sb.Append("Inner join ");
            //sb.Append("RefBankAccount c on a.AccountNo=c.AccountNo ");
            //sb.Append("Inner join ");
            //sb.Append("RefBankBranch d on c.BranchCode=d.BranchCode ");
            //sb.Append("Inner Join ");
            //sb.Append("RefPaymentType e on b.PaymentType = e.PaymentID ");
            sb.Append("select  distinct ");
            sb.Append("PaymentType.PaymentDesc + ' - ' + BankACcount.BankCode + ':' + right(Payment.AccountNo,3) ");
            sb.Append("+ ':' + BankBranch.BranchDesc  as [PaymentType], ");
            sb.Append("BankACcount.AccountNo ");
            sb.Append("from TblPaymentHdr Payment ");
            sb.Append("Inner Join TblVendor Payee on Payment.VendorID=Payee.VendorID ");
            sb.Append("Left Join TblInvoiceHdr APV on APV.InvoiceNo=(select top 1 InvoiceNo from TblMISP where MasterInvoiceNo=Payment.InvoiceNo) ");
            sb.Append("OR APV.InvoiceNo=Payment.InvoiceNo ");
            sb.Append("Inner join RefBankAccount BankACcount on Payment.AccountNo=BankACcount.AccountNo  ");
            sb.Append("Inner join RefBankBranch BankBranch on BankACcount.BranchCode=BankBranch.BranchCode  ");
            sb.Append("Inner Join RefPaymentType PaymentType on APV.PaymentType = PaymentType.PaymentID ");
            sb.Append("where Payment.PaymentStatus='PAID' and ");
            sb.Append("CAST(Payment.PaymentDate as Date) >= '" + qryPaymentMaintenanceCriteria.StarDate + "' and ");
            sb.Append("CAST(Payment.PaymentDate as Date) <= '" + qryPaymentMaintenanceCriteria.EndDate + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentTypeBankAccounts>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentTypeBankAccounts> GetFOPListByDate_MISP(qryPaymentMaintenanceCriteria qryPaymentMaintenanceCriteria)
        {
            sb = new StringBuilder();
            //sb.Append("exec sp_Get_MISP_PaymentList_Printing '" + PaymentDate + "'");
            sb.Append("select  distinct e.PaymentDesc + ' - ' ");
            sb.Append("+ (select c.BankCode + ':' + RIGHT(c.AccountNo,3) + ':' + d.BranchDesc ");
            sb.Append("from RefBankAccount c INNER JOIN refbankbranch d on c.BranchCode=d.BranchCode where c.AccountNo=a.AccountNo ");
            sb.Append("and c.PaymentType=e.PaymentDesc )as [PaymentType], ");
            sb.Append("c.AccountNo ");
            sb.Append("from ");
            sb.Append("TblPaymentHdr a ");
            sb.Append("Inner join ");
            sb.Append("TblInvoiceHdr b on b.InvoiceNo=(select top 1 InvoiceNo from TblMISP where MasterInvoiceNo=a.InvoiceNo)");
            sb.Append("Inner join ");
            sb.Append("RefBankAccount c on a.AccountNo=c.AccountNo ");
            sb.Append("Inner join ");
            sb.Append("RefBankBranch d on c.BranchCode=d.BranchCode ");
            sb.Append("Inner Join ");
            sb.Append("RefPaymentType e on b.PaymentType = e.PaymentID ");
            sb.Append("where a.PaymentStatus='PAID' and ");
            sb.Append("CAST(a.PaymentDate as Date) >= '" + qryPaymentMaintenanceCriteria.StarDate + "' and ");
            sb.Append("CAST(a.PaymentDate as Date) <= '" + qryPaymentMaintenanceCriteria.EndDate + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentTypeBankAccounts>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentPrintingList> GetPaymentListForPrinting(qryPaymentPrinting _qryPaymentPrinting, DateTime _PaymentDate)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentList_Printing '" + _qryPaymentPrinting.FormOfPayment + "','" + _qryPaymentPrinting.PaymentDate + "','" + _qryPaymentPrinting.BatchNo_From + "','" + _qryPaymentPrinting.BatchNo_To + "'");
            using (var _context = new DBContext())
            {

                //try
                //{ 
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryPaymentPrintingList>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentInquiry> GetPaymentInquiry(qryPaymentInquiryCriteria qryPaymentInquiryCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentInquiry '" + qryPaymentInquiryCriteria.TypeOfPayment + "','" + qryPaymentInquiryCriteria.PaymentStatus
             + "','" + qryPaymentInquiryCriteria.PaymentNo + "','" + qryPaymentInquiryCriteria.APVNo + "','"
             + qryPaymentInquiryCriteria.PayeeFN + "','" + qryPaymentInquiryCriteria.PayeeLN + "','" + qryPaymentInquiryCriteria.Remarks + "','" + qryPaymentInquiryCriteria.CheckNo + "'");
            using (var _compContext = new DBContext())
            {
                var objectContext = (_compContext as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _compContext.Database.SqlQuery<qryPaymentInquiry>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentInquiry> GetPaymentInquiry_MISP(qryPaymentInquiryCriteria qryPaymentInquiryCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentInquiry_MISP '" + qryPaymentInquiryCriteria.TypeOfPayment + "','" + qryPaymentInquiryCriteria.PaymentStatus + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentInquiry>(sb.ToString()).ToList();
            }
        }

        public string GetVendorIDByPaymentNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select VendorID from TblPaymentHdr where PaymentNumber ='" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string GetCheckNo_ByPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Select CheckNo from TblPaymentHdr where PaymentNumber ='" + PaymentNumber + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<string> GetDistinctBatchNo()
        {
            sb = new StringBuilder();
            sb.Append("select distinct BatchNo from TblPaymentHdr where BatchNo != 'NEW' order by BatchNo asc");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public qryCreditAdvice GetCreditAdviceByPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetCreditAdviceByPaymentNo '" + PaymentNumber + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryCreditAdvice>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryICR_DailySummary> GetDailySummaryICR(qryICR_DailySummaryCriteria qryICR_DailySummaryCriteria_List)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetDailySummaryCheckReport '" + qryICR_DailySummaryCriteria_List.StartDate + "','" + qryICR_DailySummaryCriteria_List.EndDate + "','" + qryICR_DailySummaryCriteria_List.PaymentStatus + "','"  + qryICR_DailySummaryCriteria_List.DateType +"'," + qryICR_DailySummaryCriteria_List.WithBranchExpense +"");
            using (var _compContext = new DBContext())
            {
                var objectContext = (_compContext as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _compContext.Database.SqlQuery<qryICR_DailySummary>(sb.ToString()).ToList();
            }
        }

        public List<string> GetBatchList_ForPrinting(qryPaymentPrinting qryPaymentPrinting)
        {
            sb = new StringBuilder();
            sb.Append("select distinct Payment.BatchNo from TblPaymentHdr Payment ");
            //sb.Append("Left Join TblInvoiceHdr APV on APV.InvoiceNo=(select top 1 InvoiceNo from TblMISP where MasterInvoiceNo=Payment.InvoiceNo)  ");
            //sb.Append("OR APV.InvoiceNo=Payment.InvoiceNo ");
            sb.Append("Inner join RefBankAccount BankACcount on Payment.AccountNo=BankACcount.AccountNo  ");
            sb.Append("Inner join RefBankBranch BankBranch on BankACcount.BranchCode=BankBranch.BranchCode  ");
            sb.Append("Inner Join RefPaymentType PaymentType on Payment.PaymentType = PaymentType.PaymentID ");
            sb.Append(" where  ");
            sb.Append("PaymentType.PaymentDesc + ' - ' + BankACcount.BankCode + ':' + right(Payment.AccountNo,3)  ");
            sb.Append("+ ':' + BankBranch.BranchDesc  ");
            sb.Append("like '%' +  '" + qryPaymentPrinting.FormOfPayment + "' + '%' ");
            sb.Append("and  ");
            sb.Append("CAST(Payment.PaymentDate as Date) = '" + qryPaymentPrinting.PaymentDate + "' ");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentCancellation> GetPaymentList_PaymentCancellation(qryPaymentCancelationCriteria qryPaymentCancelationCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetPaymentList_PaymentCancellation '" + qryPaymentCancelationCriteria.StartDate + "','" + qryPaymentCancelationCriteria.EndDate + "','" + qryPaymentCancelationCriteria.TypeOfPayment + "'");
            using (var _context = new DBContext())
            {
                //{ 
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryPaymentCancellation>(sb.ToString()).ToList();
            }
        }

        public void UpdatePaymentAsVoid(string PaymentNumber, string EditUser, DateTime EditDate)
        {
            sb = new StringBuilder();
            sb.Append("Update TblPaymentHdr set PaymentStatus='VOID',EditUser='" + EditUser + "',EditDate='" + EditDate + "' where PaymentNumber='" + PaymentNumber + "' ");
            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public int GetPaymentTypeByPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentType from TblPaymentHdr where PaymentNumber='" + PaymentNumber + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetInvoiceNoByPaymentNo(string SelectedPaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select InvoiceNo from TblPaymentHdr where PaymentNumber='" + SelectedPaymentNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public DateTime GetInvoiceDateByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentDate from TblPaymentHdr where PaymentNumber='" + PaymentNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetTreasurerNameByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select AuditUser from TblPaymentHdr where InvoiceNo='" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public qryPopPaymentInfoHdr PopPayment_GetPaymentHdrInfoByPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadPopPaymentHdrByPaymentNo '" + PaymentNumber + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryPopPaymentInfoHdr>(sb.ToString()).FirstOrDefault();
            }
        }


        public string GetPaymentNoByInvoiceNo(string _InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 PaymentNumber From Tblpaymenthdr where InvoiceNo = '" + _InvoiceNo + "'  order by AuditDate desc");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryPopPRPaymentInfo> GetPopPRPaymentInfoByInvoiceNo(string _InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ReadPopPRPaymentInfo '" + _InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryPopPRPaymentInfo>(sb.ToString()).ToList();
            }
        }

        public bool IsCheckNoPrintedByPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Select IsPrinted from TblPaymentHdr where PaymentNumber='" + PaymentNumber + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckPaymentStatByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentStatus from TblPaymentHdr where InvoiceNo='" + InvoiceNo + "' and PaymentStatus != 'VOID' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<string> GetPaymentNoListByAPVNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentNumber from TblPaymentHdr where InvoiceNo='" + APVNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public void VoidPaymentByAPVNo(string _APVNo)
        {
            sb = new StringBuilder();
            sb.Append("Update TblPaymentHdr set PaymentStatus='VOID' where InvoiceNo='" + _APVNo + "' ");
            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void UpdatePaymentAsPaidByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Update TblPaymentHdr set PaymentStatus='PAID' where PaymentNumber='" + PaymentNo + "' ");
            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<qryBIR_InputTaxReport> SearchInputTaxReport(qryBIRReportCriteria qryBIRReportCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_Get_BIRInputTaxReport '" + qryBIRReportCriteria.StartDate + "','" + qryBIRReportCriteria.EndDate + "' ");
            using (var _context = new DBContext())
            {
                //{ 
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryBIR_InputTaxReport>(sb.ToString()).ToList();
            }
        }

        public decimal GetPaymentAmountByPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentAmount from TblPaymentHdr where PaymentNumber='" + PaymentNumber + "' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public decimal GetActivePaymentAmount(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select isnull(sum(PaymentAmount),0) from TblPaymentHdr where InvoiceNo='" + InvoiceNo + "' and PaymentStatus != 'VOID' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }


        public string GetAPVNoByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 InvoiceNo from TblPaymentHdr where PaymentNumber='" + PaymentNo + "' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckStatusByCheckNo(string CheckNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 PaymentStatus from TblPaymentHdr where CheckNo != '' and CheckNo is not null and Cast(RTRIM(LTRIM((REPLACE(REPLACE(REPLACE(CheckNo,'BN',''),'-',''),'PAY','')))) as bigint) = Cast(RTRIM(LTRIM((REPLACE(REPLACE(REPLACE('" + CheckNo + "','BN',''),'-',''),'PAY','')))) as bigint) ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateChkNoByPaymentNo(string NewCheckNo, string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Update TblPaymentHdr set CheckNo='" + NewCheckNo + "' where PaymentNumber='" + PaymentNumber + "' ");
            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<qryAdvisePaymentList> GetPaymentListForSendingAdvise(qryAdvisePaymentListCriteria _qryAdvisePaymentListCriteria)
        {
            sb = new StringBuilder();
            sb.Append("sp_GetPaymentsForSendingAdvise '" + _qryAdvisePaymentListCriteria.StartDate + "','" + _qryAdvisePaymentListCriteria.EndDate + "','" + _qryAdvisePaymentListCriteria.FormOfPayment + "'");
            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryAdvisePaymentList>(sb.ToString()).ToList();
            }
        }

        public DateTime GetPaymentDateByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentDate from TblPaymentHdr Where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetAcctNoByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select AccountNo from TblPaymentHdr Where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public int CheckUnsentAdvise()
        {
            sb = new StringBuilder();
            sb.Append("Select ");
            sb.Append("Count(a.PaymentNumber) ");
            sb.Append("from ");
            sb.Append("TblPaymentHdr a ");
            sb.Append("inner join  ");
            sb.Append("TblVendorContact b on a.VendorID=b.VendorID ");
            sb.Append("where ");
            sb.Append("PaymentNumber not in (select PaymentNo from TblAdviseHistory) ");
            sb.Append("and ");
            sb.Append("CAST(a.AuditDate as Date) >= '10/26/2022'  ");
            sb.Append("and ");
            sb.Append("CAST(a.PaymentDate as date) <= CAST(DATEADD(day,-1,GETDATE()) as date) and a.PaymentStatus != 'VOID' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public void CreateSplitPayment(string APVNo, qrySplitPayment qrySplitPayment, string EmpCode, string _GeneratedBatchNo, string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_CreateSplitPayment '" + _GeneratedBatchNo + "','" + PaymentNo + "','" + EmpCode + "','" + APVNo + "','" + qrySplitPayment.PaymentDate + "','" + qrySplitPayment.Amount + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public decimal SumActivePaymentByAPVNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("Select isnull(Sum(PaymentAmount),0) from TblpaymentHdr where PaymentStatus != 'VOID' and InvoiceNo='" + APVNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetChkBranchByPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("select dbo.GetChequeBranch('" + PaymentNumber + "')");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetRemarksByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select Remarks from TblPaymentHdr Where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetClassIDDescByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select UPPER(c.RequestDesc) from TblPaymentHdr a ");
            sb.Append("left join Tblinvoicehdr b on a.invoiceno=b.invoiceno and b.status != 'VOID' ");
            sb.Append("left join RefPaymentrequesttype c on b.ClassID=c.RequestType ");
            sb.Append("where ");
            sb.Append("a.PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetLPANoInRemarksByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select LTRIM(RIGHT(Remarks,CHARINDEX(' ',REVERSE(Remarks),0))) from TblPaymentHdr Where PaymentNumber='" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public qryRptEndorsedCheck GetEndorsedCheckRptByPayNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_RptEndorsedCheck '" + PaymentNo + "'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryRptEndorsedCheck>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetBatchNoBypaymentNo(string _PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select BatchNo from TblPaymentHdr Where PaymentNumber='" + _PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string CheckPostedpayment(string AccountNo, int PayType)
        {
            sb = new StringBuilder();
            sb.Append("select PaymentNumber from TblPaymentHdr Where AccountNo='" + AccountNo + "' and PaymentType='" + PayType + "' and PaymentStatus!='VOID'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<qryInventoryEmail> GetInventoryEmailDetails(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("sp_GetInventoryEmailDetails '" + PaymentNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryInventoryEmail>(sb.ToString()).ToList();
            }
        }

        public List<string> GetIncompletePaymentNoList(List<string> PaymentNoList)
        {
            sb = new StringBuilder();
            string ConcattedPaymentNo = string.Empty;
            ConcattedPaymentNo = "'" + string.Join("','", PaymentNoList) + "'";

            sb.Append("select BatchNo + ' - ' + PaymentNumber  from TblPaymentHdr where PaymentNumber not in ");
            sb.Append("( select PaymentNo From TblUploadedCollectionReport ) ");
            sb.Append("and BatchNo in ( select distinct BatchNo from TblPaymentHdr where PaymentNumber in ( " + ConcattedPaymentNo + " )) order by BatchNo asc ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }
    }
}
