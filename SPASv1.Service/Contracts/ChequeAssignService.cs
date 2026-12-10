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
    public class ChequeAssignService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        public ChequeAssignService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        } 

        public IList<qryAssignCheck> GetBankAccountsByAcctNo(string AcctNo)
        {
            return _RepositoryUnit.RefBankAccountRepository.GetBankAccountsByAcctNo(AcctNo);
        }

        public IList<TblAssignCheck> GetAssignedCheckByBankAcctNo(string AcctNo, string TypeOfPayment)
        {
            return _RepositoryUnit.TblAssignCheckRepository.GetAssignedCheckByBankAcctNo(AcctNo, TypeOfPayment);
        }

        public bool CanCreateCheckSeries(qryNewAssignCheck qryNewAssignCheck)
        {
            ChequeAssignRules _ChequeAssignRules = new ChequeAssignRules();
            ChequeAssignParams _ChequeAssignParams = new ChequeAssignParams();

            string _DocEnd = string.Empty;

            _DocEnd = GetDocEnd(qryNewAssignCheck);

            _ChequeAssignParams.IsCheckNoUsed = false;
            //if (Convert.ToInt32(qryNewAssignCheck.DocStart) <= Convert.ToInt32(_RepositoryUnit.RefBankAccountRepository.GetLastUsedCheckNo(qryNewAssignCheck.BankAcctNo, 3))
            //    || Convert.ToInt32(qryNewAssignCheck.DocEnd) <= Convert.ToInt32(_RepositoryUnit.RefBankAccountRepository.GetLastUsedCheckNo(qryNewAssignCheck.BankAcctNo, 3))
            //   )
            if (!string.IsNullOrEmpty(_RepositoryUnit.RefBankAccountRepository.CheckInBetweenChequeNo(qryNewAssignCheck.DocStart,qryNewAssignCheck.BankAcctNo))
                || !string.IsNullOrEmpty(_RepositoryUnit.RefBankAccountRepository.CheckInBetweenChequeNo(_DocEnd, qryNewAssignCheck.BankAcctNo)))
            {
                _ChequeAssignParams.IsCheckNoUsed = true;
            }

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblAssignCheckRepository.GetControlNoCheckByBankAcctNo(qryNewAssignCheck.DocStart,qryNewAssignCheck.BankAcctNo)) 
                ||  !string.IsNullOrEmpty(_RepositoryUnit.TblAssignCheckRepository.GetControlNoCheckByBankAcctNo(_DocEnd,qryNewAssignCheck.BankAcctNo)))
            {
                _ChequeAssignParams.IsCheckNoUsed = true;
            }


            return _ChequeAssignRules.CanCreate(_ChequeAssignParams);
        }

        private string GetDocEnd(qryNewAssignCheck qryNewAssignCheck)
        {
            string _DocEnd = string.Empty;

            int _BookletSize = _RepositoryUnit.RefBankAccountRepository.GetBookletSizeByBankAcctNo(qryNewAssignCheck.BankAcctNo, qryNewAssignCheck.TypeOfPayment);
            _BookletSize = _BookletSize * qryNewAssignCheck.Qty;

            if (qryNewAssignCheck.DocStart.StartsWith("0"))
            {
                _DocEnd = Convert.ToString(Convert.ToInt64(qryNewAssignCheck.DocStart) + _BookletSize).PadLeft(qryNewAssignCheck.DocStart.Length, '0');
            }
            else
            {
                _DocEnd = (Convert.ToInt64(qryNewAssignCheck.DocStart) + _BookletSize).ToString();
            }

            return _DocEnd;
        }


        public void CreateCheckSeries(qryNewAssignCheck qryNewAssignCheck,string EmpCode)
        {
            TblAssignCheck _TblAssignCheck = new TblAssignCheck();

            int _BookletSize = _RepositoryUnit.RefBankAccountRepository.GetBookletSizeByBankAcctNo(qryNewAssignCheck.BankAcctNo,qryNewAssignCheck.TypeOfPayment);
            _BookletSize = _BookletSize * qryNewAssignCheck.Qty;

            _TblAssignCheck.DocStart = qryNewAssignCheck.DocStart;
            _TblAssignCheck.DocEnd = GetDocEnd(qryNewAssignCheck);
            _TblAssignCheck.Qty = qryNewAssignCheck.Qty;
            _TblAssignCheck.RemainingQty = _BookletSize;
            _TblAssignCheck.BankAcctNo = qryNewAssignCheck.BankAcctNo;
            _TblAssignCheck.TypeOfPayment = qryNewAssignCheck.TypeOfPayment;
            _TblAssignCheck.BankCode = qryNewAssignCheck.BankCode;
            _TblAssignCheck.AuditUser = EmpCode;
            _TblAssignCheck.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            _TblAssignCheck.ControlNo = _RepositoryUnit.TblAssignCheckRepository.GenerateControlNo();
            _RepositoryUnit.TblAssignCheckRepository.Create(_TblAssignCheck);
        }

        public DataTable ReadExcelFileToDataTable(string Path)
        {
            string SheetName = string.Empty;
            SheetName = Utilities.Utility.GetSheetName(Path);
            return _RepositoryUnit.FileUploadRepository.readICRExcelFile(Path, SheetName);
        }

        public bool CanUploadTrackingNo(TblCheckTracking _TblCheckTracking)
        {
            ChequeAssignRules _ChequeAssignRules = new ChequeAssignRules();
            ChequeAssignParams _ChequeAssignParams = new ChequeAssignParams();

            _ChequeAssignParams.IsPaymentNoNotFound = false;
            _ChequeAssignParams.CurrentPaymentNo = _TblCheckTracking.PaymentNo;

            if (string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNo(_TblCheckTracking.PaymentNo)))
            {
                _ChequeAssignParams.IsPaymentNoNotFound = true;
            }

            return _ChequeAssignRules.CanUploadTrackingNo(_ChequeAssignParams);
        }

        public void CreateTrackingNo(TblCheckTracking tblCheckTracking)
        {
            tblCheckTracking.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            if (string.IsNullOrEmpty(_RepositoryUnit.TblCheckTrackingRepository.CheckPaymentNo(tblCheckTracking.PaymentNo)))
            {
                _RepositoryUnit.TblCheckTrackingRepository.Create(tblCheckTracking);
            } 
        }

         
    }
}
