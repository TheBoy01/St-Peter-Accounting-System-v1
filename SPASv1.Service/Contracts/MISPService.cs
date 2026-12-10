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
    public class MISPService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        public MISPService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        }

        public IList<qryPaymentTypeBankAccounts> readCompanyPaymentsBankAccounts()
        {
            return _RepositoryUnit.RefBankAccountRepository.readCompanyPaymentsBankAccounts();
        }

        public IList<qryMISP_InvoiceList> GetMISP_InvoiceList()
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetMISP_InvoiceList();
        }

        public IList<qryVendorIDAndName> GetInvoiceVendorList()
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceVendorList();
        }

        public bool CanCreate(string CheckName, DateTime CheckDate, int CheckedRows)
        {
            MISPRules _MISPRules = new MISPRules();
            MISPParams _MISPParams = new MISPParams();



            _MISPParams.CheckName = CheckName;
            _MISPParams.CheckDate = CheckDate;

            return _MISPRules.CanCreate(_MISPParams);
        }

        public string CreatePayment(tblPaymentHdr tblPaymentHdr, int FOP, IList<qryMISP_InvoiceList> qryMISP_InvoiceList)
        {
            string MINo = string.Empty;
            string InvoiceNo = string.Empty; 
            MINo = _RepositoryUnit.TblMISPRepository.GenerateMasterInvoiceNo();
            tblPaymentHdr.BatchNo = _RepositoryUnit.TblPaymentHdrRepository.GenerateBatchNo();
            tblPaymentHdr.PaymentNumber = _RepositoryUnit.TblPaymentHdrRepository.GeneratePaymentNo(); 
            foreach (qryMISP_InvoiceList item in qryMISP_InvoiceList)
            {
                TblMISP _TblMISP = new TblMISP();

                _TblMISP.MasterInvoiceNo = MINo;
                _TblMISP.InvoiceNo = item.InvoiceNo;
                _TblMISP.PaymentNo = tblPaymentHdr.PaymentNumber;

                _RepositoryUnit.TblMISPRepository.Create(_TblMISP);
                InvoiceNo = item.InvoiceNo;
            }
            //tblPaymentHdr.PaymentDate = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd"));
            //tblPaymentHdr.CheckNo = _RepositoryUnit.RefBankAccountRepository.GetLastUsedCheckNo(tblPaymentHdr.AccountNo, FOP);
            tblPaymentHdr.InvoiceNo = MINo;
            tblPaymentHdr.AuditDate = DateTime.Now;
            tblPaymentHdr.EditDate = DateTime.Now;

            _RepositoryUnit.TblPaymentHdrRepository.Create(tblPaymentHdr);


            CreatePaymentDtl(InvoiceNo, tblPaymentHdr.PaymentAmount, tblPaymentHdr.AuditUser, FOP, tblPaymentHdr.PaymentNumber);

            return tblPaymentHdr.PaymentNumber;
            //Get InvoiceNo -> Loop { qryMISP_InvoiceList.InvoiceNo }
            //tblPaymentHdr.CheckNo = _RepositoryUnit.RefPaymentTypeRepository.GetCheckNo(tblPaymentHdr.VendorID,FOP);
        }

        public void CreatePaymentDtl(string InvoiceNo,decimal PaymentAmount, string EmpCode, int FOP, string PaymentNumber)
        {
            //string DtlNo = string.Empty;
            //DtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
            //_RepositoryUnit.TblPaymentDtlRepository.CreateMISPPaymentDtl_Credit(DtlNo,PaymentNumber, EmpCode, InvoiceNo,
            //                                                                    FOP,PaymentAmount);
            //DtlNo = _RepositoryUnit.TblPaymentDtlRepository.GeneratePaymentDtlNo();
            //_RepositoryUnit.TblPaymentDtlRepository.CreateMISPPaymentDtl_Debit(DtlNo, PaymentNumber, EmpCode, InvoiceNo,
                                                                                //FOP, PaymentAmount);
        }

        public IList<RefPaymentType> readRefPaymentTypeList()
        {
            return _RepositoryUnit.RefPaymentTypeRepository.PaymentTypeList();
        }

        public bool CanProcess(int TotalCheckedRows, IList<qryMISP_InvoiceList> qryMISP_InvoiceList_List)
        {
            MISPRules _MISPRules = new MISPRules();
            MISPParams _MISPParams = new MISPParams();

            _MISPParams.CheckedRows = TotalCheckedRows;
            _MISPParams.InvalidClassIDAndFOP = false;
            _MISPParams.InvalidFOPinGrid = false;

            string FOP = string.Empty;
            string ClassID = string.Empty;
            string CheckName = string.Empty;
            foreach (qryMISP_InvoiceList item in qryMISP_InvoiceList_List)
            {
                if (item.FormOfPayment.Substring(0, item.FormOfPayment.IndexOf("-")).TrimEnd().ToUpper() != "CHECK VOUCHER")
                {
                    _MISPParams.InvalidFOPinGrid = true;
                    break;
                }

                if (string.IsNullOrEmpty(FOP) || string.IsNullOrEmpty(ClassID) || string.IsNullOrEmpty(CheckName))
                {
                    FOP = item.FormOfPayment;
                    ClassID = item.ClassID;
                    CheckName = item.CheckName;
                }
                else
                {
                    if (FOP != item.FormOfPayment || ClassID != item.ClassID || CheckName != item.CheckName)
                    {
                        _MISPParams.InvalidClassIDAndFOP = true;
                        break;
                    }
                    else
                    {
                        continue;
                    }
                }
            }

            return _MISPRules.CanProcess(_MISPParams);
        }

        public bool AuthorizeCheckName(qryCNAuthorizationAccount qryCNAuthorizationAccount, string EmpID)
        { 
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

        public void CreateAuthorization(IList<qryMISP_InvoiceList> Selected_GridInvoiceList, string EmpID, string NewCheckName)
        {
            foreach (qryMISP_InvoiceList item in Selected_GridInvoiceList)
            {
                TblCheckNameAuthorization _TblCheckNameAuthorization = new TblCheckNameAuthorization();
                _TblCheckNameAuthorization.RefNo = item.InvoiceNo;
                _TblCheckNameAuthorization.SourceDoc = "INV";
                _TblCheckNameAuthorization.OldChequeName = item.CheckName;
                _TblCheckNameAuthorization.NewChequeName = NewCheckName;
                _TblCheckNameAuthorization.AuthorizationUser = _RepositoryUnit.TblAuthorizeUserRepository.GetSuperiorEmpCodeByEmpID(EmpID);

                _RepositoryUnit.TblCheckNameAuthorizationRepository.CreateAuthorization(ref _TblCheckNameAuthorization);
            }
        }

        public void UpdatePRStat(string PRStat, IList<qryMISP_InvoiceList> Grid_SelectedInvoiceNo,string EmpCode)
        {
            foreach (qryMISP_InvoiceList item in Grid_SelectedInvoiceNo)
            {
                bool Success = false;
                string ReferenceNo = _RepositoryUnit.TblInvoiceHdrRepository.GetReferenceNoByInvoiceNo(item.InvoiceNo);
                DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateRequestStat(ReferenceNo, _CurrentDate, ref Success, PRStat, EmpCode, item.VendorID);
            }
        }
    }
}
