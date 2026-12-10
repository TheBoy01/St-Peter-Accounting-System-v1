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
    public class BankReconService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        public BankReconService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        } 

        public bool CheckFileName_BankRecon(string FileName)
        {
            BankReconRules _BankReconRules = new BankReconRules();
            BankReconParams _BankReconParams = new BankReconParams();

            string _BankCode = string.Empty;
            string _BankAcctNo = string.Empty;

            _BankReconParams.IsInvalidFilename = false;
            _BankReconParams.IsBankAcctNotFound = false;
            string _FileName = Path.GetFileNameWithoutExtension(FileName);

            if (!_FileName.Contains("-")) 
            {
                _BankReconParams.IsInvalidFilename = true;
            }
            else
            {
                if (FileName.Contains("CIB_"))
                {
                    _FileName = _FileName.Replace("CIB_", "");
                }
                _BankCode = _FileName.Substring(0, _FileName.IndexOf("-"));
                _BankAcctNo = _FileName.Substring(_FileName.LastIndexOf('-') + 1);

                if (string.IsNullOrEmpty(_RepositoryUnit.RefBankAccountRepository.CheckActiveBankCodeByBankCode(_BankCode, _BankAcctNo)))
                {
                    _BankReconParams.IsBankAcctNotFound = true;
                }
            }

            return _BankReconRules.CheckFileName(_BankReconParams);
        }

        public List<TblBankReconDtl> ExtractExcelData(string SourceFile, string BankCode , string TrxType, bool IsCIB)
        {
            List<TblBankReconDtl> BankReconList = new List<TblBankReconDtl>();
            TblBankReconDtl _TblBankReconDtl = new TblBankReconDtl();

            DataTable dt = new DataTable();
            dt = _RepositoryUnit.FileUploadRepository.readExcelFileDetails(SourceFile); 
            RefBankReconCols _RefBankReconCols = new RefBankReconCols();
            _RefBankReconCols = _RepositoryUnit.RefBankReconColsRepository.GetBankReconColByTrx_BankCode(BankCode, TrxType);

            for (int i = _RefBankReconCols.Start_RowNo; i < dt.Rows.Count; i++)
            {
                if (string.IsNullOrEmpty(dt.Rows[i][_RefBankReconCols.CheckNo_ColNo].ToString()))
                {
                    continue;
                }
                _TblBankReconDtl = new TblBankReconDtl();
                _TblBankReconDtl.CheckNo = _RefBankReconCols.TrxType.ToUpper().Equals("CIB") ? _RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNo_TrackingNo(dt.Rows[i][_RefBankReconCols.CheckNo_ColNo].ToString()) : dt.Rows[i][_RefBankReconCols.CheckNo_ColNo].ToString(); //_RefBankReconCols.CheckNo_ColNo == 20 ? " " : dt.Rows[i][_RefBankReconCols.CheckNo_ColNo].ToString();
                _TblBankReconDtl.PostingDate = _RefBankReconCols.PostingDate_ColNo == 20 ? Convert.ToDateTime("01/1/1900") : Convert.ToDateTime(dt.Rows[i][_RefBankReconCols.PostingDate_ColNo].ToString().Replace("T", " "));
                _TblBankReconDtl.Amount = string.IsNullOrEmpty(dt.Rows[i][_RefBankReconCols.Amount_ColNo].ToString()) ? 0.00M : 
                    dt.Rows[i][_RefBankReconCols.Amount_ColNo].ToString() == "-" ? 0.00M : Convert.ToDecimal(dt.Rows[i][_RefBankReconCols.Amount_ColNo].ToString());
                _TblBankReconDtl.StatusDesc = _RefBankReconCols.StatusDesc_ColNo == 20 ? " " : dt.Rows[i][_RefBankReconCols.StatusDesc_ColNo].ToString();
                _TblBankReconDtl.BranchDesc = _RefBankReconCols.BranchDesc_ColNo == 20 ? " " : dt.Rows[i][_RefBankReconCols.BranchDesc_ColNo].ToString();
                _TblBankReconDtl.SubscriberName = _RefBankReconCols.SubscriberName_ColNo == 20 ? " " : dt.Rows[i][_RefBankReconCols.SubscriberName_ColNo].ToString();

                if (string.IsNullOrEmpty(_TblBankReconDtl.CheckNo) || _TblBankReconDtl.Amount <= 0 || _TblBankReconDtl.CheckNo == "0")
                {
                    continue;
                }

                if (_TblBankReconDtl.CheckNo.Contains("/"))
                {
                    _TblBankReconDtl.CheckNo = _TblBankReconDtl.CheckNo.Substring(0, _TblBankReconDtl.CheckNo.IndexOf("/"));
                }

                BankReconList.Add(_TblBankReconDtl);
            }

            //BankReconList = (from DataRow dr in dt.Rows
            //                 select new TblBankReconDtl()
            //                 {
            //                     CheckNo = dr[5].ToString(),
            //                     PostingDate = Convert.ToDateTime(dr[0].ToString()),
            //                     Amount = string.IsNullOrEmpty(dr[4].ToString()) ? 0.00M : Convert.ToDecimal(dr[4].ToString()),
            //                     //BankCode = _BankCode,
            //                     //BankAcctNo = _BankAcctNo,
            //                     StatusDesc = dr[2].ToString(),
            //                     BranchDesc = dr[1].ToString(),
            //                     SubscriberName = dr[3].ToString()
            //                 }).ToList();

            return BankReconList;
        }
        
        public void  CreateBankReconDtl(TblBankReconDtl tblBankRecon,string EmpCode, bool IsCIB)
        {
            //tblBankRecon.AuditUser = EmpCode;
            //tblBankRecon.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            //tblBankRecon.BankReconNo = _RepositoryUnit.TblBankReconDtlRepository.GenerateBRNo();
            tblBankRecon.TagStatus = "VERIFIED";
            switch (IsCIB)
            {
                case true:
                    if (string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNo_TrackingNo(tblBankRecon.CheckNo)))
                    {
                        tblBankRecon.TagStatus = "UNVERIFIED";
                    }
                    break;

                default:
                    if (string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.CheckStatusByCheckNo(tblBankRecon.CheckNo)))
                    {
                        tblBankRecon.TagStatus = "UNVERIFIED";
                    }
                    break;
            }

            _RepositoryUnit.TblBankReconDtlRepository.Create(tblBankRecon);
        }

        public bool CanCreate(IList<TblBankReconDtl> BankReconDtlList, string TrxType)
        {
            BankReconRules _BankReconRules = new BankReconRules();
            BankReconParams _BankReconParams = new BankReconParams();

            //_BankReconParams.IsChecknoNotPosted = false;
            _BankReconParams.CheckNoHasDuplicate = false;
            _BankReconParams.IsUploadedEmpty = true;
            _BankReconParams.IsPaymentNoNotExist = false;

            //if (!string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.CheckStatusByCheckNo(CheckNo)))
            //{
            //    if (_RepositoryUnit.TblPaymentHdrRepository.CheckStatusByCheckNo(CheckNo) != "POSTED PAYMENT")
            //    {
            //        _BankReconParams.IsChecknoNotPosted = true;
            //    }
            //}

            if (BankReconDtlList != null)
            {
                if (BankReconDtlList.Count > 0)
                {
                    _BankReconParams.IsUploadedEmpty = false;
                    List<string> _CheckNoList = new List<string>();
                    _CheckNoList = BankReconDtlList.Select(a => a.CheckNo).ToList();
                    List<string> result = _CheckNoList.GroupBy(x => x)
                               .Where(g => g.Count() > 1)
                               .Select(x => x.Key)
                               .ToList();
                    if (_CheckNoList.Count != _CheckNoList.Distinct().Count())
                    {
                        // Duplicates exist
                        _BankReconParams.CheckNoHasDuplicate = true;
                        _BankReconParams.CheckNoDuplicates = result;
                    }
                }

                if (TrxType.Equals("CIB"))
                {
                    for (int i = 0; i < BankReconDtlList.Count; i++)
                    {
                        _BankReconParams.CurrentCheckNo = BankReconDtlList[i].CheckNo;

                        if (string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.CheckPaymentNo_TrackingNo(BankReconDtlList[i].CheckNo)))
                        {
                            _BankReconParams.IsPaymentNoNotExist = true;
                            break;
                        }
                    }
                }
            }
           
            //_BankReconParams.CurrentCheckNo = CheckNo;

            return _BankReconRules.CanCreate(_BankReconParams);
        }

        public string CreateBankReconHdr(string FileDestination, string EmpCode)
        {
            string _BankReconNo = string.Empty;
            TblBankReconHdr _TblBankReconHdr = new TblBankReconHdr();
             string _BankCode = string.Empty;
            string _BankAcctNo = string.Empty;

            string _FileName = Path.GetFileNameWithoutExtension(FileDestination);
            _BankCode = _FileName.Substring(0, _FileName.IndexOf("-"));
            _BankAcctNo = _FileName.Substring(_FileName.LastIndexOf('-') + 1);

            _TblBankReconHdr.BankAcctNo = _BankAcctNo;
            _TblBankReconHdr.BankCode = _BankCode;
            _TblBankReconHdr.AuditUser = EmpCode;
            _TblBankReconHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            _RepositoryUnit.TblBankReconHdrRepository.Create(ref _TblBankReconHdr);

            _BankReconNo = _TblBankReconHdr.BankReconNo;

            return _BankReconNo;
        }

        public IList<qryBankList> GetBankList()
        {
            return _RepositoryUnit.RefBankAccountRepository.GetBankListForBankRecon();
        }

        public IList<qryBankReconList> GetBankReconList_ByBankAcctNo(qryBankReconCriteria _qryBankReconCriteria)
        {
            string _BankCode = string.Empty;
            string _BankAcctNo = string.Empty;
            string _BankAcctCriteria = Path.GetFileNameWithoutExtension(_qryBankReconCriteria.BankAccountNo);

            _BankCode = _BankAcctCriteria.Substring(0, _BankAcctCriteria.IndexOf("-"));
            _BankAcctNo = _BankAcctCriteria.Substring(_BankAcctCriteria.LastIndexOf('-') + 1);

            return _RepositoryUnit.TblBankReconDtlRepository.GetBankReconList_ByBankAcctNo(_qryBankReconCriteria,_BankCode,_BankAcctNo);
        }

        public IList<qryBankReconList> GetBankReconList_ByCheckNo(qryBankReconCriteria _qryBankReconCriteria)
        {
            return _RepositoryUnit.TblBankReconDtlRepository.GetBankReconList_ByCheckNo(_qryBankReconCriteria);
        }


        public IList<TblChkHistory> GetCheckHistoryByDate(qryChkHistoryCriteria qryChkHistoryCriteria)
        {
            return _RepositoryUnit.TblChkHistoryRepository.GetCheckHistoryByDate(qryChkHistoryCriteria);
        } 

        public string CheckChkNo(string CheckNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.CheckStatusByCheckNo(CheckNo);
        }

        public IList<qryPaymentTypeBankAccounts> GetTypeOfPaymentList()
        {
            return _RepositoryUnit.RefBankAccountRepository.readCompanyPaymentsBankAccounts_ForPaymentModule();
        }

        public IList<qryBankReconReport> GetBankReconReport(qryReconReportCriteria qryReconReportCriteria)
        {
            return _RepositoryUnit.TblBankReconDtlRepository.GetBankReconReport(qryReconReportCriteria);
        }

        public bool CanCreateReconReport(IList<qryBankReconReport> BankReconReportList)
        {
            BankReconRules _BankReconRules = new BankReconRules();
            BankReconParams _BankReconParams = new BankReconParams();

            _BankReconParams.BankReconReportList = BankReconReportList;

            return _BankReconRules.CanCreateReconReport(_BankReconParams);
        }

        public IList<qryUnreconciledList> GetUnreconciledList(qryLookUpCriteria qryLookUpCriteria)
        {
            return _RepositoryUnit.TblBankReconDtlRepository.GetUnreconciledList(qryLookUpCriteria);
        }

        public void UpdateAsVerified(qryVerifiyList qryVerifiyList)
        {
            _RepositoryUnit.TblBankReconDtlRepository.UpdateAsVerified(qryVerifiyList.BankReconNo, qryVerifiyList.CheckNo);
        }

        public IList<RefPaymentRequestType> GetClassIDList()
        {
            return _RepositoryUnit.RefPaymentRequestTypeRepository.GetClassIDList();
        }

        public IList<qryChkEndorsementList> GetChkEndorsementList(qryLookUpCriteria qryLookUpCriteria)
        {
            return _RepositoryUnit.TblBankReconDtlRepository.GetChkEndorsementList(qryLookUpCriteria);
        }

        public bool CanEndorseChk()
        {
            BankReconRules _BankReconRules = new BankReconRules();
            BankReconParams _BankReconParams = new BankReconParams();

            _BankReconParams.IsIS2Inactive = false;
            _BankReconParams.IsCheckNoNotFound = false;

            //_BankReconParams.CurrentPaymentNo = PaymentNo;

            if (string.IsNullOrEmpty(_RepositoryUnit.TblROPCheckRepository.CheckConnection()))
            {
                _BankReconParams.IsIS2Inactive = true;
            }

            //if (string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.GetCheckNo_ByPaymentNo(PaymentNo)))
            //{
            //    _BankReconParams.IsCheckNoNotFound = true;
            //}

            return _BankReconRules.CanEndorseChk(_BankReconParams);
        }

        public void EndorseCheck(string PaymentNo,string EmpCode)
        {
            _RepositoryUnit.TblROPCheckRepository.EndorseCheckNoByPyNo(PaymentNo,EmpCode);
        }

        public qryRptEndorsedCheck GetEndorsedCheckRptByPayNo(string PaymentNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetEndorsedCheckRptByPayNo(PaymentNo);
        }
    }
}
