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
using System.Globalization;
using SPASv1.Presentation.Interfaces;
using System.Text.RegularExpressions;
using SPASv1.Service.Utilities;
using System.IO;

namespace SPASv1.Service.Contracts
{
    public class InvoiceService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;
        //StringBuilder sb;
        //IInvoiceRules _IInvoiceRules;
        //bool success = false;

        public InvoiceService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();

        }
        private string[] formats = {"M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt", 
                   "MM/dd/yyyy hh:mm:ss", "M/d/yyyy h:mm:ss", 
                   "M/d/yyyy hh:mm tt", "M/d/yyyy hh tt", 
                   "M/d/yyyy h:mm", "M/d/yyyy h:mm", 
                   "MM/dd/yyyy hh:mm", "M/dd/yyyy hh:mm"};
        private string[] dateStrings = {"5/1/2009 6:32 PM", "05/01/2009 6:32:05 PM", 
                        "5/1/2009 6:32:00", "05/01/2009 06:32", 
                        "05/01/2009 06:32:00 PM", "05/01/2009 06:32:00"};
        //private enum PayClass
        //{
        //    CAB_ECAB = 1,
        //    CSP,
        //    CSV,
        //    CSVAdditional,
        //    Freight,
        //    FundTransfers,
        //    FundTransfersBDO,
        //    LightAndWater,
        //    OtherPayables,
        //    OVC,
        //    PaymentToSupplier,
        //    Rental,
        //    ROP,
        //    Telephone,
        //    TrustFund,
        //    USB,
        //    TranspoOthers,
        //    MktgSrvExpense
        //}

        //private PayClass ToEnum(string payclass)
        //{
        //    try
        //    {
        //        return (PayClass)Enum.Parse(typeof(PayClass), payclass);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //        throw new Exception("Pay class not found. Please contact your system administrator.");
        //    }
        //}

        //private void InstantiateInvoiceByClassID(PayClass payClass, string DeptCode, decimal _TotalAmount, string RefNo, string VendorID)
        //{
        //    switch ((int)payClass)
        //    {
        //        case (int)PayClass.CAB_ECAB:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);
        //            break;

        //        case (int)PayClass.CSP:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);
        //            break;

        //        case (int)PayClass.CSV:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;

        //        case (int)PayClass.CSVAdditional:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;

        //        case (int)PayClass.Freight:
        //            _IInvoiceRules = new ClassFreight((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;

        //        case (int)PayClass.FundTransfers:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;
        //        case (int)PayClass.FundTransfersBDO:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;
        //        case (int)PayClass.LightAndWater:
        //            _IInvoiceRules = new ClassLightAndWater((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;
        //        case (int)PayClass.OtherPayables:
        //            _IInvoiceRules = new ClassOtherPayables((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;
        //        case (int)PayClass.OVC:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;
        //        case (int)PayClass.PaymentToSupplier:
        //            _IInvoiceRules = new ClassPaymentToSuppliers((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;
        //        case (int)PayClass.Rental:
        //            _IInvoiceRules = new ClassRental((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;
        //        case (int)PayClass.ROP:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;

        //        case (int)PayClass.Telephone:
        //            _IInvoiceRules = new ClassTelephone((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;

        //        case (int)PayClass.TrustFund:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;

        //        case (int)PayClass.USB:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;

        //        case (int)PayClass.TranspoOthers:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;

        //        case (int)PayClass.MktgSrvExpense:
        //            _IInvoiceRules = new ClassDefault((int)payClass, DeptCode, _TotalAmount, RefNo, VendorID);

        //            break;
        //    }
        //}

        public IList<RefInvoiceType> readInvoiceType()
        {
            return _RepositoryUnit.RefInvoiceTypeRepository.InvoiceTypeList();

        }

        public IList<RefPaymentRequestType> readClassID()
        {
            return _RepositoryUnit.RefPaymentRequestTypeRepository.ReadRefRequestType();
        }

        public IList<RefPaymentType> readPaymentType()
        {
            return _RepositoryUnit.RefPaymentTypeRepository.PaymentTypeList();
        }

        public IList<qryRequestListByRefNo> readRef(qryGetRequestInfoCriteria qryGetRequestInfoCriteria)
        {
            return _RepositoryUnit.TblAuthorizationHdrRepository.readToGetRef(qryGetRequestInfoCriteria);
        }

        public qryGetInvoiceInfoByRef GetInvoiceInfoByCreated_InvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetInvoiceInfoByCreated_InvoiceNo(InvoiceNo);
        }

        public qryGetInvoiceInfoByRef GetInvoiceInfoByRefNo(string PRNo)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetInvoiceInfoByRefNo(PRNo);
        }

        public IList<qryVendorLookUp> LookUpVendor()
        {
            string vendor = string.Empty;
            IList<qryVendorLookUp> LookUpVendor = _RepositoryUnit.RefVendorRepository.LookUpVendor(vendor);
            return LookUpVendor;
        }

        public string GetDeptCodeByEmpCode(string EmpCode)
        {
            return _RepositoryUnit.TblEmployeeRepository.read_deptCode(EmpCode);
        }

        public List<qryInvoiceVendorBankList> GetInvoiceVendorBankList(string VendorID)
        {
            return _RepositoryUnit.TblVendorBankAccountRepository.GetVendorBank(VendorID);
        }

        public IList<TblInvoiceDtl> GetInvoiceDtlByClassID(int ClassID, qryAccountCodesByAccountDept qryInvoiceCOADtl, string RefNo,
                                                           string VendorATC, string VendorID, string CompanyCode)
        {
            return GetInvoiceDtl(ClassID, qryInvoiceCOADtl, RefNo, VendorATC, VendorID, CompanyCode);
            //_IInvoiceRules = new ClassDefault(ClassID,DeptCode, AmountDue);
            //return _IInvoiceRules.GetAccountMap();
        }

        public IList<TblInvoiceDtl> GetInvoiceDtl(int ClassID, qryAccountCodesByAccountDept _qryInvoiceCOADtl, string PaymentRequestNo,
                                                  string VendorATC, string VendorID, string CompanyCode)
        {
            IList<RefAccountMap> _AccountMap = new List<RefAccountMap>();
            IList<TblInvoiceDtl> _TblInvoiceDtls = new List<TblInvoiceDtl>();

            _AccountMap = _ServiceUnit.InvoiceService.GetRefAccountMapInfoByReqType(ClassID);
            string MainCompanyDeptCode = _RepositoryUnit.RefCompanyMainRepository.GetDeptCodeByCompanyCode(CompanyCode);
            qryAccountCodesByAccountDept COADept_MainCompany = new qryAccountCodesByAccountDept();
            COADept_MainCompany = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(MainCompanyDeptCode);

            foreach (RefAccountMap item in _AccountMap)
            {
                if (Company_ATCRules(CompanyCode, VendorATC, VendorID, _ServiceUnit.COAService.GetAccountCodeDescByAccCode(item.AccountCode)))
                {
                    TblInvoiceDtl TblInvoiceDtl = new TblInvoiceDtl();
                    TblInvoiceDtl.InvoiceNo = "New";
                    TblInvoiceDtl.AccountCode = item.AccountCode;
                    TblInvoiceDtl.AccountDesc = _ServiceUnit.COAService.GetAccountCodeDescByAccCode(item.AccountCode);

                    string _AccountType = string.Empty;
                    _AccountType = _RepositoryUnit.TblCOARepository.GetAccountCodeTypeByAccountCode(item.AccountCode);
                    switch (_AccountType)
                    {
                        case "EXPENSE":
                            TblInvoiceDtl.DepartmentCode = _qryInvoiceCOADtl.DeptAccountCode;
                            TblInvoiceDtl.DivisionCode = _qryInvoiceCOADtl.DivAccountCode;
                            TblInvoiceDtl.TerritoryCode = _qryInvoiceCOADtl.TerAccountCode;
                            break;
                        default:
                            TblInvoiceDtl.DepartmentCode = COADept_MainCompany.DeptAccountCode;
                            TblInvoiceDtl.DivisionCode = COADept_MainCompany.DivAccountCode;
                            TblInvoiceDtl.TerritoryCode = COADept_MainCompany.TerAccountCode;
                            break;
                    }
                    switch (item.AccountCode)
                    {
                        case "4411501":
                            if (CompanyCode != "SPLPI")
                            {
                                break;
                            }
                            TblInvoiceDtl.DepartmentCode = _qryInvoiceCOADtl.DeptAccountCode;
                            TblInvoiceDtl.DivisionCode = _qryInvoiceCOADtl.DivAccountCode;
                            TblInvoiceDtl.TerritoryCode = _qryInvoiceCOADtl.TerAccountCode;

                            break;
                    }

                    GetDebitCredit(item, ref TblInvoiceDtl, PaymentRequestNo, VendorATC, ClassID, VendorID);
                    _TblInvoiceDtls.Add(TblInvoiceDtl);
                }
            }

            return _TblInvoiceDtls;
        }

        public bool Company_ATCRules(string CompanyCode, string VendorATC, string VendorID, string AccountDesc)
        {
            bool _isvld = true;

            switch (CompanyCode)
            {
                case "SPLPI":

                    if (AccountDesc.ToUpper().Contains("WITHOLDING TAX"))
                    {
                        if (VendorATC == "NA" || string.IsNullOrEmpty(VendorATC))
                        {
                            _isvld = false;
                        }
                    }

                    if (AccountDesc.ToUpper() == "INPUT TAX")
                    {
                        if (!_RepositoryUnit.TblVendorATCRepository.CheckATCVAT(VendorATC, VendorID))
                        {
                            _isvld = false;
                        }
                    }

                    break;
            }

            return _isvld;
        }

        public void GetDebitCredit(RefAccountMap RefAccountMap, ref TblInvoiceDtl TblInvoiceDtl, string RefNo, string VendorATC, int ClassID, string VendorID)
        {
            if (RefAccountMap.NormalBalance == "DEBIT")
            {
                TblInvoiceDtl.Debit = GetDebitCreditByRefAcctMap(TblInvoiceDtl.AccountCode, RefNo, VendorATC, ClassID, VendorID);
                //txtAmountDue.Text = string.Format("{0:0#,0.####}", Convert.ToDecimal(txtAmountDue.Text));
            }

            if (RefAccountMap.NormalBalance == "CREDIT")
            {
                TblInvoiceDtl.Credit = GetDebitCreditByRefAcctMap(TblInvoiceDtl.AccountCode, RefNo, VendorATC, ClassID, VendorID);
            }
        }

        public IList<RefAccountMap> GetRefAccountMapInfoByReqType(int ClassID)
        {
            return _RepositoryUnit.RefAccountMapRepository.GetRefAccountMapInfoByReqType(ClassID);
        }

        public decimal GetDebitCreditByRefAcctMap(string AccountCode, string RefNo, string VendorATC, int RequestType, string VendorID)
        {
            return _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap(AccountCode, RefNo, VendorATC, RequestType, VendorID);
        }

        public IList<qryWithHoldingTax> GetWithHoldingTax(string VendorID, int ClassID, string RefNo, string VendorATC)
        {
            IList<TblVendorATC> _TblVendorATC = new List<TblVendorATC>();
            IList<qryWithHoldingTax> _qryWithHoldingTaxes = new List<qryWithHoldingTax>();
            qryWithHoldingTax _qryWithHoldingTax = new qryWithHoldingTax();
            // if vendor has VAT ask sir dave
            if (VendorATC != "NA")
            {
                _TblVendorATC = _RepositoryUnit.TblVendorATCRepository.GetVendorATC(VendorID);

                if (_TblVendorATC.Count > 0)
                {
                    string AccountCode = _RepositoryUnit.TblCOARepository.GetAcctCodeUsingSPByReqType(ClassID);
                    //string TaxAccountCode = _RepositoryUnit.TblCOARepository.GetTaxAcctCode(ClassID);

                    _qryWithHoldingTax.Name = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(VendorID);
                    _qryWithHoldingTax.ATC = _RepositoryUnit.TblVendorATCRepository.ReadWithholdingTax(VendorATC);

                    //if (!string.IsNullOrEmpty(AccountCode))
                    //{
                    //    _qryWithHoldingTax.BaseAmount = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap(AccountCode, RefNo, VendorATC, ClassID, VendorID);
                    //}
                    //if (!string.IsNullOrEmpty(TaxAccountCode))
                    //{
                    //    _qryWithHoldingTax.Tax = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap(TaxAccountCode, RefNo, VendorATC, ClassID, VendorID);
                    //}

                    _qryWithHoldingTaxes.Add(_qryWithHoldingTax);
                }
            }

            return _qryWithHoldingTaxes;
        }

        public decimal GetDisbursement(int ClassID, string RefNo, string VendorATC, string VendorID)
        {
            string AccountCode = _RepositoryUnit.TblCOARepository.GetDisbursementAccountCode(ClassID);

            return _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap(AccountCode, RefNo, VendorATC, ClassID, VendorID);
        }

        public IList<qryPayablesAccounts> GetpayablesAccounts()
        {
            return _RepositoryUnit.TblCOARepository.GetPayablesAccounts();
        }

        public IList<TblChartOfAccounts> GetCOA()
        {
            return _RepositoryUnit.TblCOARepository.ReadChartOfAccountsAPV();
        }

        public IList<qryGetInvoiceRefCOA> readRefCOADepartments()
        {
            return _RepositoryUnit.TblCOARepository.GetInvoiceRefCOADepartments();
        }

        public bool CanInsertToGridInvoice(qryGridInvoiceDtl _qryGridInvoiceDetails)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.qryGridInvoiceDetails = _qryGridInvoiceDetails;
            _InvoiceParams.qryGridInvoiceDetails.AccountCode = CheckAccountCode(_qryGridInvoiceDetails.AccountCode, _qryGridInvoiceDetails.AccountDesc);

            return _InvoiceRules.CanInsertToGrid(_InvoiceParams);
        }

        public string CheckAccountCode(string AccountCode, string AccountDesc)
        {
            return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckAccountCode(AccountCode, AccountDesc);
        }

        public bool CanCreate(TblInvoiceHdr TblInvoiceHdr, qryTotalInvoiceDebitCredit qryTotalInvoiceDebitCredit,
             IList<TblInvoiceDtl> InvoiceDtl_List, string RefNo, string _SelectedClassID, string CompanyCode,
             TblPrepaymentExpense TblPrepaymentExpense)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            _InvoiceParams.AP_Total = 0.00M;

            _InvoiceParams.InvoiceType = TblInvoiceHdr.InvoiceType;
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(TblInvoiceHdr.ReferenceNo);
            _InvoiceParams.TblInvoiceHdr = TblInvoiceHdr;
            _InvoiceParams.qryTotalInvoiceDebitCredit = qryTotalInvoiceDebitCredit;
            _InvoiceParams.Payables = 0;
            IList<RefAPDeductionList> _RefAPDeductionList = new List<RefAPDeductionList>();
            _RefAPDeductionList = _RepositoryUnit.RefAPDeductionListRepository.GetAPDeductionsList();
            _InvoiceParams.IsNoACTSetupOnVendor = false;
            string _AP = string.Empty;
            _InvoiceParams.IsInvalidAcctCode = false;
            _InvoiceParams.IsPrepaymentExpenseEmpty = false;

            if (_SelectedClassID.ToUpper().TrimStart().TrimEnd() == "PREPAYMENT")
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorATCRepository.CheckVendorATC(TblInvoiceHdr.VendorID, TblInvoiceHdr.VendorATC)))
                {
                    _InvoiceParams.IsNoACTSetupOnVendor = true;
                }

                if (!Utilities.Utility.IsValidEntity(TblPrepaymentExpense))
                {
                    _InvoiceParams.IsPrepaymentExpenseEmpty = true;
                }
            }

            //For checking of Disbursment and Total amount/invoice DTL

            if (_RefAPDeductionList.Where(x => x.ClassID.ToUpper() == _SelectedClassID.ToUpper() && x.IsForDeduction).ToList().Count() > 0)
            {
                var List = _RefAPDeductionList.Where(b => b.ClassID.ToUpper().Equals(_SelectedClassID.ToUpper()) && b.IsForDeduction).Select(a => a.AccountCode).ToList();
                _InvoiceParams.DisbursementAmount = InvoiceDtl_List.Where(a => List.Contains(a.AccountCode)).Sum(a => a.Credit);
                _InvoiceParams.AP_Total = _InvoiceParams.DisbursementAmount;
            }
            else
            {
                switch (_SelectedClassID.ToUpper())
                {
                    case "PAYROLL":

                        _InvoiceParams.Is_Different_AP = true;


                        for (int i = 0; i < InvoiceDtl_List.Count; i++)
                        {
                            if (_RefAPDeductionList.Where(x => x.ClassID == "PAYROLL").ToList().Count() <= 0)
                            {
                                //bool _Continue = true;

                                if (InvoiceDtl_List[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE")
                                {
                                    _InvoiceParams.Is_Different_AP = false;
                                    _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                                    break;
                                }
                                continue;
                            }

                            for (int row = 0; row < _RefAPDeductionList.Count; row++)
                            {
                                if (_RefAPDeductionList[row].ClassID == "PAYROLL" && !_RefAPDeductionList[row].IsForDeduction)
                                {
                                    if (InvoiceDtl_List[i].AccountDesc.ToUpper() == _RefAPDeductionList[row].AccountDesc.ToUpper())
                                    {
                                        _InvoiceParams.Is_Different_AP = false;
                                        _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                                        break;
                                    }
                                }
                            }
                            //switch (CompanyCode.ToUpper())
                            //{
                            //    case "SPLPI":
                            //    case "TSPLP":
                            //    case "NFMCD":

                            //        if (InvoiceDtl_List[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE -TRADE")
                            //        {
                            //            _InvoiceParams.Is_Different_AP = false;
                            //            _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                            //            break;
                            //        }
                            //        break;

                            //    default:

                            //        if (InvoiceDtl_List[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE")
                            //        {
                            //            _InvoiceParams.Is_Different_AP = false;
                            //            _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                            //            break;
                            //        }

                            //        break;
                            //}

                            if (!_InvoiceParams.Is_Different_AP)
                            {
                                break;
                            }

                            _InvoiceParams.Is_Different_AP = true;
                            _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                        }

                        break;

                    default:

                        if (_RefAPDeductionList.Where(x => x.ClassID.ToUpper() == _SelectedClassID.ToUpper()).ToList().Count() > 0)
                        {
                            var List = _RefAPDeductionList.Where(b => b.ClassID.ToUpper().Equals(_SelectedClassID.ToUpper()) && b.IsForDeduction).Select(a => a.AccountCode).ToList();
                            _InvoiceParams.DisbursementAmount = InvoiceDtl_List.Where(a => List.Contains(a.AccountCode)).Sum(a => a.Credit);
                            _InvoiceParams.AP_Total = _InvoiceParams.DisbursementAmount;
                            break;
                        }
                        for (int i = 0; i < InvoiceDtl_List.Count; i++)
                        {
                            bool _Continue = true;

                            if (InvoiceDtl_List[i].AccountCode == "5511100" && InvoiceDtl_List[i].AccountDesc.ToUpper() == "LIGHT AND WATER")
                            {
                                _InvoiceParams.IsInvalidAcctCode = true;
                                break;
                            }

                            if (InvoiceDtl_List[i].Credit <= 0)
                            {
                                continue;
                            }

                            foreach (RefAPDeductionList item in _RefAPDeductionList)
                            {
                                if (InvoiceDtl_List[i].AccountDesc.ToUpper() == item.AccountDesc.ToUpper() && item.IsForDeduction && string.IsNullOrEmpty(item.ClassID))
                                {
                                    _Continue = false;
                                    break;
                                }
                            }

                            if (InvoiceDtl_List[i].AccountDesc.ToUpper().Contains("PAYABLE") && _Continue && InvoiceDtl_List[i].Credit > 0)
                            {
                                if (string.IsNullOrEmpty(_AP))
                                {
                                    _AP = InvoiceDtl_List[i].AccountDesc.ToUpper();
                                }

                                if (InvoiceDtl_List[i].AccountDesc.ToUpper() != _AP)
                                {
                                    //if (InvoiceDtl_List[i].Debit > 0)
                                    //{
                                    //    continue;
                                    //}
                                    if (string.IsNullOrEmpty(_RepositoryUnit.RefDisbursementAccountRepository.CheckDisbursementAccount(InvoiceDtl_List[i].AccountCode)))
                                    {
                                        _InvoiceParams.Is_Different_AP = true;
                                        break;
                                    }
                                }

                                //_InvoiceParams.Payables++;
                                _InvoiceParams.AP_Total += InvoiceDtl_List[i].Credit;
                            }
                        }

                        break;
                }
            }

            //if (_SelectedClassID.ToUpper() == "PAYROLL" && CompanyCode.Contains("SPLPI"))
            //{
            //    for (int i = 0; i < InvoiceDtl_List.Count; i++)
            //    {
            //        if (InvoiceDtl_List[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE -TRADE")
            //        {
            //            _InvoiceParams.Is_Different_AP = false;
            //            _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
            //            break;
            //        }
            //        _InvoiceParams.Is_Different_AP = true;
            //        _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
            //    }
            //}
            //else
            //{

            //}

            //switch (_SelectedClassID.ToUpper().TrimStart().TrimEnd())
            //{
            //    case "PAYROLL":

            //        break;
            //    default:

            //        break;
            //}

            _InvoiceParams.IsPurposeEmpty = false;

            if (string.IsNullOrEmpty(TblInvoiceHdr.Remarks) || (string.IsNullOrWhiteSpace(TblInvoiceHdr.Remarks)))
            {
                _InvoiceParams.IsPurposeEmpty = true;
            }

            //_InvoiceParams.IsAccountCodeNotExists = false;
            //for (int i = 0; i < InvoiceDtl_List.Count; i++)
            //{
            //    if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(InvoiceDtl_List[i].AccountCode)))
            //    {
            //        _InvoiceParams.IsAccountCodeNotExists = true;
            //        break;
            //    }
            //}

            _InvoiceParams.Check_AccountCode = false;
            foreach (TblInvoiceDtl item in InvoiceDtl_List)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCodeByDescAndAcctCode(item.AccountCode, item.AccountDesc)))
                {
                    _InvoiceParams.acctcodenotexists = item.AccountCode + ' ' + item.AccountDesc;
                    _InvoiceParams.Check_AccountCode = true;
                    break;
                }
            }

            return _InvoiceRules.CanCreate(_InvoiceParams);
        }

        private string CheckRefNo(string RefNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(RefNo);
        }

        public string CreateInvoice(TblInvoiceHdr TblInvoiceHdr, IList<TblInvoiceDtl> InvoiceDtl_List, TblPrepaymentExpense TblPrepaymentExpense)
        {
            TblInvoiceDtl InvoiceDtlEntity;

            TblInvoiceHdr.InvoiceNo = string.Empty;
            TblInvoiceHdr.InvoiceNo = _RepositoryUnit.TblInvoiceHdrRepository.GenerateInvoiceNo();
            TblInvoiceHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            TblInvoiceHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            if (_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(TblInvoiceHdr.ClassID).ToUpper().Equals("PREPAYMENT"))
            {
                //if (string.IsNullOrEmpty(PrepaymentExpAcctCode) || string.IsNullOrWhiteSpace(PrepaymentExpAcctCode))
                //{
                //    throw new Exception("No Prepayment Reversal Selected.");
                //}
                //else
                //{
                CreatePrepaymentExpense(TblPrepaymentExpense, TblInvoiceHdr.InvoiceNo);
                //}
            }

            _RepositoryUnit.TblInvoiceHdrRepository.Create(TblInvoiceHdr);

            foreach (TblInvoiceDtl item in InvoiceDtl_List)
            {
                item.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                item.InvoiceNo = TblInvoiceHdr.InvoiceNo;

                InvoiceDtlEntity = item;

                _RepositoryUnit.TblInvoiceDtlRepository.Create(InvoiceDtlEntity);
            }

            //Check Created Invoice
            decimal _TotalDebit = 0;
            decimal _TotalCredit = 0;

            if (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckInvoiceNoByInvoiceNo(TblInvoiceHdr.InvoiceNo)))
            {
                _RepositoryUnit.TblInvoiceDtlRepository.DeleteDtlByInvoiceNo(TblInvoiceHdr.InvoiceNo);
                throw new Exception("Invoice is not successfully created due to network error. Please try to save it again.");
            }

            _TotalCredit = _RepositoryUnit.TblInvoiceDtlRepository.SumCreditByInvoice(TblInvoiceHdr.InvoiceNo);
            _TotalDebit = _RepositoryUnit.TblInvoiceDtlRepository.SumDebitByInvoice(TblInvoiceHdr.InvoiceNo);

            if (_TotalDebit != _TotalCredit)
            {
                _RepositoryUnit.TblInvoiceHdrRepository.Delete(TblInvoiceHdr.InvoiceNo);
                _RepositoryUnit.TblInvoiceDtlRepository.DeleteDtlByInvoiceNo(TblInvoiceHdr.InvoiceNo);
                throw new Exception("Invoice is not successfully created due to network error. Please try to save it again.");
            }

            //Lock Vendor
            _RepositoryUnit.TblVendorRepository.LockVendorByVendorID(TblInvoiceHdr.VendorID);


            CreateINVAddress_CreateHistory(TblInvoiceHdr.InvoiceNo, TblInvoiceHdr.VendorID, TblInvoiceHdr.AuditUser);


            return TblInvoiceHdr.InvoiceNo;

        }

        public bool CanRead(string RefNo)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.CheckRefNo = CheckRefNo(RefNo);

            return _InvoiceRules.CanRead(_InvoiceParams);
        }

        public IList<qryInvoiceLookUp> GetSelectedInvoiceList(string SearchBy, string SearchString)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetSelectedColInvoiceList(SearchBy, SearchString);
        }

        public TblInvoiceHdr readInvoiceHdr(string InvoiceNo)
        {
            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();
            string _APVStatus = string.Empty;
            _TblInvoiceHdr = _RepositoryUnit.TblInvoiceHdrRepository.Read(InvoiceNo);

            _APVStatus = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByInvoiceNo(InvoiceNo);

            if (!string.IsNullOrEmpty(_APVStatus))
            {
                _TblInvoiceHdr.Status = _APVStatus;
            }

            _TblInvoiceHdr.AuditUser = _RepositoryUnit.TblEmployeeRepository.GetFirstNameByEmpCode(_TblInvoiceHdr.AuditUser);

            return _TblInvoiceHdr;
        }

        public IList<qryInvoiceVendorATC> GetInvoiceVendorATCList(string VendorID)
        {
            return _RepositoryUnit.TblVendorATCRepository.GetInvoiceVendorBankList(VendorID);
        }

        public string GetInvoiceVendorName(string VendorID)
        {
            return _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(VendorID);//return _RepositoryUnit.TblVendorRepository.ReadVendorNameByVendorID(VendorID);
        }

        public bool CanDelete(TblInvoiceHdr tblInvoiceHdr)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.TblInvoiceHdr = _RepositoryUnit.TblInvoiceHdrRepository.Read(tblInvoiceHdr.InvoiceNo);
            //_InvoiceParams.IsPaymentVoided = true;
            //string _PaymentNumber = string.Empty;
            //Check if has payment or if has payment check payment status
            //_PaymentNumber = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNoByInvoiceNo(tblInvoiceHdr.InvoiceNo);
            //if (!string.IsNullOrEmpty(_PaymentNumber))
            //{
            //    string _PaymentStatus = string.Empty;
            //    _PaymentStatus = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(_PaymentNumber);
            //    if (_PaymentStatus != "VOID")
            //    {
            //          _InvoiceParams.IsPaymentVoided = false;
            //    }
            //}

            return _InvoiceRules.CanDelete(_InvoiceParams);
        }

        public void VoidPayment(string SelectedPaymentNo, string EmpCode)
        {
            _ServiceUnit.PaymentService.VoidPayment(SelectedPaymentNo, EmpCode, "");
            //string _PaymentRequestStat = string.Empty;
            //if (_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(SelectedPaymentNo) == "POSTED PAYMENT")
            //{
            //    //REVERSE PAYMENT kung posted lang
            //    //List<string> DtlPaymentNo = new List<string>();
            //    //DtlPaymentNo = _RepositoryUnit.TblPaymentDtlRepository.GetPaymentDtlList(SelectedPaymentNo);
            //    //foreach (string _DtlPaymentNo in DtlPaymentNo)
            //    //{
            //    //    string LedgerNo = _RepositoryUnit.TblGeneralLedgerRepository.GenerateLedgerNo();
            //    _RepositoryUnit.TblGeneralLedgerRepository.VoidPaymentByPaymentNo(SelectedPaymentNo, EmpCode);
            //    //}
            //    //_RepositoryUnit.TblGeneralLedgerRepository.UpdateAsVOID(SelectedPaymentNo, "PMT");
            //    _PaymentRequestStat = "VO";
            //    _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(SelectedPaymentNo, "PMT", "VOID", EmpCode);
            //}
            //else
            //{
            //    _PaymentRequestStat = "NINV";
            //}
            ////UPDATE STATUS OF PAYMENT IN TBLPAYMENTHDR
            //_RepositoryUnit.TblPaymentHdrRepository.UpdatePaymentAsVoid(SelectedPaymentNo,EmpCode,_RepositoryUnit.RefServerDateRepository.GetServerDate_Today());

            //if (_RepositoryUnit.TblAPVBalanceRepository.GetBalanceByAPVNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo)) > 0)
            //{
            //    _RepositoryUnit.TblAPVBalanceRepository.Delete(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo));
            //}

            ////UPDATE STATUS OF PAYMENT REQUEST
            //string VendorID = string.Empty;
            //VendorID = _RepositoryUnit.TblPaymentHdrRepository.GetVendorIDByPaymentNo(SelectedPaymentNo);
            //string _InvoiceNo = _RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(SelectedPaymentNo);
            ////if (_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTypeByAPVNo(_InvoiceNo) == "PR")
            ////{
            //    bool _success = false;
            //    string _Reference = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(_InvoiceNo);
            //    string _VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(_InvoiceNo);
            //    DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            //    _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(_Reference, _CurrentDate, ref _success, _PaymentRequestStat, EmpCode, _VendorID);
            ////}
            ////_RepositoryUnit.TblPaymentHdrRepository.VoidPayment(PaymentNumber);
        }

        public void VoidInvoiceByInvoiceNo(string InvoiceNo, string EmpCode, string VoidStatus)
        {
            string _PaymentRequestStatus = string.Empty;
            if (_RepositoryUnit.TblInvoiceHdrRepository.GetAPVStatusByAPVNo(InvoiceNo) == "POSTED")
            {
                //IList<TblInvoiceDtl> InvoiceDtlList = _RepositoryUnit.TblInvoiceDtlRepository.GetListInvoiceDtlByInvoiceNo(InvoiceNo);
                //foreach (TblInvoiceDtl item in InvoiceDtlList)
                //{
                //    string GeneratedLedgerNo = _RepositoryUnit.TblGeneralLedgerRepository.GenerateLedgerNo();

                //    _RepositoryUnit.TblGeneralLedgerRepository.VoidInvoiceByInvoiceNo(InvoiceNo, GeneratedLedgerNo, EmpCode, item.InvoiceDtlNo);
                //}
                //_RepositoryUnit.TblGeneralLedgerRepository.UpdateAsVOID(InvoiceNo, "INV");
                _RepositoryUnit.TblGeneralLedgerRepository.VoidInvoiceByInvoiceNo(InvoiceNo, EmpCode);
                _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(InvoiceNo, "INV", "VOID", EmpCode);
            }

            //Update Invoice as VOID
            switch (VoidStatus)
            {
                case "POSTED APV":
                    _RepositoryUnit.TblInvoiceHdrRepository.ReUseAPV(InvoiceNo, EmpCode, _RepositoryUnit.RefServerDateRepository.GetServerDate_Today());
                    //_RepositoryUnit.TblInvoiceDtlRepository.DeleteDtlByInvoiceNo(InvoiceNo);
                    _PaymentRequestStatus = "APP";
                    break;
                default:
                    _RepositoryUnit.TblInvoiceHdrRepository.InvoiceUpdatAsVOID(InvoiceNo, EmpCode, _RepositoryUnit.RefServerDateRepository.GetServerDate_Today());
                    _PaymentRequestStatus = "VO";
                    break;
            }

            //Update APPROVED/NEW in PaymentRequest
            //if (_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTypeByAPVNo(InvoiceNo) == "PR")
            //{
            bool _success = false;
            string _Reference = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(InvoiceNo);
            string _VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(InvoiceNo);
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(_Reference, _CurrentDate, ref _success, _PaymentRequestStatus, EmpCode, _VendorID);
            //}
        }

        public bool CanUpdate(TblInvoiceHdr tblInvoiceHdr, IList<TblInvoiceDtl> InvoiceDtl_List, qryTotalInvoiceDebitCredit qryTotalInvoiceDebitCredit,
            string _SelectedClassID, string CompanyCode, TblPrepaymentExpense TblPrepaymentExpense)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            _InvoiceParams.AP_Total = 0;
            _InvoiceParams.Is_Different_AP = false;
            _InvoiceParams.IsPostingOnGoing = false;
            _InvoiceParams.IsInvalidAcctCode = false;
            _InvoiceParams.DisbursementAmount = tblInvoiceHdr.Disbursement;
            _InvoiceParams.IsPrepaymentExpenseEmpty = false;

            if (_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(tblInvoiceHdr.ClassID).ToUpper().Equals("PREPAYMENT"))
            {
                if (!Utilities.Utility.IsValidEntity(TblPrepaymentExpense))
                {
                    _InvoiceParams.IsPrepaymentExpenseEmpty = true;
                }
            }

            if (!String.IsNullOrEmpty(_RepositoryUnit.TblOnPostingAPVRepository.CheckOnPostingAPV(tblInvoiceHdr.InvoiceNo)))
            {
                _InvoiceParams.IsPostingOnGoing = true;
            }

            _InvoiceParams.TblInvoiceHdr = tblInvoiceHdr;
            _InvoiceParams.TblInvoiceDtlList = InvoiceDtl_List;
            _InvoiceParams.qryTotalInvoiceDebitCredit = qryTotalInvoiceDebitCredit;
            IList<RefAPDeductionList> _RefAPDeductionList = new List<RefAPDeductionList>();
            _RefAPDeductionList = _RepositoryUnit.RefAPDeductionListRepository.GetAPDeductionsList();

            string _AP = string.Empty;
            if (_RefAPDeductionList.Where(x => x.ClassID.ToUpper() == _SelectedClassID.ToUpper() && x.IsForDeduction).ToList().Count() > 0)
            {
                var List = _RefAPDeductionList.Where(b => b.ClassID.ToUpper().Equals(_SelectedClassID.ToUpper()) && b.IsForDeduction).Select(a => a.AccountCode).ToList();
                _InvoiceParams.DisbursementAmount = InvoiceDtl_List.Where(a => List.Contains(a.AccountCode)).Sum(a => a.Credit);
                _InvoiceParams.AP_Total = _InvoiceParams.DisbursementAmount;
            }
            else
            {
                switch (_SelectedClassID.ToUpper())
                {
                    case "PAYROLL":

                        _InvoiceParams.Is_Different_AP = true;
                        for (int i = 0; i < InvoiceDtl_List.Count; i++)
                        {
                            if (_RefAPDeductionList.Where(x => x.ClassID == "PAYROLL").ToList().Count() <= 0)
                            {
                                //bool _Continue = true;

                                if (InvoiceDtl_List[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE")
                                {
                                    _InvoiceParams.Is_Different_AP = false;
                                    _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                                    break;
                                }
                                continue;
                            }

                            for (int row = 0; row < _RefAPDeductionList.Count; row++)
                            {
                                if (_RefAPDeductionList[row].ClassID == "PAYROLL" && !_RefAPDeductionList[row].IsForDeduction)
                                {
                                    if (InvoiceDtl_List[i].AccountDesc.ToUpper() == _RefAPDeductionList[row].AccountDesc.ToUpper())
                                    {
                                        _InvoiceParams.Is_Different_AP = false;
                                        _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                                        break;
                                    }
                                }
                            }
                            //switch (CompanyCode.ToUpper())
                            //{
                            //    case "SPLPI":
                            //    case "TSPLP":
                            //    case "NFMCD":

                            //        if (InvoiceDtl_List[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE -TRADE")
                            //        {
                            //            _InvoiceParams.Is_Different_AP = false;
                            //            _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                            //            break;
                            //        }
                            //        break;

                            //    default:

                            //        if (InvoiceDtl_List[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE")
                            //        {
                            //            _InvoiceParams.Is_Different_AP = false;
                            //            _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                            //            break;
                            //        }

                            //        break;
                            //}

                            if (!_InvoiceParams.Is_Different_AP)
                            {
                                break;
                            }

                            _InvoiceParams.Is_Different_AP = true;
                            _InvoiceParams.AP_Total = InvoiceDtl_List[i].Credit;
                        }

                        break;

                    default:

                        for (int i = 0; i < InvoiceDtl_List.Count; i++)
                        {
                            bool _Continue = true;

                            if (InvoiceDtl_List[i].AccountCode == "5511100" && InvoiceDtl_List[i].AccountDesc.ToUpper() == "LIGHT AND WATER")
                            {
                                _InvoiceParams.IsInvalidAcctCode = true;
                                break;
                            }

                            foreach (RefAPDeductionList item in _RefAPDeductionList)
                            {
                                if (InvoiceDtl_List[i].AccountDesc.ToUpper() == item.AccountDesc.ToUpper() && item.IsForDeduction && string.IsNullOrEmpty(item.ClassID))
                                {
                                    _Continue = false;
                                    break;
                                }
                            }

                            if (InvoiceDtl_List[i].AccountDesc.ToUpper().Contains("PAYABLE") && _Continue && InvoiceDtl_List[i].Credit > 0)
                            {
                                if (string.IsNullOrEmpty(_AP))
                                {
                                    _AP = InvoiceDtl_List[i].AccountDesc.ToUpper();
                                }

                                if (InvoiceDtl_List[i].AccountDesc.ToUpper() != _AP)
                                {
                                    //if (InvoiceDtl_List[i].Debit > 0)
                                    //{
                                    //    continue;
                                    //}
                                    if (string.IsNullOrEmpty(_RepositoryUnit.RefDisbursementAccountRepository.CheckDisbursementAccount(InvoiceDtl_List[i].AccountCode)))
                                    {
                                        _InvoiceParams.Is_Different_AP = true;
                                        break;
                                    }
                                }

                                //_InvoiceParams.Payables++;
                                _InvoiceParams.AP_Total += InvoiceDtl_List[i].Credit;
                            }
                        }
                        break;
                }
            }





            //if (_SelectedClassID.ToUpper() == "PAYROLL" && CompanyCode.Contains("SPLPI"))
            //{

            //}
            //else
            //{

            //}

            //switch (_SelectedClassID.ToUpper())
            //{
            //    case "PAYROLL":

            //        break;
            //    default:

            //        break;
            //}

            _InvoiceParams.Check_AccountCode = false;
            foreach (TblInvoiceDtl item in InvoiceDtl_List)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCodeByDescAndAcctCode(item.AccountCode, item.AccountDesc)))
                {
                    _InvoiceParams.Check_AccountCode = true;
                    break;
                }
            }

            //_InvoiceParams.Duplicate = 
            _InvoiceParams.IsPurposeEmpty = false;
            if (string.IsNullOrEmpty(tblInvoiceHdr.Remarks))
            {
                _InvoiceParams.IsPurposeEmpty = true;
            }

            _InvoiceParams.APVStatus = _RepositoryUnit.TblInvoiceHdrRepository.GetAPVStatusByAPVNo(tblInvoiceHdr.InvoiceNo);

            return _InvoiceRules.CanUpdate(_InvoiceParams);
        }

        public void UpdateInvoice(TblInvoiceHdr tblInvoiceHdr, IList<TblInvoiceDtl> Dtl_List, TblPrepaymentExpense TblPrepaymentExpense)
        {
            //tblInvoiceHdr.InvoiceNo = InvoiceNo;
            tblInvoiceHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblInvoiceHdrRepository.Update(tblInvoiceHdr);

            _RepositoryUnit.TblInvoiceDtlRepository.DeleteDtlByInvoiceNo(tblInvoiceHdr.InvoiceNo);

            foreach (TblInvoiceDtl item in Dtl_List)
            {
                item.InvoiceNo = tblInvoiceHdr.InvoiceNo;
                item.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                _RepositoryUnit.TblInvoiceDtlRepository.Create(item);
                //switch(item.InvoiceNo.ToString())
                //{
                //    case "New": 
                //        item.InvoiceNo = tblInvoiceHdr.InvoiceNo;
                //        item.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                //        _RepositoryUnit.TblInvoiceDtlRepository.Create(item); 
                //        break;

                //    case "Deleted":
                //        _RepositoryUnit.TblInvoiceDtlRepository.Delete(item.InvoiceDtlNo);
                //        break; 
                //}

                //var oldEntity = _RepositoryUnit.TblPaymentRequestDtlRepository.Read(item.InvoiceDtlNo);

                //if (oldEntity != null)
                //{
                //    //item.InvoiceNo = tblInvoiceHdr.InvoiceNo;
                //    _RepositoryUnit.TblInvoiceDtlRepository.Update(item);
                //}
            }

            if (_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(tblInvoiceHdr.ClassID).ToUpper().Equals("PREPAYMENT"))
            {
                CreatePrepaymentExpense(TblPrepaymentExpense, tblInvoiceHdr.InvoiceNo);
            }

            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(tblInvoiceHdr.InvoiceNo, "INV", "EDITED", tblInvoiceHdr.AuditUser);
        }

        public void CreatePrepaymentExpense(TblPrepaymentExpense TblPrepaymentExpense, string APVNo)
        {
            //TblPrepaymentExpense _TblPrepaymentExpense = new TblPrepaymentExpense();
            //_TblPrepaymentExpense.APVNo = TblPrepaymentExpense.APVNo;
            //_TblPrepaymentExpense.ExpenseAcctCode = TblPrepaymentExpense.ExpenseAcctCode;
            //_TblPrepaymentExpense.BranchAcctCode = TblPrepaymentExpense.BranchAcctCode;

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblPrepaymentExpenseRepository.CheckPrepaymentApvNo(APVNo)))
            {
                _RepositoryUnit.TblPrepaymentExpenseRepository.Delete(APVNo);
            }

            _RepositoryUnit.TblPrepaymentExpenseRepository.Create(TblPrepaymentExpense);
        }

        public IList<TblInvoiceDtl> GetListInvoiceDtlByInvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceDtlRepository.GetListInvoiceDtlByInvoiceNo(InvoiceNo);
        }

        public DataTable readExcelFileContents(string SourceFile)
        {
            return _RepositoryUnit.FileUploadRepository.readExcelFileContents_APV(SourceFile);
        }

        public bool CheckSingleLoader(qrySingleLoaderContents qrySingleLoaderContents)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            _InvoiceParams.Check_DeptCode = true;
            _InvoiceParams.Check_AccountCode = true;
            _InvoiceParams.qryExcelFileContent = qrySingleLoaderContents;

            if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(qrySingleLoaderContents.AccountCode)))
            {
                _InvoiceParams.Check_AccountCode = false;
            }

            //if (!string.IsNullOrEmpty(qryExcelFileContent.DepartmentCode))
            //{
            //    if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckAccountDeptCode(qryExcelFileContent.DepartmentCode)))
            //    {
            //        _InvoiceParams.Check_DeptCode = false;
            //    }
            //}


            return _InvoiceRules.CanUploadToGrid(_InvoiceParams);
        }

        public IList<qryPostingInvoiceList> GetInvoiceList()
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceList();
        }

        public void PostInvoice(string InvoiceNo, string EmpCode, RefCompany RefCompany)
        {
            //IList<TblInvoiceDtl> InvoiceDtlList = _RepositoryUnit.TblInvoiceDtlRepository.GetListInvoiceDtlByInvoiceNo(InvoiceNo);

            //foreach (TblInvoiceDtl item in InvoiceDtlList)
            //{
            //string GeneratedLedgerNo = _RepositoryUnit.TblGeneralLedgerRepository.GenerateLedgerNo();

            _RepositoryUnit.TblGeneralLedgerRepository.PostInvoice(InvoiceNo, EmpCode);
            //}
            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(InvoiceNo, "INV", "POSTED", EmpCode);
            //_RepositoryUnit.TblInvoiceHdrRepository.InvoiceUpdatAsPosted(InvoiceNo, EmpCode); 
            if (RefCompany.CompanyClass.Equals("CH"))
            {
                string _SystemCode = string.Empty;
                _SystemCode = _RepositoryUnit.TblDataSourceHdrRepository.GetSystemCodeByRefNo(_RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(InvoiceNo));
                qryUpdateStatusAuth _qryUpdatePR = new qryUpdateStatusAuth();
                _qryUpdatePR.PRRefNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(InvoiceNo);
                _qryUpdatePR.PersonID = "ACCTG-POST";
                _qryUpdatePR.StatusType = "AP";
                Utilities.Utility.UpdateSPASv2PRStatus(_qryUpdatePR, _SystemCode);
            }
        }

        public IList<RefPaymentType> readRefFormOfPaymentList()
        {
            return _RepositoryUnit.RefPaymentTypeRepository.PaymentTypeList();
        }

        public IList<qryPaymentTypeBankAccounts> readCompanyPaymentsBankAccounts()
        {
            var a = _RepositoryUnit.RefBankAccountRepository.readCompanyPaymentsBankAccounts();
            string _AccountNo = _RepositoryUnit.RefBankAssignmentRepository.GetTopAccountNo();
            if (!string.IsNullOrEmpty(_AccountNo))
            {
                a = a.OrderBy(g => g.AccountNo == _AccountNo ? 0 : 1)
                                      .ThenBy(g => g.PaymentType).ToList();
            }
            return a;
        }

        public bool Invoice_BatchUpload_CheckUploadingDetails(IList<qryBatchLoaderContents> qryInvoiceBU_ExcelDetails_List, qryBatchLoaderContents _qryInvoiceBU_ExcelDetails,
            int Index, bool _IsRefNoRepeated, string CompanyCode)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            decimal? _TotalDebit = 0;
            decimal? _TotalCredit = 0;

            _InvoiceParams.Duplicate = qryInvoiceBU_ExcelDetails_List.GroupBy(s => s.Reference_No)
                             .Where(g => g.Count() > 1)
                             .Select(g => g.Key).ToList();

            _InvoiceParams.ExcelRow = Index + 2;
            _InvoiceParams.IsVendorName_Provided = true;
            _InvoiceParams.IsVendorID_Provided = true;
            _InvoiceParams.IsDebitCredit_Equal = false;
            _InvoiceParams.IsLessThan_Date = false;
            _InvoiceParams.IsValid_InvoiceDate = true;
            _InvoiceParams.Check_BU_VendorATC = string.Empty;
            _InvoiceParams.qryBatchLoaderContents = _qryInvoiceBU_ExcelDetails;

            _InvoiceParams.Check_VendorID = _RepositoryUnit.TblVendorRepository.CheckVendorID(_qryInvoiceBU_ExcelDetails.Vendor_ID);
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(_qryInvoiceBU_ExcelDetails.Reference_No);
            _InvoiceParams.Check_ClassIDDesc = _RepositoryUnit.RefPaymentRequestTypeRepository.Check_ClassIDDesc(_qryInvoiceBU_ExcelDetails.Class_ID);

            //if (string.IsNullOrEmpty(_qryInvoiceBU_ExcelDetails.Vendor_ID))
            //{
            //    _InvoiceParams.IsVendorID_Provided = false;
            //}
            //else
            //{
            //    if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(_qryInvoiceBU_ExcelDetails.Vendor_ID)))
            //    {
            if (string.IsNullOrEmpty(_qryInvoiceBU_ExcelDetails.Vendor_CompanyName))
            {
                //_InvoiceParams.IsVendorID_Provided = false;
                _InvoiceParams.IsVendorName_Provided = false;
            }
            //    }
            //}

            _InvoiceParams.Check_BU_AccountsDeptCode = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(_qryInvoiceBU_ExcelDetails.Account_DeptCode.ToUpper().TrimStart().TrimEnd());

            _TotalDebit = _qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT + _qryInvoiceBU_ExcelDetails.DEBIT_INPUT;
            _TotalCredit = _qryInvoiceBU_ExcelDetails.CREDIT_WTAX + _qryInvoiceBU_ExcelDetails.CREDIT_MISC
                                + _qryInvoiceBU_ExcelDetails.CREDIT_AP;

            if (_TotalDebit == _TotalCredit)
            {
                _InvoiceParams.IsDebitCredit_Equal = true;
            }

            if (string.IsNullOrEmpty(_qryInvoiceBU_ExcelDetails.InvoiceDate))
            {
                _qryInvoiceBU_ExcelDetails.InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString("MM/dd/yyyy");
            }

            if (!IsDateTime(_qryInvoiceBU_ExcelDetails.InvoiceDate))
            {
                //DateTime temp;
                //if (DateTime.TryParse(_qryInvoiceBU_ExcelDetails.InvoiceDate, out temp))
                //{
                //    // Yay :)
                //}
                //else
                //{
                //    // Aww.. :(
                //}

                //DateTime dateValue;
                //if (!DateTime.TryParseExact(_qryInvoiceBU_ExcelDetails.InvoiceDate, formats,
                //                 new CultureInfo("en-US"),
                //                 DateTimeStyles.None,
                //                 out dateValue) )
                //{
                //Invalid date
                //log , show error
                _InvoiceParams.IsValid_InvoiceDate = false;
                //}
            }

            // Check Debit Credit.
            _InvoiceParams.IsComputedDebitCredit_Equal = true;
            IList<RefAcctMapSetup> RefAcctMapSetup = new List<RefAcctMapSetup>();
            IList<TblInvoiceDtl> _TblInvoiceDtl_List = new List<TblInvoiceDtl>();
            RefAcctMapSetup = _RepositoryUnit.RefAcctMapSetupRepository.GetAcctMapSetup_List(_qryInvoiceBU_ExcelDetails.Class_ID);
            foreach (RefAcctMapSetup AcctMap in RefAcctMapSetup)
            {
                TblInvoiceDtl _TblInvoiceDtl = new TblInvoiceDtl();
                _TblInvoiceDtl.AccountDesc = _ServiceUnit.COAService.GetAccountCodeDescByAccCode(AcctMap.AccountCode);
                switch (AcctMap.Category)
                {
                    case "EXPENSE":

                        _TblInvoiceDtl.Debit = _qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT;
                        _TblInvoiceDtl.Credit = 0.00M;
                        break;

                    case "MISCELLANEOUS":
                        _TblInvoiceDtl.Debit = 0.00M;
                        _TblInvoiceDtl.Credit = _qryInvoiceBU_ExcelDetails.CREDIT_MISC;
                        break;

                    case "ACCOUNTS PAYABLE":
                        _TblInvoiceDtl.Debit = 0.00M;
                        _TblInvoiceDtl.Credit = _qryInvoiceBU_ExcelDetails.CREDIT_AP;
                        break;

                    case "WITHOLDING TAX":
                        _TblInvoiceDtl.Debit = 0.00M;
                        _TblInvoiceDtl.Credit = _qryInvoiceBU_ExcelDetails.CREDIT_WTAX;
                        break;

                    case "INPUT TAX":
                        _TblInvoiceDtl.Debit = _qryInvoiceBU_ExcelDetails.DEBIT_INPUT;
                        _TblInvoiceDtl.Credit = 0.00M;
                        break;
                }
                _TblInvoiceDtl_List.Add(_TblInvoiceDtl);
            }

            decimal _TotalDbit = 0.00M;
            decimal _TotalCrdit = 0.00M;

            _TotalDbit = Math.Round(_TblInvoiceDtl_List.Sum(a => a.Debit), 2);
            _TotalCrdit = Math.Round(_TblInvoiceDtl_List.Sum(a => a.Credit), 2);


            if (_TotalDbit != _TotalCrdit)
            {
                //if (_qryInvoiceBU_ExcelDetails.Class_ID.ToUpper() != "OTHER PAYABLES")
                if (!_RepositoryUnit.RefPaymentRequestTypeRepository.IsUserInputByClassIDDesc(_qryInvoiceBU_ExcelDetails.Class_ID.ToUpper()))
                {
                    _InvoiceParams.IsComputedDebitCredit_Equal = false;
                    _InvoiceParams.TblInvoiceDtlList = _TblInvoiceDtl_List;
                }
            }

            _InvoiceParams.ClassIDList = new List<string>();
            _InvoiceParams.ClassIDList = _RepositoryUnit.RefAcctMapSetupRepository.GetDistinctClassIDsForBatchUpload();

            _InvoiceParams.IsRefNoRepeated = _IsRefNoRepeated;

            //Check Main Company dept code if exists in Tblchartofaccountsdeptcode

            string _CompanyMainDeptCode = string.Empty;
            _CompanyMainDeptCode = _RepositoryUnit.RefCompanyMainRepository.GetDeptCodeByCompanyCode(CompanyCode);
            _InvoiceParams.IsCompanyMainDeptCodeExists = true;

            if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(_CompanyMainDeptCode)))
            {
                _InvoiceParams.IsCompanyMainDeptCodeExists = false;
            }

            //check special char
            //Regex rgx = new Regex("[^A-Za-z0-9]");
            //bool hasSpecialChars = rgx.IsMatch(_qryInvoiceBU_ExcelDetails.Vendor_CheckName.TrimStart().TrimEnd());

            _InvoiceParams.HasSpecialChar = false;
            if (CheckSpecialChar(_qryInvoiceBU_ExcelDetails.Vendor_CheckName.TrimStart().TrimEnd(), _qryInvoiceBU_ExcelDetails.PaymentType))
            {
                _InvoiceParams.HasSpecialChar = true;
            }

            if (CheckSpecialChar(_qryInvoiceBU_ExcelDetails.Reason.TrimStart().TrimEnd(), _qryInvoiceBU_ExcelDetails.PaymentType))
            {
                _InvoiceParams.HasSpecialChar = true;
            }

            if (CheckSpecialChar(_qryInvoiceBU_ExcelDetails.Purpose.TrimStart().TrimEnd(), _qryInvoiceBU_ExcelDetails.PaymentType))
            {
                _InvoiceParams.HasSpecialChar = true;
            }

            _InvoiceParams.IsPurposeEmpty = false;
            if (string.IsNullOrEmpty(_qryInvoiceBU_ExcelDetails.Purpose) || string.IsNullOrWhiteSpace(_qryInvoiceBU_ExcelDetails.Purpose))
            {
                _InvoiceParams.IsPurposeEmpty = true;
            }

            _InvoiceParams.IsNoDisbursementAmount = false;
            if (_qryInvoiceBU_ExcelDetails.CREDIT_AP <= 0)
            {
                _InvoiceParams.IsNoDisbursementAmount = true;
            }

            return _InvoiceRules.CanBatchUpload(_InvoiceParams);
        }

        //Another Option
        public static bool CheckSpecialChar(string input, int PaymentType)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }
            string specialChar = string.Empty;
            switch (PaymentType)
            {
                case 3:
                    specialChar = @"|!$%=?»«@£§€{};~'<>Ü";
                    break;
                default:
                    specialChar = @"|!$%=?»«@£§€{};~'<>Ü*#Ññ";
                    break;
            }

            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }

        public static bool IsDateTime(string txtDate)
        {
            DateTime tempDate;
            return DateTime.TryParse(txtDate, out tempDate);
        }

        public DataTable readBatchUploadExcelFile(string SourceFile)
        {
            //DataTable dt = new DataTable();
            //dt = _RepositoryUnit.FileUploadRepository.readBatchUpload(SourceFile);
            //for (int i = 0; i < dt.Rows.Count ; i++)
            //{
            //    string a = dt.Rows[i][0].ToString();
            //}
            return _RepositoryUnit.FileUploadRepository.readBatchUpload(SourceFile);
            //return dt;
        }

        public IList<qryInvoiceBUHdr> GetBUHdr(IList<qryBatchLoaderContents> _qryInvoiceBU_ExcelDetails, string EmpCode, string DeptCode)
        {
            //IList<qryInvoiceBUHdr> NewHdrsList = new List<qryInvoiceBUHdr>();
            //foreach (qryInvoiceBUHdr item in _qryInvoiceBU_ExcelDetails)
            //{ 
            //    item.InvoiceType = "BU";
            //    item.Status = "NEW";
            //    item.DeptCode = DeptCode; 
            //    item.Disbursement = GetDisbursement_BU(item.ClassID,item.AmountDue,item.VendorATC,item.VendorID);
            //    item.VendorName = _RepositoryUnit.TblVendorRepository.ReadVendorName(item.VendorID);
            //    item.ClassIDDesc = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(item.ClassID);
            //} 
            //return _qryInvoiceBU_ExcelDetails;
            IList<qryInvoiceBUHdr> _qryInvoiceBUHdrs = new List<qryInvoiceBUHdr>();
            qryInvoiceBUHdr _qryInvoiceBUHdr = new qryInvoiceBUHdr();

            foreach (qryBatchLoaderContents item in _qryInvoiceBU_ExcelDetails)
            {
                _qryInvoiceBUHdr.InvoiceType = "BU";
                _qryInvoiceBUHdr.ReferenceNo = item.Reference_No;
                _qryInvoiceBUHdr.ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(item.Class_ID);
                _qryInvoiceBUHdr.ClassIDDesc = item.Class_ID;
                _qryInvoiceBUHdr.Status = "NEW";
                _qryInvoiceBUHdr.VendorID = item.Vendor_ID;
                _qryInvoiceBUHdr.VendorATC = item.Vendor_ATC;
                _qryInvoiceBUHdr.DeptCode = DeptCode;
                _qryInvoiceBUHdr.AccountNumber = item.AccountNo;
                _qryInvoiceBUHdr.PaymentType = item.PaymentType;
                _qryInvoiceBUHdr.VendorBankAcctNo = item.Vendor_BankAccountNo;
                _qryInvoiceBUHdr.AmountDue = item.DEBIT_AMOUNT;
                _qryInvoiceBUHdr.Disbursement = item.CREDIT_AP;
                _qryInvoiceBUHdr.AccountsDeptCode = item.Account_DeptCode;
                _qryInvoiceBUHdr.CheckName = item.Vendor_CheckName;
                _qryInvoiceBUHdr.Reason = item.Reason;

                _qryInvoiceBUHdrs.Add(_qryInvoiceBUHdr);
            }
            return _qryInvoiceBUHdrs;
        }

        public decimal GetDisbursement_BU(int ClassID, decimal AmountDue, string VendorATC, string VendorID)
        {
            string AccountCode = _RepositoryUnit.TblCOARepository.GetDisbursementAccountCode(ClassID);

            return _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(AccountCode, AmountDue, VendorATC, ClassID, VendorID);
        }

        public IList<TblInvoiceDtl> GenerateBUDtl(TblInvoiceHdr Invoice_BUHdr, string CompanyCode)
        {
            IList<TblInvoiceDtl> NewDtlList = new List<TblInvoiceDtl>();

            IList<RefAccountMap> _AccountMap = new List<RefAccountMap>();
            _AccountMap = _ServiceUnit.InvoiceService.GetRefAccountMapInfoByReqType(Invoice_BUHdr.ClassID);

            foreach (RefAccountMap Account in _AccountMap)
            {
                TblInvoiceDtl DtlItem = new TblInvoiceDtl();
                string MainCompanyDeptCode = _RepositoryUnit.RefCompanyMainRepository.GetDeptCodeByCompanyCode(CompanyCode);
                string _AccountType = string.Empty;
                qryAccountCodesByAccountDept COA = new qryAccountCodesByAccountDept();

                COA = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(Invoice_BUHdr.DeptCode);

                if (COA == null)
                {
                    COA = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(MainCompanyDeptCode);
                }

                _AccountType = _RepositoryUnit.TblCOARepository.GetAccountCodeTypeByAccountCode(Account.AccountCode);

                qryAccountCodesByAccountDept COADept_MainCompany = new qryAccountCodesByAccountDept();
                COADept_MainCompany = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(MainCompanyDeptCode);
                switch (_AccountType)
                {
                    case "EXPENSE":

                        DtlItem.TerritoryCode = COA.TerAccountCode;
                        DtlItem.DivisionCode = COA.DivAccountCode;
                        DtlItem.DepartmentCode = COA.DeptAccountCode;
                        break;
                    default:
                        DtlItem.TerritoryCode = COADept_MainCompany.TerAccountCode;
                        DtlItem.DivisionCode = COADept_MainCompany.DivAccountCode;
                        DtlItem.DepartmentCode = COADept_MainCompany.DeptAccountCode;
                        break;
                }

                switch (Account.AccountCode)
                {
                    case "4411501":

                        DtlItem.TerritoryCode = COA.TerAccountCode;
                        DtlItem.DivisionCode = COA.DivAccountCode;
                        DtlItem.DepartmentCode = COA.DeptAccountCode;

                        break;
                }

                DtlItem.InvoiceNo = "New";
                //DtlItem.RefNo = Invoice_BUHdr.ReferenceNo; ;
                DtlItem.AccountCode = Account.AccountCode;
                DtlItem.AccountDesc = _ServiceUnit.COAService.GetAccountCodeDescByAccCode(Account.AccountCode);
                GenerateDebitCredit_BU(Account, ref DtlItem, Invoice_BUHdr.AmountDue, Invoice_BUHdr.VendorATC, Invoice_BUHdr.ClassID, Invoice_BUHdr.VendorID);
                NewDtlList.Add(DtlItem);
            }

            return NewDtlList;
        }

        public void GenerateDebitCredit_BU(RefAccountMap RefAccountMap, ref TblInvoiceDtl TblInvoiceDtl, decimal AmountDue, string VendorATC, int ClassID, string VendorID)
        {
            if (RefAccountMap.NormalBalance == "DEBIT")
            {
                TblInvoiceDtl.Debit = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(TblInvoiceDtl.AccountCode, AmountDue, VendorATC, ClassID, VendorID);
                //txtAmountDue.Text = string.Format("{0:0#,0.####}", Convert.ToDecimal(txtAmountDue.Text));
            }

            if (RefAccountMap.NormalBalance == "CREDIT")
            {
                TblInvoiceDtl.Credit = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(TblInvoiceDtl.AccountCode, AmountDue, VendorATC, ClassID, VendorID);
            }
        }

        public TblInvoiceHdr readSelectedBUHdrByRef(IList<qryInvoiceBUHdr> InvoiceBUHdr_List, string SelectedBURefNo)
        {
            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();

            foreach (qryInvoiceBUHdr item in InvoiceBUHdr_List)
            {
                if (SelectedBURefNo == item.ReferenceNo)
                {
                    _TblInvoiceHdr.InvoiceType = item.InvoiceType;
                    _TblInvoiceHdr.ReferenceNo = item.ReferenceNo;
                    _TblInvoiceHdr.ClassID = item.ClassID;
                    _TblInvoiceHdr.Status = item.Status;
                    _TblInvoiceHdr.VendorID = item.VendorID;
                    _TblInvoiceHdr.VendorATC = item.VendorATC;
                    _TblInvoiceHdr.DeptCode = item.DeptCode;
                    _TblInvoiceHdr.AccountNumber = item.AccountNumber;
                    _TblInvoiceHdr.PaymentType = item.PaymentType;
                    _TblInvoiceHdr.VendorBankAcctNo = item.VendorBankAcctNo;
                    _TblInvoiceHdr.AmountDue = item.AmountDue;
                    _TblInvoiceHdr.Disbursement = item.Disbursement;
                    _TblInvoiceHdr.CheckName = item.CheckName;
                    _TblInvoiceHdr.Remarks = item.Reason;
                }
            }

            return _TblInvoiceHdr;
        }

        public IList<TblInvoiceDtl> readSelectedBUDtlByRef(IList<qryInvoiceBUDtl> BUInvoiceDtl_List, string SelectedBURefNo)
        {
            IList<TblInvoiceDtl> InvoiceDtl_List = new List<TblInvoiceDtl>();

            foreach (qryInvoiceBUDtl item in BUInvoiceDtl_List)
            {
                if (SelectedBURefNo == item.RefNo)
                {
                    TblInvoiceDtl InvoiceDtl = new TblInvoiceDtl();

                    InvoiceDtl.AccountCode = item.AccountCode;
                    InvoiceDtl.AccountDesc = item.AccountDesc;
                    InvoiceDtl.TerritoryCode = item.TerritoryCode;
                    InvoiceDtl.DivisionCode = item.DivisionCode;
                    InvoiceDtl.DepartmentCode = item.DepartmentCode;
                    InvoiceDtl.Debit = item.Debit;
                    InvoiceDtl.Credit = item.Credit;

                    InvoiceDtl_List.Add(InvoiceDtl);
                }
            }

            return InvoiceDtl_List;
        }

        //Same process iba ang Criteria
        public IList<qryWithHoldingTax> GetWithHoldingTax_BU(string VendorID, int ClassID, string InvoiceNo, string RefNo, string VendorATC)
        {
            // if vendor has VAT ask sir dave   
            IList<TblVendorATC> _TblVendorATC = new List<TblVendorATC>();
            IList<qryWithHoldingTax> _qryWithHoldingTaxes = new List<qryWithHoldingTax>();
            qryWithHoldingTax _qryWithHoldingTax = new qryWithHoldingTax();
            decimal AmountDue = 0.00M;
            if (VendorATC != "NA")
            {
                AmountDue = _RepositoryUnit.TblInvoiceHdrRepository.GetAmountDueByInvoiceNo(InvoiceNo);

                //foreach (qryInvoiceBUHdr item in BUHdr_List)
                //{
                //    if (item.ReferenceNo == RefNo)
                //    {
                //        AmountDue = item.AmountDue;
                //        break;
                //    }
                //}

                if (AmountDue == null || AmountDue == 0.00M)
                {
                    return _qryWithHoldingTaxes;
                }

                _TblVendorATC = _RepositoryUnit.TblVendorATCRepository.GetVendorATC(VendorID);

                if (_TblVendorATC.Count > 0)
                {
                    string AccountCode = _RepositoryUnit.TblCOARepository.GetAcctCodeUsingSPByReqType(ClassID);
                    string TaxAccountCode = _RepositoryUnit.TblCOARepository.GetTaxAcctCode(ClassID);

                    _qryWithHoldingTax.Name = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(VendorID);
                    _qryWithHoldingTax.ATC = _RepositoryUnit.TblVendorATCRepository.ReadWithholdingTax(VendorATC);

                    if (!string.IsNullOrEmpty(AccountCode))
                    {
                        _qryWithHoldingTax.BaseAmount = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(AccountCode, AmountDue, VendorATC, ClassID, VendorID);
                    }
                    if (!string.IsNullOrEmpty(TaxAccountCode))
                    {
                        _qryWithHoldingTax.Tax = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(TaxAccountCode, AmountDue, VendorATC, ClassID, VendorID);
                    }
                    _qryWithHoldingTaxes.Add(_qryWithHoldingTax);
                }

            }
            return _qryWithHoldingTaxes;
        }

        //public IList<TblInvoiceDtl> ChangeSelectedBUDtl (int ClassID, decimal AmountDue, string VendorATC, string DeptCode)
        //{
        //    IList<RefAccountMap> _AccountMap = new List<RefAccountMap>();
        //    IList<TblInvoiceDtl> _TblInvoiceDtls = new List<TblInvoiceDtl>();
        //    qryAccountCodesByAccountDept _qryInvoiceCOADtl = new qryAccountCodesByAccountDept();

        //    _AccountMap = _ServiceUnit.InvoiceService.GetRefAccountMapInfoByReqType(ClassID); 
        //    _qryInvoiceCOADtl = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(DeptCode);
        //    foreach (RefAccountMap item in _AccountMap)
        //    {
        //        TblInvoiceDtl TblInvoiceDtl = new TblInvoiceDtl();
        //        TblInvoiceDtl.AccountCode = item.AccountCode;
        //        TblInvoiceDtl.AccountDesc = _ServiceUnit.COAService.GetAccountCodeDescByAccCode(item.AccountCode);
        //        TblInvoiceDtl.DepartmentCode = _qryInvoiceCOADtl.DeptAccountCode;
        //        TblInvoiceDtl.DivisionCode = _qryInvoiceCOADtl.DivAccountCode;
        //        TblInvoiceDtl.TerritoryCode = _qryInvoiceCOADtl.TerAccountCode; 
        //        switch (item.NormalBalance)
        //        {
        //            case "DEBIT":
        //                {
        //                    TblInvoiceDtl.Debit = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(item.AccountCode, AmountDue, VendorATC, ClassID);
        //                } 
        //                break;

        //            case "CREDIT":
        //                {
        //                    TblInvoiceDtl.Credit = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(item.AccountCode, AmountDue, VendorATC, ClassID);
        //                } 
        //                break;
        //        }  
        //        _TblInvoiceDtls.Add(TblInvoiceDtl);
        //    }

        //    return _TblInvoiceDtls;
        //}

        //public string readSelectedBU_DeptCode(IList<qryInvoiceBUHdr> InvoiceBUHdr_List, string RefNo)
        //{
        //    string _DeptCode = string.Empty;
        //    foreach (qryInvoiceBUHdr item in InvoiceBUHdr_List)
        //    {
        //        if (RefNo == item.ReferenceNo)
        //        {
        //            _DeptCode = item.AccountsDeptCode;
        //            break;
        //        }
        //    }

        //    return _DeptCode;
        //}

        public bool CanDelete(qryTotalInvoiceDebitCredit qryTotalInvoiceDebitCredit, decimal p)
        {
            throw new NotImplementedException();
        }

        public IList<qryInvoiceBUHdr> DeleteHdrSelectedBU(string RefNo, IList<qryInvoiceBUHdr> List)
        {
            //List<qryInvoiceBUHdr> InvoiceBUHdrList = new List<qryInvoiceBUHdr>();

            //foreach (qryInvoiceBUHdr item in List)
            //{
            //    if (item.ReferenceNo != RefNo)
            //    {
            //        InvoiceBUHdrList.Add(item);
            //    }
            //}

            //for (int i = 0; i < List.Cast<qryInvoiceBUHdr>().Where(a => a.ReferenceNo == RefNo).Count(); i++)
            //{
            List.Remove(List.Cast<qryInvoiceBUHdr>().Where(a => a.ReferenceNo == RefNo).FirstOrDefault());
            //}

            return List;
        }

        public IList<qryInvoiceBUDtl> DeleteDtlBySelectedBU(string RefNo, IList<qryInvoiceBUDtl> List)
        {
            //List<qryInvoiceBUDtl> InvoiceBUDtl = new List<qryInvoiceBUDtl>();

            //foreach (qryInvoiceBUDtl item in List)
            //{
            //    if (item.RefNo != RefNo)
            //    {
            //        InvoiceBUDtl.Add(item);
            //    }
            //}
            List.Remove(List.Cast<qryInvoiceBUDtl>().Where(a => a.RefNo == RefNo).FirstOrDefault());

            return List;
        }

        public bool CanUpdate_BU(decimal AmountDue, qryTotalInvoiceDebitCredit qryTotalInvoiceDebitCredit)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.AmountDue_BU = AmountDue;
            _InvoiceParams.qryTotalInvoiceDebitCredit = qryTotalInvoiceDebitCredit;
            return _InvoiceRules.CanUpdate_BU(_InvoiceParams);
        }

        public IList<qryInvoiceBUHdr> UpdateHdrSelectedBU(string RefNo, IList<qryInvoiceBUHdr> BUHdr_List, TblInvoiceHdr _TblInvoiceHdr)
        {
            foreach (qryInvoiceBUHdr item in BUHdr_List)
            {
                if (item.ReferenceNo == RefNo)
                {
                    item.AccountNumber = _TblInvoiceHdr.AccountNumber;
                    item.CheckName = _TblInvoiceHdr.CheckName;
                    item.Reason = _TblInvoiceHdr.Remarks;

                    break;
                }
            }

            return BUHdr_List;
        }

        public IList<qryInvoiceBUDtl> UpdateDtlBySelectedBU(string RefNo, IList<qryInvoiceBUDtl> BUDtl_List, IList<TblInvoiceDtl> TblInvoiceDtl)
        {
            BUDtl_List.Remove(BUDtl_List.Cast<qryInvoiceBUDtl>().Where(a => a.RefNo == RefNo).FirstOrDefault());

            List<qryInvoiceBUDtl> asd = BUDtl_List.ToList();

            foreach (qryInvoiceBUDtl items in asd)
            {
                if (items.RefNo == RefNo)
                {
                    foreach (qryInvoiceBUDtl item in BUDtl_List)
                    {
                        if (item.RefNo == RefNo)
                        {
                            BUDtl_List.Remove(item);
                            break;
                        }
                    }
                }
            }


            foreach (TblInvoiceDtl Update_BUItem in TblInvoiceDtl)
            {
                List<qryInvoiceBUDtl> NewDtlList = new List<qryInvoiceBUDtl>
                {
                    new qryInvoiceBUDtl
                    {
                        RefNo = RefNo,
                        AccountCode = Update_BUItem.AccountCode,
                        AccountDesc = Update_BUItem.AccountDesc,
                        TerritoryCode = Update_BUItem.TerritoryCode,
                        DivisionCode = Update_BUItem.DivisionCode,
                        DepartmentCode = Update_BUItem.DepartmentCode,
                        Debit = Update_BUItem.Debit,
                        Credit = Update_BUItem.Credit
                    }
                };

                ((List<qryInvoiceBUDtl>)BUDtl_List).AddRange(NewDtlList);

            }
            //Update na ko ng batch. Dito dapat every detail ng batch ma update niya which is nasa tblinvoicedtl 

            return BUDtl_List;
        }

        //public void CreteBU(qryInvoiceBUHdr _qryInvoiceBUHdr, IList<qryInvoiceBUDtl> BUDtl_List, string GeneratedBatchNo, string EmpCode)
        //{
        //        TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();
        //        IList<TblInvoiceDtl> _TblInvoiceDtlList = new List<TblInvoiceDtl>();

        //        _TblInvoiceHdr.InvoiceDate = DateTime.Now;
        //        _TblInvoiceHdr.InvoiceType = _qryInvoiceBUHdr.InvoiceType;
        //        _TblInvoiceHdr.ReferenceNo = _qryInvoiceBUHdr.ReferenceNo;
        //        _TblInvoiceHdr.ClassID = _qryInvoiceBUHdr.ClassID;
        //        _TblInvoiceHdr.Status = _qryInvoiceBUHdr.Status;
        //        _TblInvoiceHdr.VendorID = _qryInvoiceBUHdr.VendorID;
        //        _TblInvoiceHdr.VendorATC = _qryInvoiceBUHdr.VendorATC;
        //        _TblInvoiceHdr.DeptCode = _qryInvoiceBUHdr.DeptCode;
        //        _TblInvoiceHdr.AccountNumber = _qryInvoiceBUHdr.AccountNumber;
        //        _TblInvoiceHdr.PaymentType = _qryInvoiceBUHdr.PaymentType;
        //        _TblInvoiceHdr.VendorBankAcctNo = _qryInvoiceBUHdr.VendorBankAcctNo;
        //        _TblInvoiceHdr.AmountDue = _qryInvoiceBUHdr.AmountDue;
        //        _TblInvoiceHdr.Disbursement = _qryInvoiceBUHdr.Disbursement;
        //        _TblInvoiceHdr.CheckName = _qryInvoiceBUHdr.CheckName;
        //        _TblInvoiceHdr.Remarks = _qryInvoiceBUHdr.Reason;
        //        _TblInvoiceHdr.AuditUser = EmpCode;
        //        _TblInvoiceHdr.AuditDate = DateTime.Now;
        //        _TblInvoiceHdr.EditUser = EmpCode;
        //        _TblInvoiceHdr.EditDate = DateTime.Now;

        //        foreach (qryInvoiceBUDtl _qryInvoiceBUDtl in BUDtl_List)
        //        {
        //            if (_qryInvoiceBUHdr.ReferenceNo == _qryInvoiceBUDtl.RefNo)
        //            {
        //                TblInvoiceDtl _TblInvoiceDtl = new TblInvoiceDtl();

        //                _TblInvoiceDtl.AccountCode = _qryInvoiceBUDtl.AccountCode;
        //                _TblInvoiceDtl.AccountDesc = _qryInvoiceBUDtl.AccountDesc;
        //                _TblInvoiceDtl.TerritoryCode = _qryInvoiceBUDtl.TerritoryCode;
        //                _TblInvoiceDtl.DivisionCode = _qryInvoiceBUDtl.DivisionCode;
        //                _TblInvoiceDtl.DepartmentCode = _qryInvoiceBUDtl.DepartmentCode;
        //                _TblInvoiceDtl.Debit = _qryInvoiceBUDtl.Debit;
        //                _TblInvoiceDtl.Credit = _qryInvoiceBUDtl.Credit;
        //                _TblInvoiceDtl.AuditUser = EmpCode;
        //                _TblInvoiceDtl.AuditDate = DateTime.Now;
        //                _TblInvoiceDtl.EditUser = EmpCode;
        //                _TblInvoiceDtl.EditDate = DateTime.Now;

        //                _TblInvoiceDtlList.Add(_TblInvoiceDtl); 
        //            }
        //        } 
        //        CreateInvoice(_TblInvoiceHdr, _TblInvoiceDtlList);
        //        _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.CreateBatch(_TblInvoiceHdr.InvoiceNo, GeneratedBatchNo, EmpCode);
        //}

        public bool CanCreateBU(IList<qryInvoiceBUHdr> qryInvoiceBUHdr_List)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.HasError = false;

            foreach (qryInvoiceBUHdr item in qryInvoiceBUHdr_List)
            {
                if (!string.IsNullOrEmpty(item.Remarks))
                {
                    _InvoiceParams.HasError = true;
                    break;
                }

                if (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(item.ReferenceNo)))
                {
                    _InvoiceParams.DuplicatedRefno = true;
                    break;
                }
            }

            //_InvoiceParams.IsCheckNameValid = true;
            //_InvoiceParams.DuplicatedRefno = false;

            //for (int i = 0; i < qryInvoiceBUHdr_List.Count; i++)
            //{
            //    string RefNo = _RepositoryUnit.TblInvoiceHdrRepository.SelectRefNoByRefNo(qryInvoiceBUHdr_List[i].ReferenceNo);
            //    if (!string.IsNullOrEmpty(RefNo))
            //    {
            //        _InvoiceParams.DuplicatedRefno = true;
            //        _InvoiceParams.DuplicatedRefNo_Row = i + 1;
            //        break;
            //    }

            //    if (qryInvoiceBUHdr_List[i].CheckName.Count() > 75)
            //    {
            //        _InvoiceParams.IsCheckNameValid = false;
            //        _InvoiceParams.CheckNameErrorRow = i + 1;
            //        break;
            //    }
            //}

            return _InvoiceRules.CanCreateBU(_InvoiceParams);
        }

        //public IList<qryInvoiceBUDtl> GetInvoiceDtlForBatchUpload(IList<qryInvoiceBU_ExcelDetails> Invoice_BUHdr_List)
        //{
        //    IList<qryInvoiceBUDtl> NewDtlList = new List<qryInvoiceBUDtl>();
        //    qryInvoiceBUDtl _qryInvoiceBUDtl;
        //    IList<RefAcctMapSetup> RefAcctMapSetup = new List<RefAcctMapSetup>();
        //    string ClassID = string.Empty;
        //    foreach (qryInvoiceBU_ExcelDetails Item in Invoice_BUHdr_List)
        //    {
        //        ClassID = Item.Class_ID;
        //        break;
        //    }

        //    RefAcctMapSetup = _RepositoryUnit.RefAcctMapSetupRepository.GetAcctMapSetup_List(ClassID);

        //    foreach (qryInvoiceBU_ExcelDetails Item in Invoice_BUHdr_List)
        //    {
        //        qryAccountCodesByAccountDept COA = new qryAccountCodesByAccountDept();
        //        COA = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(Item.Account_DeptCode);
        //        foreach (RefAcctMapSetup item in RefAcctMapSetup)
        //        {
        //            _qryInvoiceBUDtl = new qryInvoiceBUDtl();

        //            _qryInvoiceBUDtl.AccountCode = item.AccountCode;
        //            _qryInvoiceBUDtl.AccountDesc = _ServiceUnit.COAService.GetAccountCodeDescByAccCode(item.AccountCode);
        //            _qryInvoiceBUDtl.TerritoryCode = COA.TerAccountCode;
        //            _qryInvoiceBUDtl.DivisionCode = COA.DivAccountCode;
        //            _qryInvoiceBUDtl.DepartmentCode = COA.DeptAccountCode;

        //            switch (item.Category)
        //            {
        //                case "EXPENSE":

        //                    _qryInvoiceBUDtl.Debit = Item.Amount_Due;
        //                    _qryInvoiceBUDtl.Credit = 0.00M;

        //                    break;

        //                case "MISCELLANEOUS":
        //                    _qryInvoiceBUDtl.Debit = 0.00M;
        //                    _qryInvoiceBUDtl.Credit = Item.CREDIT_MISC;
        //                    break;

        //                case "ACCOUNTS PAYABLE":
        //                    _qryInvoiceBUDtl.Debit = 0.00M;
        //                    _qryInvoiceBUDtl.Credit = Item.CREDIT_AP;
        //                    break;

        //                case "WITHOLDING TAX":
        //                    _qryInvoiceBUDtl.Debit = 0.00M;
        //                    _qryInvoiceBUDtl.Credit = Item.CREDIT_WTAX;
        //                    break;

        //                case "INPUT TAX":
        //                    _qryInvoiceBUDtl.Debit = Item.DEBIT_INPUT;
        //                    _qryInvoiceBUDtl.Credit = 0.00M;
        //                    break;
        //            }
        //            NewDtlList.Add(_qryInvoiceBUDtl);
        //        }
        //    }

        //    return NewDtlList;

        //    //foreach (qryInvoiceBUHdr BUHdrItem in Invoice_BUHdr_List)
        //    //{
        //    //    IList<RefAccountMap> _AccountMap = new List<RefAccountMap>();
        //    //    _AccountMap = _ServiceUnit.InvoiceService.GetRefAccountMapInfoByReqType(BUHdrItem.ClassID);

        //    //    foreach (RefAccountMap Account in _AccountMap)
        //    //    {
        //    //        qryInvoiceBUDtl DtlItem = new qryInvoiceBUDtl();

        //    //        qryAccountCodesByAccountDept COA = new qryAccountCodesByAccountDept();
        //    //        COA = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(BUHdrItem.AccountsDeptCode);
        //    //        DtlItem.RefNo = BUHdrItem.ReferenceNo; ;
        //    //        DtlItem.AccountCode = Account.AccountCode;
        //    //        DtlItem.AccountDesc = _ServiceUnit.COAService.GetAccountCodeDescByAccCode(Account.AccountCode);
        //    //        DtlItem.TerritoryCode = COA.TerAccountCode;
        //    //        DtlItem.DivisionCode = COA.DivAccountCode;
        //    //        DtlItem.DepartmentCode = COA.DeptAccountCode;
        //    //        GetDebitCredit_BU(Account, ref DtlItem, BUHdrItem.AmountDue, BUHdrItem.VendorATC, BUHdrItem.ClassID, BUHdrItem.VendorID);
        //    //        NewDtlList.Add(DtlItem);
        //    //    }
        //    //}

        //    //return NewDtlList;

        //}

        public void GetDebitCredit_BU(RefAccountMap RefAccountMap, ref qryInvoiceBUDtl qryInvoiceBUDtl, decimal AmountDue, string VendorATC, int ClassID, string VendorID)
        {
            if (RefAccountMap.NormalBalance == "DEBIT")
            {
                qryInvoiceBUDtl.Debit = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(qryInvoiceBUDtl.AccountCode, AmountDue, VendorATC, ClassID, VendorID);
                //txtAmountDue.Text = string.Format("{0:0#,0.####}", Convert.ToDecimal(txtAmountDue.Text));
            }

            if (RefAccountMap.NormalBalance == "CREDIT")
            {
                qryInvoiceBUDtl.Credit = _RepositoryUnit.RefAccountMapRepository.GetDebitCreditBySPRefAccountMap_BU(qryInvoiceBUDtl.AccountCode, AmountDue, VendorATC, ClassID, VendorID);
            }
        }

        public string GenerateBatchNo()
        {
            return _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.GenerateBatchNo();
        }

        public void CreateBatch(string SelectedInvoice, string GeneratedBatchNo, string EmpCode)
        {
            _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.CreateBatch(SelectedInvoice, GeneratedBatchNo, EmpCode);
        }

        public void UpdateInvoiceAsPosted(string InvoiceNo, string EmpCode)
        {
            _RepositoryUnit.TblInvoiceHdrRepository.InvoiceUpdatAsPosted(InvoiceNo, EmpCode);
        }

        public List<TblBatchUploadInvoiceHdr> readBatchInvoiceList()
        {
            return _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.ReadBatchNoList();
        }

        public List<string> readBatchNumbers()
        {
            return _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.readBatchNumbers();
        }

        public IList<qryPostingInvoiceList> GetInvoiceListByBatchNo(string BatchNo)
        {
            return _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.GetInvoiceListByBatchNo(BatchNo);
        }

        public IList<qryPostingInvoiceList> GetInvoiceListForPosting(qryInvoicePosting _qryInvoicePosting)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceListForPosting(_qryInvoicePosting);
        }

        public IList<qryPaymentsListByBatch> readInvoiceListByBatch(List<string> BatchNoList)
        {
            qryPaymentsListByBatch _qryPaymentsListByBatch;
            IList<qryPaymentsListByBatch> _qryPaymentsListByBatch_List = new List<qryPaymentsListByBatch>();

            foreach (string item in BatchNoList)
            {
                _qryPaymentsListByBatch = new qryPaymentsListByBatch();

                _qryPaymentsListByBatch.BatchNo = item;

                List<string> _InvoiceList = new List<string>();
                _InvoiceList = _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.GetInvoiceNoListByBatchNo(item);
                foreach (string InvoiceNo in _InvoiceList)
                {
                    _qryPaymentsListByBatch.TotalDebit += _RepositoryUnit.TblInvoiceDtlRepository.SumDebitByInvoice(InvoiceNo);
                    _qryPaymentsListByBatch.TotalCredit += _RepositoryUnit.TblInvoiceDtlRepository.SumCreditByInvoice(InvoiceNo);
                }
                _qryPaymentsListByBatch.TotalNoOfTransactions = _InvoiceList.Count();
                _qryPaymentsListByBatch.AuditUser = _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.GetTop1AuditUserByBatchNo(item);
                _qryPaymentsListByBatch.AuditDate = _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.GetTop1AuditDateByBatchNo(item);

                _qryPaymentsListByBatch_List.Add(_qryPaymentsListByBatch);
            }

            return _qryPaymentsListByBatch_List.ToList();
            //return _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.readInvoiceListByBatch();
        }

        //public void PostSelectedBatchNo(string BatchNo, string EmpCode)
        //{
        //    //List<string> InvoiceNo = new List<string>();
        //    //InvoiceNo = _RepositoryUnit.TblBatchUploadInvoiceHdrRepository.GetInvoiceNoListByBatchNo(BatchNo);

        //    //foreach (string item in InvoiceNo)
        //    //{
        //    //    PostInvoice(item,EmpCode);
        //    //}
        //}

        public void UpdateRequestStatus(string Reference, string InvoiceType, string RequestStat, string EmpCode, string VendorID)
        {
            //if (InvoiceType == "PR")
            //{
            bool Success = false;
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(Reference, _CurrentDate, ref Success, RequestStat, EmpCode, VendorID);
            if (!Success)
            {
                throw new Exception("Connection Timeout. Please contact your administrator.");
            }
            //}
        }

        public void UpdateRequestStatByInvoiceNo(string SelectedInvoice, string RequestStat, string EmpCode)
        {
            string Reference = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(SelectedInvoice);
            //string InvoiceType = _RepositoryUnit.TblPaymentRequestHdrRepository.GetInvoiceTypeByInvoiceNo(SelectedInvoice);
            string VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(SelectedInvoice);
            UpdateRequestStatus(Reference, "PR", RequestStat, EmpCode, VendorID);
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

        public void InsertAuthorization(string InvoiceNo, string OldCheckName, string NewCheckName, string EmpID)
        {
            TblCheckNameAuthorization _TblCheckNameAuthorization = new TblCheckNameAuthorization();
            _TblCheckNameAuthorization.RefNo = InvoiceNo;
            _TblCheckNameAuthorization.SourceDoc = "INV";
            _TblCheckNameAuthorization.OldChequeName = OldCheckName;
            _TblCheckNameAuthorization.NewChequeName = NewCheckName;
            _TblCheckNameAuthorization.AuthorizationUser = _RepositoryUnit.TblAuthorizeUserRepository.GetSuperiorEmpCodeByEmpID(EmpID);
            _RepositoryUnit.TblCheckNameAuthorizationRepository.CreateAuthorization(ref _TblCheckNameAuthorization);

        }

        public List<qryUserList> readRefUsernames(RefCompany _RefCompany)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.readRefUsernames(_RefCompany.CompanyCode);
        }

        public bool CanUpdateDtlToGrid(qryGridInvoiceDtl qryGridInvoiceDtl, decimal _DisbursementAmount)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.qryGridInvoiceDetails = qryGridInvoiceDtl;
            _InvoiceParams.DisbursementAmount = _DisbursementAmount;

            return _InvoiceRules.CanUpdateDtlToGrid(_InvoiceParams);
        }

        public void CheckVendor_TempVendor(ref string VendorID, string Vendor_CompanyName, string EmpCode)
        {
            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(VendorID)))
            {
                if (string.IsNullOrEmpty(Vendor_CompanyName))
                {
                    Vendor_CompanyName = VendorID;
                }

                TblVendor _TblVendor = new TblVendor();

                _TblVendor.VendorID = VendorID;
                //if (string.IsNullOrEmpty(Vendor_CompanyName))
                //{
                //    _TblVendor.VendorType = "EMPLOYEE";
                //}
                //else
                //{
                _TblVendor.VendorType = "COMPANY";
                //}

                _TblVendor.CompanyName = Utilities.Utility.Replace_SpecialChar(Vendor_CompanyName);
                _TblVendor.LastName = "";
                _TblVendor.FirstName = "";
                _TblVendor.MiddleName = "";
                _TblVendor.DisplayName = Utilities.Utility.Replace_SpecialChar(Vendor_CompanyName);
                _TblVendor.RefNo = "";
                _TblVendor.TIN = "";
                _TblVendor.Active = true;
                _TblVendor.AuditUser = EmpCode;
                _TblVendor.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblVendor.UploadStat = true; //Auto LOCK VENDOR 
                _TblVendor.EditUser = EmpCode;
                _TblVendor.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                _RepositoryUnit.TblVendorRepository.Create_ReturnVendorID(ref _TblVendor);
                VendorID = _TblVendor.VendorID;
            }
            //Lock Vendor
            _RepositoryUnit.TblVendorRepository.LockVendorByVendorID(VendorID);
        }

        public void CheckVendor_BatchUpload(string VendorID, string Vendor_CompanyName, string EmpCode)
        {
            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(VendorID)))
            {
                if (string.IsNullOrEmpty(Vendor_CompanyName))
                {
                    Vendor_CompanyName = VendorID;
                }

                TblVendor _TblVendor = new TblVendor();

                _TblVendor.VendorID = VendorID;
                //if (string.IsNullOrEmpty(Vendor_CompanyName))
                //{
                //    _TblVendor.VendorType = "EMPLOYEE";
                //}
                //else
                //{
                _TblVendor.VendorType = "INDIVIDUAL";
                //}

                _TblVendor.CompanyName = Utilities.Utility.Replace_SpecialChar(Vendor_CompanyName);
                _TblVendor.LastName = "";
                _TblVendor.FirstName = "";
                _TblVendor.MiddleName = "";
                _TblVendor.DisplayName = Utilities.Utility.Replace_SpecialChar(Vendor_CompanyName);
                _TblVendor.RefNo = "";
                _TblVendor.TIN = "";
                _TblVendor.Active = true;
                _TblVendor.AuditUser = EmpCode;
                _TblVendor.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblVendor.UploadStat = true; //Auto LOCK VENDOR 
                _TblVendor.EditUser = EmpCode;
                _TblVendor.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                _RepositoryUnit.TblVendorRepository.Create(_TblVendor);
            }
            //Lock Vendor
            _RepositoryUnit.TblVendorRepository.LockVendorByVendorID(VendorID);
        }

        public void CreateBatchUpload(qryBatchLoaderContents item, string EmpCode, string GeneratedBatchNo, string CompanyCode, string EmployeeDeptCode)
        {
            TblVendor _TblVendor = new TblVendor();
            //if (string.IsNullOrEmpty(item.Vendor_CompanyName) && string.IsNullOrEmpty(item.Vendor_CheckName))
            //if (string.IsNullOrEmpty(item.Vendor_CheckName))
            //{
            //    _TblVendor = _RepositoryUnit.TblVendorRepository.Read(item.Vendor_ID);
            //    if (!string.IsNullOrEmpty(_TblVendor.FirstName))
            //    {
            //        item.Vendor_CheckName = _TblVendor.FirstName + " " + _TblVendor.MiddleName + " " + _TblVendor.LastName;
            //    }
            //    else
            //    {
            //        item.Vendor_CheckName = _TblVendor.CompanyName;
            //    }
            //}

            if (string.IsNullOrWhiteSpace(item.Vendor_CheckName))
            {
                _TblVendor = _RepositoryUnit.TblVendorRepository.Read(item.Vendor_ID);
                //if (!string.IsNullOrEmpty(_TblVendor.FirstName))
                //{
                //    item.Vendor_CheckName = _TblVendor.FirstName + " " + _TblVendor.MiddleName + " " + _TblVendor.LastName;
                //}
                //else
                //{
                item.Vendor_CheckName = _TblVendor.DisplayName;
                //}
            }

            string InvoiceNo = string.Empty;

            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();
            IList<RefAcctMapSetup> RefAcctMapSetup = new List<RefAcctMapSetup>();
            DateTime _InvoiceDate;
            RefAcctMapSetup = _RepositoryUnit.RefAcctMapSetupRepository.GetAcctMapSetup_List(item.Class_ID);

            string _VendorATC = _RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(item.Vendor_ID);

            string _VendorBankAcctNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(item.Vendor_ID);

            if (string.IsNullOrEmpty(item.InvoiceDate))
            {
                _InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            }
            else
            {
                _InvoiceDate = Convert.ToDateTime(item.InvoiceDate);
            }

            if (string.IsNullOrEmpty(item.Purpose))
            {
                item.Purpose = "";
            }

            _TblInvoiceHdr.InvoiceDate = _InvoiceDate;
            _TblInvoiceHdr.InvoiceType = "BU";
            _TblInvoiceHdr.ReferenceNo = item.Reference_No;
            _TblInvoiceHdr.ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(item.Class_ID);
            _TblInvoiceHdr.Status = "NEW";
            _TblInvoiceHdr.VendorID = item.Vendor_ID;
            _TblInvoiceHdr.VendorATC = _VendorATC;
            _TblInvoiceHdr.DeptCode = EmployeeDeptCode; //item.Account_DeptCode;
            _TblInvoiceHdr.AccountNumber = item.AccountNo;
            _TblInvoiceHdr.PaymentType = item.PaymentType;
            _TblInvoiceHdr.VendorBankAcctNo = _VendorBankAcctNo;
            _TblInvoiceHdr.AmountDue = item.DEBIT_AMOUNT + item.DEBIT_INPUT;
            _TblInvoiceHdr.Disbursement = item.CREDIT_AP;
            _TblInvoiceHdr.CheckName = Utilities.Utility.Replace_SpecialChar(item.Vendor_CheckName); ;
            _TblInvoiceHdr.Remarks = item.Purpose;
            _TblInvoiceHdr.Reason = item.Reason;
            _TblInvoiceHdr.AuditUser = EmpCode;
            _TblInvoiceHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.EditUser = EmpCode;
            _TblInvoiceHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            //RETURN ERROR IF DOUBLE PROCESS SAVING
            if (!string.IsNullOrEmpty(_RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(_TblInvoiceHdr.ReferenceNo)) || !string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(_TblInvoiceHdr.ReferenceNo)))
            {
                throw new Exception("Double reference on " + _TblInvoiceHdr.ReferenceNo + " has been detected. This will stop your saving process. Please contact your administrator.");
            }

            _RepositoryUnit.TblInvoiceHdrRepository.Create(_TblInvoiceHdr); //Nasa repository na ang create ng Invoice No 

            /////////// -- Invoice Dtl ---  ////////////////////
            //IList<qryInvoiceBUDtl> NewDtlList = new List<qryInvoiceBUDtl>(); 
            qryAccountCodesByAccountDept COA_dtl = new qryAccountCodesByAccountDept();
            qryAccountCodesByAccountDept COADept_MainCompany = new qryAccountCodesByAccountDept();
            string MainCompanyDeptCode = _RepositoryUnit.RefCompanyMainRepository.GetDeptCodeByCompanyCode(CompanyCode);
            COA_dtl = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(item.Account_DeptCode);
            COADept_MainCompany = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(MainCompanyDeptCode);
            foreach (RefAcctMapSetup AcctMap in RefAcctMapSetup)
            {
                TblInvoiceDtl _TblInvoiceDtl = new TblInvoiceDtl();
                //_TblInvoiceDtl.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                _TblInvoiceDtl.InvoiceNo = _TblInvoiceHdr.InvoiceNo;
                _TblInvoiceDtl.AccountCode = AcctMap.AccountCode;
                _TblInvoiceDtl.AccountDesc = _ServiceUnit.COAService.GetAccountCodeDescByAccCode(AcctMap.AccountCode);
                _TblInvoiceDtl.Note = "";

                string _AccountType = string.Empty;
                _AccountType = _RepositoryUnit.TblCOARepository.GetAccountCodeTypeByAccountCode(AcctMap.AccountCode);
                switch (_AccountType)
                {
                    case "EXPENSE":
                        _TblInvoiceDtl.DepartmentCode = COA_dtl.DeptAccountCode;
                        _TblInvoiceDtl.DivisionCode = COA_dtl.DivAccountCode;
                        _TblInvoiceDtl.TerritoryCode = COA_dtl.TerAccountCode;
                        break;
                    default:
                        if (AcctMap.Category == "EXPENSE")
                        {
                            _TblInvoiceDtl.DepartmentCode = COA_dtl.DeptAccountCode;
                            _TblInvoiceDtl.DivisionCode = COA_dtl.DivAccountCode;
                            _TblInvoiceDtl.TerritoryCode = COA_dtl.TerAccountCode;
                            break;
                        }
                        _TblInvoiceDtl.TerritoryCode = COADept_MainCompany.TerAccountCode;
                        _TblInvoiceDtl.DivisionCode = COADept_MainCompany.DivAccountCode;
                        _TblInvoiceDtl.DepartmentCode = COADept_MainCompany.DeptAccountCode;
                        break;
                }
                _TblInvoiceDtl.AuditUser = EmpCode;
                _TblInvoiceDtl.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblInvoiceDtl.EditUser = EmpCode;
                _TblInvoiceDtl.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                switch (AcctMap.Category)
                {
                    case "EXPENSE":

                        _TblInvoiceDtl.Debit = item.DEBIT_AMOUNT;
                        _TblInvoiceDtl.Credit = 0.00M;

                        break;

                    case "MISCELLANEOUS":
                        _TblInvoiceDtl.Debit = 0.00M;
                        _TblInvoiceDtl.Credit = item.CREDIT_MISC;
                        _TblInvoiceDtl.DepartmentCode = COA_dtl.DeptAccountCode;
                        _TblInvoiceDtl.DivisionCode = COA_dtl.DivAccountCode;
                        _TblInvoiceDtl.TerritoryCode = COA_dtl.TerAccountCode;
                        break;

                    case "ACCOUNTS PAYABLE":
                        _TblInvoiceDtl.Debit = 0.00M;
                        _TblInvoiceDtl.Credit = item.CREDIT_AP;
                        break;

                    case "WITHOLDING TAX":
                        _TblInvoiceDtl.Debit = 0.00M;
                        _TblInvoiceDtl.Credit = item.CREDIT_WTAX;
                        break;

                    case "INPUT TAX":
                        _TblInvoiceDtl.Debit = item.DEBIT_INPUT;
                        _TblInvoiceDtl.Credit = 0.00M;
                        break;
                }

                _RepositoryUnit.TblInvoiceDtlRepository.Create(_TblInvoiceDtl);
                //Create Batches uploaded in Invoice

                //while (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceDtlRepository.CheckInvoiceDtlAndAPVNoByDtlNo(_TblInvoiceDtl.InvoiceDtlNo,_TblInvoiceHdr.InvoiceNo)))
                //{
                //    while (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceDtlRepository.CheckInvoiceDtlByDtlNo(_TblInvoiceDtl.InvoiceDtlNo)))
                //    {
                //        _TblInvoiceDtl.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                //        _RepositoryUnit.TblInvoiceDtlRepository.Create(_TblInvoiceDtl);
                //    }
                //}
            }

            CreateBatch(_TblInvoiceHdr.InvoiceNo, GeneratedBatchNo, EmpCode);
            CreateINVAddress_CreateHistory(_TblInvoiceHdr.InvoiceNo, _TblInvoiceHdr.VendorID, _TblInvoiceHdr.AuditUser);
        }

        public IList<qryInvoice_TransStat> GetInvoiceTransStat_List_Invoice(qryInvoiceTransaction _qryInvoiceTransaction)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTransStat_List_Invoice(_qryInvoiceTransaction);
        }


        public List<qryVendorName> InvoiceTransStat_GetVendorList()
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.InvoiceTransStat_GetVendorList();
        }

        public decimal ComputeDisbursement(IList<TblInvoiceDtl> _InvoiceDtlList, string _SelectedClassID, string CompanyCode)
        {
            string _AP = string.Empty;
            decimal _DisbursementAmount = 0.00M;
            IList<RefAPDeductionList> _RefAPDeductionList = new List<RefAPDeductionList>();
            _RefAPDeductionList = _RepositoryUnit.RefAPDeductionListRepository.GetAPDeductionsList();
            bool _BreakLoop = false;

            switch (_SelectedClassID.ToUpper())
            {
                case "PAYROLL":
                    for (int i = 0; i < _InvoiceDtlList.Count; i++)
                    {
                        if (_RefAPDeductionList.Where(x => x.ClassID == "PAYROLL").ToList().Count() <= 0)
                        {
                            bool _Continue = true;

                            foreach (RefAPDeductionList item in _RefAPDeductionList)
                            {
                                if (_InvoiceDtlList[i].AccountDesc.ToUpper() == item.AccountDesc.ToUpper() && item.IsForDeduction)
                                {
                                    _Continue = false;
                                    break;
                                }
                            }
                            if (_InvoiceDtlList[i].AccountDesc.ToUpper().Contains("ACCOUNTS PAYABLE") && _Continue)
                            {
                                _DisbursementAmount += _InvoiceDtlList[i].Credit;
                            }
                            continue;
                        }
                        if (_BreakLoop)
                        {
                            break;
                        }
                        for (int row = 0; row < _RefAPDeductionList.Count; row++)
                        {
                            if (_RefAPDeductionList[row].ClassID == "PAYROLL" && !_RefAPDeductionList[row].IsForDeduction)
                            {
                                if (_InvoiceDtlList[i].AccountDesc.ToUpper() == _RefAPDeductionList[row].AccountDesc.ToUpper())
                                {
                                    _DisbursementAmount = _InvoiceDtlList[i].Credit;
                                    _BreakLoop = true;
                                    break;
                                }
                            }
                        }
                        //switch (CompanyCode.ToUpper())
                        //{
                        //    case "SPLPI":
                        //    case "TSPLP":
                        //    case "NFMCD":
                        //        if (_InvoiceDtlList[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE -TRADE")
                        //        {
                        //            _DisbursementAmount = _InvoiceDtlList[i].Credit;
                        //            _BreakLoop = true;
                        //        }
                        //        break;

                        //    default:
                        //        //if (_InvoiceDtlList[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE")
                        //        //{
                        //        //    _DisbursementAmount = _InvoiceDtlList[i].Credit;
                        //        //    _BreakLoop = true;
                        //        //}
                        //        break;
                        //}
                    }

                    break;

                default:

                    if (_RefAPDeductionList.Where(x => x.ClassID.ToUpper() == _SelectedClassID.ToUpper()).ToList().Count() > 0)
                    {
                        var List = _RefAPDeductionList.Where(b => b.ClassID.ToUpper().Equals(_SelectedClassID.ToUpper()) && b.IsForDeduction).Select(a => a.AccountCode).ToList();
                        _DisbursementAmount = _InvoiceDtlList.Where(a => List.Contains(a.AccountCode)).Sum(a => a.Credit);
                        break;
                    }

                    for (int i = 0; i < _InvoiceDtlList.Count; i++)
                    {
                        bool _Continue = true;
                        if (_InvoiceDtlList[i].Credit <= 0)
                        {
                            continue;
                        }
                        foreach (RefAPDeductionList item in _RefAPDeductionList)
                        {
                            if (_InvoiceDtlList[i].AccountDesc.ToUpper() == item.AccountDesc.ToUpper() && item.IsForDeduction && string.IsNullOrEmpty(item.ClassID))
                            {
                                _Continue = false;
                                break;
                            }
                        }
                        if (_InvoiceDtlList[i].AccountDesc.ToUpper().Contains("PAYABLE") && _Continue)
                        {
                            if (string.IsNullOrEmpty(_AP))
                            {
                                _AP = _InvoiceDtlList[i].AccountDesc.ToUpper();
                            }

                            if (_InvoiceDtlList[i].AccountDesc.ToUpper() != _AP)
                            {
                                if (string.IsNullOrEmpty(_RepositoryUnit.RefDisbursementAccountRepository.CheckDisbursementAccount(_InvoiceDtlList[i].AccountCode)))
                                {
                                    continue;
                                }
                            }

                            //_InvoiceParams.Payables++;

                            _DisbursementAmount += _InvoiceDtlList[i].Credit;
                        }
                    }
                    break;
            }

            //if (_SelectedClassID.ToUpper() == "PAYROLL" && CompanyCode.Contains("SPLPI"))
            //{
            //    for (int i = 0; i < _InvoiceDtlList.Count; i++)
            //    {
            //        if (_InvoiceDtlList[i].AccountDesc.ToUpper() == "ACCOUNTS PAYABLE -TRADE")
            //        {
            //            _DisbursementAmount = _InvoiceDtlList[i].Credit;
            //            break;
            //        }
            //    }
            //}
            //else
            //{

            //}

            //switch ()
            //{
            //    case "PAYROLL":

            //        break;
            //    default:


            //        break;
            //}

            return _DisbursementAmount;
        }

        public IList<qryInvoice_TransStat> GetInvoiceTransStat_List_Payment()
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTransStat_List_Payment();
        }

        public IList<qryUserList> readInvoiceTransStat_UserList()
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.Get_InvoiceTransStat_UserList();
        }

        public qryAccountCodesByAccountDept GetCompany_MainDept(string CompanyCode)
        {
            string _DeptCode = _RepositoryUnit.RefCompanyMainRepository.GetDeptCodeByCompanyCode(CompanyCode);
            return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(_DeptCode);
        }

        //public bool CheckIfRF(string SourceFile)
        //{
        //    bool IsRF = false;
        //    //int CountRF = 0;
        //    DataTable dt = new DataTable();

        //    dt = _RepositoryUnit.FileUploadRepository.readBatchUpload_CheckIfRF(SourceFile);

        //    List<string> ClassIDs = dt.AsEnumerable()
        //                   .Select(r => r.Field<string>("Class ID"))
        //                   .ToList();

        //    foreach (string item in ClassIDs)
        //    {
        //        if (item.ToUpper() == "REVOLVING FUND")
        //        {
        //            IsRF = true;
        //        }
        //        break;
        //    }

        //    return IsRF;
        //}

        // Function not used due to misunderstanding - RF Batch Upload is on Detail Upload only
        public bool Invoice_BatchUpload_CheckUploadingDetails_RF(IList<qryInvoiceBU_ExcelDetails_RF> _qryInvoiceBU_ExcelDetails_RF_List, qryInvoiceBU_ExcelDetails_RF qryInvoiceBU_ExcelDetails_RF, int Index)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            decimal? _TotalDebit = 0;
            decimal? _TotalCredit = 0;

            _InvoiceParams.Duplicate = _qryInvoiceBU_ExcelDetails_RF_List.GroupBy(s => s.Reference_No)
                             .Where(g => g.Count() > 1)
                             .Select(g => g.Key).ToList();

            //for (int i = 0; i < InvoiceBUExcelHdr_List.Count; i++)
            //{

            _InvoiceParams.ExcelRow = Index + 2;
            _InvoiceParams.IsVendorName_Provided = true;
            _InvoiceParams.IsVendorID_Provided = true;
            _InvoiceParams.IsDebitCredit_Equal = false;
            _InvoiceParams.IsLessThan_Date = false;
            _InvoiceParams.IsValid_InvoiceDate = true;
            _InvoiceParams.Check_BU_VendorATC = string.Empty;
            _InvoiceParams.qryInvoiceBU_ExcelDetails_RF = qryInvoiceBU_ExcelDetails_RF;

            _InvoiceParams.Check_VendorID = _RepositoryUnit.TblVendorRepository.CheckVendorID(qryInvoiceBU_ExcelDetails_RF.Vendor_ID);
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryInvoiceBU_ExcelDetails_RF.Reference_No);
            _InvoiceParams.Check_ClassIDDesc = _RepositoryUnit.RefPaymentRequestTypeRepository.Check_ClassIDDesc(qryInvoiceBU_ExcelDetails_RF.Class_ID);


            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(qryInvoiceBU_ExcelDetails_RF.Vendor_ID)))
            {
                if (string.IsNullOrEmpty(qryInvoiceBU_ExcelDetails_RF.Vendor_CompanyName))
                {
                    //_InvoiceParams.IsVendorID_Provided = false;
                    _InvoiceParams.IsVendorName_Provided = false;
                }
            }

            //if (string.IsNullOrEmpty(qryInvoiceBU_ExcelDetails_RF.Vendor_FN) && string.IsNullOrEmpty(qryInvoiceBU_ExcelDetails_RF.Vendor_LN)
            //        && string.IsNullOrEmpty(qryInvoiceBU_ExcelDetails_RF.Vendor_MN) && string.IsNullOrEmpty(qryInvoiceBU_ExcelDetails_RF.Vendor_CompanyName))
            //{
            //    _InvoiceParams.IsVendorName_Provided = false;
            //}
            if (true)
            {

            }

            _InvoiceParams.Check_BU_AccountsDeptCode = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode
                (qryInvoiceBU_ExcelDetails_RF.Account_DeptCode.ToUpper().TrimStart().TrimEnd());

            _TotalDebit = qryInvoiceBU_ExcelDetails_RF.Repairs_Maintenance + qryInvoiceBU_ExcelDetails_RF.Light_Water + qryInvoiceBU_ExcelDetails_RF.Tel_Faxes
                + qryInvoiceBU_ExcelDetails_RF.Seminar_Training + qryInvoiceBU_ExcelDetails_RF.Office_Supplies + qryInvoiceBU_ExcelDetails_RF.Transportation_Expense
                + qryInvoiceBU_ExcelDetails_RF.Misc_Expense + qryInvoiceBU_ExcelDetails_RF.Freight_Postage + qryInvoiceBU_ExcelDetails_RF.Wreath
                + qryInvoiceBU_ExcelDetails_RF.StaffBenefits_Others + qryInvoiceBU_ExcelDetails_RF.Taxes_Licenses;
            _TotalCredit = qryInvoiceBU_ExcelDetails_RF.Credit_AP;

            if (_TotalDebit == _TotalCredit)
            {
                if (qryInvoiceBU_ExcelDetails_RF.DebitAmount == _TotalDebit)
                {
                    _InvoiceParams.IsDebitCredit_Equal = true;
                }
            }

            if (!string.IsNullOrEmpty(qryInvoiceBU_ExcelDetails_RF.InvoiceDate))
            {
                DateTime dateValue;
                if (!DateTime.TryParseExact(qryInvoiceBU_ExcelDetails_RF.InvoiceDate, formats,
                              new CultureInfo("en-US"),
                              DateTimeStyles.None,
                              out dateValue))
                {
                    //Invalid date
                    //log , show error
                    _InvoiceParams.IsValid_InvoiceDate = false;
                }
                //if (pDate < DateTime.Today)
                //{
                //    _InvoiceParams.IsLessThan_Date = true;
                //}

            }

            return _InvoiceRules.CanBatchUpload_RF(_InvoiceParams);
        }

        public void CreateBatchUpload_RF(qryInvoiceBU_ExcelDetails_RF item, string EmpCode, string GeneratedBatchNo)
        {
            string InvoiceNo = string.Empty;

            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();
            IList<RefAcctMapSetup> RefAcctMapSetup = new List<RefAcctMapSetup>();
            DateTime _InvoiceDate;
            RefAcctMapSetup = _RepositoryUnit.RefAcctMapSetupRepository.GetAcctMapSetup_List(item.Class_ID.ToUpper());

            string _VendorATC = _RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(item.Vendor_ID);
            string _VendorBankAcctNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(item.Vendor_ID);

            if (string.IsNullOrEmpty(item.InvoiceDate))
            {
                _InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(); ;
            }
            else
            {
                _InvoiceDate = Convert.ToDateTime(item.InvoiceDate);
            }

            _TblInvoiceHdr.InvoiceNo = _RepositoryUnit.TblInvoiceHdrRepository.GenerateInvoiceNo();
            _TblInvoiceHdr.InvoiceDate = _InvoiceDate;
            _TblInvoiceHdr.InvoiceType = "BU";
            _TblInvoiceHdr.ReferenceNo = item.Reference_No;
            _TblInvoiceHdr.ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(item.Class_ID);
            _TblInvoiceHdr.Status = "NEW";
            _TblInvoiceHdr.VendorID = item.Vendor_ID;
            _TblInvoiceHdr.VendorATC = _VendorATC;
            _TblInvoiceHdr.DeptCode = item.Account_DeptCode;
            _TblInvoiceHdr.AccountNumber = item.AccountNo;
            _TblInvoiceHdr.PaymentType = item.PaymentType;
            _TblInvoiceHdr.VendorBankAcctNo = _VendorBankAcctNo;
            _TblInvoiceHdr.AmountDue = item.DebitAmount;
            _TblInvoiceHdr.Disbursement = item.Credit_AP;
            _TblInvoiceHdr.CheckName = item.Vendor_CheckName;
            _TblInvoiceHdr.Remarks = "";
            _TblInvoiceHdr.Reason = item.Reason;
            _TblInvoiceHdr.AuditUser = EmpCode;
            _TblInvoiceHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.EditUser = EmpCode;
            _TblInvoiceHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            _RepositoryUnit.TblInvoiceHdrRepository.Create(_TblInvoiceHdr);
            CreateBatch(_TblInvoiceHdr.InvoiceNo, GeneratedBatchNo, EmpCode);
            //IList<qryInvoiceBUDtl> NewDtlList = new List<qryInvoiceBUDtl>(); 
            qryAccountCodesByAccountDept COA = new qryAccountCodesByAccountDept();
            COA = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(item.Account_DeptCode);
            foreach (RefAcctMapSetup AcctMap in RefAcctMapSetup)
            {
                TblInvoiceDtl _TblInvoiceDtl = new TblInvoiceDtl();
                _TblInvoiceDtl.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                _TblInvoiceDtl.InvoiceNo = _TblInvoiceHdr.InvoiceNo;
                _TblInvoiceDtl.AccountCode = AcctMap.AccountCode;
                _TblInvoiceDtl.AccountDesc = _ServiceUnit.COAService.GetAccountCodeDescByAccCode(AcctMap.AccountCode);
                _TblInvoiceDtl.Note = "";
                _TblInvoiceDtl.TerritoryCode = COA.TerAccountCode;
                _TblInvoiceDtl.DivisionCode = COA.DivAccountCode;
                _TblInvoiceDtl.DepartmentCode = COA.DeptAccountCode;
                _TblInvoiceDtl.AuditUser = EmpCode;
                _TblInvoiceDtl.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblInvoiceDtl.EditUser = EmpCode;
                _TblInvoiceDtl.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                switch (AcctMap.Category)
                {
                    case "EXPENSE":

                        switch (AcctMap.AccountCode)
                        {
                            case "5911000":
                                _TblInvoiceDtl.Debit = item.Repairs_Maintenance;
                                break;
                            case "5511100":
                                _TblInvoiceDtl.Debit = item.Light_Water;
                                break;
                            case "5511200":
                                _TblInvoiceDtl.Debit = item.Tel_Faxes;
                                break;
                            case "5611100":
                                _TblInvoiceDtl.Debit = item.Seminar_Training;
                                break;
                            case "5631000":
                                _TblInvoiceDtl.Debit = item.Office_Supplies;
                                break;
                            case "5621000":
                                _TblInvoiceDtl.Debit = item.Transportation_Expense;
                                break;
                            case "5941600":
                                _TblInvoiceDtl.Debit = item.Misc_Expense;
                                break;
                            case "5511300":
                                _TblInvoiceDtl.Debit = item.Freight_Postage;
                                break;
                            case "5211500":
                                _TblInvoiceDtl.Debit = item.Wreath;
                                break;
                            case "5311202":
                                _TblInvoiceDtl.Debit = item.StaffBenefits_Others;
                                break;
                            case "5411000":
                                _TblInvoiceDtl.Debit = item.Repairs_Maintenance;
                                break;
                        }

                        //_TblInvoiceDtl.Debit = item.DEBIT_AMOUNT;
                        _TblInvoiceDtl.Credit = 0.00M;

                        break;

                    case "ACCOUNTS PAYABLE":
                        _TblInvoiceDtl.Debit = 0.00M;
                        _TblInvoiceDtl.Credit = item.Credit_AP;
                        break;
                }
                _RepositoryUnit.TblInvoiceDtlRepository.Create(_TblInvoiceDtl);
            }

        }
        // End of RF Function Batch Upload

        public IList<qryTaxListingReport> GetInvoiceTaxInfoList(qryInvoiceWitholdingTax _qryInvoiceWitholdingTax, string CurrentUser)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTaxInfoList(_qryInvoiceWitholdingTax, CurrentUser);
        }

        public bool AuthorizeTaxForm(List<string> _PrintedInvoiceList, string EmpID)
        {
            WitheldTaxRules _WitheldTaxRules = new WitheldTaxRules();
            WitheldTaxParams _WitheldTaxParams = new WitheldTaxParams();
            //List<string> _IsPrintedForm2307List = new List<string>();

            //string IsAuthorized = _RepositoryUnit.TblAuthorizeUserRepository.CheckAuthorizeUserByEmpID(EmpID);
            //if (string.IsNullOrWhiteSpace(IsAuthorized) && string.IsNullOrEmpty(IsAuthorized))
            //{
            //    foreach (string InvoiceNo in _PrintedInvoiceList)
            //    {
            //        string IsPrinted = _RepositoryUnit.TblPrintedWitheldTaxRepository.CheckIfPrintedFormByInvoiceNo(InvoiceNo);
            //        if (!string.IsNullOrEmpty(IsPrinted) && !string.IsNullOrWhiteSpace(IsPrinted))
            //        {
            //            _IsPrintedForm2307List.Add(IsPrinted);
            //        }
            //    }
            //}

            //_WitheldTaxParams.IsAuthorized = IsAuthorized;
            //_WitheldTaxParams.IsPrintedForm2307List = _IsPrintedForm2307List;
            //_WitheldTaxParams.SelectedInvoiceList = _PrintedInvoiceList;

            return _WitheldTaxRules.CanPrint(_WitheldTaxParams);
        }

        public string GetInvoiceList(List<string> _PrintedInvoiceList, string EmpID)
        {
            //List<string> _IsPrintedForm2307List = new List<string>();
            //List<string> PrintedInvoiceList = new 
            string IsAuthorized = _RepositoryUnit.TblAuthorizeUserRepository.CheckAuthorizeUserByEmpID(EmpID);
            //if (string.IsNullOrWhiteSpace(IsAuthorized) && string.IsNullOrEmpty(IsAuthorized))
            //{
            foreach (string InvoiceNo in _PrintedInvoiceList.ToList())
            {
                //REMOVE INVOICE NO SA LIST PAG PRINTED SIYA
                string IsPrinted = _RepositoryUnit.TblPrintedWitheldTaxRepository.CheckIfPrintedFormByInvoiceNo(InvoiceNo);
                if (!string.IsNullOrEmpty(IsPrinted) && !string.IsNullOrWhiteSpace(IsPrinted))
                {
                    if (string.IsNullOrWhiteSpace(IsAuthorized) && string.IsNullOrEmpty(IsAuthorized))
                    {

                        _PrintedInvoiceList.Remove(InvoiceNo);
                        //_IsPrintedForm2307List.Add(IsPrinted);
                    }
                }
            }
            return string.Join(",", _PrintedInvoiceList);
            //}
            //else
            //{
            //    return string.Join(",", _PrintedInvoiceList);
            //}
        }

        public List<string> SearchPayee(string SearchString)
        {
            return _RepositoryUnit.TblVendorRepository.SearchPayee(SearchString);
        }

        public qryPayrollInfo GetPayrollList(string SearchString)
        {
            return _RepositoryUnit.TblPayrollHdrRepository.GetPayrollList(SearchString);
        }

        public qryGetInvoiceInfoByRef GetPayrollHdrByPayrollNo(string PayrollNo)
        {
            qryGetInvoiceInfoByRef _qryGetInvoiceInfoByRef = new qryGetInvoiceInfoByRef();
            TblPayrollHdr _TblPayrollHdr = new TblPayrollHdr();

            _TblPayrollHdr = _RepositoryUnit.TblPayrollHdrRepository.Read(PayrollNo);
            if (_TblPayrollHdr != null)
            {
                _qryGetInvoiceInfoByRef.InvoiceNo = "";
                _qryGetInvoiceInfoByRef.InvoiceType = "PU";
                _qryGetInvoiceInfoByRef.RequestType = 20;
                _qryGetInvoiceInfoByRef.VendorID = _TblPayrollHdr.VendorID;
                _qryGetInvoiceInfoByRef.VendorName = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_TblPayrollHdr.VendorID);
                _qryGetInvoiceInfoByRef.AmountDue = _RepositoryUnit.TblPayrollHdrRepository.ComputeCreditByPayrollNo(PayrollNo);
                _qryGetInvoiceInfoByRef.CheckName = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_TblPayrollHdr.VendorID);
                _qryGetInvoiceInfoByRef.DeptCode = "";
                _qryGetInvoiceInfoByRef.Purpose = "";
                _qryGetInvoiceInfoByRef.Reason = "";
            }

            return _qryGetInvoiceInfoByRef;
        }

        public IList<TblInvoiceDtl> GetPayrollDtlByPayrollNo(string PayrollNo)
        {
            return _RepositoryUnit.TblPayrollHdrRepository.GetPayrollDtlByPayrollNo(PayrollNo);
        }

        public string GetVendorIDByPayrollNo(string PayrollNo)
        {
            return _RepositoryUnit.TblPayrollHdrRepository.GetVendorIDByPayrollNo(PayrollNo);
        }

        public decimal GetPayrollDisbursementAmountByPayrollNo(string PayrollNo)
        {
            return _RepositoryUnit.TblPayrollHdrRepository.GetDisbursementAmountByPayrollNo(PayrollNo);
        }

        public bool CanPostInvoice(DateTime PostingDate, string InvoiceNo, string Empcode, string CompanyCode)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            _InvoiceParams.IsInvalidMonth = false;
            _InvoiceParams.IsBankAssignEmpty = false;
            _InvoiceParams.IsEntryDoubleAmount = false;
            _InvoiceParams.IsEntryZeroValue = false;
            _InvoiceParams.IsAccountCodeEmpty = false;
            _InvoiceParams.SelectedInvoiceNo = InvoiceNo;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.IsPrepaymentExpenseEmpty = false;

            int InvalidMonth = DateTime.Today.Month - 2;

            if (PostingDate.Month <= InvalidMonth)
            {
                _InvoiceParams.IsInvalidMonth = true;
            }

            _InvoiceParams.IsNoAPVDtl = false;
            if (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceDtlRepository.CheckDtlByInvoiceNo(InvoiceNo)))
            {
                _InvoiceParams.IsNoAPVDtl = true;
            }

            _InvoiceParams.IsDebitCredit_Equal = true;
            if (!_InvoiceParams.IsNoAPVDtl)
            {
                decimal _TotalDebit = 0.0000M;
                decimal _TotalCredit = 0.0000M;
                _TotalDebit = _RepositoryUnit.TblInvoiceDtlRepository.SumDebitByInvoice(InvoiceNo);
                _TotalCredit = _RepositoryUnit.TblInvoiceDtlRepository.SumCreditByInvoice(InvoiceNo);

                if (_TotalCredit != _TotalDebit)
                {
                    _InvoiceParams.IsDebitCredit_Equal = false;
                }
            }

            _InvoiceParams.HasEditingAPV = false;
            if (!String.IsNullOrEmpty(_RepositoryUnit.TblOnEditingAPVRepository.CheckApvOnEdit(InvoiceNo)))
            {
                _InvoiceParams.HasEditingAPV = true;
            }

            _InvoiceParams.HasPostingAccess = _RepositoryUnit.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("INVOICE", Empcode, CompanyCode);

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceDtlRepository.CheckDoubleAmount(InvoiceNo)))
            {
                if (!_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(InvoiceNo)).ToUpper().Equals("PAYROLL"))
                {
                    _InvoiceParams.IsEntryDoubleAmount = true;
                }
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceDtlRepository.CheckZeroAmountEntry(InvoiceNo)))
            {
                _InvoiceParams.IsEntryZeroValue = true;
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceDtlRepository.CheckCOAEntry(InvoiceNo)))
            {
                _InvoiceParams.IsAccountCodeEmpty = true;
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceDtlRepository.CheckDepartmentByAPVNo(InvoiceNo)))
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            if ("PREPAYMENT".Equals(_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(InvoiceNo)).ToUpper()))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblPrepaymentExpenseRepository.CheckPrepaymentApvNo(InvoiceNo)))
                {
                    _InvoiceParams.IsPrepaymentExpenseEmpty = true;
                }
            }

            return _InvoiceRules.CanPostInvoice(_InvoiceParams);
        }

        public string GetReferenceByPRNo(string PRNo)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetReferenceByPRNo(PRNo);
        }

        public IList<qryVoidAPV> GetAPVListForVoid(qryVoidAPVCriteria qryVoidAPVCriteria)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetAPVListForVoid(qryVoidAPVCriteria);
        }

        public bool CanVoid(string APVNo, string EmpCode, string CompanyCode, qryVoidAPVCriteria qryVoidAPVCriteria)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            _InvoiceParams.IsPostedInv = true;
            _InvoiceParams.IsPostedPmt = true;
            _InvoiceParams.IsVoidingInvalid = string.Empty;
            string PaymentNo = string.Empty;
            //if (_RepositoryUnit.TblInvoiceHdrRepository.GetAPVStatusByAPVNo(APVNo) != "POSTED")
            //{
            //    _InvoiceParams.IsPostedInv = false;
            //}

            PaymentNo = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNoByInvoiceNo(APVNo);


            string APVStatus = _RepositoryUnit.TblInvoiceHdrRepository.GetAPVStatusByAPVNo(APVNo);
            string PaymentStatus = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(PaymentNo);
            //if (_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentStatByPaymentNo(PaymentNo) != "POSTED PAYMENT")
            //{
            //    _InvoiceParams.IsPostedPmt = false;
            //}

            switch (qryVoidAPVCriteria.Status.ToUpper())
            {
                case "NEW APV": //Void New APV
                    if (!APVStatus.Equals("NEW"))
                    {
                        _InvoiceParams.IsVoidingInvalid = "Voiding Invalid. APV status is not NEW.";
                    }
                    break;

                case "POSTED APV": //Update as New APV
                    if (!APVStatus.Equals("POSTED"))
                    {
                        _InvoiceParams.IsVoidingInvalid = "Voiding Invalid. APV status is not POSTED.";
                    }
                    break;

                default: //Void APV and Payment
                    if (!APVStatus.Equals("POSTED"))
                    {
                        _InvoiceParams.IsVoidingInvalid = "Voiding Invalid. APV status is not POSTED.";
                    }
                    if (!PaymentStatus.Equals("POSTED PAYMENT"))
                    {
                        _InvoiceParams.IsVoidingInvalid = "Voiding Invalid. Payment status is not POSTED.";
                    }
                    break;
            }

            _InvoiceParams.HasVoidingAccess = _RepositoryUnit.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("INV", EmpCode, CompanyCode);

            return _InvoiceRules.CanVoid(_InvoiceParams);
        }

        public void VoidSelectedAPV(string APVNo)
        {
            _RepositoryUnit.TblGeneralLedgerRepository.VoidSelectedAPV(APVNo);
        }

        public qryAccountCodesByAccountDept GetAccountCodes_SingleLoader_ByDeptCode(string _ExcelDeptCode)
        {
            qryAccountCodesByAccountDept _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();

            if (!string.IsNullOrEmpty(_ExcelDeptCode))
            {
                _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(_ExcelDeptCode);
            }

            return _qryAccountCodesByAccountDept;
        }

        public qryAccountCodesByAccountDept GetAccountCodes_ManualEncoding_ByDeptCode(string InvoiceType, string _RefNo, string InvoiceNo)
        {
            qryAccountCodesByAccountDept _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();

            switch (InvoiceType)
            {
                case "PAYMENT REQUEST":
                    _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyRefNo(_RefNo);
                    break;
                case "BATCH UPLOAD":
                    _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyInvoiceNo(InvoiceNo);
                    break;
            }
            return _qryAccountCodesByAccountDept;
        }

        public string GetRequestNoBySelectedINVNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetRequestNoByInvoiceNo(InvoiceNo);
        }

        public string GetPaymentNoByInvoiceNo(string _InvoiceNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNoByInvoiceNo(_InvoiceNo);
        }

        public List<string> GetPaymentListByInvoiceNo(string _InvoiceNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentNoListByInvoiceNo(_InvoiceNo);
        }

        public string GenerateVendorID()
        {
            return _RepositoryUnit.TblVendorRepository.GenerateTempVendorID();
        }

        public IList<qryPRUploadedBatch> GetUploadedPaymentRequest(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            return _RepositoryUnit.TblUploadedPRBatchRepository.GetUploadedPaymentRequest(qryReadPRUploadedBatchCriteria);
        }

        public IList<qryBatchLoaderContents> GetPRDataForUploading(string UploadedRequestFileName, int PaymentType, string AccountNo, string CompanyCode)
        {
            IList<qryBatchLoaderContents> _qryInvoiceBU_ExcelDetails_List = new List<qryBatchLoaderContents>();

            List<string> _GetAllRequestNo = new List<string>();
            _GetAllRequestNo = _RepositoryUnit.TblUploadedPRBatchRepository.GetAllRequestNoByPRBatchFileName(UploadedRequestFileName);
            int Count = 0;
            foreach (string RequestNo in _GetAllRequestNo)
            {
                TblPaymentRequestHdr _TblPaymentRequestHdr = new TblPaymentRequestHdr();
                qryBatchLoaderContents qryInvoiceBU_ExcelDetails = new qryBatchLoaderContents();
                _TblPaymentRequestHdr = _RepositoryUnit.TblPaymentRequestHdrRepository.Read(RequestNo);
                if (_TblPaymentRequestHdr.RequestStatus != "APP")
                {
                    continue;
                }
                Count += 1;
                qryInvoiceBU_ExcelDetails.Index = Count.ToString();
                qryInvoiceBU_ExcelDetails.Reference_No = _TblPaymentRequestHdr.Reference;
                qryInvoiceBU_ExcelDetails.Class_ID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_TblPaymentRequestHdr.RequestType);
                qryInvoiceBU_ExcelDetails.Vendor_ID = _TblPaymentRequestHdr.VendorID;
                qryInvoiceBU_ExcelDetails.Vendor_CheckName = Utilities.Utility.Replace_SpecialChar(_TblPaymentRequestHdr.CheckName);
                qryInvoiceBU_ExcelDetails.Account_DeptCode = _RepositoryUnit.TblPaymentRequestDtlRepository.GetTopOneDtlByRequestNo(RequestNo);
                //qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT = _TblPaymentRequestHdr.AmountDue;
                //qryInvoiceBU_ExcelDetails.CREDIT_AP = _TblPaymentRequestHdr.AmountDue;
                qryInvoiceBU_ExcelDetails.Reason = _RepositoryUnit.TblPaymentRequestDtlRepository.GetTopOneReasonByRequestNo(_TblPaymentRequestHdr.RequestNo);
                qryInvoiceBU_ExcelDetails.PaymentType = PaymentType;//_RepositoryUnit.TblPaymentRequestHdrRepository.GetPaymentTsypeByRequestNo(_TblPaymentRequestHdr.RequestNo); ;
                qryInvoiceBU_ExcelDetails.InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString();
                qryInvoiceBU_ExcelDetails.AccountNo = AccountNo;
                qryInvoiceBU_ExcelDetails.Vendor_ATC = _RepositoryUnit.TblPaymentRequestHdrRepository.GetVendorATCByRequestNo(RequestNo);
                qryInvoiceBU_ExcelDetails.Purpose = _TblPaymentRequestHdr.Purpose;

                qryAccountCodesByAccountDept _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();
                _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(qryInvoiceBU_ExcelDetails.Account_DeptCode);
                string _PaymentRequestNo = string.Empty;
                _PaymentRequestNo = _RepositoryUnit.TblPaymentRequestHdrRepository.GetRequestNoByRefAndVendorID(qryInvoiceBU_ExcelDetails.Reference_No, qryInvoiceBU_ExcelDetails.Vendor_ID);
                IList<TblInvoiceDtl> _TblInvoiceDtl_List = new List<TblInvoiceDtl>();

                _TblInvoiceDtl_List = GetInvoiceDtl(_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(qryInvoiceBU_ExcelDetails.Class_ID),
                                                    _qryAccountCodesByAccountDept, _PaymentRequestNo, qryInvoiceBU_ExcelDetails.Vendor_ATC, qryInvoiceBU_ExcelDetails.Vendor_ID, CompanyCode);

                //_TblInvoiceDtl_List = GenerateBUDtl(_TblInvoiceHdr, CompanyCode);
                decimal _Disbursement_Amount = 0.00m;
                IList<RefAcctMapSetup> _RefAcctMapSetup = new List<RefAcctMapSetup>();
                _RefAcctMapSetup = _RepositoryUnit.RefAcctMapSetupRepository.GetAcctMapSetup_List(qryInvoiceBU_ExcelDetails.Class_ID);
                if (_RefAcctMapSetup == null || _RefAcctMapSetup.Count <= 0)
                {
                    throw new Exception("No Account Formula on selected ClassID");
                }
                foreach (TblInvoiceDtl InvoiceDtl_Item in _TblInvoiceDtl_List)
                {
                    foreach (RefAcctMapSetup AcctMap in _RefAcctMapSetup)
                    {
                        if (AcctMap.AccountCode == InvoiceDtl_Item.AccountCode)
                        {
                            switch (AcctMap.Category)
                            {
                                case "EXPENSE":

                                    qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT = qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT + InvoiceDtl_Item.Debit;
                                    break;

                                //case "MISCELLANEOUS":
                                //    qryInvoiceBU_ExcelDetails.CREDIT_MISC = qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT + InvoiceDtl_Item.Debit;
                                //    //HOW TO GET MISC 
                                //    break;

                                case "ACCOUNTS PAYABLE":
                                    _Disbursement_Amount = _Disbursement_Amount + InvoiceDtl_Item.Credit;
                                    //if (qryInvoiceBU_ExcelDetails.Class_ID.ToUpper() == "OTHER PAYABLES")
                                    if (_RepositoryUnit.RefPaymentRequestTypeRepository.IsUserInputByClassIDDesc(qryInvoiceBU_ExcelDetails.Class_ID.ToUpper()))
                                    {
                                        qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT = _Disbursement_Amount;
                                    }
                                    break;

                                case "WITHOLDING TAX":
                                    qryInvoiceBU_ExcelDetails.CREDIT_WTAX = qryInvoiceBU_ExcelDetails.CREDIT_WTAX + InvoiceDtl_Item.Credit;
                                    break;

                                case "INPUT TAX":
                                    qryInvoiceBU_ExcelDetails.DEBIT_INPUT = qryInvoiceBU_ExcelDetails.DEBIT_INPUT + InvoiceDtl_Item.Debit;
                                    break;
                            }
                        }
                    }
                    //if (InvoiceDtl_Item.AccountDesc.ToUpper().Contains("ACCOUNTS PAYABLE"))
                    //{
                    //    _Disbursement_Amount = _Disbursement_Amount + InvoiceDtl_Item.Credit;
                    //}
                    //if (InvoiceDtl_Item.AccountDesc.ToUpper().Contains("WITHOLDING"))
                    //{
                    //    qryInvoiceBU_ExcelDetails.CREDIT_WTAX = qryInvoiceBU_ExcelDetails.CREDIT_WTAX + InvoiceDtl_Item.Credit;
                    //}
                    //if (InvoiceDtl_Item.AccountDesc.ToUpper().Contains("INPUT TAX"))
                    //{
                    //    qryInvoiceBU_ExcelDetails.DEBIT_INPUT = qryInvoiceBU_ExcelDetails.DEBIT_INPUT + InvoiceDtl_Item.Debit;
                    //}
                    //if (_RepositoryUnit.TblCOARepository.GetAccountCodeTypeByAccountCode(InvoiceDtl_Item.AccountCode) == "EXPENSE")
                    //{
                    //    qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT = qryInvoiceBU_ExcelDetails.DEBIT_AMOUNT + InvoiceDtl_Item.Debit;
                    //}
                }

                qryInvoiceBU_ExcelDetails.CREDIT_AP = _Disbursement_Amount;

                _qryInvoiceBU_ExcelDetails_List.Add(qryInvoiceBU_ExcelDetails);
            }

            return _qryInvoiceBU_ExcelDetails_List;
        }

        public void UpdatePRBatch_UploadStat_ByBatchFileName(string UploadedRequestFileName, string EmpCode)
        {
            bool _success = false;
            DateTime _EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblUploadedPRBatchRepository.UpdatePRBatch_UploadStat_ByBatchFileName(UploadedRequestFileName);
            List<string> _RequestNoList = new List<string>();
            _RequestNoList = _RepositoryUnit.TblUploadedPRBatchRepository.GetAllRequestNoByPRBatchFileName(UploadedRequestFileName);
            foreach (string RequestNo in _RequestNoList)
            {
                _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStatByRequestNo(RequestNo, "NINV", _EditDate, EmpCode);
            }
        }

        public qrySingleLoaderContents CheckAccountDescByAccountCode(qrySingleLoaderContents item, string CompanyCode)
        {
            qrySingleLoaderContents _qrySingleLoaderContents = new qrySingleLoaderContents();
            _qrySingleLoaderContents = item;
            string CheckAccountCode = string.Empty;
            CheckAccountCode = _RepositoryUnit.TblCOARepository.CheckAccountCode(item.AccountCode);
            if (!string.IsNullOrEmpty(CheckAccountCode))
            {
                _qrySingleLoaderContents.AccountDesc = _RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(item.AccountCode);
            }

            qryAccountCodesByAccountDept _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();
            _qryAccountCodesByAccountDept = _ServiceUnit.InvoiceService.GetAccountCodes_SingleLoader_ByDeptCode(item.DepartmentCode);
            if (string.IsNullOrEmpty(item.DepartmentCode))
            {
                _qryAccountCodesByAccountDept = _ServiceUnit.InvoiceService.GetAccountCodes_SingleLoader_ByDeptCode
                                                                                                            (_ServiceUnit.InvoiceService.GetMainCompanyDeptCode(CompanyCode));
            }
            if (_qryAccountCodesByAccountDept == null)
            {
                throw new Exception("Division of " + item.DepartmentCode + " Department is not exists.  ");
            }
            _qrySingleLoaderContents.TerAccountCode = _qryAccountCodesByAccountDept.TerAccountCode;
            _qrySingleLoaderContents.DepartmentCode = _qryAccountCodesByAccountDept.DeptAccountCode;
            _qrySingleLoaderContents.DivAccountCode = _qryAccountCodesByAccountDept.DivAccountCode;

            return _qrySingleLoaderContents;
        }

        public DateTime GetInvoiceDateByInvoiceNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceDateByInvoiceNo(InvoiceNo);
        }

        public string GetMainCompanyDeptCode(string CompanyCode)
        {
            return _RepositoryUnit.RefCompanyMainRepository.GetDeptCodeByCompanyCode(CompanyCode);
        }

        public bool CanReadPayroll(string PayrollNumber)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            string _CheckPayrollNo = string.Empty;
            List<string> _CheckAcctDeptCode = new List<string>();

            _InvoiceParams.IsPayrollNoNotFound = false;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.IsPayrollNoHasUsed = false;

            //check if payroll has used
            _CheckPayrollNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(PayrollNumber);
            if (!string.IsNullOrEmpty(_CheckPayrollNo))
            {
                _InvoiceParams.IsPayrollNoHasUsed = true;
            }

            //check if payroll is existing
            _CheckPayrollNo = _RepositoryUnit.TblPayrollHdrRepository.CheckPayrollNoByPayrollNo(PayrollNumber);
            if (string.IsNullOrEmpty(_CheckPayrollNo))
            {
                _InvoiceParams.IsPayrollNoNotFound = true;
            }

            //check if Payroll has invalid dept code
            _CheckAcctDeptCode = _RepositoryUnit.TblPayrollDtlRepository.CheckInvalidAcctBranchCodeByPayrollNo(PayrollNumber);
            if (_CheckAcctDeptCode.Count > 0)
            {
                _InvoiceParams.PayrollAcctDeptCode = new List<string>();
                _InvoiceParams.PayrollAcctDeptCode = _CheckAcctDeptCode;
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            return _InvoiceRules.CanReadPayroll(_InvoiceParams);
        }



        public bool CanPrintAPV(string InvoiceNo)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            _InvoiceParams.SelectedInvoiceNo = string.Empty;
            _InvoiceParams.SelectedInvoiceNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckInvoiceNoByInvoiceNo(InvoiceNo);

            return _InvoiceRules.CanPrintAPV(_InvoiceParams);
        }

        public Report ReadAPVReport(string InvoiceNo, string EmpCode, RefCompany _RefCOmpany)
        {

            Report _Report = new Report();
            _Report.WindowName = "APV Report";
            _Report.ReportName = "rptAPV.rpt";
            _Report.SelectionFormula = "{TblInvoiceHdr.InvoiceNo} IN '" + InvoiceNo + "'";
            DataTable ParameterFields = new DataTable();
            ParameterFields.Columns.Add("ParameterName", typeof(string));
            ParameterFields.Columns.Add("ParameterDetails", typeof(string));
            ParameterFields.Columns.Add("ParameterDataType", typeof(string));


            string _TreasurerName = "";
            _TreasurerName = _RepositoryUnit.TblPaymentHdrRepository.GetTreasurerNameByInvoiceNo(InvoiceNo);
            if (!string.IsNullOrEmpty(_TreasurerName))
            {
                _TreasurerName = _RepositoryUnit.TblEmployeeRepository.GetNameByEmpCode(_TreasurerName);
            }

            ParameterFields.Rows.Add("APVNo", InvoiceNo, "string");
            ParameterFields.Rows.Add("Server_CurrentDate", _RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString("MM/dd/yyyy"), "string");
            ParameterFields.Rows.Add("CompanyName", _RefCOmpany.CompanyName, "string");
            ParameterFields.Rows.Add("TreasurerName", _TreasurerName, "string");

            //""
            //{sp_GetWitholdingTax_2307;1.InvoiceNo} in ["", "1", "2"]
            //_Report.SelectionFormula = "{sp_GetWitholdingTax_2307 " + "'" + _qryInvoiceWitholdingTax.ClassID + "', '" +_qryInvoiceWitholdingTax.User +"';1.InvoiceNo} IN '" + InvoiceNo + "'";
            //ung stored proc mo parameter mo paisa isa lang. dpat multiple din.
            DataTable formulaFields = new DataTable();

            _Report.FormulaFields = null;
            _Report.ParameterFields = ParameterFields;

            return _Report;
        }

        public void VoidNewAPV(TblInvoiceHdr _TblInvoiceHdr, string _EmpCode)
        {
            bool _Success = false;
            //_RepositoryUnit.TblInvoiceDtlRepository.DeleteDtlByInvoiceNo(_TblInvoiceHdr.InvoiceNo);
            _RepositoryUnit.TblInvoiceHdrRepository.InvoiceUpdatAsVOID(_TblInvoiceHdr.InvoiceNo, _EmpCode, _RepositoryUnit.RefServerDateRepository.GetServerDate_Today());
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(_TblInvoiceHdr.ReferenceNo, _CurrentDate, ref _Success, "VO", _EmpCode, _TblInvoiceHdr.VendorID);
            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(_TblInvoiceHdr.InvoiceNo, "INV", "VOID", _TblInvoiceHdr.AuditUser);
        }


        public void CreateBatchUpload_ViaPR(qryBatchLoaderContents item, string EmpCode, string GeneratedBatchNo, string CompanyCode,
                                            string EmployeeDeptCode, string APV_FilesServerPath, string PR_FilesServerPath)
        {
            TblVendor _TblVendor = new TblVendor();
            //if (string.IsNullOrEmpty(item.Vendor_CompanyName) && string.IsNullOrEmpty(item.Vendor_CheckName))
            if (string.IsNullOrEmpty(item.Vendor_CheckName))
            {
                _TblVendor = _RepositoryUnit.TblVendorRepository.Read(item.Vendor_ID);
                if (!string.IsNullOrEmpty(_TblVendor.FirstName))
                {
                    item.Vendor_CheckName = _TblVendor.FirstName + " " + _TblVendor.MiddleName + " " + _TblVendor.LastName;
                }
                else
                {
                    item.Vendor_CheckName = _TblVendor.CompanyName;
                }
            }

            if (string.IsNullOrWhiteSpace(item.Vendor_CheckName))
            {
                _TblVendor = _RepositoryUnit.TblVendorRepository.Read(item.Vendor_ID);
                if (!string.IsNullOrEmpty(_TblVendor.FirstName))
                {
                    item.Vendor_CheckName = _TblVendor.FirstName + " " + _TblVendor.MiddleName + " " + _TblVendor.LastName;
                }
                else
                {
                    item.Vendor_CheckName = _TblVendor.CompanyName;
                }
            }

            string InvoiceNo = string.Empty;

            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();
            IList<RefAcctMapSetup> RefAcctMapSetup = new List<RefAcctMapSetup>();
            DateTime _InvoiceDate;
            RefAcctMapSetup = _RepositoryUnit.RefAcctMapSetupRepository.GetAcctMapSetup_List(item.Class_ID);

            //string _VendorATC = _RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(item.Vendor_ID);
            string _VendorBankAcctNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(item.Vendor_ID);

            if (string.IsNullOrEmpty(item.InvoiceDate))
            {
                _InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            }
            else
            {
                _InvoiceDate = Convert.ToDateTime(item.InvoiceDate);
            }

            if (string.IsNullOrEmpty(item.Remarks))
            {
                item.Remarks = "";
            }

            _TblInvoiceHdr.InvoiceDate = _InvoiceDate;
            _TblInvoiceHdr.InvoiceType = "BU";
            _TblInvoiceHdr.ReferenceNo = item.Reference_No;
            _TblInvoiceHdr.ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(item.Class_ID);
            _TblInvoiceHdr.Status = "NEW";
            _TblInvoiceHdr.VendorID = item.Vendor_ID;
            _TblInvoiceHdr.VendorATC = item.Vendor_ATC;//_VendorATC;
            _TblInvoiceHdr.DeptCode = EmployeeDeptCode; //item.Account_DeptCode;
            _TblInvoiceHdr.AccountNumber = item.AccountNo;
            _TblInvoiceHdr.PaymentType = item.PaymentType;
            _TblInvoiceHdr.VendorBankAcctNo = _VendorBankAcctNo;
            _TblInvoiceHdr.AmountDue = item.DEBIT_AMOUNT + item.DEBIT_INPUT;
            _TblInvoiceHdr.Disbursement = item.CREDIT_AP;
            _TblInvoiceHdr.CheckName = item.Vendor_CheckName;
            _TblInvoiceHdr.Remarks = item.Purpose;
            _TblInvoiceHdr.Reason = item.Reason;
            _TblInvoiceHdr.AuditUser = EmpCode;
            _TblInvoiceHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.EditUser = EmpCode;
            _TblInvoiceHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            //while (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckInvoiceNoByInvoiceNo(_TblInvoiceHdr.InvoiceNo)))
            //{
            _TblInvoiceHdr.InvoiceNo = _RepositoryUnit.TblInvoiceHdrRepository.GenerateInvoiceNo();
            _RepositoryUnit.TblInvoiceHdrRepository.Create(_TblInvoiceHdr);
            //}
            //Create Batches uploaded in Invoice
            CreateBatch(_TblInvoiceHdr.InvoiceNo, GeneratedBatchNo, EmpCode);
            //

            /////////// -- Invoice Dtl ---  ////////////////////

            //IList<qryInvoiceBUDtl> NewDtlList = new List<qryInvoiceBUDtl>();  
            IList<TblInvoiceDtl> _TblInvoiceDtl_List = new List<TblInvoiceDtl>();
            qryAccountCodesByAccountDept _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();
            _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(item.Account_DeptCode);
            string _PaymentRequestNo = string.Empty;
            _PaymentRequestNo = _RepositoryUnit.TblPaymentRequestHdrRepository.GetRequestNoByRefAndVendorID(item.Reference_No, item.Vendor_ID);
            //string _VendorATC = _RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(item.Vendor_ID);

            _TblInvoiceDtl_List = GetInvoiceDtl(_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(item.Class_ID),
                                            _qryAccountCodesByAccountDept, _PaymentRequestNo, item.Vendor_ATC, item.Vendor_ID, CompanyCode);

            //_TblInvoiceDtl_List = GenerateBUDtl(_TblInvoiceHdr, CompanyCode);

            foreach (TblInvoiceDtl InvoiceDtl_Item in _TblInvoiceDtl_List)
            {
                InvoiceDtl_Item.InvoiceNo = _TblInvoiceHdr.InvoiceNo;
                //InvoiceDtl_Item.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                InvoiceDtl_Item.Note = "";
                InvoiceDtl_Item.AuditUser = EmpCode;
                InvoiceDtl_Item.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                InvoiceDtl_Item.EditUser = EmpCode;
                InvoiceDtl_Item.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                //while (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceDtlRepository.CheckInvoiceDtlAndAPVNoByDtlNo(InvoiceDtl_Item.InvoiceDtlNo)))
                //{
                //    _RepositoryUnit.TblInvoiceDtlRepository.Create(InvoiceDtl_Item);
                //}
                InvoiceDtl_Item.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                _RepositoryUnit.TblInvoiceDtlRepository.Create(InvoiceDtl_Item);
            }

            CreateINVAddress_CreateHistory(_TblInvoiceHdr.InvoiceNo, _TblInvoiceHdr.VendorID, _TblInvoiceHdr.AuditUser);

            //string _RequestNo = _RepositoryUnit.TblPaymentRequestHdrRepository.GetRequestNoByRefAndVendorID(item.Reference_No,item.Vendor_ID);
            CopyPRScannedFileToAPV(_PaymentRequestNo, _TblInvoiceHdr.InvoiceNo, APV_FilesServerPath, PR_FilesServerPath);
            _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStatByRequestNo(_PaymentRequestNo, "NINV", _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(), EmpCode);
        }

        public void CopyPRScannedFileToAPV(string _RequestNo, string APVNo, string APV_ServerPath, string PR_ScannedDocsServerPath)
        {
            DirectoryInfo directory = new DirectoryInfo(PR_ScannedDocsServerPath);
            List<FileInfo> FileList = new List<FileInfo>();
            FileList = directory.GetFiles("*" + _RequestNo.TrimStart().TrimEnd().ToUpper() + "*.*",
                                                        SearchOption.AllDirectories).Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)).ToList();
            foreach (FileInfo FileInfo in FileList)
            {
                if (!File.Exists(APV_ServerPath + "INV" + APVNo + "_" + FileInfo.Name))
                {
                    //add folder - with APV name
                    File.Copy(FileInfo.FullName, APV_ServerPath + "INV" + APVNo + "_" + FileInfo.Name);
                }
            }
        }
        public void CreateINVAddress_CreateHistory(string InvoiceNo, string VendorID, string EmpCode)
        {
            try
            {
                TblInvoiceVendorAddress _TblInvoiceVendorAddress = new TblInvoiceVendorAddress();
                _TblInvoiceVendorAddress.InvoiceNo = InvoiceNo;
                _TblInvoiceVendorAddress.AddressID = _RepositoryUnit.TblVendorAddressRepository.GetDefaultAddressIDByVendorID(VendorID);
                _TblInvoiceVendorAddress.VendorID = VendorID;

                if (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceVendorAddressRepository.CheckInvoiceNo(InvoiceNo)))
                {
                    _RepositoryUnit.TblInvoiceVendorAddressRepository.Create(_TblInvoiceVendorAddress);
                }
                else
                {
                    _RepositoryUnit.TblInvoiceVendorAddressRepository.UpdateInvoiceVendorAddress(_TblInvoiceVendorAddress);
                }

                _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(InvoiceNo, "INV", "CREATED", EmpCode);

            }
            catch (Exception)
            {

            }
        }

        public void CancelPostedAPV(string APVNo, string EmpCode)
        {
            //IList<TblInvoiceDtl> InvoiceDtlList = _RepositoryUnit.TblInvoiceDtlRepository.GetListInvoiceDtlByInvoiceNo(APVNo);
            //foreach (TblInvoiceDtl item in InvoiceDtlList)
            //{
            //    string GeneratedLedgerNo = _RepositoryUnit.TblGeneralLedgerRepository.GenerateLedgerNo();

            //    _RepositoryUnit.TblGeneralLedgerRepository.VoidInvoiceByInvoiceNo(APVNo, GeneratedLedgerNo, EmpCode, item.InvoiceDtlNo);
            //}
            //_RepositoryUnit.TblGeneralLedgerRepository.UpdateAsVOID(APVNo, "INV");

            _RepositoryUnit.TblGeneralLedgerRepository.VoidInvoiceByInvoiceNo(APVNo, EmpCode);

            _RepositoryUnit.TblInvoiceHdrRepository.ReUseAPV(APVNo, EmpCode, _RepositoryUnit.RefServerDateRepository.GetServerDate_Today());

            //if (_RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTypeByAPVNo(APVNo) == "PR")
            //{
            bool _success = false;
            string _Reference = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(APVNo);
            string _VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(APVNo);
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(_Reference, _CurrentDate, ref _success, "NINV", EmpCode, _VendorID);
            //}

            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(APVNo, "INV", "RE-USE", EmpCode);

        }

        public void VoidSelectedNewAPVByAPVNo(string APVNo, string EmpCode)
        {
            bool _Success = false;
            //_RepositoryUnit.TblInvoiceDtlRepository.DeleteDtlByInvoiceNo(_TblInvoiceHdr.InvoiceNo);

            _RepositoryUnit.TblInvoiceHdrRepository.InvoiceUpdatAsVOID(APVNo, EmpCode, _RepositoryUnit.RefServerDateRepository.GetServerDate_Today());
            string _Reference = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(APVNo);
            string _VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(APVNo);
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(_Reference, _CurrentDate, ref _Success, "VO", EmpCode, _VendorID);
            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(APVNo, "INV", "VOID", EmpCode);
        }


        public IList<qryCSPList> GetNewCSPList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            return _RepositoryUnit.TblCSPHdrRepository.GetNewCSPList(qryReadPRUploadedBatchCriteria);
        }

        public bool CanCreateCSP(string BillingNo, string VendorID, decimal _AmountDue)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.IsVendorIDNotExists = false;
            _InvoiceParams.IsDebitCredit_Equal = true;
            _InvoiceParams.IsDebitCreditNotEqualToAmount = false;
            _InvoiceParams.IsAccountCodeNotExists = false;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.HasNoDebitCredit = true;
            _InvoiceParams.HasNegativeAmount = false;
            _InvoiceParams.IsInvalidWreathAmount = false;

            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(VendorID)))
            {
                _InvoiceParams.IsVendorIDNotExists = true;
            }

            decimal _TotalDebit = 0.00M;
            decimal _TotalCredit = 0.00M;

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblCSPDtlRepository.CheckDebitCreditByBillingNo(BillingNo)))
            {
                _InvoiceParams.HasNoDebitCredit = false;
                _TotalCredit = _RepositoryUnit.TblCSPDtlRepository.GetTotalCreditByBillingNo(BillingNo);
                _TotalDebit = _RepositoryUnit.TblCSPDtlRepository.GetTotalDebitByBillingNo(BillingNo);

                if (_TotalCredit != _TotalDebit)
                {
                    _InvoiceParams.IsDebitCredit_Equal = false;
                }

                if (_TotalCredit != _AmountDue || _TotalDebit != _AmountDue)
                {
                    _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
                }
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblCSPDtlRepository.CheckMissingAccountCodeByBillingNo(BillingNo)))
            {
                _InvoiceParams.IsAccountCodeNotExists = true;
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblCSPDtlRepository.CheckMissingDeptCodeByBillingNo(BillingNo))) // Checking ng DeptAccountCode ng CSP
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            if (_RepositoryUnit.TblCSPDtlRepository.CheckDebitNegativeAmount(BillingNo) < 0)
            {
                _InvoiceParams.HasNegativeAmount = true;
            }

            //if (!string.IsNullOrEmpty(_RepositoryUnit.TblCSPHdrRepository.CheckEndorsedDateByBillNo(BillingNo)))
            //{
            //    string _CompanyCode = _RepositoryUnit.RefCompanyRepository.GetCompanyCodeByName(_RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(VendorID));
            //    if (!string.IsNullOrEmpty(_CompanyCode))
            //    {
            //        if (_RepositoryUnit.TblCSPHdrRepository.CheckWreathAmountByBillingNo(BillingNo) <= 0)
            //        {
            //            _InvoiceParams.IsInvalidWreathAmount = true;
            //        }
            //    }
            //}

            return _InvoiceRules.CanCreateCSP(_InvoiceParams);
        }

        public bool CanCreateROP(qryROPList qryROPList)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.IsDebitCreditNotEqualToAmount = false;
            _InvoiceParams.IsBankCodeNotExist = false;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.IsBankAcctNoEmpty = false;
            _InvoiceParams.HasAccountNo = false;
            _InvoiceParams.IsInvalidContactDetails = false;
            _InvoiceParams.IsInvalidAmount = false;
            _InvoiceParams.IsROPNoEmpty = false;
            _InvoiceParams.IsInvalidROPSchedule = false;
            _InvoiceParams.IsInvalidReleaseDate = false;


            if (qryROPList.DebitInput + qryROPList.DebitAmount != qryROPList.AmountDue
                && qryROPList.CreditAP + qryROPList.CreditMisc + qryROPList.CreditWtax != qryROPList.AmountDue)
            {
                _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            }

            if (!string.IsNullOrEmpty(qryROPList.BankCode) && qryROPList.BankCode != "104")
            {
                if (!string.IsNullOrEmpty(qryROPList.BankAccountNumber))
                {
                    if (string.IsNullOrEmpty(_RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(qryROPList.BankCode)))
                    {
                        _InvoiceParams.IsBankCodeNotExist = true;
                    }
                }
                else
                {
                    _InvoiceParams.IsBankAcctNoEmpty = true;
                }
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(qryROPList.AccountDeptCode)))
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(qryROPList.ReferenceNo);
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryROPList.ReferenceNo);

            if (qryROPList.BankCode == "104")
            {
                if (!string.IsNullOrEmpty(qryROPList.BankAccountNumber))
                {
                    if (Utilities.Utility.IsNumeric(qryROPList.BankAccountNumber))
                    {
                        _InvoiceParams.HasAccountNo = true;
                    }
                }
            }

            if (qryROPList.AmountDue <= 0)
            {
                _InvoiceParams.IsInvalidAmount = true;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblROPNoRepository.GetROPNoByReferenceNo(qryROPList.ReferenceNo)))
            {
                _InvoiceParams.IsROPNoEmpty = true;
            }

            //if (string.IsNullOrEmpty(_RepositoryUnit.TblROPNoRepository.GetROPSchedByRefNo(qryROPList.ReferenceNo)))
            //{
            //    _InvoiceParams.IsInvalidROPSchedule = true;
            //}
            //else
            //{
            //    if (!Utilities.Utility.IsNumeric(_RepositoryUnit.TblROPNoRepository.GetROPSchedByRefNo(qryROPList.ReferenceNo)))
            //    {
            //        _InvoiceParams.IsInvalidROPSchedule = true;
            //    }
            //}

            //if (_RepositoryUnit.TblROPNoRepository.GetReleaseDateByRefNo(qryROPList.ReferenceNo) == null
            //    || _RepositoryUnit.TblROPNoRepository.GetReleaseDateByRefNo(qryROPList.ReferenceNo) == Convert.ToDateTime("1900-01-01 00:00:00.000"))
            //{
            //    _InvoiceParams.IsInvalidReleaseDate = true;
            //}

            return _InvoiceRules.CanCreateROP(_InvoiceParams);
        }

        public void CreateCSP(string BillingNo, TblEmployee TblEmployee, int PaymentType, string AccountNo, string EmpCode,
                             DateTime BU_APVDate)
        {
            TblCSPHdr _TblCSPHdr = new TblCSPHdr();
            IList<TblCSPDtl> _TblCSPDtl = new List<TblCSPDtl>();
            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();

            _TblCSPHdr = _RepositoryUnit.TblCSPHdrRepository.Read(BillingNo);
            _TblCSPDtl = _RepositoryUnit.TblCSPDtlRepository.GetCSPDtlListByBillingNo(BillingNo);

            if (string.IsNullOrEmpty(_TblCSPHdr.Remarks))
            {
                _TblCSPHdr.Remarks = " ";
            }



            _TblInvoiceHdr.InvoiceDate = BU_APVDate;//_RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.InvoiceType = "BU";
            _TblInvoiceHdr.ReferenceNo = _TblCSPHdr.BillingNo;
            _TblInvoiceHdr.ClassID = 2;
            _TblInvoiceHdr.Status = "NEW";
            _TblInvoiceHdr.VendorID = _TblCSPHdr.VendorID;
            _TblInvoiceHdr.VendorATC = _RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(_TblCSPHdr.VendorID);
            _TblInvoiceHdr.DeptCode = TblEmployee.DeptCode;
            _TblInvoiceHdr.AccountNumber = AccountNo;
            _TblInvoiceHdr.PaymentType = PaymentType;
            _TblInvoiceHdr.VendorBankAcctNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(_TblCSPHdr.VendorID);
            _TblInvoiceHdr.AmountDue = _TblCSPHdr.AmountDue;
            _TblInvoiceHdr.Disbursement = _TblCSPHdr.DisbursementAmount;
            _TblInvoiceHdr.CheckName = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_TblCSPHdr.VendorID);
            _TblInvoiceHdr.Remarks = _TblCSPHdr.Remarks;
            _TblInvoiceHdr.Reason = "";
            _TblInvoiceHdr.Note = "";
            _TblInvoiceHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.AuditUser = EmpCode;
            _TblInvoiceHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.EditUser = EmpCode;

            if (_TblCSPHdr.BillingBatchName.Contains("_"))
            {
                _TblInvoiceHdr.CheckName = _RepositoryUnit.RefCSPCompDeductionRepository.Read(_TblCSPHdr.BillingBatchName.Substring(_TblCSPHdr.BillingBatchName.IndexOf("_") + 1).ToString()).CompanyDesc;
            }

            //_TblInvoiceHdr.InvoiceNo = _RepositoryUnit.TblInvoiceHdrRepository.GenerateInvoiceNo();
            _RepositoryUnit.TblInvoiceHdrRepository.Create(_TblInvoiceHdr);

            foreach (TblCSPDtl item in _TblCSPDtl)
            {
                TblInvoiceDtl _TblInvoiceDtl = new TblInvoiceDtl();

                _TblInvoiceDtl.InvoiceNo = _TblInvoiceHdr.InvoiceNo;
                _TblInvoiceDtl.AccountCode = item.AccountCode;
                _TblInvoiceDtl.AccountDesc = _RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(item.AccountCode);
                _TblInvoiceDtl.Note = "";
                qryAccountCodesByAccountDept COADept_MainCompany = new qryAccountCodesByAccountDept();
                COADept_MainCompany = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(item.BranchAcctCode);
                _TblInvoiceDtl.TerritoryCode = COADept_MainCompany.TerAccountCode;
                _TblInvoiceDtl.DivisionCode = COADept_MainCompany.DivAccountCode;
                _TblInvoiceDtl.DepartmentCode = COADept_MainCompany.DeptAccountCode;
                _TblInvoiceDtl.Debit = item.Debit;
                _TblInvoiceDtl.Credit = item.Credit;
                _TblInvoiceDtl.AuditUser = EmpCode;
                _TblInvoiceDtl.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblInvoiceDtl.EditUser = EmpCode;
                _TblInvoiceDtl.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                //_TblInvoiceDtl.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                _RepositoryUnit.TblInvoiceDtlRepository.Create(_TblInvoiceDtl);
            }

            CreateINVAddress_CreateHistory(_TblInvoiceHdr.InvoiceNo, _TblInvoiceHdr.VendorID, _TblInvoiceHdr.AuditUser);
        }

        public IList<qryPaymentDetails> GetPaymentDetailsByAPVNo(string APVNo)
        {
            IList<qryPaymentDetails> _qryPaymentDetails = new List<qryPaymentDetails>();

            //string _paymentnumber = string.Empty;
            //_paymentnumber = _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNoByInvoiceNo(APVNo);

            if (!string.IsNullOrEmpty(APVNo))
            {
                _qryPaymentDetails = _RepositoryUnit.TblInvoiceDtlRepository.GetPaymentDetailsByAPVNo(APVNo);
            }

            return _qryPaymentDetails;
        }

        public void CreatePrepaymentExpense(string ExpenseAcctCode, string APVNo)
        {
            TblPrepaymentExpense _TblPrepaymentExpense = new TblPrepaymentExpense();
            _TblPrepaymentExpense.APVNo = APVNo;
            _TblPrepaymentExpense.ExpenseAcctCode = ExpenseAcctCode;

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblPrepaymentExpenseRepository.CheckPrepaymentApvNo(APVNo)))
            {
                _RepositoryUnit.TblPrepaymentExpenseRepository.Delete(APVNo);
            }

            _RepositoryUnit.TblPrepaymentExpenseRepository.Create(_TblPrepaymentExpense);
        }

        public IList<qryROPList> GetNewROPList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetNewROPList(qryReadPRUploadedBatchCriteria);
        }

        public void CreateBankAccount(string VendorID, string BankValue, string BankAccountNumber, string EmpCode)
        {
            if (BankValue == "104")
            {
                return;
            }

            string _BankCode = string.Empty;
            _BankCode = _RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(BankValue);

            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorBankAccountRepository.CheckBankAcct(VendorID, _BankCode, BankAccountNumber)))
            {
                _RepositoryUnit.TblVendorBankAccountRepository.EmptyDefaultBankAcct(VendorID); // to empty the default bank
                TblVendorBankAccount BankAcct = new TblVendorBankAccount();
                BankAcct.VendorID = VendorID;
                BankAcct.BankCode = _BankCode;
                BankAcct.AccountType = "SAVINGS";
                BankAcct.AccountNo = BankAccountNumber.Replace("-", "");
                BankAcct.IsDefaultBank = true;
                BankAcct.Active = true;
                BankAcct.AuditUser = EmpCode;
                BankAcct.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                BankAcct.EditUser = EmpCode;
                BankAcct.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                BankAcct.UploadStat = false;
                BankAcct.VendorBankID = _RepositoryUnit.TblVendorBankAccountRepository.GenerateBankID();

                _RepositoryUnit.TblVendorBankAccountRepository.Create(BankAcct);

            }
            //else
            //{
            //    //kung nakita ang bank acct by vendor id, ito ang gagawin niyang default para ito ang mabayaran.
            //    _RepositoryUnit.TblVendorBankAccountRepository.UpdateActiveBankAcct(VendorID, _BankCode, BankAccountNumber);
            //}
        }


        public IList<string> GetRefListByBatchName(string ROPTransmittalRpt_Batchname, string ClassID)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetROPListBySelectedBatchName(ROPTransmittalRpt_Batchname, ClassID);
        }

        public bool CanEdit(string EditingAPVNo)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            //_InvoiceParams.CheckRefNo = CheckRefNo(RefNo);

            _InvoiceParams.IsPostingOnGoing = false;

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblOnPostingAPVRepository.CheckOnPostingAPV(EditingAPVNo)))
            {
                _InvoiceParams.IsPostingOnGoing = true;
            }

            //if (_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(EditingAPVNo)).ToUpper().Equals("INVENTORY"))
            //{

            //}

            return _InvoiceRules.CanEdit(_InvoiceParams);
        }

        public void InsertOnEditing(string InvoiceNo, string EmpCode)
        {
            _RepositoryUnit.TblOnEditingAPVRepository.InsertOnEditing(InvoiceNo, EmpCode, _RepositoryUnit.RefServerDateRepository.GetServerDate_Today());
        }

        public void RemoveAPVOnEditing(string InvoiceNo_OnEditing)
        {
            _RepositoryUnit.TblOnEditingAPVRepository.RemoveAPVOnEditing(InvoiceNo_OnEditing);
        }

        public void RemoveAPVOnEditingByUser(string EmpCode)
        {
            _RepositoryUnit.TblOnEditingAPVRepository.RemoveAPVOnEditingByUser(EmpCode);
        }

        public void CreateOnPosting(string InvoiceNo, string EmpCode)
        {
            _RepositoryUnit.TblOnPostingAPVRepository.InsertOnPosting(InvoiceNo, EmpCode, _RepositoryUnit.RefServerDateRepository.GetServerDate_Today());
        }

        public void ClearOnPosting()
        {
            _RepositoryUnit.TblOnPostingAPVRepository.ClearOnPosting();
        }

        public IList<qryCSVList> GetNewCSVList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetNewCSVList(qryReadPRUploadedBatchCriteria);
        }

        public bool CanCreateCSV(qryCSVList qryCSVList, RefCompany RefCompany)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            List<TblDatasourceDtl> _TblDatasourceDtl = new List<TblDatasourceDtl>();

            _InvoiceParams.IsDebitCreditNotEqualToAmount = false;
            _InvoiceParams.IsBankCodeNotExist = false;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.IsBankAcctNoEmpty = false;

            if (qryCSVList.DebitInput + qryCSVList.DebitAmount != qryCSVList.AmountDue
                && qryCSVList.CreditAP + qryCSVList.CreditMisc + qryCSVList.CreditWtax != qryCSVList.AmountDue)
            {
                _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            }

            if (RefCompany.CompanyCode.ToUpper().Equals("TSPLP"))
            {
                _TblDatasourceDtl = _RepositoryUnit.TblDatasourceDtlRepository.GetDtlListByRefNo(qryCSVList.ReferenceNo);
                if (!_TblDatasourceDtl.Sum(a => a.Debit).Equals(qryCSVList.AmountDue) || !_TblDatasourceDtl.Sum(a => a.Credit).Equals(qryCSVList.AmountDue))
                {
                    _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
                }
            }

            if (!string.IsNullOrEmpty(qryCSVList.BankCode) && qryCSVList.BankCode != "104")
            {
                if (!string.IsNullOrEmpty(qryCSVList.BankAccountNumber))
                {
                    if (string.IsNullOrEmpty(_RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(qryCSVList.BankCode)))
                    {
                        _InvoiceParams.IsBankCodeNotExist = true;
                    }
                }
                else
                {
                    _InvoiceParams.IsBankAcctNoEmpty = true;
                }
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(qryCSVList.AccountDeptCode)))
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(qryCSVList.ReferenceNo);
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryCSVList.ReferenceNo);

            return _InvoiceRules.CanCreateCSV(_InvoiceParams);
        }

        public bool CanCreateCSVFinance(qryCSVList qryCSVList)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.IsDebitCreditNotEqualToAmount = false;
            _InvoiceParams.IsBankCodeNotExist = false;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.IsBankAcctNoEmpty = false;
            _InvoiceParams.IsAccountCodeNotExists = false;

            if (qryCSVList.DebitInput + qryCSVList.DebitAmount != qryCSVList.AmountDue
                && qryCSVList.CreditAP + qryCSVList.CreditMisc + qryCSVList.CreditWtax != qryCSVList.AmountDue)
            {
                _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            }

            if (qryCSVList.AmountDue != _RepositoryUnit.TblDatasourceDtlRepository.GetTotalDebitByRefNo(qryCSVList.ReferenceNo)
                || qryCSVList.AmountDue != _RepositoryUnit.TblDatasourceDtlRepository.GetTotalCreditByRefNo(qryCSVList.ReferenceNo))
            {
                _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(qryCSVList.AccountDeptCode)))
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblDatasourceDtlRepository.CheckDepartmentByRefNo(qryCSVList.ReferenceNo)))
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblDatasourceDtlRepository.CheckAccountCodeByRefNo(qryCSVList.ReferenceNo)))
            {
                _InvoiceParams.IsAccountCodeNotExists = true;
            }

            if (!string.IsNullOrEmpty(qryCSVList.BankCode) && qryCSVList.BankCode != "104")
            {
                if (!string.IsNullOrEmpty(qryCSVList.BankAccountNumber))
                {
                    if (string.IsNullOrEmpty(_RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(qryCSVList.BankCode)))
                    {
                        _InvoiceParams.IsBankCodeNotExist = true;
                    }
                }
                else
                {
                    _InvoiceParams.IsBankAcctNoEmpty = true;
                }
            }

            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(qryCSVList.ReferenceNo);
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryCSVList.ReferenceNo);

            return _InvoiceRules.CanCreateCSVFinance(_InvoiceParams);
        }

        public IList<qryCSVList> GetNewCSVFinanceList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetNewCSVFinanceList(qryReadPRUploadedBatchCriteria);
        }

        public void CreateCSVFinancebyBatch(qryBatchLoaderContents _qryBatchLoaderContents, string EmpCode, string GeneratedBatchNo, string DeptCode)
        {
            IList<TblDatasourceDtl> _TblCSVFinanceDtl = new List<TblDatasourceDtl>();
            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr();

            _TblCSVFinanceDtl = _RepositoryUnit.TblDatasourceDtlRepository.GetCSVFinanceDtlListByRefNo(_qryBatchLoaderContents.Reference_No);

            if (string.IsNullOrEmpty(_qryBatchLoaderContents.Purpose))
            {
                _qryBatchLoaderContents.Purpose = " ";
            }


            _TblInvoiceHdr.InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.InvoiceType = "BU";
            _TblInvoiceHdr.ReferenceNo = _qryBatchLoaderContents.Reference_No;
            _TblInvoiceHdr.ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(_qryBatchLoaderContents.Class_ID);
            _TblInvoiceHdr.Status = "NEW";
            _TblInvoiceHdr.VendorID = _qryBatchLoaderContents.Vendor_ID;
            _TblInvoiceHdr.VendorATC = _RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(_qryBatchLoaderContents.Vendor_ID);
            _TblInvoiceHdr.DeptCode = DeptCode;
            _TblInvoiceHdr.AccountNumber = _qryBatchLoaderContents.AccountNo;
            _TblInvoiceHdr.PaymentType = _qryBatchLoaderContents.PaymentType;
            _TblInvoiceHdr.VendorBankAcctNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(_qryBatchLoaderContents.Vendor_ID);
            _TblInvoiceHdr.AmountDue = _qryBatchLoaderContents.DEBIT_AMOUNT + _qryBatchLoaderContents.DEBIT_INPUT;
            _TblInvoiceHdr.Disbursement = _qryBatchLoaderContents.CREDIT_AP;
            _TblInvoiceHdr.CheckName = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_qryBatchLoaderContents.Vendor_ID);
            _TblInvoiceHdr.Remarks = _qryBatchLoaderContents.Purpose;

            _TblInvoiceHdr.Reason = "";
            _TblInvoiceHdr.Note = "";
            _TblInvoiceHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.AuditUser = EmpCode;
            _TblInvoiceHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblInvoiceHdr.EditUser = EmpCode;

            //_TblInvoiceHdr.InvoiceNo = _RepositoryUnit.TblInvoiceHdrRepository.GenerateInvoiceNo();
            _RepositoryUnit.TblInvoiceHdrRepository.Create(_TblInvoiceHdr);

            foreach (TblDatasourceDtl item in _TblCSVFinanceDtl)
            {
                TblInvoiceDtl _TblInvoiceDtl = new TblInvoiceDtl();

                _TblInvoiceDtl.InvoiceNo = _TblInvoiceHdr.InvoiceNo;
                _TblInvoiceDtl.AccountCode = item.AccountCode;
                _TblInvoiceDtl.AccountDesc = _RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(item.AccountCode);
                _TblInvoiceDtl.Note = "";
                qryAccountCodesByAccountDept COADept_MainCompany = new qryAccountCodesByAccountDept();
                COADept_MainCompany = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(item.BranchAcctCode);
                _TblInvoiceDtl.TerritoryCode = COADept_MainCompany.TerAccountCode;
                _TblInvoiceDtl.DivisionCode = COADept_MainCompany.DivAccountCode;
                _TblInvoiceDtl.DepartmentCode = COADept_MainCompany.DeptAccountCode;
                _TblInvoiceDtl.Debit = item.Debit;
                _TblInvoiceDtl.Credit = item.Credit;
                _TblInvoiceDtl.AuditUser = EmpCode;
                _TblInvoiceDtl.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _TblInvoiceDtl.EditUser = EmpCode;
                _TblInvoiceDtl.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                //_TblInvoiceDtl.InvoiceDtlNo = _RepositoryUnit.TblInvoiceDtlRepository.GenerateInvoiceDtlNo();
                _RepositoryUnit.TblInvoiceDtlRepository.Create(_TblInvoiceDtl);
            }

            CreateINVAddress_CreateHistory(_TblInvoiceHdr.InvoiceNo, _TblInvoiceHdr.VendorID, _TblInvoiceHdr.AuditUser);
        }

        public IList<qryCABList> GetNewCABList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetNewCABList(qryReadPRUploadedBatchCriteria);
        }

        public bool CanCreateCAB(qryCABList qryCABList, RefCompany RefCompany)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.IsDebitCreditNotEqualToAmount = false;
            _InvoiceParams.IsBankCodeNotExist = false;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.IsBankAcctNoEmpty = false;
            _InvoiceParams.IsAccountCodeNotExists = false;
            _InvoiceParams.IsGrossNotEqual = false;
            _InvoiceParams.IsBankAssignEmpty = false;
            //_InvoiceParams.HasZeroAmount = false;

            if (qryCABList.DebitInput + qryCABList.DebitAmount != qryCABList.AmountDue
                && qryCABList.CreditAP + qryCABList.CreditMisc + qryCABList.CreditWtax != qryCABList.AmountDue)
            {
                _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            }

            if (!string.IsNullOrEmpty(qryCABList.BankCode) && qryCABList.BankCode != "104")
            {
                if (!string.IsNullOrEmpty(qryCABList.BankAccountNumber))
                {
                    if (string.IsNullOrEmpty(_RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(qryCABList.BankCode)))
                    {
                        _InvoiceParams.IsBankCodeNotExist = true;
                    }
                }
                else
                {
                    _InvoiceParams.IsBankAcctNoEmpty = true;
                }
            }

            //if (qryCABList.AmountDue != _RepositoryUnit.TblDatasourceDtlRepository.GetTotalDebitByRefNo(qryCABList.ReferenceNo)
            //    || qryCABList.AmountDue != _RepositoryUnit.TblDatasourceDtlRepository.GetTotalCreditByRefNo(qryCABList.ReferenceNo))
            //{
            //    _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            //}

            if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(qryCABList.AccountDeptCode)))
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            //if (!string.IsNullOrEmpty(_RepositoryUnit.TblDatasourceDtlRepository.CheckDepartmentByRefNo(qryCABList.ReferenceNo)))
            //{
            //    _InvoiceParams.IsDeptCodeNotFound = true;
            //}

            //if (!string.IsNullOrEmpty(_RepositoryUnit.TblDatasourceDtlRepository.CheckAccountCodeByRefNo(qryCABList.ReferenceNo)))
            //{
            //    _InvoiceParams.IsAccountCodeNotExists = true;
            //}

            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(qryCABList.ReferenceNo);
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryCABList.ReferenceNo);

            if (qryCABList.CreditMisc + qryCABList.CreditAP != qryCABList.AmountDue)
            {
                _InvoiceParams.IsGrossNotEqual = true;
            }

            //if (qryCABList.AmountDue <= 0)
            //{
            //    _InvoiceParams.HasZeroAmount = true;
            //}



            if (_RepositoryUnit.RefPNBInstapayBankRepository.GetBankDescByBankValue(qryCABList.BankCode).Contains("CHECK") && RefCompany.CompanyCode.ToUpper().Equals("SPLPI"))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.RefBankAssignmentRepository.ReadList().Where(
                                                                                                     a => a.DeptCode.Equals(qryCABList.AccountDeptCode)
                    //&& a.PaymentType.Equals(1)
                                                                                                     )
                                                                                               .Select(a => a.AccountNo).FirstOrDefault()))
                {
                    //_InvoiceParams.IsBankAssignEmpty = true;
                    //Insert default
                    RefBankAssignment _RefBankAssignment = new RefBankAssignment
                    {
                        PaymentType = 2,
                        BankCode = "UBP",
                        AccountNo = "480010560",
                        DeptCode = qryCABList.AccountDeptCode,
                        StartDate = Convert.ToDateTime(_RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString("yyyy-MM-dd")),
                        EndDate = Convert.ToDateTime("2050-12-31"),
                        EditUser = "MAIN ORUDYAB",
                        EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
                        AuditUser = "MAIN ORUDYAB",
                        AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
                    };

                    _RepositoryUnit.RefBankAssignmentRepository.Create(_RefBankAssignment);
                }
            }

            return _InvoiceRules.CanCreateCABECAB(_InvoiceParams);
        }

        public IList<qryUSBList> GetNewUSBList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetNewUSBList(qryReadPRUploadedBatchCriteria);
        }

        public bool CanCreateUSB(qryUSBList qryUSBList, RefCompany RefCompany)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.IsDebitCreditNotEqualToAmount = false;
            _InvoiceParams.IsBankCodeNotExist = false;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.IsBankAcctNoEmpty = false;
            _InvoiceParams.IsAccountCodeNotExists = false;
            _InvoiceParams.IsBankAssignEmpty = false;

            if (qryUSBList.DebitInput + qryUSBList.DebitAmount != qryUSBList.AmountDue
                && qryUSBList.CreditAP + qryUSBList.CreditMisc + qryUSBList.CreditWtax != qryUSBList.AmountDue)
            {
                _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            }

            if (!string.IsNullOrEmpty(qryUSBList.BankCode) && qryUSBList.BankCode != "104")
            {
                if (!string.IsNullOrEmpty(qryUSBList.BankAccountNumber))
                {
                    if (string.IsNullOrEmpty(_RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(qryUSBList.BankCode)))
                    {
                        _InvoiceParams.IsBankCodeNotExist = true;
                    }
                }
                else
                {
                    _InvoiceParams.IsBankAcctNoEmpty = true;
                }
            }

            //if (qryUSBList.AmountDue != _RepositoryUnit.TblDatasourceDtlRepository.GetTotalDebitByRefNo(qryUSBList.ReferenceNo)
            //    || qryUSBList.AmountDue != _RepositoryUnit.TblDatasourceDtlRepository.GetTotalCreditByRefNo(qryUSBList.ReferenceNo))
            //{
            //    _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            //}

            if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(qryUSBList.AccountDeptCode)))
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            //if (!string.IsNullOrEmpty(_RepositoryUnit.TblDatasourceDtlRepository.CheckDepartmentByRefNo(qryUSBList.ReferenceNo)))
            //{
            //    _InvoiceParams.IsDeptCodeNotFound = true;
            //}

            //if (!string.IsNullOrEmpty(_RepositoryUnit.TblDatasourceDtlRepository.CheckAccountCodeByRefNo(qryUSBList.ReferenceNo)))
            //{
            //    _InvoiceParams.IsAccountCodeNotExists = true;
            //}

            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(qryUSBList.ReferenceNo);
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryUSBList.ReferenceNo);

            if (_RepositoryUnit.RefPNBInstapayBankRepository.GetBankDescByBankValue(qryUSBList.BankCode).Contains("CHECK") && RefCompany.CompanyCode.ToUpper().Equals("TSPLP"))
            {
                if (string.IsNullOrEmpty(
                                         _RepositoryUnit.RefBankAssignmentRepository.ReadList().Where(
                                                                                                     a => a.DeptCode.Equals(qryUSBList.AccountDeptCode)
                                                                                                     && a.PaymentType.Equals(1)
                                                                                                     )
                                                                                               .Select(a => a.AccountNo).FirstOrDefault()))
                {
                    _InvoiceParams.IsBankAssignEmpty = true;
                }
            }

            return _InvoiceRules.CanCreateUSB(_InvoiceParams);
        }

        public void CreateVendorContactByRefNo(string ReferenceNo, string EmpCode, string VendorID)
        {
            if ((_RepositoryUnit.TblVendorContactRepository.GetVendorEmailByVendorID(VendorID)).Count > 0)
            {
                //_RepositoryUnit.TblVendorContactRepository.Delete(VendorID);
                return;
            }

            TblDataSourceHdr _TblDataSourceHdr = new TblDataSourceHdr();
            TblVendorContact _TblVendorContact = new TblVendorContact();

            _TblDataSourceHdr = _RepositoryUnit.TblDataSourceHdrRepository.GetDataSourceByRefNo(ReferenceNo);

            if (!CheckMobileNo(_TblDataSourceHdr.ContactNo))
            {
                return;
            }

            if (_TblDataSourceHdr.Email == "NA")
            {
                _TblVendorContact.Vendor_EmailAddress = "";
            }
            else
            {
                if (!string.IsNullOrEmpty(_TblDataSourceHdr.Email) && _TblDataSourceHdr.Email.Contains("@"))
                {
                    _TblVendorContact.Vendor_EmailAddress = _TblDataSourceHdr.Email;
                }
                else
                {
                    _TblVendorContact.Vendor_EmailAddress = "";
                }
            }

            _TblVendorContact.Vendor_ContactNo = _TblDataSourceHdr.ContactNo;
            _TblVendorContact.Vendor_DeptCode = _TblDataSourceHdr.AccountDeptCode;
            _TblVendorContact.VendorID = VendorID;
            _TblVendorContact.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblVendorContact.AuditUser = EmpCode;
            _TblVendorContact.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblVendorContact.EditUser = EmpCode;
            _TblVendorContact.UploadStat = false;
            _TblVendorContact.Active = true;
            _TblVendorContact.IsDefaultContact = true;

            _RepositoryUnit.TblVendorContactRepository.Create(_TblVendorContact);
        }

        public bool CheckMobileNo(string MobileNo)
        {
            bool _IsValid = true;

            if (string.IsNullOrWhiteSpace(MobileNo) || string.IsNullOrEmpty(MobileNo) || MobileNo == "NA" || MobileNo.Length <= 10 || MobileNo.Length >= 12)
            {
                _IsValid = false;
            }

            if (_IsValid)
            {
                if (!MobileNo.Substring(0, 2).Contains("09"))
                {
                    _IsValid = false;
                }
            }

            return _IsValid;
        }

        public string GetEndorsedDateByBatchName(string BatchName, string ClassID)
        {
            DateTime _EndorsedDate = new DateTime();
            switch (ClassID.ToUpper())
            {
                case "CSP":
                    _EndorsedDate = _RepositoryUnit.TblCSPHdrRepository.GetEndorsedDateByBatchName(BatchName);
                    break;
                default:
                    _EndorsedDate = _RepositoryUnit.TblDataSourceHdrRepository.GetEndorsedDateByBatchName(BatchName);
                    break;
            }

            return _EndorsedDate.ToString("MM-dd-yyyy");
        }

        public bool CanCreateOP(qryInvoiceBUHdr qryInvoiceBUHdr)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.HasError = false;


            if (!string.IsNullOrEmpty(qryInvoiceBUHdr.Remarks))
            {
                _InvoiceParams.HasError = true;
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryInvoiceBUHdr.ReferenceNo)))
            {
                _InvoiceParams.DuplicatedRefno = true;
            }

            if (qryInvoiceBUHdr.PaymentType == 1)
            {
                if (CheckSpecialChar(qryInvoiceBUHdr.Purpose, 1))
                {
                    _InvoiceParams.HasSpecialChar = true;
                }
            }

            //_InvoiceParams.IsCheckNameValid = true;
            //_InvoiceParams.DuplicatedRefno = false;

            //for (int i = 0; i < qryInvoiceBUHdr_List.Count; i++)
            //{
            //    string RefNo = _RepositoryUnit.TblInvoiceHdrRepository.SelectRefNoByRefNo(qryInvoiceBUHdr_List[i].ReferenceNo);
            //    if (!string.IsNullOrEmpty(RefNo))
            //    {
            //        _InvoiceParams.DuplicatedRefno = true;
            //        _InvoiceParams.DuplicatedRefNo_Row = i + 1;
            //        break;
            //    }

            //    if (qryInvoiceBUHdr_List[i].CheckName.Count() > 75)
            //    {
            //        _InvoiceParams.IsCheckNameValid = false;
            //        _InvoiceParams.CheckNameErrorRow = i + 1;
            //        break;
            //    }
            //}

            return _InvoiceRules.CanCreateBU(_InvoiceParams);
        }

        public DateTime GetServerDate()
        {
            return _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
        }

        public bool CanPrintTransmittal(string InvoiceNo)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();
            _InvoiceParams.ReportNotAvailable = true;
            _InvoiceParams.SelectedInvoiceNo = InvoiceNo;

            if (!string.IsNullOrEmpty(InvoiceNo))
            {
                switch (_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(InvoiceNo)).ToUpper())
                {
                    case "ROP":
                    case "EROP":
                    case "CAB/ECAB/ADB":
                    case "USB":
                    case "INVENTORY":
                    case "ESTORE PAYOUT":
                    case "CSP":
                        _InvoiceParams.ReportNotAvailable = false;
                        break;

                    default:
                        _InvoiceParams.ReportNotAvailable = true;
                        break;
                }
            }

            return _InvoiceRules.CanPrintTransmittal(_InvoiceParams);
        }

        public string GetBatchNameByInvNo(string Invoiceno)
        {
            string _ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(Invoiceno);

            switch (_RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(Invoiceno)).ToUpper())
            {
                case "CSP":
                    return _ReferenceNo.Contains("_") ? _ReferenceNo.Substring(0, _ReferenceNo.IndexOf("_")) : _ReferenceNo;
                default:
                    return _RepositoryUnit.TblDataSourceHdrRepository.GetBatchNameByRefNo(_ReferenceNo);
            }


        }

        public string[] GetRefNoArrayByBatchName(string SelectedBatchName, string ClassID)
        {
            List<string> _RefList = new List<string>();
            List<string> _ReturnList = new List<string>();

            _RefList = _RepositoryUnit.TblDataSourceHdrRepository.GetRefNoArrayByBatchName(SelectedBatchName);

            foreach (string Ref in _RefList)
            {
                if (Ref.Contains("ADB"))
                {
                    ClassID = "ADB";
                }

                if (ClassID.Contains("CAB") || ClassID.Contains("USB"))
                {
                    TblDataSourceHdr _TblDataSourceHdr = new TblDataSourceHdr();
                    _TblDataSourceHdr = _RepositoryUnit.TblDataSourceHdrRepository.ReadByRefNo(Ref.Substring(1));
                    if (_TblDataSourceHdr.Remarks.Contains("PT"))
                    {
                        _ReturnList.Add("*" + _TblDataSourceHdr.ReferenceNo.Substring(0, _TblDataSourceHdr.ReferenceNo.IndexOf(ClassID) + 3) + "-" + _TblDataSourceHdr.CheckName.Replace(".", "") + "*.*");
                    }
                    else
                    {
                        _ReturnList.Add(Ref.Substring(0, Ref.IndexOf(ClassID) + 3).Replace("*", "") + ".pdf");
                    }
                    continue;
                }

                _ReturnList.Add(Ref.Substring(0, Ref.IndexOf(ClassID) + 3) + "*.*");
            }


            // PANO KUNG USB ito
            //return _RepositoryUnit.TblDataSourceHdrRepository.GetRefNoArrayByBatchName(SelectedBatchName)
            //    .Select(x => x.Substring(0, x.IndexOf(ClassID) + 3) + "*.*").Distinct().ToArray(); 
            return _ReturnList.Distinct().ToArray();
        }

        public string GetRefNoByInv(string APVNo, string ClassID)
        {
            string _RefNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(APVNo);

            if (_RefNo.Contains("ADB"))
            {
                ClassID = "ADB";
            }
            if (string.IsNullOrEmpty(ClassID))
            {
                return _RefNo;
            }
            return _RefNo.Substring(0, _RefNo.IndexOf(ClassID) + 3);

        }

        public string GetBankDetailsByInvNo(string APVNo)
        {
            string _BankDetails = "";

            _BankDetails = _RepositoryUnit.TblVendorBankAccountRepository.GetDefaultBankAcctByVendorID(_RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(APVNo));

            return _BankDetails;
        }

        public IList<qryROPList> GetNewEROPList(qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetNewEstoreROPList(qryReadPRUploadedBatchCriteria);
        }

        public bool CanCreateEROP(qryROPList qryEROPList)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.IsDebitCreditNotEqualToAmount = false;
            _InvoiceParams.IsBankCodeNotExist = false;
            _InvoiceParams.IsDeptCodeNotFound = false;
            _InvoiceParams.IsBankAcctNoEmpty = false;
            _InvoiceParams.HasAccountNo = false;
            _InvoiceParams.IsInvalidContactDetails = false;
            _InvoiceParams.IsROPNoEmpty = false;
            _InvoiceParams.IsInvalidROPSchedule = false;
            _InvoiceParams.IsInvalidReleaseDate = false;
            _InvoiceParams.IsBankAssignEmpty = false;

            if (qryEROPList.DebitInput + qryEROPList.DebitAmount != qryEROPList.AmountDue
                && qryEROPList.CreditAP + qryEROPList.CreditMisc + qryEROPList.CreditWtax != qryEROPList.AmountDue)
            {
                _InvoiceParams.IsDebitCreditNotEqualToAmount = true;
            }

            if (!string.IsNullOrEmpty(qryEROPList.BankCode) && qryEROPList.BankCode != "104")
            {
                if (!string.IsNullOrEmpty(qryEROPList.BankAccountNumber))
                {
                    if (string.IsNullOrEmpty(_RepositoryUnit.RefPNBInstapayBankRepository.GetBankCodeByBankValue(qryEROPList.BankCode)))
                    {
                        _InvoiceParams.IsBankCodeNotExist = true;
                    }
                }
                else
                {
                    _InvoiceParams.IsBankAcctNoEmpty = true;
                }
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(qryEROPList.AccountDeptCode)))
            {
                _InvoiceParams.IsDeptCodeNotFound = true;
            }

            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(qryEROPList.ReferenceNo);
            _InvoiceParams.CheckRefNo = _RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryEROPList.ReferenceNo);

            if (qryEROPList.BankCode == "104")
            {
                if (!string.IsNullOrEmpty(qryEROPList.BankAccountNumber))
                {
                    if (Utilities.Utility.IsNumeric(qryEROPList.BankAccountNumber))
                    {
                        _InvoiceParams.HasAccountNo = true;
                    }
                }
            }

            string _Email = _RepositoryUnit.TblDataSourceHdrRepository.CheckEmailByRefNo(qryEROPList.ReferenceNo, qryEROPList.BatchName);
            string _ContactNo = _RepositoryUnit.TblDataSourceHdrRepository.CheckMobileNoByRefNo(qryEROPList.ReferenceNo, qryEROPList.BatchName);

            string[] Prefix = { "09", "08" };
            if (!_Email.Contains("@") || string.IsNullOrEmpty(_Email)
                || !Prefix.Any(_ContactNo.Substring(0, 2).Contains) || string.IsNullOrEmpty(_ContactNo))
            {
                _InvoiceParams.IsInvalidContactDetails = true;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblROPNoRepository.GetROPNoByReferenceNo(qryEROPList.ReferenceNo)))
            {
                _InvoiceParams.IsROPNoEmpty = true;
            }

            //if (string.IsNullOrEmpty(_RepositoryUnit.TblROPNoRepository.GetROPSchedByRefNo(qryEROPList.ReferenceNo)))
            //{
            //    _InvoiceParams.IsInvalidROPSchedule = true;
            //}
            //else
            //{
            //    if (!Utilities.Utility.IsNumeric(_RepositoryUnit.TblROPNoRepository.GetROPSchedByRefNo(qryEROPList.ReferenceNo)))
            //    {
            //        _InvoiceParams.IsInvalidROPSchedule = true;
            //    }
            //}

            //if (_RepositoryUnit.TblROPNoRepository.GetReleaseDateByRefNo(qryEROPList.ReferenceNo) == Convert.ToDateTime("1900-01-01 00:00:00.000"))
            //{
            //    _InvoiceParams.IsInvalidReleaseDate = true;
            //}

            //if (_RepositoryUnit.RefPNBInstapayBankRepository.GetBankDescByBankValue(qryEROPList.BankCode).Contains("CHECK"))
            //{
            //    if (string.IsNullOrEmpty(
            //                             _RepositoryUnit.RefBankAssignmentRepository.ReadList().Where(
            //                                                                                         a => a.DeptCode.Equals(qryEROPList.AccountDeptCode)
            //                                                                                         && a.PaymentType.Equals(1)
            //                                                                                         )
            //                                                                                   .Select(a => a.AccountNo).FirstOrDefault()))
            //    {
            //        _InvoiceParams.IsBankAssignEmpty = true;
            //    }
            //}

            return _InvoiceRules.CanCreateROP(_InvoiceParams);
        }


        public bool CheckCSPBatch(string BatchName)
        {
            bool _IsUploaded = false;

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckCSPByBatch(BatchName)))
            {
                _IsUploaded = true;
            }

            return _IsUploaded;
        }

        public bool CheckDecimal(string InvoiceNo)
        {
            bool _Result = false;

            decimal _AmountDue = _RepositoryUnit.TblInvoiceHdrRepository.GetAmountDueByInvoiceNo(InvoiceNo);
            decimal _DisBursementAmount = _RepositoryUnit.TblInvoiceHdrRepository.GetInvDisbursementAmountByInvoiceNo(InvoiceNo);

            List<decimal> _EntryList = _RepositoryUnit.TblInvoiceDtlRepository.GetCreditEntriesWithMoreThan2Decimal(InvoiceNo);
            _EntryList.AddRange(_RepositoryUnit.TblInvoiceDtlRepository.GetDebitEntriesWithMoreThan2Decimal(InvoiceNo));

            if (Utility.CountDecimalPlaces(_AmountDue) > 2 || Utility.CountDecimalPlaces(_DisBursementAmount) > 2 || _EntryList.Count > 0)
            {
                _Result = true;
            }

            return _Result;
        }

        public decimal GetAmoountDueByAPVNo(string InvoiceNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetAmountDueByInvoiceNo(InvoiceNo);
        }

        public IList<RefModulePayType> readPayTypeModule()
        {
            return _RepositoryUnit.RefPaymentTypeRepository.GetPayTypeModule();
        }

        public string GetEndorsedDate(string InvoiceNo)
        {
            string _ReturnString = string.Empty;
            string _ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(InvoiceNo);
            if (!string.IsNullOrEmpty(_RepositoryUnit.TblDataSourceHdrRepository.CheckRefNoByRefNo(_ReferenceNo)))
            {
                _ReturnString = "Endorsed Date: " + _RepositoryUnit.TblDataSourceHdrRepository.GetEndorsedDateByRefNo(_ReferenceNo).ToString("MMMM dd, yyyy");
            }

            return _ReturnString;
        }


        public qryDataSource GetTopDataSource(string SelectedBatchName)
        {
            return _RepositoryUnit.TblDataSourceHdrRepository.GetTopDataSource(SelectedBatchName);
        }

        public bool CanCreateSPASv2(qryBatchLoaderContents _qryBatchLoaderList, string InvLOC_AttachmentPath)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.qryBatchLoaderContents = _qryBatchLoaderList;

            _InvoiceParams.IsInvalidAmount = false;
            _InvoiceParams.IsInvalidDtlAmount = false;
            _InvoiceParams.IsInvalidAcctCode = false;
            _InvoiceParams.IsInvalidBranchAcctCode = false;
            _InvoiceParams.IsVendorIDNotExists = false;
            _InvoiceParams.IsAttachmentEmpty = false;

            List<TblDatasourceDtl> _TblDatasourceDtlList = new List<TblDatasourceDtl>();
            _TblDatasourceDtlList = _RepositoryUnit.TblDatasourceDtlRepository.GetDtlListByRefNo(_qryBatchLoaderList.Reference_No);

            decimal _TotalDebit = _TblDatasourceDtlList.Sum(a => a.Debit);
            decimal _TotalCredit = _TblDatasourceDtlList.Sum(a => a.Credit);

            if (_TotalCredit != _qryBatchLoaderList.Amount)
            {
                _InvoiceParams.IsInvalidDtlAmount = true;
            }

            if (_TotalDebit != _qryBatchLoaderList.Amount)
            {
                _InvoiceParams.IsInvalidDtlAmount = true;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(_qryBatchLoaderList.Vendor_ID)))
            {
                _InvoiceParams.IsVendorIDNotExists = true;
            }

            if ((_qryBatchLoaderList.DEBIT_AMOUNT + -_qryBatchLoaderList.DEBIT_INPUT) != _qryBatchLoaderList.Amount || (_qryBatchLoaderList.CREDIT_AP + _qryBatchLoaderList.CREDIT_MISC + _qryBatchLoaderList.CREDIT_WTAX) != _qryBatchLoaderList.Amount)
            {
                _InvoiceParams.IsInvalidAmount = true;
            }

            for (int i = 0; i < _TblDatasourceDtlList.Count; i++)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(_TblDatasourceDtlList[i].AccountCode)))
                {
                    _InvoiceParams.IsInvalidAcctCode = true;
                    break;
                }

                if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetDeptCodeByAcctCode(_TblDatasourceDtlList[i].BranchAcctCode)))
                {
                    _InvoiceParams.IsInvalidBranchAcctCode = true;
                    break;
                }
            }

            List<string> _ReqNoList = _RepositoryUnit.TblDatasourceDtlRepository.GetReqNoList(_qryBatchLoaderList.Reference_No);

            if (_ReqNoList.Count <= 0)
            {
                _InvoiceParams.IsAttachmentEmpty = true;
            }
            else
            {
                foreach (var item in _ReqNoList)
                {
                    DirectoryInfo directory = new DirectoryInfo(Path.Combine(InvLOC_AttachmentPath, item));
                    List<FileInfo> FileList = new List<FileInfo>();
                    FileList = directory.GetFiles("*.*", SearchOption.AllDirectories).Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)).ToList();

                    //foreach (string ReqNo in _ReqNoList)
                    //{
                    //    FileList = directory.GetFiles("*" + ReqNo.TrimStart().TrimEnd().ToUpper() + "*.*",
                    //                                            SearchOption.AllDirectories).Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)).ToList();

                    //    //foreach (FileInfo FileInfo in FileList)
                    //    //{
                    //    //    if (!File.Exists(APV_ServerPath + "INV" + APVNo + "_" + FileInfo.Name))
                    //    //    {
                    //    //        //add folder - with APV name
                    //    //        File.Copy(FileInfo.FullName, APV_ServerPath + "INV" + APVNo + "_" + FileInfo.Name);
                    //    //    }
                    //    //}
                    //} 
                    if (FileList.Count <= 0)
                    {
                        _InvoiceParams.IsAttachmentEmpty = true;
                    }
                }
            }

            return _InvoiceRules.CanCreateSPASv2(_InvoiceParams);
        }

        public IList<qryBatchLoaderContents> CollectDatasourceByBatch(string SelectedBatchName)
        {
            IList<qryBatchLoaderContents> _BatchDetailList = new List<qryBatchLoaderContents>();

            List<TblDataSourceHdr> _TblDataSourceHdrList = new List<TblDataSourceHdr>();
            _TblDataSourceHdrList = _RepositoryUnit.TblDataSourceHdrRepository.GetSPASv2DataSource(SelectedBatchName);

            for (int i = 0; i < _TblDataSourceHdrList.Count; i++)
            {
                TblVendor _TblVendor = new TblVendor();
                _TblVendor = _RepositoryUnit.TblVendorRepository.Read(_TblDataSourceHdrList[i].VendorID);

                qryBatchLoaderContents _qryBatchLoaderContents = new qryBatchLoaderContents()
                {
                    BatchName = _TblDataSourceHdrList[i].BatchName,
                    Index = "" + i + 1,
                    Reference_No = _TblDataSourceHdrList[i].ReferenceNo,
                    Class_ID = _TblDataSourceHdrList[i].ClassID,
                    Vendor_ID = _TblDataSourceHdrList[i].VendorID,
                    Vendor_CheckName = _TblDataSourceHdrList[i].CheckName,
                    Vendor_BankAccountNo = _TblDataSourceHdrList[i].BankAccountNumber,
                    Account_DeptCode = _TblDataSourceHdrList[i].AccountDeptCode,
                    Amount = _TblDataSourceHdrList[i].AmountDue,
                    DEBIT_AMOUNT = _TblDataSourceHdrList[i].DebitAmount,
                    DEBIT_INPUT = _TblDataSourceHdrList[i].DebitInput,
                    CREDIT_WTAX = _TblDataSourceHdrList[i].CreditWtax,
                    CREDIT_MISC = _TblDataSourceHdrList[i].CreditMisc,
                    CREDIT_AP = _TblDataSourceHdrList[i].CreditAP,
                    Reason = _TblDataSourceHdrList[i].Reason,
                    EndorsedDate = _TblDataSourceHdrList[i].AuditDate,
                    Purpose = _TblDataSourceHdrList[i].Remarks,
                    PaymentType = 0,
                    AccountNo = "",
                    InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString(),
                    VendorName = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_TblDataSourceHdrList[i].VendorID),
                    Vendor_LN = _TblVendor.LastName,
                    Vendor_MN = _TblVendor.MiddleName,
                    Vendor_FN = _TblVendor.FirstName,
                    Vendor_CompanyName = _TblVendor.CompanyName
                };

                _BatchDetailList.Add(_qryBatchLoaderContents);
            }

            return _BatchDetailList;
        }

        public qryFOP GetFOP_EPPS(string VendorCode)
        {
            qryFOP qryFOP = new qryFOP();

            string PaymentType = _RepositoryUnit.RefOutsideServerRepository.GetVendorDetailsEPPS(VendorCode);

            switch (PaymentType)
            {
                case "EBANK TRANSFER":
                    qryFOP.PaymentType = 2;
                    qryFOP.BankAccount = _RepositoryUnit.RefBankAccountRepository.GetTopBankAcct(2);
                    break;

                default:
                    qryFOP.PaymentType = 1;
                    qryFOP.BankAccount = _RepositoryUnit.RefBankAccountRepository.GetTopBankAcct(1);
                    break;
            }

            return qryFOP;
        }

        public void CreateSPASv2Batch(qryBatchLoaderContents qryBatchLoaderContents, string EmpCode, RefCompany RefCompany, int PayType, string PayTypeAcctNo,
                                      string APV_FilesServerPath, string APVLOC_AttachmentPath)
        {
            List<TblInvoiceDtl> _InvoiceDtl_List = new List<TblInvoiceDtl>();
            TblDataSourceHdr _TblDataSourceHdr = new TblDataSourceHdr();
            List<string> _ReqNoList = new List<string>();
            //_TblDatasourceDtl_List = _RepositoryUnit.TblDatasourceDtlRepository.GetDtlListByRefNo(qryBatchLoaderContents.Reference_No);
            _TblDataSourceHdr = _RepositoryUnit.TblDataSourceHdrRepository.ReadByRefNo(qryBatchLoaderContents.Reference_No);

            DateTime _InvoiceDate;

            string _VendorATC = _RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(qryBatchLoaderContents.Vendor_ID);

            string _VendorBankAcctNo = string.Empty;
            _VendorBankAcctNo = qryBatchLoaderContents.Vendor_BankAccountNo;

            //_RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(qryBatchLoaderContents.Vendor_ID);
            if (!string.IsNullOrEmpty(_VendorBankAcctNo))
            {
                CreateBankAccount(_TblDataSourceHdr.VendorID, _RepositoryUnit.RefPNBInstapayBankRepository.GetChannelCodeByBankCode(_TblDataSourceHdr.BankCode).ToString(), _TblDataSourceHdr.BankAccountNumber, EmpCode);
            }

            if (!string.IsNullOrEmpty(_TblDataSourceHdr.ContactNo))
            {
                CreateVendorContactByRefNo(qryBatchLoaderContents.Reference_No, EmpCode, qryBatchLoaderContents.Vendor_ID);
            }

            if (string.IsNullOrEmpty(qryBatchLoaderContents.InvoiceDate))
            {
                _InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            }
            else
            {
                _InvoiceDate = Convert.ToDateTime(qryBatchLoaderContents.InvoiceDate);
            }

            if (string.IsNullOrEmpty(qryBatchLoaderContents.Purpose))
            {
                qryBatchLoaderContents.Purpose = "";
            }

            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr()
            {
                InvoiceDate = _InvoiceDate,
                InvoiceType = "BU",
                ReferenceNo = qryBatchLoaderContents.Reference_No,
                ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(qryBatchLoaderContents.Class_ID),
                Status = "NEW",
                VendorID = qryBatchLoaderContents.Vendor_ID,
                VendorATC = _VendorATC,
                DeptCode = qryBatchLoaderContents.Account_DeptCode, //item.Account_DeptCode,
                //PaymentType = PayType,  
                //AccountNumber = PayTypeAcctNo,
                PaymentType = GetFOP_EPPS(qryBatchLoaderContents.Vendor_ID).PaymentType,
                AccountNumber = GetFOP_EPPS(qryBatchLoaderContents.Vendor_ID).BankAccount,
                VendorBankAcctNo = _VendorBankAcctNo,
                AmountDue = qryBatchLoaderContents.DEBIT_AMOUNT + qryBatchLoaderContents.DEBIT_INPUT,
                Disbursement = qryBatchLoaderContents.CREDIT_AP,
                CheckName = Utilities.Utility.Replace_SpecialChar(qryBatchLoaderContents.Vendor_CheckName),
                Remarks = qryBatchLoaderContents.Purpose,
                Reason = "", //Remarks 
                Note = qryBatchLoaderContents.Reason, // PO and SI
                AuditUser = EmpCode,
                AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
                EditUser = EmpCode,
                EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
            };

            _RepositoryUnit.TblInvoiceHdrRepository.Create(_TblInvoiceHdr);

            _InvoiceDtl_List = _RepositoryUnit.TblDatasourceDtlRepository.GetInvoiceDtlDataSourceList(_TblInvoiceHdr.InvoiceNo, _TblInvoiceHdr.ReferenceNo, EmpCode);

            foreach (TblInvoiceDtl item in _InvoiceDtl_List)
            {
                _RepositoryUnit.TblInvoiceDtlRepository.Create(item);
            }
            //foreach (TblDatasourceDtl item in _TblDatasourceDtl_List)
            //{
            //    qryAccountCodesByAccountDept _qryCOADepartment = new qryAccountCodesByAccountDept();
            //    _qryCOADepartment = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetDeptCodeByAcctCode(item.BranchAcctCode));

            //    TblInvoiceDtl _TblInvoiceDtl = new TblInvoiceDtl()
            //    {
            //        InvoiceNo = _TblInvoiceHdr.InvoiceNo,
            //        AccountCode = item.AccountCode,
            //        AccountDesc = _RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(item.AccountCode),
            //        Note = item.Note,
            //        DepartmentCode = _qryCOADepartment.DeptAccountCode,
            //        DivisionCode = _qryCOADepartment.DivAccountCode,
            //        TerritoryCode = _qryCOADepartment.TerAccountCode,
            //        Credit = item.Credit,
            //        Debit = item.Debit,
            //        AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
            //        EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
            //        AuditUser = EmpCode,
            //        EditUser = EmpCode
            //    };

            //    _RepositoryUnit.TblInvoiceDtlRepository.Create(_TblInvoiceDtl);
            //}

            if (RefCompany.CompanyClass.Equals("CH"))
            {
                string _SystemCode = string.Empty;
                _SystemCode = _RepositoryUnit.TblDataSourceHdrRepository.GetSystemCodeByRefNo(qryBatchLoaderContents.Reference_No);
                qryUpdateStatusAuth _qryUpdatePR = new qryUpdateStatusAuth();
                _qryUpdatePR.PRRefNo = qryBatchLoaderContents.Reference_No;
                _qryUpdatePR.PersonID = "ACCTG-APV";
                _qryUpdatePR.StatusType = "AP";
                Utilities.Utility.UpdateSPASv2PRStatus(_qryUpdatePR, _SystemCode);
            }

            _ReqNoList = _RepositoryUnit.TblDatasourceDtlRepository.GetReqNoList(_TblInvoiceHdr.ReferenceNo);

            foreach (string item in _ReqNoList)
            {
                CopyPRScannedFileToAPV("", _TblInvoiceHdr.InvoiceNo, APV_FilesServerPath, APVLOC_AttachmentPath + item);
            }
        }

        public qryFOP GetFOPByRefNoDTSource(string ReferenceNo)
        {
            qryFOP _qryFOP = new qryFOP();

            TblDataSourceHdr _TblDataSourceHdr = new TblDataSourceHdr();
            List<RefBankAssignment> _RefBankAssignment = new List<RefBankAssignment>();
            List<RefBankAssignClassID> _RefBankAssignClassID = new List<RefBankAssignClassID>();
            string _BankName = string.Empty;
            _RefBankAssignment = _RepositoryUnit.RefBankAssignmentRepository.ReadList();
            _RefBankAssignClassID = _RepositoryUnit.RefBankAssignClassIDRepository.ReadList();
            _TblDataSourceHdr = _RepositoryUnit.TblDataSourceHdrRepository.ReadByRefNo(ReferenceNo);
            _BankName = _RepositoryUnit.RefPNBInstapayBankRepository.GetBankDescByBankValue(_TblDataSourceHdr.BankCode);

            if (_RefBankAssignClassID.Any(a => a.ClassID.Equals(_TblDataSourceHdr.ClassID.ToUpper())))
            {
                if (_BankName.Contains("CHECK"))
                {
                    _qryFOP = new qryFOP()
                    {
                        BankAccount = _RefBankAssignment.Where(a => a.DeptCode.Equals(_TblDataSourceHdr.AccountDeptCode) && a.PaymentType.Equals(1)).Select(a => a.AccountNo).FirstOrDefault(),
                        PaymentType = _RefBankAssignment.Where(a => a.DeptCode.Equals(_TblDataSourceHdr.AccountDeptCode)).Select(a => a.PaymentType).FirstOrDefault()
                    };
                }
                else
                {
                    //CIB
                    _qryFOP = new qryFOP()
                    {
                        BankAccount = _RefBankAssignment.Where(a => a.PaymentType.Equals(2)).Select(a => a.AccountNo).FirstOrDefault(),
                        PaymentType = _RefBankAssignment.Where(a => a.PaymentType.Equals(2)).Select(a => a.PaymentType).FirstOrDefault(),
                    };
                }

                if (_qryFOP.BankAccount == null)
                {
                    _qryFOP = new qryFOP()
                    {
                        BankAccount = _RefBankAssignment.Select(a => a.AccountNo).FirstOrDefault(),
                        PaymentType = _RefBankAssignment.Select(a => a.PaymentType).FirstOrDefault()
                    };
                }
            }

            return _qryFOP;
        }


        public IList<qryBatchLoaderContents> CollectEstorePayoutByBatch(string BatchName, string ClassID)
        {
            IList<qryBatchLoaderContents> _BatchDetailList = new List<qryBatchLoaderContents>();

            IList<TblDataSourceHdr> _TblDataSourceHdr = new List<TblDataSourceHdr>();
            _TblDataSourceHdr = _RepositoryUnit.TblDataSourceHdrRepository.CollectDataSourceByBatchAndClassID(BatchName, ClassID);

            for (int i = 0; i < _TblDataSourceHdr.Count; i++)
            {
                TblVendor _TblVendor = new TblVendor();
                _TblVendor = _RepositoryUnit.TblVendorRepository.Read(_TblDataSourceHdr[i].VendorID);

                qryBatchLoaderContents _qryBatchLoaderContents = new qryBatchLoaderContents()
                {
                    BatchName = _TblDataSourceHdr[i].BatchName,
                    Index = "" + i + 1,
                    Reference_No = _TblDataSourceHdr[i].ReferenceNo,
                    Class_ID = _TblDataSourceHdr[i].ClassID,
                    Vendor_ID = _TblDataSourceHdr[i].VendorID,
                    Vendor_CheckName = _TblDataSourceHdr[i].CheckName,
                    Vendor_BankAccountNo = _TblDataSourceHdr[i].BankAccountNumber,
                    Account_DeptCode = _TblDataSourceHdr[i].AccountDeptCode,
                    Amount = _TblDataSourceHdr[i].AmountDue,
                    DEBIT_AMOUNT = _TblDataSourceHdr[i].DebitAmount,
                    DEBIT_INPUT = _TblDataSourceHdr[i].DebitInput,
                    CREDIT_WTAX = _TblDataSourceHdr[i].CreditWtax,
                    CREDIT_MISC = _TblDataSourceHdr[i].CreditMisc,
                    CREDIT_AP = _TblDataSourceHdr[i].CreditAP,
                    Reason = _TblDataSourceHdr[i].Reason,
                    EndorsedDate = _TblDataSourceHdr[i].AuditDate,
                    Purpose = _TblDataSourceHdr[i].Remarks,
                    PaymentType = 0, //GetFOP(_TblDataSourceHdrList[i].BankCode).PaymentType,
                    AccountNo = "", //GetFOP(_TblDataSourceHdrList[i].BankCode).BankAccount,
                    InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today().ToString(),
                    VendorName = _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_TblDataSourceHdr[i].VendorID),
                    Vendor_LN = _TblVendor.LastName,
                    Vendor_MN = _TblVendor.MiddleName,
                    Vendor_FN = _TblVendor.FirstName,
                    Vendor_CompanyName = _TblVendor.CompanyName
                };

                _BatchDetailList.Add(_qryBatchLoaderContents);
            }

            return _BatchDetailList;

        }

        public bool CanCreateEstorePayOut(qryBatchLoaderContents _qryBatchLoaderList)
        {
            InvoiceRules _InvoiceRules = new InvoiceRules();
            InvoiceParams _InvoiceParams = new InvoiceParams();

            _InvoiceParams.qryBatchLoaderContents = _qryBatchLoaderList;

            _InvoiceParams.IsInvalidAmount = false;
            _InvoiceParams.IsInvalidDtlAmount = false;
            _InvoiceParams.IsInvalidAcctCode = false;
            _InvoiceParams.IsInvalidBranchAcctCode = false;
            _InvoiceParams.IsVendorIDNotExists = false;

            List<TblDatasourceDtl> _TblDatasourceDtlList = new List<TblDatasourceDtl>();
            _TblDatasourceDtlList = _RepositoryUnit.TblDatasourceDtlRepository.GetDtlListByRefNo(_qryBatchLoaderList.Reference_No);

            decimal _TotalDebit = _TblDatasourceDtlList.Sum(a => a.Debit);
            decimal _TotalCredit = _TblDatasourceDtlList.Sum(a => a.Credit);

            if (_TotalCredit != _qryBatchLoaderList.Amount)
            {
                _InvoiceParams.IsInvalidDtlAmount = true;
            }

            if (_TotalDebit != _qryBatchLoaderList.Amount)
            {
                _InvoiceParams.IsInvalidDtlAmount = true;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(_qryBatchLoaderList.Vendor_ID)))
            {
                _InvoiceParams.IsVendorIDNotExists = true;
            }

            if ((_qryBatchLoaderList.DEBIT_AMOUNT + -_qryBatchLoaderList.DEBIT_INPUT) != _qryBatchLoaderList.Amount || (_qryBatchLoaderList.CREDIT_AP + _qryBatchLoaderList.CREDIT_MISC + _qryBatchLoaderList.CREDIT_WTAX) != _qryBatchLoaderList.Amount)
            {
                _InvoiceParams.IsInvalidAmount = true;
            }

            for (int i = 0; i < _TblDatasourceDtlList.Count; i++)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(_TblDatasourceDtlList[i].AccountCode)))
                {
                    _InvoiceParams.IsInvalidAcctCode = true;
                    break;
                }

                if (string.IsNullOrEmpty(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetDeptCodeByAcctCode(_TblDatasourceDtlList[i].BranchAcctCode)))
                {
                    _InvoiceParams.IsInvalidBranchAcctCode = true;
                    break;
                }
            }

            return _InvoiceRules.CanCreateEstorePayOut(_InvoiceParams);
        }

        public void CreateEstorePayOutBatch(qryBatchLoaderContents qryBatchLoaderContents, string EmpCode, RefCompany refCompany, int PaymentType, string AccountNo)
        {
            List<TblDatasourceDtl> _TblDatasourceDtl_List = new List<TblDatasourceDtl>();
            List<string> _ReqNoList = new List<string>();
            _TblDatasourceDtl_List = _RepositoryUnit.TblDatasourceDtlRepository.GetDtlListByRefNo(qryBatchLoaderContents.Reference_No);
            DateTime _InvoiceDate;

            string _VendorATC = _RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(qryBatchLoaderContents.Vendor_ID);

            string _VendorBankAcctNo = _RepositoryUnit.TblVendorBankAccountRepository.Get_DefaultVendorBankAcctByVendorID(qryBatchLoaderContents.Vendor_ID);

            if (string.IsNullOrEmpty(qryBatchLoaderContents.InvoiceDate))
            {
                _InvoiceDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            }
            else
            {
                _InvoiceDate = Convert.ToDateTime(qryBatchLoaderContents.InvoiceDate);
            }

            if (string.IsNullOrEmpty(qryBatchLoaderContents.Purpose))
            {
                qryBatchLoaderContents.Purpose = "";
            }



            TblInvoiceHdr _TblInvoiceHdr = new TblInvoiceHdr()
            {
                InvoiceDate = _InvoiceDate,
                InvoiceType = "BU",
                ReferenceNo = qryBatchLoaderContents.Reference_No,
                ClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(qryBatchLoaderContents.Class_ID),
                Status = "NEW",
                VendorID = qryBatchLoaderContents.Vendor_ID,
                VendorATC = _VendorATC,
                DeptCode = qryBatchLoaderContents.Account_DeptCode, //item.Account_DeptCode,
                PaymentType = PaymentType, //qryBatchLoaderContents.PaymentType,
                AccountNumber = AccountNo,
                VendorBankAcctNo = qryBatchLoaderContents.Vendor_BankAccountNo,
                AmountDue = qryBatchLoaderContents.DEBIT_AMOUNT + qryBatchLoaderContents.DEBIT_INPUT,
                Disbursement = qryBatchLoaderContents.CREDIT_AP,
                CheckName = Utilities.Utility.Replace_SpecialChar(qryBatchLoaderContents.Vendor_CheckName),
                Remarks = qryBatchLoaderContents.Purpose,
                Reason = qryBatchLoaderContents.Reason, //Remarks 
                Note = "",
                AuditUser = EmpCode,
                AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
                EditUser = EmpCode,
                EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
            };

            _RepositoryUnit.TblInvoiceHdrRepository.Create(_TblInvoiceHdr);

            foreach (TblDatasourceDtl item in _TblDatasourceDtl_List)
            {
                qryAccountCodesByAccountDept _qryCOADepartment = new qryAccountCodesByAccountDept();
                _qryCOADepartment = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(_RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetDeptCodeByAcctCode(item.BranchAcctCode));

                TblInvoiceDtl _TblInvoiceDtl = new TblInvoiceDtl()
                {
                    InvoiceNo = _TblInvoiceHdr.InvoiceNo,
                    AccountCode = item.AccountCode,
                    AccountDesc = _RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(item.AccountCode),
                    Note = item.Note,
                    DepartmentCode = _qryCOADepartment.DeptAccountCode,
                    DivisionCode = _qryCOADepartment.DivAccountCode,
                    TerritoryCode = _qryCOADepartment.TerAccountCode,
                    Credit = item.Credit,
                    Debit = item.Debit,
                    AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
                    EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today(),
                    AuditUser = EmpCode,
                    EditUser = EmpCode
                };

                _RepositoryUnit.TblInvoiceDtlRepository.Create(_TblInvoiceDtl);
            }

            CreateVendorContactByRefNo(_TblInvoiceHdr.ReferenceNo, EmpCode, _TblInvoiceHdr.VendorID);
        }

        public bool IsQATestingData(string ReferenceNo)
        {

            bool _IsQATestingData = false;

            //RefQADetails _RefQADetails = new RefQADetails();
            TblDataSourceHdr _TblDataSourceHdr = new TblDataSourceHdr();
            _TblDataSourceHdr = _RepositoryUnit.TblDataSourceHdrRepository.ReadByRefNo(ReferenceNo);



            return _IsQATestingData;
        }


        //public List<string> GetDuplicatedRefNo(List<string> list)
        //{
        //    List<string> DuplicatedRefNo = new List<string>();

        //    DuplicatedRefNo = _RepositoryUnit.TblInvoiceHdrRepository.GetDuplicated
        //}

        public List<vwChartOfAccount> GetActiveCOAList()
        {
            return _RepositoryUnit.TblCOARepository.getActiveChartOfAccount().ToList();
        }

        public List<TblChartOfAccountsDepartment> GetCOADeptList()
        {
            return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.ChartOfAccountsDepartmentList().ToList();
        }

        public IList<qryCOALookUp> LoadPrepaymentCOA()
        {
            return _RepositoryUnit.TblCOARepository.GetCOAList();
        }

        public IList<TblChartOfAccountsDepartment> LoadPrepaymentDepartments()
        {
            return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOADepartmentList();
        }

        public TblPrepaymentExpense GetSelectedAccount(string APVNo)
        {
            return _RepositoryUnit.TblPrepaymentExpenseRepository.Read(APVNo);
        }


        // bool _IsQATestingData = false;

        // //RefQADetails _RefQADetails = new RefQADetails();
        // TblDataSourceHdr _TblDataSourceHdr = new TblDataSourceHdr();
        // _TblDataSourceHdr = _RepositoryUnit.TblDataSourceHdrRepository.ReadByRefNo(ReferenceNo);



        //return _IsQATestingData;
        //}

    }
}



