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
using System.Data;
using System.IO;
using SPASv1.Presentation.Interfaces;
using System.Security.Cryptography.X509Certificates;
using System.Net.Mail;
using System.Net;
using System.Net.Security;

namespace SPASv1.Service.Contracts
{
    public class PaymentRequestService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;
        StringBuilder sb;
        bool success = false;

        public PaymentRequestService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        }

        public IList<RefPaymentRequestType> readRefRequestType()
        {
            return _RepositoryUnit.RefPaymentRequestTypeRepository.ReadRefRequestType();
        }

        public IList<RefPaymentRequestStatus> readRequestStat()
        {
            return _RepositoryUnit.RefPaymentRequestStatusRepository.ReadPaymentRequestStatusList();
        }

        public IList<TblChartOfAccountsDepartment> readRefDept()
        {
            return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.ReadRefDepartments();
        }

        public IList<qryVendorLookUp> LookUpVendor(string VendorID)
        {
            IList<qryVendorLookUp> LookUpVendor = _RepositoryUnit.RefVendorRepository.LookUpVendor(VendorID);
            return LookUpVendor;
        }

        public IList<qryDeptSegment> LookUpDeptSegment(string Department)
        {
            IList<qryDeptSegment> LookUpDeptSegment = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.LookUpSegment(Department);
            return LookUpDeptSegment;
        }

        public string CheckDept(string DeptCode)
        {
            return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(DeptCode);
        }

        public string CheckDeptDivTerByDeptDivTer(string DeptCode, string DeptDesc, string DivDesc, string TerDesc)
        {
            return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDeptDivTerByDeptDivTer(DeptCode, DeptDesc, DivDesc, TerDesc);
        }

        public string CheckStatus(string RequestStat)
        {
            return _RepositoryUnit.RefPaymentRequestStatusRepository.CheckStatusByStat(RequestStat);
        }


        public bool CanInsertCharge(qryChargeInfo qryChargeInfo, qryRequestForm qryRequestForm, bool IsDuplicatedRef, IList<TblPaymentRequestDtl> _TblPaymentRequestDtl)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();

            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();

            _PaymentRequestParams.CheckDepartment = CheckDept(qryChargeInfo.DepartmentCode);

            _PaymentRequestParams.qryChargeInfo = qryChargeInfo;
            _PaymentRequestParams.qryRequestForm = qryRequestForm;
            _PaymentRequestParams.IsDuplicateRef = IsDuplicatedRef;

            foreach (TblPaymentRequestDtl item in _TblPaymentRequestDtl)
            {
                if (item.DeptCode == qryChargeInfo.DepartmentCode && item.RequestNo != "Deleted")
                {
                    _PaymentRequestParams.IsDuplicatedDeptCode = true;
                    break;
                }
            }

            return _PaymentRequestRules.CanInsertToGrid(_PaymentRequestParams);
        }

        public bool CanCreate(qryChargeInfo qryChargeInfo, qryRequestForm qryRequestForm, IList<TblPaymentRequestDtl> TblPaymentRequestDtl_List, DateTime DueDate,
                              bool IsDuplicateRef, int FileSize)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();

            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();

            string _ChargeDtlDeptCode = string.Empty;
            foreach (TblPaymentRequestDtl item in TblPaymentRequestDtl_List)
	        {
		        _ChargeDtlDeptCode = item.DeptCode;
                break;
	        }

            _PaymentRequestParams.IsVendorNoATC = false;


            _PaymentRequestParams.CheckDepartment = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckAccountDeptCode(_ChargeDtlDeptCode);
            _PaymentRequestParams.qryChargeInfo = qryChargeInfo;
            _PaymentRequestParams.qryRequestForm = qryRequestForm;
            _PaymentRequestParams.TblPaymentRequestDtl = TblPaymentRequestDtl_List;

            _PaymentRequestParams.DueDate = DueDate;
            
            _PaymentRequestParams.IsDuplicateRef = IsDuplicateRef;
            if (!string.IsNullOrEmpty(_RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(qryRequestForm.Reference)))
            {
                _PaymentRequestParams.IsDuplicateRef = true;
            }
            if (!string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryRequestForm.Reference)))
            {
                _PaymentRequestParams.IsDuplicateRef = true;
            }
            _PaymentRequestParams.CheckVendorID = _RepositoryUnit.TblVendorRepository.CheckVendorID(qryRequestForm.VendorID);

            _PaymentRequestParams.IsPurposeEmpty = false;
            if (string.IsNullOrEmpty(qryRequestForm.Purpose))
            {
                _PaymentRequestParams.IsPurposeEmpty = true;
            }

            if (qryRequestForm.RequestType == 33)
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorATCRepository.CheckVendorATC(qryRequestForm.VendorID,qryRequestForm.SelectedATC)))
                {
                    _PaymentRequestParams.IsVendorNoATC = true;
                }
            }

            _PaymentRequestParams.IsChargeEmpty = false;
            if (TblPaymentRequestDtl_List.Count <= 0)
            {
                _PaymentRequestParams.IsChargeEmpty = true;
            }

            _PaymentRequestParams.FileSize = FileSize;

            return _PaymentRequestRules.CanCreate(_PaymentRequestParams);
        }

        public string CreatePaymentReqHdrReqDtl( IList<TblPaymentRequestHdr> tblPaymentRequestHdr, 
                                                 IList<TblPaymentRequestDtl> TblPaymentRequestDtl_List)
        {
            TblPaymentRequestHdr entity;
            TblPaymentRequestDtl entity2;
            TblAuthorizationHdr entity3;

            string RequestNo=string.Empty;
            string DeptCode = string.Empty;

            foreach (TblPaymentRequestDtl TblPaymentRequestDtl in TblPaymentRequestDtl_List)
            {
                DeptCode = TblPaymentRequestDtl.DeptCode;
                break;
            }

            foreach (TblPaymentRequestHdr TblPaymentRequestHdr in tblPaymentRequestHdr)
            {
                TblPaymentRequestHdr.RequestNo = "";
                TblPaymentRequestHdr.RequestNo = _RepositoryUnit.TblPaymentRequestHdrRepository.GetLatestRequestNo();
                RequestNo = TblPaymentRequestHdr.RequestNo;
                entity = TblPaymentRequestHdr;
                //entity.DeptCode = DeptCode;

                _RepositoryUnit.TblPaymentRequestHdrRepository.Create(entity);

                _RepositoryUnit.TblVendorRepository.LockVendorByVendorID(entity.VendorID);
                _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(TblPaymentRequestHdr.RequestNo,"PR","CREATED",TblPaymentRequestHdr.AuditUser);
                break;
            }

            foreach (TblPaymentRequestDtl TblPaymentRequestDtl in TblPaymentRequestDtl_List)
            {
                TblPaymentRequestDtl.RequestDtlNo = "";
                TblPaymentRequestDtl.RequestDtlNo = _RepositoryUnit.TblPaymentRequestDtlRepository.GetLatestDtlNo();
                TblPaymentRequestDtl.RequestNo = RequestNo;

                entity2 = TblPaymentRequestDtl;

                _RepositoryUnit.TblPaymentRequestDtlRepository.Create(entity2);
            }

            //Lock Vendor 
           

            //insert to authorization
            //TblAuthorizationHdr.RefNo = RequestNo;
            //entity3 = TblAuthorizationHdr;

            //_RepositoryUnit.TblAuthorizationHdrRepository.Create(entity3);


            return RequestNo;

        }

        public IList<TblPaymentRequestHdr> LookUpPaymentRequestHdr(string SearchType,string SearchString, string DeptCode)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.LookUpPaymentRequestHdr(SearchType, SearchString, DeptCode);
        }

        public IList<TblPaymentRequestDtl> LookUpPaymentRequestDtl(IList<TblPaymentRequestHdr> TblPaymentRequestHdrList)
        {
            string RequestNo = string.Empty;

            foreach (TblPaymentRequestHdr item in TblPaymentRequestHdrList)
            {
                RequestNo = item.RequestNo;
                break;
            }
            IList<TblPaymentRequestDtl> LookUpPaymentRequestDtl = _RepositoryUnit.TblPaymentRequestDtlRepository.LookUpPaymentRequestDtl(RequestNo);
            return LookUpPaymentRequestDtl;
        }

        public void UpdatePaymentRequestHdr(IList<TblPaymentRequestHdr> TblPaymentRequestHdr_List)
        {
            TblPaymentRequestHdr entity;

            foreach (TblPaymentRequestHdr TblPaymentRequestHdr in TblPaymentRequestHdr_List)
            {
                entity = TblPaymentRequestHdr;

                _RepositoryUnit.TblPaymentRequestHdrRepository.Update(entity);
                _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(TblPaymentRequestHdr.RequestNo, "PR", "EDITED", TblPaymentRequestHdr.AuditUser);
                break;
            }
        }

        public void UpdatepaymentRequestDtl(IList<TblPaymentRequestDtl> TblPaymentRequestDtl_List,IList<TblPaymentRequestHdr> TblPaymentRequestHdr_List)
        {
            TblPaymentRequestDtl entity;
            string RequestNo= string.Empty;

            foreach (TblPaymentRequestHdr item in TblPaymentRequestHdr_List)
            {
                RequestNo = item.RequestNo;
                break;
            }

            foreach (TblPaymentRequestDtl TblPaymentRequestDtl in TblPaymentRequestDtl_List)
            {
                switch (TblPaymentRequestDtl.RequestNo)
                {
                    case "Deleted":
                        {
                            entity = TblPaymentRequestDtl;
                            _RepositoryUnit.TblPaymentRequestDtlRepository.Delete(entity.RequestDtlNo);
                            break;
                        }
                    case "Req_No":
                        {
                            TblPaymentRequestDtl.RequestDtlNo = "";
                            TblPaymentRequestDtl.RequestDtlNo = _RepositoryUnit.TblPaymentRequestDtlRepository.GetLatestDtlNo();
                            TblPaymentRequestDtl.RequestNo = RequestNo;

                            entity = TblPaymentRequestDtl;

                            _RepositoryUnit.TblPaymentRequestDtlRepository.Create(entity);
                            break;
                        }
                }


                //Update
                var oldEntity = _RepositoryUnit.TblPaymentRequestDtlRepository.Read(TblPaymentRequestDtl.RequestDtlNo);

                if (oldEntity != null)
                {
                    entity = TblPaymentRequestDtl;
                    _RepositoryUnit.TblPaymentRequestDtlRepository.Update(entity);
                }

                //var oldEntity = _RepositoryUnit.TblPaymentRequestDtlRepository.Read(TblPaymentRequestDtl.RequestDtlNo);

                //if (oldEntity == null)
                //{
                //    //var _FindSameAccountNo = _RepositoryUnit.TblVendorBankAccountRepository.FindSameAccountNo(item);
                //}
                //else
                //{
                //}
            }
        }

        public bool CanUpdateChargeInGrid(qryChargeInfo qryChargeInfo, decimal SelectedChargeAmount)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();

            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();

            _PaymentRequestParams.qryChargeInfo = qryChargeInfo;

            _PaymentRequestParams.SelectedChargeAmount = SelectedChargeAmount;

            return _PaymentRequestRules.CanUpdateChargeInGrid(_PaymentRequestParams);
        }

        public void DeletePaymentRequest(IList<TblPaymentRequestHdr> TblPaymentRequestHdrList, IList<TblPaymentRequestDtl> TblPaymentRequestDtlList, string EmpCode)
        {
            foreach (TblPaymentRequestHdr item in TblPaymentRequestHdrList)
            {
                _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateToDeleteByReqNo(item.RequestNo,EmpCode,_RepositoryUnit.RefServerDateRepository.GetServerDate_Today());
                _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(item.RequestNo, "PR", "DELETED", item.AuditUser);
                break;
            }

            //foreach (TblPaymentRequestDtl item in TblPaymentRequestDtlList)
            //{
            //    _RepositoryUnit.TblPaymentRequestDtlRepository.Delete(item.RequestDtlNo);
            //} 
        }

        public bool CanUploadCharge(qryRequestUpload entity)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();

            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();

            _PaymentRequestParams.qryRequestUpload = entity;

            string DivDesc = entity.DivTer.Substring(0, entity.DivTer.IndexOf("-"));
            string TerDesc = entity.DivTer.Substring(entity.DivTer.IndexOf("-") + 1);

            _PaymentRequestParams.CheckDeptDivTer = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckAccountDeptCode(entity.DepartmentCode);

            return _PaymentRequestRules.CanUploadRequest(_PaymentRequestParams);
        }

        public IList<qryPaymentRequestList> readRequest(string EmpCode)
        {
            string _UserPosCode = string.Empty;
            _UserPosCode = _RepositoryUnit.TblEmployeeRepository.GetUserPOSCode(EmpCode);
            string _DeptCode = string.Empty;
            _DeptCode = _RepositoryUnit.TblEmployeeRepository.read_deptCode(EmpCode);
            return _RepositoryUnit.TblPaymentRequestHdrRepository.readEncodedPaymentRequest(EmpCode, _UserPosCode, _DeptCode);
        }

        public void ApproveRequest(string RequestNo, string UserEmpcode)
        {
            TblAuthorizationHdr tblAuthorizationHdr = new TblAuthorizationHdr();
            tblAuthorizationHdr.RefNo = RequestNo;
            tblAuthorizationHdr.SourceDoc = "PR";
            tblAuthorizationHdr.IsAuthorized = true;
            tblAuthorizationHdr.AuthorizedDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            tblAuthorizationHdr.AuthorizedBy = UserEmpcode; 

            _RepositoryUnit.TblAuthorizationHdrRepository.Create(tblAuthorizationHdr,ref success);
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblPaymentRequestHdrRepository.UpdateApproveStatusByRequestNo(RequestNo, _CurrentDate, ref success);
           
            if (!success)
            {
                _RepositoryUnit.TblAuthorizationHdrRepository.Delete(tblAuthorizationHdr);
            }
        }

        public void DenyRequest(string RequestNo, string UserEmpcode)
        {
            TblAuthorizationHdr tblAuthorizationHdr = new TblAuthorizationHdr();
            tblAuthorizationHdr.RefNo = RequestNo;
            tblAuthorizationHdr.SourceDoc = "PR";
            tblAuthorizationHdr.IsAuthorized = false;
            tblAuthorizationHdr.AuthorizedDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            tblAuthorizationHdr.AuthorizedBy = UserEmpcode; 

            _RepositoryUnit.TblAuthorizationHdrRepository.Create(tblAuthorizationHdr, ref success);
            DateTime _CurrentDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblPaymentRequestHdrRepository.DenyStatusByRequestNo(RequestNo, _CurrentDate, ref success);

            if (!success)
            {
                _RepositoryUnit.TblAuthorizationHdrRepository.Delete(tblAuthorizationHdr);
            }
        }

        public IList<TblPaymentRequestHdr> ReadPaymentRequestHdrByReqNo(string RequestNo)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.ReadListPaymentByReqNo(RequestNo);
        }


        public IList<TblPaymentRequestDtl> ReadPaymentRequestDtlByReqNo(string RequestNo)
        {
            IList<TblPaymentRequestDtl> LookUpPaymentRequestDtl = _RepositoryUnit.TblPaymentRequestDtlRepository.LookUpPaymentRequestDtl(RequestNo);
            return LookUpPaymentRequestDtl;
        }

        public string GetDeptCodeByEmpCode(string EmpCode)
        {
            return _RepositoryUnit.TblEmployeeRepository.read_deptCode(EmpCode);
        }

        public string GetInvoiceNo(string RequestNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceNo(RequestNo);
        }

        public string GetPaymentNo(string RequestNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentNo(RequestNo);
        }

        public bool New_CheckPRReference(string Reference, string VendorID)
        {
            string CheckRef = _RepositoryUnit.TblPaymentRequestHdrRepository.New_CheckPRReference(Reference, VendorID);

            if (string.IsNullOrEmpty(CheckRef) && string.IsNullOrWhiteSpace(CheckRef))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(Reference)))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }
        }

        public bool Update_CheckPRReference(string Reference, string VendorID, string RequestNo)
        {
            string CheckRef = _RepositoryUnit.TblPaymentRequestHdrRepository.Update_CheckPRReference(Reference, VendorID, RequestNo);

            if (string.IsNullOrEmpty(CheckRef) && string.IsNullOrWhiteSpace(CheckRef))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(Reference)))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }
        }

        public IList<qryEncodedRequestList> ReadPRListEncodedByUser(string EmpCode, qryRequestListCriteria _qryRequestListCriteria)
        {
            string _UserDept = string.Empty;
            _UserDept = _RepositoryUnit.TblEmployeeRepository.GetUserPOSCode(EmpCode);
            string _DeptCode = string.Empty;
            _DeptCode = _RepositoryUnit.TblEmployeeRepository.read_deptCode(EmpCode);

            return _RepositoryUnit.TblPaymentRequestHdrRepository.ReadPRListEncodedByUser(EmpCode, _qryRequestListCriteria, _UserDept, _DeptCode);
        }

        public bool CanUpdate(qryChargeInfo qryChargeInfo, qryRequestForm qryRequestForm, IList<TblPaymentRequestDtl> TblPaymentRequestDtl_List,
                              DateTime DueDate, bool IsDuplicateRef, int FileSize)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();

            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();

            string _ChargeDtlDeptCode = string.Empty;
            foreach (TblPaymentRequestDtl item in TblPaymentRequestDtl_List)
            {
                _ChargeDtlDeptCode = item.DeptCode;
                break;
            }

            _PaymentRequestParams.CheckDepartment = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckAccountDeptCode(_ChargeDtlDeptCode);
            _PaymentRequestParams.qryChargeInfo = qryChargeInfo;
            _PaymentRequestParams.qryRequestForm = qryRequestForm;
            _PaymentRequestParams.TblPaymentRequestDtl = TblPaymentRequestDtl_List;
            _PaymentRequestParams.DueDate = DueDate;
            _PaymentRequestParams.IsDuplicateRef = IsDuplicateRef;
            _PaymentRequestParams.CheckVendorID = _RepositoryUnit.TblVendorRepository.CheckVendorID(qryRequestForm.VendorID);
            _PaymentRequestParams.PRStatus = qryRequestForm.RequestStatus;

            _PaymentRequestParams.IsPurposeEmpty = false;
            if (string.IsNullOrEmpty(qryRequestForm.Purpose) || (string.IsNullOrWhiteSpace(qryRequestForm.Purpose)))
            {
                _PaymentRequestParams.IsPurposeEmpty = true;
            }
            _PaymentRequestParams.FileSize = FileSize;
            return _PaymentRequestRules.CanUpdate(_PaymentRequestParams);
        }

        public IList<RefPaymentRequestPurpose> readRefPurpose()
        {
            // FINISH THIS REF PURPOSE NG PAYMENT REQUEST
            return _RepositoryUnit.RefPaymentRequestPurposeRepository.readRefPurpose();
        }

        public IList<qryVendorTaxList> GetVendorTaxList(string VendorID)
        {
            return _RepositoryUnit.TblVendorATCRepository.GetVendorTaxList(VendorID);
        }

        public DataTable readExcelFileContents(string SourceFile)
        {
            return _RepositoryUnit.FileUploadRepository.readExcelFilePRDetails(SourceFile);
        }


        public bool CanDeleteRequest(string PRStat)
        {

            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();

            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();

            _PaymentRequestParams.PRStatus = PRStat;

            return _PaymentRequestRules.CanDelete(_PaymentRequestParams);
        }

        public DataTable readBatchUploadExcel(string SourceFile)
        {
            return _RepositoryUnit.FileUploadRepository.readPaymentRequestBatchUploadExcel(SourceFile);
        }

        public bool CheckBatchUpload(qryPRBatchUpload qryPRBatchUpload, int Row, bool IsRefNoRepeated, string CurrentClassID,
            string PR_ScannedDocsPath, List<char> CharList)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();

            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();
            bool _CheckEror = false;



            _PaymentRequestParams.IsRefNoRepeated = false;
            if (IsRefNoRepeated)
            {
                _PaymentRequestParams.IsRefNoRepeated = true;
            }

            _PaymentRequestParams.Current_Row = Row + 2;
             
            _PaymentRequestParams.CheckVendorID = _RepositoryUnit.TblVendorRepository.CheckVendorID(qryPRBatchUpload.VendorID);   
            _PaymentRequestParams.CheckClassID = _RepositoryUnit.RefPaymentRequestTypeRepository.CheckClassIDByClassIDDesc(qryPRBatchUpload.ClassID);
            _PaymentRequestParams.CheckPRBatchUpload_AmountDue = qryPRBatchUpload.AmountDue;
            _PaymentRequestParams.DueDate = qryPRBatchUpload.DueDate;
            _PaymentRequestParams.CheckDtlDeptCode = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckAccountDeptCode(qryPRBatchUpload.DtlDeptCode);

            if (string.IsNullOrEmpty(_PaymentRequestParams.CheckVendorID))
            {
                if (string.IsNullOrEmpty(qryPRBatchUpload.CompanyName))
                {
                    _PaymentRequestParams.IsDisplayNameNull = true; ;
                }
                else
                {
                    _PaymentRequestParams.IsDisplayNameNull = false;
                }
            }

            _PaymentRequestParams.IsDuplicateRef = true;
            if (string.IsNullOrEmpty(_RepositoryUnit.TblPaymentRequestHdrRepository.New_CheckPRReference(qryPRBatchUpload.ReferenceNo.TrimStart().TrimEnd(),qryPRBatchUpload.VendorID)))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblInvoiceHdrRepository.CheckRefNo(qryPRBatchUpload.ReferenceNo.TrimStart().TrimEnd())))
                {
                    _PaymentRequestParams.IsDuplicateRef = false;
                }
            }

            _PaymentRequestParams.PRBatchUpload_Reason = qryPRBatchUpload.Reason;

            _PaymentRequestParams.qryPRBatchUpload = qryPRBatchUpload;

            if (qryPRBatchUpload.ClassID.ToUpper() != CurrentClassID.ToUpper())
            {
                _PaymentRequestParams.IsClassIDChanged = true;
            }
            else
            {
                _PaymentRequestParams.IsClassIDChanged = false;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblPaymentRequestHdrRepository.CheckReference(qryPRBatchUpload.ReferenceNo)))
            {
                _PaymentRequestParams.IsRefNoUsed = false;
            }
            else
            {
                _PaymentRequestParams.IsRefNoUsed = true; 
            }
              
            _PaymentRequestParams.IsATCNotFound = false;
            if (!string.IsNullOrEmpty(qryPRBatchUpload.VendorATC))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorATCRepository.CheckVendorATC(qryPRBatchUpload.VendorID, qryPRBatchUpload.VendorATC)))
                {
                    _PaymentRequestParams.IsATCNotFound = true;
                }
            }

            _PaymentRequestParams.HasSpecialChar = false;

            if (CheckSpecialChar(qryPRBatchUpload.CheckName.TrimStart().TrimEnd()))
            {
                _PaymentRequestParams.HasSpecialChar = true;
            }

            if (CheckSpecialChar(qryPRBatchUpload.Purpose.TrimStart().TrimEnd()))
            {
                _PaymentRequestParams.HasSpecialChar = true;
            }

            _PaymentRequestParams.HasNoATCSelected = false;
            _PaymentRequestParams.WrongATCSelected = false;

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblVendorATCRepository.Get_DefaultVendorATCByVendorID(qryPRBatchUpload.VendorID)))
            {
                if (string.IsNullOrEmpty(qryPRBatchUpload.VendorATC))
                {
                    _PaymentRequestParams.HasNoATCSelected = true;
                }
                else
                {
                    if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorATCRepository.GetATCByIDandATC(qryPRBatchUpload.VendorID, qryPRBatchUpload.VendorATC)))
                    {
                        _PaymentRequestParams.WrongATCSelected = true;
                    }
                }
            }

            _PaymentRequestParams.IsPurposeEmpty = false;
            if (string.IsNullOrEmpty(qryPRBatchUpload.Purpose) || (string.IsNullOrWhiteSpace(qryPRBatchUpload.Purpose)))
            {
                _PaymentRequestParams.IsPurposeEmpty = true;
            }

            
            _PaymentRequestParams.IsFileNotFound = false;
            if (!string.IsNullOrEmpty(qryPRBatchUpload.ReferenceNo) && !CharList.Any(qryPRBatchUpload.ReferenceNo.Contains))
            {
                //List<string> _FileList = qryPRBatchUpload.ReferenceNo.Split(',').ToList();
                //foreach (string item in _FileList)
                //{
                    DirectoryInfo _PRBatchScannedDocs_Directory = new DirectoryInfo(PR_ScannedDocsPath);

                    //var exts = new string[] { "*" + item + "*.*" };
                    List<FileInfo> FileList = new List<FileInfo>();

                    FileList = _PRBatchScannedDocs_Directory.GetFiles("*" + qryPRBatchUpload.ReferenceNo.TrimStart().TrimEnd().ToUpper() + "*.*", SearchOption.AllDirectories).ToList();
                    //FileList = exts.SelectMany(ext => _PRBatchScannedDocs_Directory.GetFiles
                    //    (ext.ToUpper(), SearchOption.AllDirectories)).OrderBy(a => a.LastWriteTime).ToList();

                    //foreach (FileInfo file in FileList)
                    //{

                    //}
                    if (FileList.Count <= 0)
                    {
                        if (qryPRBatchUpload.ClassID.ToUpper() == "PAYMENT TO SUPPLIERS")
                        {
                            _PaymentRequestParams.IsFileNotFound = true;
                            _PaymentRequestParams.FileName_NotFound = qryPRBatchUpload.ReferenceNo.TrimStart().TrimEnd();
                        }
                        //break;
                    }

                    //if (_PaymentRequestParams.IsFileNotFound)
                    //{
                    //    break;
                    //}
                //}
            }

            _PaymentRequestParams.HasNoAddress = false;
            if (!string.IsNullOrEmpty(qryPRBatchUpload.VendorATC))
            {
                if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorAddressRepository.GetDefaultAddressIDByVendorID(qryPRBatchUpload.VendorID)))
                {
                    _PaymentRequestParams.HasNoAddress = true;
                }
            }

            return _PaymentRequestRules.Check_Upload_PR_BatchUpload(_PaymentRequestParams);
        }

        public static bool CheckSpecialChar(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }
            string specialChar = @"|!#$%=?»«@£§€{};~'<>Ü`";
            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }

        public bool CanBatchUpload(qryPRBatchUpload qryPRBatchUpload, int Row, int FileSize)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();
            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();

            _PaymentRequestParams.Current_Row = Row + 1;
            _PaymentRequestParams.IsBatchHasError = false;
            _PaymentRequestParams.FileSize = FileSize;

            if (!string.IsNullOrEmpty(qryPRBatchUpload.Error))
            {
                _PaymentRequestParams.IsBatchHasError = true;     
            } 
          
            return _PaymentRequestRules.Can_BatchUpload(_PaymentRequestParams);
        }

        public void CreatePR(qryPRBatchUpload qryPRBatchUpload, string EmpCode, string SourceFile, string ScannedDocs_LocalPath, string ScannedDocs_ServerPath)
        {
            TblVendor _TblVendor = new TblVendor();
            _TblVendor = _RepositoryUnit.TblVendorRepository.Read(qryPRBatchUpload.VendorID);
            if (string.IsNullOrEmpty(qryPRBatchUpload.CheckName))
            //if (string.IsNullOrEmpty(qryPRBatchUpload.CompanyName) && string.IsNullOrEmpty(qryPRBatchUpload.CheckName))
            {
                if (!string.IsNullOrEmpty(_TblVendor.FirstName))
                {
                    qryPRBatchUpload.CheckName = _TblVendor.FirstName + " " + _TblVendor.MiddleName + " " + _TblVendor.LastName;
                }
                else
                {
                    qryPRBatchUpload.CheckName = _TblVendor.CompanyName;
                }
            }
           

            TblPaymentRequestHdr _TblPaymentRequestHdr = new TblPaymentRequestHdr();
            TblPaymentRequestDtl _TblPaymentRequestDtl = new TblPaymentRequestDtl();

            _TblPaymentRequestHdr.RequestDate = DateTime.Now;
            _TblPaymentRequestHdr.RequesterName = qryPRBatchUpload.RequesterName;
            _TblPaymentRequestHdr.DeptCode = qryPRBatchUpload.DeptCode;
            _TblPaymentRequestHdr.RequestStatus = "FA";
            _TblPaymentRequestHdr.CheckName = Utilities.Utility.Replace_SpecialChar(qryPRBatchUpload.CheckName);
            _TblPaymentRequestHdr.VendorID = qryPRBatchUpload.VendorID;
            _TblPaymentRequestHdr.RequestType = _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestTypeByReqDesc(qryPRBatchUpload.ClassID);
            _TblPaymentRequestHdr.AmountDue = qryPRBatchUpload.AmountDue;
            _TblPaymentRequestHdr.DueDate = qryPRBatchUpload.DueDate;
            _TblPaymentRequestHdr.Reference = qryPRBatchUpload.ReferenceNo;
            _TblPaymentRequestHdr.Purpose = qryPRBatchUpload.Purpose;
            _TblPaymentRequestHdr.VendorATC = qryPRBatchUpload.VendorATC;
            _TblPaymentRequestHdr.AuditUser = EmpCode;
            _TblPaymentRequestHdr.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblPaymentRequestHdr.EditUser = EmpCode;
            _TblPaymentRequestHdr.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            _TblPaymentRequestDtl.DeptCode = qryPRBatchUpload.DtlDeptCode;
            _TblPaymentRequestDtl.PercentCharge = 100;
            _TblPaymentRequestDtl.ChargeAmount = qryPRBatchUpload.AmountDue;
            _TblPaymentRequestDtl.Reason = Utilities.Utility.Replace_SpecialChar(qryPRBatchUpload.Reason);
            _TblPaymentRequestDtl.AuditUser = EmpCode;
            _TblPaymentRequestDtl.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _TblPaymentRequestDtl.EditUser = EmpCode;
            _TblPaymentRequestDtl.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            _TblPaymentRequestHdr.RequestNo = _RepositoryUnit.TblPaymentRequestHdrRepository.GetLatestRequestNo();
            _TblPaymentRequestDtl.RequestNo = _TblPaymentRequestHdr.RequestNo;
            _TblPaymentRequestDtl.RequestDtlNo = _RepositoryUnit.TblPaymentRequestDtlRepository.GetLatestDtlNo();

            _RepositoryUnit.TblPaymentRequestHdrRepository.Create(_TblPaymentRequestHdr);
            _RepositoryUnit.TblPaymentRequestDtlRepository.Create(_TblPaymentRequestDtl);
            _RepositoryUnit.TblHistoryRepository.CreateHistoryUsingSP(_TblPaymentRequestHdr.RequestNo, "PR", "CREATED", EmpCode);

            TblUploadedPRBatch _TblUploadedPRBatch = new TblUploadedPRBatch();
            _TblUploadedPRBatch.PR_Batch_FileName = Path.GetFileNameWithoutExtension(SourceFile);
            _TblUploadedPRBatch.PR_Batch_RequestNo = _TblPaymentRequestHdr.RequestNo;
            _TblUploadedPRBatch.UploadStat = false;
            _TblUploadedPRBatch.PR_TotalAmount = _TblPaymentRequestHdr.AmountDue;
            _TblUploadedPRBatch.AuditUser = EmpCode;
            _TblUploadedPRBatch.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            _RepositoryUnit.TblUploadedPRBatchRepository.CreatePRBatch(_TblUploadedPRBatch);

            //Lock vendor
            _RepositoryUnit.TblVendorRepository.LockVendorByVendorID(qryPRBatchUpload.VendorID);
            InsertFileToServer(ScannedDocs_LocalPath, _TblPaymentRequestHdr.RequestNo, ScannedDocs_ServerPath, qryPRBatchUpload.ReferenceNo);
        }

        public void InsertFileToServer(string _LocalPath, string ReferenceNo,string ServerPath, string file)
        {
            //List<string> _FileList = ConcattedFiles.Split(',').ToList();

            //foreach (string file in _FileList)
            //{
                DirectoryInfo _PRBatchScannedDocs_Directory = new DirectoryInfo(_LocalPath);

                //var exts = new string[] { "*" + item + "*.*" };

                List<FileInfo> FileList = new List<FileInfo>();
                FileList = _PRBatchScannedDocs_Directory.GetFiles("*" + file.TrimStart().TrimEnd().ToUpper() + "*.*", SearchOption.AllDirectories).ToList();

                foreach (FileInfo FileInfo in FileList)
                {
                    if (Path.GetFileNameWithoutExtension(FileInfo.FullName.ToUpper()) != file.ToUpper())
                    {
                        continue;
                    }
                    string CopyToServerFN = Path.GetFileNameWithoutExtension(ReferenceNo.Replace(@"-", string.Empty)) + "_" + Path.GetFileName(FileInfo.FullName);
                    CopyToServerFN = Path.Combine(ServerPath, CopyToServerFN);

                    int FileNameIndex = 0;
                    string _FullPath = string.Empty;
                    _FullPath = CopyToServerFN;

                    while (File.Exists(_FullPath))
                    {
                        _FullPath = CopyToServerFN;
                        FileNameIndex += 1;
                        //CopyToServerFN = CopyToServerFN.Insert(CopyToServerFN.LastIndexOf('.'), "(" + FileNameIndex + ")");
                        string index = "(" + FileNameIndex + ")";
                        _FullPath = CopyToServerFN.Insert(CopyToServerFN.LastIndexOf('.'), index);
                    }

                    CopyToServerFN = _FullPath;
                    File.Copy(FileInfo.FullName, CopyToServerFN);
                }
            //}
        }

        public bool Check_UniqueFileName(string SourceFile)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();
            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();
            _PaymentRequestParams.IsFileNameDuplicated = false;
            string _FileName = Path.GetFileNameWithoutExtension(SourceFile);
            string _HasDuplicate = string.Empty;
            _HasDuplicate = _RepositoryUnit.TblUploadedPRBatchRepository.Check_UniqueFileName(_FileName.ToUpper());

            if (!string.IsNullOrEmpty(_HasDuplicate) || !string.IsNullOrWhiteSpace(_HasDuplicate))
            {
                _PaymentRequestParams.IsFileNameDuplicated = true;
            }

            return _PaymentRequestRules.CanUploadFile(_PaymentRequestParams);
        }

        public IList<qryUploadedRequestList> GetUploadedRequestList(string EmpCode)
        {
            string _UserPosCode = string.Empty;
            _UserPosCode = _RepositoryUnit.TblEmployeeRepository.GetUserPOSCode(EmpCode);
            string _DeptCode = string.Empty;
            _DeptCode = _RepositoryUnit.TblEmployeeRepository.read_deptCode(EmpCode);
            return _RepositoryUnit.TblPaymentRequestHdrRepository.readUploadedBatchRequest(EmpCode, _UserPosCode, _DeptCode);
        }

        public List<string> GetRequestListByUploadedBatchFileName(string PRBatchFileName)
        {
            return _RepositoryUnit.TblUploadedPRBatchRepository.GetAllRequestNoByPRBatchFileName(PRBatchFileName);
        }

        public string GenerateVendorID()
        {
            return _RepositoryUnit.TblVendorRepository.GenerateTempVendorID();
        }

        public void CheckVendor_BatchUpload(string VendorID, string Vendor_CompanyName, string EmpCode)
        {
            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(VendorID)))
            {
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
                _TblVendor.CompanyName = Vendor_CompanyName;
                _TblVendor.LastName = "";
                _TblVendor.FirstName = "";
                _TblVendor.MiddleName = "";
                _TblVendor.DisplayName = Vendor_CompanyName;
                _TblVendor.RefNo = "";
                _TblVendor.TIN = "";
                _TblVendor.Active = true;
                _TblVendor.AuditUser = EmpCode;
                _TblVendor.AuditDate = DateTime.Now;
                _TblVendor.UploadStat = true; //Auto LOCK VENDOR 
                _TblVendor.EditUser = EmpCode;
                _TblVendor.EditDate = DateTime.Now;

                _RepositoryUnit.TblVendorRepository.Create(_TblVendor);
            }
            //Lock Vendor
            _RepositoryUnit.TblVendorRepository.LockVendorByVendorID(VendorID);
        }

        public IList<qryBatchPaymentRequestList> readPRListUploadedByUser(string EmpCode)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.readPRListUploadedByUser(EmpCode);
        }

        public IList<qryPopupRequestList> GetListRequestByBatchName(string SelectedBatchFilename)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetListRequestByBatchName(SelectedBatchFilename);
        }


        public Report PrintAuthorizedPaymentRequests(string RequestNo_List, string Empcode, string _CompanyName)
        {
            string _AuthorizedUserName = _RepositoryUnit.TblEmployeeRepository.GetNameByEmpCode(Empcode).ToUpper();
            //string Selected_RequestNo_List = string.Join(",", _RepositoryUnit.TblUploadedPRBatchRepository.GetAllRequestNoByPRBatchFileName(SelectedPRBatchFileName));
            string _AuthorizedDate = string.Empty;
            string _RequestNo = string.Empty;
            if (RequestNo_List.Contains(","))
            {
                _RequestNo = RequestNo_List.Substring(0, RequestNo_List.IndexOf(","));
            }
            else
            {
	         _RequestNo = RequestNo_List;
            }
            _AuthorizedDate = _RepositoryUnit.TblAuthorizationHdrRepository.GetAuthorizeDate(_RequestNo).ToString("MM/dd/yyyy");

            Report _Report = new Report();
            _Report.WindowName = "Authorized Requests";
            _Report.ReportName = "rptAuthorizedRequests.rpt";
            _Report.SelectionFormula = "{sp_RptAuthorizedRequests;1.RequestNo} IN '" + RequestNo_List + "'";
            DataTable formulaFields = new DataTable();
            DataTable ParameterFields = new DataTable();

            ParameterFields.Columns.Add("ParameterName", typeof(string));
            ParameterFields.Columns.Add("ParameterDetails", typeof(string));
            ParameterFields.Columns.Add("ParameterDataType", typeof(string));

            ParameterFields.Rows.Add("CompanyName", _CompanyName, "string");
            ParameterFields.Rows.Add("UserAuthorize", _AuthorizedUserName, "string");
            ParameterFields.Rows.Add("AuthorizeDate", _AuthorizedDate, "string");
             
            _Report.FormulaFields = null;
            _Report.ParameterFields = ParameterFields;
             
            return _Report;
        }

        public string GetRequestNoListByBatchName(string PRBatchFileName)
        {
            string Selected_RequestNo_List = string.Empty;

            Selected_RequestNo_List = string.Join(",", _RepositoryUnit.TblUploadedPRBatchRepository.GetAllRequestNoByPRBatchFileName(PRBatchFileName));

            return Selected_RequestNo_List;
        }


        public IList<qryUploadedRequestList> GetReprintPaymentRequestList_Uploaded(qryReprintCriteria qryReprintCriteria, string EmpCode)
        {
            string _DeptCode = _RepositoryUnit.TblEmployeeRepository.read_deptCode(EmpCode);
            string _POSCode = _RepositoryUnit.TblEmployeeRepository.GetUserPOSCode(EmpCode);
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetReprintPaymentRequestList_Uploaded(qryReprintCriteria,EmpCode,_DeptCode,_POSCode);
        }

        public IList<qryEncodedRequestList> GetReprintPaymentRequestList_Encoded(qryReprintCriteria qryReprintCriteria, string EmpCode)
        {
            string _DeptCode = _RepositoryUnit.TblEmployeeRepository.read_deptCode(EmpCode);
            string _POSCode = _RepositoryUnit.TblEmployeeRepository.GetUserPOSCode(EmpCode);
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetReprintPaymentRequestList_Encoded(qryReprintCriteria, EmpCode, _DeptCode, _POSCode);
        }

        public qryPopPRAuthInfo GetPopPRAuthInfoByRefandVendorID(string RequestNo)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetPopPRAuthInfo(RequestNo);
        }

        public string GetInvoiceNoByRequestNo(string RequestNo)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceNoByRequestNo(RequestNo);
        }

        public IList<qryPopPRAPVInfo> GetPopPRAPVInfoByInvoiceNo(string InvoiceNo)
        {


            return _RepositoryUnit.TblInvoiceHdrRepository.GetPopPRAPVInfoByInvoiceNo(InvoiceNo);
        }

        public string GetPaymentNoByInvoiceNo(string _InvoiceNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetPaymentNoByInvoiceNo(_InvoiceNo);
        }

        public IList<qryPopPRPaymentInfo> GetPopPRPaymentInfoByInvoiceNo(string _InvoiceNo)
        {
            return _RepositoryUnit.TblPaymentHdrRepository.GetPopPRPaymentInfoByInvoiceNo(_InvoiceNo);
        } 

        public void SendEmailNew(List<string> To, string Subject, string Body, List<string> AttachmentPath,
                                List<string> EmailCC) //, string Email_User, string Email_Pw)
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate(object s, X509Certificate certificate, 
                X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
            SmtpClient mailClient = new SmtpClient();
            mailClient.Host = "smtp-relay.gmail.com";//124.106.103.116
            mailClient.Port = 587;
            mailClient.EnableSsl = true;
            mailClient.UseDefaultCredentials = false;
            //mailClient.Credentials = new NetworkCredential("accounting-notification@stpeter.com.ph", "");

            //MailMessage email = new MailMessage();
            MailMessage email = new MailMessage();
            email.From = new MailAddress("accounting-notification@stpeter.com.ph");
            email.Subject = Subject;
            email.Body = Body; 

            foreach (string EmailAdd in To)
            {
                email.To.Add(EmailAdd);
            }

            foreach (string CC_mail in EmailCC)
            {
                email.CC.Add(CC_mail);
            }

            foreach (string item in AttachmentPath)
            {
                email.Attachments.Add(new System.Net.Mail.Attachment(item));
            }

            email.IsBodyHtml = true; 

            mailClient.Send(email); 

            mailClient.Dispose();
            mailClient = null;
            email.Dispose();
        }


        public bool CanAuthorize(string EmpCode, string UserDeptCode)
        {
            PaymentRequestRules _PaymentRequestRules = new PaymentRequestRules();
            PaymentRequestParams _PaymentRequestParams = new PaymentRequestParams();

            string _AuthorizationEmpID= string.Empty;

            _AuthorizationEmpID = _RepositoryUnit.TblAsignatoryRepository.CheckAuthorization(EmpCode);
            _PaymentRequestParams.CanAuthorize = true;

            if (string.IsNullOrEmpty(_AuthorizationEmpID))
            {
                _PaymentRequestParams.CanAuthorize = false;
            }
            _PaymentRequestParams.UserDeptCode = UserDeptCode;

            return _PaymentRequestRules.CanAuthorize(_PaymentRequestParams);
        }

        public string CheckPREmailNotifByEmpCode(string EmpCode)
        {
            return _RepositoryUnit.RefPREmailNotifyRepository.CheckPREmailNotif(EmpCode);
        }

        public StringBuilder CreateEmailTableBody(string _requestNo)
        {
            StringBuilder _Sb = new StringBuilder(); //
            string _TdStyle = "style=" + (char)34 + "color:black;" + (char)34;
            string _TdStyleNumeric = "style=" + (char)34 + "color:black;text-align:right;" + (char)34;

            TblPaymentRequestHdr _TblPaymentRequestHdr = new TblPaymentRequestHdr();
            _TblPaymentRequestHdr = _RepositoryUnit.TblPaymentRequestHdrRepository.Read(_requestNo);

            _Sb.Append("<tr> ");
            _Sb.Append("<td " + _TdStyle + "> " + _TblPaymentRequestHdr.RequestDate.ToString("MM/dd/yyyy") + "  </td>");
            _Sb.Append("<td " + _TdStyle + "> " + _TblPaymentRequestHdr.RequestNo + "  </td>");
            _Sb.Append("<td " + _TdStyle + "> " + _RepositoryUnit.TblVendorRepository.GetDisplayName_ByVendorID(_TblPaymentRequestHdr.VendorID) + "  </td>");
            _Sb.Append("<td " + _TdStyle + "> " + _TblPaymentRequestHdr.CheckName + "  </td>");
            _Sb.Append("<td " + _TdStyle + "> " + _TblPaymentRequestHdr.Purpose + "  </td>");
            _Sb.Append("<td " + _TdStyle + "> " + _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetDescByDeptCode(_TblPaymentRequestHdr.DeptCode) + "  </td>");
            _Sb.Append("<td " + _TdStyleNumeric + "> " + _TblPaymentRequestHdr.AmountDue.ToString("N2") + "  </td>");
            _Sb.Append("</tr> ");

            return _Sb;
        }

        public void SendEmailPRNotif(string UserDeptCode, string EmpCode, StringBuilder EmailBodyContent, List<string> _AttachmentsList,
                                     string _PRAuditUser, string CompanyCode, ref bool IsEmailSent, List<string> RequestNoList)
        {
            //if (CompanyCode.ToUpper() == "TSPLP")
            //{
            //    return;
            //}

            string _RequestedBy_Name = string.Empty;
            string _AuthorizedBy_Name = string.Empty;
            List<string> _To = new List<string>();
            List<string> _CC = new List<string>();
            TblPaymentRequestHdr _TblPaymentRequestHdr = new TblPaymentRequestHdr();
            List<RefPREmailList> _RefPREmailList = new List<RefPREmailList>();

            _RefPREmailList = _RepositoryUnit.RefPREmailListRepository.GetEmailList();

            string _TbStyle = "style=" + (char)34 + "" + (char)34;
            string _ThStyle = "style=" + (char)34 + "background-color:black;color:white;" + (char)34;
            string _TdStyle = "style=" + (char)34 + "" + (char)34;
            string _Pstyle = "style=" + (char)34 + "color:black;" + (char)34;
            string _FRed = "<font " + (char)34 + "color=red" + (char)34;

            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE>");
            sb.Append("<html> ");
            sb.Append("<body> ");

            //sb.Append(" <style> ");
            //sb.Append("table, th, td  {  ");
            //sb.Append("border: 1px solid black;   ");
            //sb.Append("border-collapse: collapse; } ");
            //sb.Append("</style>");
            sb.Append("<p " + _Pstyle + " > Company Code: " + CompanyCode.ToUpper() + " <br> <br> ");
            sb.Append("Department: " + _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(UserDeptCode) + " <br> ");
            sb.Append("Requested by: " + _FRed + ">" + _RepositoryUnit.TblEmployeeRepository.GetFullNameByEmpCode(_PRAuditUser) + "</font> <br> ");
            sb.Append("Authorized by: " + _FRed + ">" + _RepositoryUnit.TblEmployeeRepository.GetFullNameByEmpCode(EmpCode) + "</font>  </p> ");

            sb.Append("<br>");

            sb.Append("<table cellpadding =" + (char)34 + "8" + (char)34 + ">"); //+_TbStyle + ">");
            sb.Append("<tr> ");
            sb.Append("<th " + _ThStyle + ">Date: " + "</td>");
            sb.Append("<th " + _ThStyle + ">RFP #: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Payee: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Check Name: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Purpose: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Branch/Department: " + "</td>");
            sb.Append("<th " + _ThStyle + ">Amount: " + "</td>");
            sb.Append("</tr> ");

            sb.Append(EmailBodyContent);

            sb.Append("</table>"); 
            sb.Append("</body> ");
            sb.Append("</html> ");

            _To.AddRange(_RefPREmailList.Where(a => a.Type == "TO").Select(a => a.Email).ToList());
            _CC.AddRange(_RefPREmailList.Where(a => a.Type == "CC").Select(a => a.Email).ToList());
            //_To.Add("rudyab@stpeter.com.ph");
            //_To.Add("davidga@stpeter.com.ph");
            //_To.Add("mcls@stpeter.com.ph");
            //_CC.Add("cathyscf@stpeter.com.ph");
            //_CC.Add("joeymt@stpeter.com.ph");

            TblPREmailHistory _TblPREmailHistory = new TblPREmailHistory();
            _TblPREmailHistory.Subject = "Request For Payment - " + _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(UserDeptCode).ToUpper();
            _TblPREmailHistory.ErrorMsg = "";
            _TblPREmailHistory.AuthorizedBy = _RepositoryUnit.TblEmployeeRepository.GetFullNameByEmpCode(EmpCode);
            _TblPREmailHistory.AuditUser = EmpCode;
            _TblPREmailHistory.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

            try
            {
                SendEmailNew(_To, "Request For Payment - " + _RepositoryUnit.TblChartOfAccountsDepartmentRepository.CheckDepartment(UserDeptCode).ToUpper(), sb.ToString(), _AttachmentsList, _CC);
                _TblPREmailHistory.Status = "SUCCESS";
                IsEmailSent = true;
            }
            catch (Exception e)
            {
                IsEmailSent = false;
                _TblPREmailHistory.Status = "FAILED";
                if (!string.IsNullOrEmpty(e.Message))
                {
                    _TblPREmailHistory.ErrorMsg = e.Message;
                }
                else
                {
                    _TblPREmailHistory.ErrorMsg = "Error message is null";
                }
                throw new Exception(e.Message);
            }

            for (int i = 0; i < RequestNoList.Count; i++)
            {
                _TblPREmailHistory.RequestNo = RequestNoList[i];
                _RepositoryUnit.TblPREmailHistoryRepository.Create(_TblPREmailHistory);
            }
        }

        public string GetAuditUserByReqNo(string _requestNo)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.GetAuditUserByReqNo(_requestNo);
        }

        public bool IsValidToSendNotif(string RequestNo)
        {
            return _RepositoryUnit.TblPaymentRequestHdrRepository.IsValidToSendNotif(RequestNo);
        }

        public List<RefATC> GetATCList()
        {
            return _RepositoryUnit.RefATCRepository.ATCList().ToList();
        }
    }
}
