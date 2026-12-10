using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Rules;
using SPASv1.Repository.Utility;
using System.Data;
using SPASv1.Presentation.Interfaces;

namespace SPASv1.Service.Contracts
{
    public class SIMPService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        public SIMPService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        }


        public IList<qryPaymentTypeBankAccounts> readCompanyPaymentsBankAccounts()
        {
            return _RepositoryUnit.RefBankAccountRepository.readCompanyPaymentsBankAccounts();
        }

        public IList<qryPostedInvoiceList> GetPostedCheckInvoice(qryPDCCriteria _qryPDCCriteria)
        {
            //throw new NotImplementedException();
            return _RepositoryUnit.TblInvoiceHdrRepository.GetPostedInvoiceList_PDC(3, _qryPDCCriteria.APVNo, _qryPDCCriteria.PayeeName);
        }

        public IList<qryISIMP_Grid_Info> Compute(qryPDCInfos qryPDCInfos)
        {
            IList<qryISIMP_Grid_Info> _qryISIMP_MPSI_PaymentList = new List<qryISIMP_Grid_Info>();
            
            //DateTime _StartCheckdate = .AddMonths(-1); ;
            string VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(qryPDCInfos.InvoiceNo);
            string CheckName = _RepositoryUnit.TblInvoiceHdrRepository.GetCheckNameByInvoiceNo(qryPDCInfos.InvoiceNo);
            for (int i = 0; i < qryPDCInfos.MonthsToPay; i++)
            {
                qryISIMP_Grid_Info _qryISIMP_MPSI_Payment = new qryISIMP_Grid_Info();
                _qryISIMP_MPSI_Payment.PaymentDate = qryPDCInfos.StartCheckDate.AddMonths(i);
                _qryISIMP_MPSI_Payment.PaymentAmount = Math.Round(qryPDCInfos.MonthlyAmount, 2);
                _qryISIMP_MPSI_Payment.VendorID = VendorID;
                _qryISIMP_MPSI_Payment.CheckName = CheckName;
                _qryISIMP_MPSI_PaymentList.Add(_qryISIMP_MPSI_Payment);
            }

            return _qryISIMP_MPSI_PaymentList;
        }
         
        public IList<qryVendorIDAndName> GetVendorList()
        {
            return _RepositoryUnit.TblVendorRepository.GetVendorList();
        }

        public bool CanCreate(IList<qryISIMP_Grid_Info> qryISIMP_MPSI_PaymentList_List, decimal GridTotalAmount, qryPDCInfos qrySIMPInfos)
        {
            SIMPRules _SIMPRules = new SIMPRules();
            SIMPParams _SIMPParams = new SIMPParams();

            foreach (qryISIMP_Grid_Info item in qryISIMP_MPSI_PaymentList_List)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(item.VendorID)))
                {
                    _SIMPParams.InvalidVendorID = item.VendorID; //_RepositoryUnit.TblVendorRepository.GetVendorName_ByVendorID(item.VendorID);
                    break;
                }
            }

            if (GridTotalAmount == Math.Round(_RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(qrySIMPInfos.InvoiceNo),2))
            {
                _SIMPParams.IsEqualAmount = true;
            }
            else
            {
                _SIMPParams.IsEqualAmount = false;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNoByInvoiceNo(qrySIMPInfos.InvoiceNo)))
            {
                _SIMPParams.IsValidInvoice = true;
            }
            else
            {
                _SIMPParams.IsValidInvoice = false;
            }

            _SIMPParams.IsAccountCodeNotExists = false;
            string _AccounNo = _RepositoryUnit.TblInvoiceHdrRepository.GetAccountNoByAPVNo(qrySIMPInfos.InvoiceNo);
            List<string> _accountcode = _RepositoryUnit.RefBankAccountRepository.GetAccountCodeByRefAccountNo(_AccounNo);
            foreach (string acctCode in _accountcode)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(acctCode)))
                {
                    _SIMPParams.IsAccountCodeNotExists = true;
                    break;
                }
            }

            _SIMPParams.IsNoRemainingQty = false;
            _SIMPParams.IsCheckSeriesInsufficient = false;

            string _TypeOfPayment = string.Empty;
            _TypeOfPayment = _RepositoryUnit.RefPaymentTypeRepository.GetPaymentTypeDescByPayID(_RepositoryUnit.TblInvoiceHdrRepository.GetPaymentTypeByInvoiceNo(qrySIMPInfos.InvoiceNo));

            if (_TypeOfPayment == "CHECK VOUCHER")
            {

                if (_RepositoryUnit.TblAssignCheckRepository.GetCheckTotalQtyByAcctNo(qrySIMPInfos.InvoiceNo, _TypeOfPayment) <= 0)
                {
                    _SIMPParams.IsNoRemainingQty = true;
                }

                if (_RepositoryUnit.TblAssignCheckRepository.GetSumOfRemainingQtyByAPVNo(qrySIMPInfos.InvoiceNo, _TypeOfPayment) < qryISIMP_MPSI_PaymentList_List.Count)
                {
                    _SIMPParams.IsCheckSeriesInsufficient = true;
                }
            }

            if (_RepositoryUnit.TblPaymentHdrRepository.CheckUnsentAdvise() > 0)
            {
                _SIMPParams.HasUnsentAdvise = true;
            }

            return _SIMPRules.CanCreate(_SIMPParams);
        }

        public bool IsCheckNameChanged(IList<qryISIMP_Grid_Info> Grid_InfoList, string InvoiceNo)
        {
            bool IsCheckNameChanged = false;
            string OrigCheckName = _RepositoryUnit.TblInvoiceHdrRepository.GetCheckNameByInvoiceNo(InvoiceNo);

            foreach (qryISIMP_Grid_Info item in Grid_InfoList)
            {
                if (item.CheckName != OrigCheckName)
                {
                    IsCheckNameChanged = true;
                    break; 
                }
            }

            return IsCheckNameChanged;

        }

        public void Insert_CheckNameAuthList(IList<qryISIMP_Grid_Info> Grid_InfoList, string InvoiceNo, string EmpID)
        {
            string OrigCheckName = _RepositoryUnit.TblInvoiceHdrRepository.GetCheckNameByInvoiceNo(InvoiceNo);

            foreach (qryISIMP_Grid_Info item in Grid_InfoList)
            {
                if (item.CheckName != OrigCheckName)
                {
                    TblCheckNameAuthorization _TblCheckNameAuthorization = new TblCheckNameAuthorization();
                    _TblCheckNameAuthorization.RefNo = item.PaymentNumber;
                    _TblCheckNameAuthorization.SourceDoc = "PMT";
                    _TblCheckNameAuthorization.OldChequeName = OrigCheckName;
                    _TblCheckNameAuthorization.NewChequeName = item.CheckName;
                    _TblCheckNameAuthorization.AuthorizationUser = _RepositoryUnit.TblAuthorizeUserRepository.GetSuperiorEmpCodeByEmpID(EmpID);
                    _RepositoryUnit.TblCheckNameAuthorizationRepository.CreateAuthorization(ref _TblCheckNameAuthorization);
                }
            }


        }

        public bool AuthorizeCheckName(qryCNAuthorizationAccount qryCNAuthorizationAccount, string EmpID)
        {
            bool _IsAuthorize = false;
            string _SuperiorEmpID = string.Empty;
            string _SuperiorUsernameAccnt = string.Empty;
            _SuperiorEmpID = _RepositoryUnit.TblAuthorizeUserRepository.CheckSuperiorEmpIDByEmployeeID(EmpID);
            _SuperiorUsernameAccnt = _RepositoryUnit.TblUserRepository.GetUsernameByUserandPw(qryCNAuthorizationAccount.UserName, qryCNAuthorizationAccount.Password, _SuperiorEmpID);

            CheckNameAuthorizationRules _CheckNameAuthorizationRules = new CheckNameAuthorizationRules();
            CheckNameAuthorizationParams _CheckNameAuthorizationParams = new CheckNameAuthorizationParams();
            _CheckNameAuthorizationParams._SuperiorEmpID = _SuperiorEmpID;
            _CheckNameAuthorizationParams._SuperiorUsernameAccnt = _SuperiorUsernameAccnt;

            return _CheckNameAuthorizationRules.IsAuthorize(_CheckNameAuthorizationParams);
        }

        public void InsertInvoiceHdr(string BatchNo, string PaymentNo, qryPDCInfos qrySIMPInfos, string EmpCode, qryISIMP_Grid_Info _qryISIMP_MPSI_PaymentList)
        {
            _RepositoryUnit.TblPaymentHdrRepository.SIMP_CreatePaymentHdr(BatchNo, PaymentNo, EmpCode,
                                                                          qrySIMPInfos.InvoiceNo, _qryISIMP_MPSI_PaymentList.CheckName,
                                                                          _qryISIMP_MPSI_PaymentList.PaymentDate, _qryISIMP_MPSI_PaymentList.VendorID,
                                                                          _qryISIMP_MPSI_PaymentList.PaymentAmount);

            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(PaymentNo, "PMT", "CREATED", EmpCode);
        }

        public string GenerateBatchNo()
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GenerateBatchNo();
        }

        public string GeneratePaymentNo()
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GeneratePaymentNo();
        }

        public void InsertInvoiceDtl(string PaymentNo, string CVInvoiceNo, string EmpCode, int TypeOfPayment, decimal Amount)
        {
            string _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
            _RepositoryUnit.TblPaymentDtlRepository.CreateSIMPPaymentDtl_Debit(_PaymentDtlNo, PaymentNo, EmpCode, CVInvoiceNo, Amount);
            _PaymentDtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
            _RepositoryUnit.TblPaymentDtlRepository.CreateSIMPPaymentDtl_Credit(_PaymentDtlNo, PaymentNo, EmpCode, CVInvoiceNo, Amount);
        }

        public void UpdatePR(string PRStat, string InvoiceNo,string Empcode)
        {
            PRStat = "NPMT";
            bool Success = false; ;
            string ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(InvoiceNo);
            string VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(InvoiceNo);
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(ReferenceNo, _CurrentDate, ref Success, PRStat, Empcode, VendorID);
        }

        public Report ReadVoucherReport(string PrintPaymentNoList, TblEmployee tblEmployee, RefCompany refCompany)
        {

            Report _Report = new Report();
            _Report.WindowName = "Voucher";
            _Report.ReportName = "rptVoucher.rpt";
            _Report.SelectionFormula = "{TblPaymentHdr.PaymentNumber} IN '" + PrintPaymentNoList + "'";
            //ung stored proc mo parameter mo paisa isa lang. dpat multiple din.
            DataTable formulaFields = new DataTable();

            formulaFields.Columns.Add("Column0", typeof(string));
            formulaFields.Columns.Add("Column1", typeof(string));
            formulaFields.Columns.Add("DataType", typeof(string));

            formulaFields.Rows.Add("CompanyName", refCompany.CompanyName, "string");
            formulaFields.Rows.Add("CompanyAcronym", "RECEIVED FROM " + refCompany.CompanyCode + " THE SUM OF", "string");
            formulaFields.Rows.Add("User", tblEmployee.FirstName + " " + tblEmployee.FirstName.Substring(0, 1) + ". " + tblEmployee.LastName, "string");

            _Report.FormulaFields = formulaFields;

            return _Report;
        }

        public Report ReadCheckReport(string PrintPaymentNoList, TblEmployee tblEmployee, RefCompany refCompany)
        {
            Report _Report = new Report();
            _Report.WindowName = "Check";
            _Report.ReportName = "rptCheck.rpt";
            _Report.SelectionFormula = "{TblPaymentHdr.PaymentNumber} IN '" + PrintPaymentNoList + "'";
            //ung stored proc mo parameter mo paisa isa lang. dpat multiple din.
            DataTable formulaFields = new DataTable();

            return _Report;
        }

        public void CreatePDC(string PaymentNumber)
        {
            tblPaymentHdr _tblPaymentHdr = new tblPaymentHdr();
            _tblPaymentHdr = _RepositoryUnit.TblPaymentHdrRepository.Read(PaymentNumber);

            TblPDC _TblPDC = new TblPDC();
            _TblPDC.PaymentNumber = _tblPaymentHdr.PaymentNumber;
            _TblPDC.InvoiceNo = _tblPaymentHdr.InvoiceNo;
            _TblPDC.AmountDue = _tblPaymentHdr.PaymentAmount;
            _TblPDC.VendorID = _tblPaymentHdr.VendorID;

            _RepositoryUnit.TblPDCRepository.Create(_TblPDC);

        }
    }
}
