using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using System.Data;
using SPASv1.Service.Utilities;

namespace SPASv1.Service.Rules
{
    public class CMDMRules : IRules<CMDMParams>
    {
        private List<String> _invalid;

        public CMDMRules()
        {
        }

        public bool CanCreate(CMDMParams entity)
        {
            if (entity.TblCMDM == null)
            {
                throw new Exception("Nothing to save.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblCMDM.CMDMType))
            {
                throw new Exception("Please select type of CMDM you're creating.");
            }
            else if (entity.TblCMDM.TransactionDate > DateTime.Now)
            {
                throw new Exception("Transaction date should not be greater than the current date.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblCMDM.Reference))
            {
                throw new Exception("Reference No. is required in creating CMDM.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblCMDM.Remarks))
            {
                throw new Exception("Please provide remarks.");
            }

            switch (entity.TblCMDM.CMDMType.ToUpper())
            {
                case "CM":
                case "DM":

                    if (String.IsNullOrWhiteSpace(entity.TblCMDM.EmpID))
                    {
                        throw new Exception("Please select an employee for the CMDM.");
                    }
                    else if (String.IsNullOrWhiteSpace(entity.TblCMDM.AdvancesType))
                    {
                        throw new Exception("Please select advances type.");
                    }
                    else if (String.IsNullOrWhiteSpace(entity.TblCMDM.Settlement))
                    {
                        throw new Exception("Please select settlement option.");
                    }
                    else if (String.IsNullOrWhiteSpace(entity.TblCMDM.TerritoryCode) || String.IsNullOrWhiteSpace(entity.TblCMDM.RegionCode) || String.IsNullOrWhiteSpace(entity.TblCMDM.BranchCode))
                    {
                        throw new Exception("Please provide Territory, Region and Branch");
                    }

                    break;

                case "BNK":

                    if (String.IsNullOrWhiteSpace(entity.TblCMDM.AccountNo))
                    {
                        throw new Exception("Please select a Bank Account.");
                    }

                    break;
            }

            if (entity.TblCMDM.Amount <= 0 || entity.TblCMDM.Amount.ToString().Equals(String.Empty))
            {
                throw new Exception("Amount should not be equal or less than 0.");
            }
            else if (entity.TblCMDM.HandlingFee > entity.TblCMDM.Amount)
            {
                throw new Exception("Amount must be greater than the handling fee.");
            }
            else if (entity.DtCMDMEntry == null || entity.DtCMDMEntry.Rows.Count == 0)
            {
                throw new Exception("Please insert entry.");
            }
            else if (entity.TblCMDM.CMDMType.ToUpper() == "DM" && entity.TblCMDM.HandlingFee > 0)
            {
                if (entity.DtCMDMEntry.Rows.Cast<DataRow>().Where(a => a["AccountCode"].ToString() == "4411101" || a["AccountDesc"].ToString() == "4411101").Count() <= 0)
                {
                    throw new Exception("No Handling Fee detected in your entries.");
                }
            }

            Utility.ConcatExceptionMessage(entity.DtCMDMEntry.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["BranchCode"].ToString()) ||
                !entity.ListBranchAcc.Any(b => a["BranchCode"].ToString() == b.DeptCode)).Select(a => (entity.DtCMDMEntry.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Branch Code on rows :");

            Utility.ConcatExceptionMessage(entity.DtCMDMEntry.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["AccountCode"].ToString()) || //String.IsNullOrWhiteSpace(a["AccountDesc"].ToString()) ||
                !entity.ListCOA.Any(b => b.AccountCode == a["AccountCode"].ToString())).Select(a => (entity.DtCMDMEntry.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid COA detected on rows :"); //|| b.AccountCode == a["AccountDesc"].ToString()

            Utility.ConcatExceptionMessage(entity.DtCMDMEntry.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["Debit"].ToString()) && String.IsNullOrWhiteSpace(a["Credit"].ToString()) ||
               Convert.ToDecimal(a["Debit"].ToString()) == 0 && Convert.ToDecimal(a["Credit"].ToString()) == 0).Select(a => (entity.DtCMDMEntry.Rows.IndexOf(a) + 1).ToString()).ToList(), "Debit and Credit equals to 0 detected on rows :");

            if (entity.DtCMDMEntry.Rows.Cast<DataRow>().Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtCMDMEntry.Rows.Cast<DataRow>().Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
            {
                throw new Exception("Debit and Credit should be equal.");
            }
            else if (entity.DtCMDMEntry.Rows.Cast<DataRow>().Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.TblCMDM.Amount || entity.DtCMDMEntry.Rows.Cast<DataRow>().Sum(a => Convert.ToDecimal(a["Credit"].ToString())) != entity.TblCMDM.Amount)
            {
                throw new Exception("Entries total debit and credit should be equal to amount");
            }

            //foreach (String _branch in entity.DtCMDMEntry.AsEnumerable().Select(a => a["BranchCode"].ToString()).Distinct())
            //{
            //    if (entity.DtCMDMEntry.AsEnumerable().Where(a => a["BranchCode"].ToString() == _branch).Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtCMDMEntry.AsEnumerable().Where(a => a["BranchCode"].ToString() == _branch).Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
            //    {
            //        _invalid.Add(entity.ListBranchAcc.Where(a => a.DeptAcc == _branch).Select(a => a.DeptCode).FirstOrDefault());
            //    }
            //}

            //this.LoopMessage(_invalid, "Following Branches don't have equal Debit and Credit :");

            return true;
        }

        public bool CanRead(CMDMParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(CMDMParams entity)
        {
            if (entity.TblCMDM == null)
            {
                throw new Exception("There's no CMDM to be updated.");
            }

            switch (entity.TblCMDM.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblCMDM.CMDMNo + " was voided.");

                case "POSTED": throw new Exception(entity.TblCMDM.CMDMNo + " was posted.");

                default: if (entity.TblCMDM.AuditUser != entity.TblUser.EmpCode && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblCMDM.AuditUser))
                         {
                            throw new Exception("Invalid action!\nAudit user can only edit " + entity.TblCMDM.CMDMNo);
                         }
                         break;
            }

            return true;
        }

        public bool CanDelete(CMDMParams entity)
        {
            if (entity.TblCMDM == null) { throw new Exception("CMDM was not found."); }

            else if (!entity.CanVoid && entity.TblCMDM.AuditUser != entity.TblUser.EmpCode) { throw new Exception("User account does not have access to void."); }

            switch (entity.TblCMDM.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblCMDM.CMDMNo + " was already voided.");

                case "POSTED": if (entity.AuditUserCanVoid && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblCMDM.AuditUser))
                               {
                                   throw new Exception("Invalid action!\nImmediate superior can only void " + entity.TblCMDM.CMDMNo);
                               }
                               break;

                default: if (entity.TblCMDM.AuditUser != entity.TblUser.EmpCode && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblCMDM.AuditUser))
                         {
                            throw new Exception("Invalid action!\nAudit user and Immediate superior can only void " + entity.TblCMDM.CMDMNo);
                         } 
                         break;
            }

            return true;
        }

        public bool CanPost(CMDMParams entity)
        {
            if (entity.TblCMDM == null) { throw new Exception("No CMDM to be posted."); }

            else if (!entity.CanPost) { throw new Exception("User account does not have access to post."); }

            switch (entity.TblCMDM.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblCMDM.CMDMNo + " was voided.");

                case "POSTED": throw new Exception(entity.TblCMDM.CMDMNo + " was already posted.");

                default: if (entity.AuditUserCanPost && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblCMDM.AuditUser))
                         {
                            throw new Exception("Invalid action!\nImmediate superior can only post " + entity.TblCMDM.CMDMNo + ".");
                         }
                         else if (entity.ListEntry.Sum(a => a.Debit) != entity.ListEntry.Sum(a => a.Credit))
                         {
                             throw new Exception(entity.TblCMDM.CMDMNo + " Debit and Credit should be equal.");
                         }
                         else if (entity.ListEntry.Any(a => a.Debit == 0 && a.Credit == 0))
                         {
                             throw new Exception(entity.TblCMDM.CMDMNo + " has an entry with both debit and credit equals to zero(0).");
                         }
                         break;
            }

            return true;
        }

        public bool CanUpload(CMDMParams entity)
        {
            if (entity.ListUploadHeader.Count <= 0)
            {
                throw new Exception("File uploaded has no header.");
            }

            if (entity.ListUploadHeader.Select(a => a.CMDMType).Distinct().ToList().Count() > 1)
            {
                throw new Exception("File should either have CM or DM.");
            }

            Utility.ConcatExceptionMessage(entity.ListUploadHeader.GroupBy(a => a.ReferenceNo).Where(a => a.Count() > 1).Select(a => a.Key).ToList(),
                "Duplicate reference detected :");

            Utility.ConcatExceptionMessage(entity.ListUploadHeader.Where(a => String.IsNullOrWhiteSpace(a.Remarks)).Select(a => (entity.ListUploadHeader.IndexOf(a) + 1).ToString()).ToList(), 
                "Empty remarks on rows :");

            Utility.ConcatExceptionMessage(entity.ListUploadHeader.Where(a => String.IsNullOrWhiteSpace(a.CustomerId) || !entity.ListCustomer.Any(b => b.CustomerID == a.CustomerId))
                .Select(a => (entity.ListUploadHeader.IndexOf(a) + 1).ToString()).ToList(), "Invalid EmpCode on rows :");

            Utility.ConcatExceptionMessage(entity.ListUploadHeader.Where(a => String.IsNullOrWhiteSpace(a.AdvancesType) || !entity.ListAdvances.Any(b => b.AdvancesType == a.AdvancesType))
                .Select(a => (entity.ListUploadHeader.IndexOf(a) + 1).ToString()).ToList(), "Invalid Advances Type on rows :");

            Utility.ConcatExceptionMessage(entity.ListUploadHeader.Where(a => String.IsNullOrWhiteSpace(a.Settlement) || !entity.ListSettlement.Any(b => b.SettlementOption == a.Settlement))
                .Select(a => (entity.ListUploadHeader.IndexOf(a) + 1).ToString()).ToList(), "Invalid Settlement Option on rows :");

            Utility.ConcatExceptionMessage(entity.ListUploadHeader.Where(a => a.Amount <= 0)
                .Select(a => (entity.ListUploadHeader.IndexOf(a) + 1).ToString()).ToList(), "Amount not indicated on rows :");

            Utility.ConcatExceptionMessage(entity.ListUploadHeader.Where(a => a.HandlingFee > a.Amount)
                .Select(a => (entity.ListUploadHeader.IndexOf(a) + 1).ToString()).ToList(), "Handling Fee should not be greater than amount on rows :");

            Utility.ConcatExceptionMessage(entity.ListUploadHeader.Where(a => a.HandlingFee < 0)
                .Select(a => (entity.ListUploadHeader.IndexOf(a) + 1).ToString()).ToList(), "Invalid Handling Fee on rows :");

            //if (entity.ListUploadEntry.Count <= 0)
            //{
            //    throw new Exception("File uploaded has no entry.");
            //}

            //this.LoopMessage(entity.ListUploadHeader.Where(a => String.IsNullOrWhiteSpace(a.ReferenceNo) || !entity.ListUploadEntry.Any(b => b.ReferenceNo == a.ReferenceNo))
            //    .Select(a => a.ReferenceNo).ToList(), "Header Reference No has no entry / Invalid :");

            //this.LoopMessage(entity.ListUploadEntry.Where(a => String.IsNullOrWhiteSpace(a.ReferenceNo) || !entity.ListUploadHeader.Any(b => b.ReferenceNo == a.ReferenceNo))
            //    .Select(a => a.ReferenceNo).ToList(), "Entry Reference No has no header / Invalid :");

            //this.LoopMessage(entity.ListUploadEntry.Where(a => a.Debit == 0 && a.Credit == 0)
            //    .Select(a => (entity.ListUploadEntry.IndexOf(a) + 1).ToString()).ToList(), "Invalid DC Marker / Debit and Credit equals to 0 on rows :");

            //this.LoopMessage(entity.ListUploadEntry.Where(a => String.IsNullOrWhiteSpace(a.AccountCode) || !entity.ListCOA.Any(b => b.AccountCode == a.AccountCode))
            //    .Select(a => (entity.ListUploadEntry.IndexOf(a) + 1).ToString()).ToList(), "Invalid Account Code on rows :");

            return true;
        }

        public bool CanSaveUpload(CMDMParams entity)
        {
            if (entity.DtUploadHeader.Rows.Count <= 0)
            {
                throw new Exception("No Headers to be save!");
            }

            if (entity.DtUploadEntry.Rows.Count <= 0)
            {
                throw new Exception("No Entries to be save!");
            }

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().GroupBy(a => a["ReferenceNo"].ToString()).Where(a => a.Count() > 1)
                .Select(a => a.Key).ToList(), "Duplicate reference detected :");

            DateTime _trxDate;

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["TransactionDate"].ToString()) || !DateTime.TryParse(a["TransactionDate"].ToString(), out _trxDate))
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Invalid Transaction Date on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Remarks"].ToString()))
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Empty remarks on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["CustomerID"].ToString()) || !entity.ListCustomer.Any(b => b.CustomerID == a["CustomerID"].ToString()))
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Invalid EmpCode on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["AdvancesType"].ToString()) || !entity.ListAdvances.Any(b => b.AdvancesType == a["AdvancesType"].ToString()))
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Invalid Advances Type on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Settlement"].ToString()) || !entity.ListSettlement.Any(b => b.SettlementOption == a["Settlement"].ToString()))
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Invalid Settlement Option on rows :");

            if (entity.DtUploadHeader.AsEnumerable().Select(a => a["CMDMType"].ToString()).Distinct().FirstOrDefault().ToUpper() == "CM")
            {
                Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Match"].ToString()))
                    .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Missing Match on rows :");
            }

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => Convert.ToDecimal(a["Amount"].ToString()) <= 0)
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Amount not indicated on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => Convert.ToDecimal(a["HandlingFee"].ToString()) > Convert.ToDecimal(a["Amount"].ToString()))
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Handling Fee should not be greater than amount on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => Convert.ToDecimal(a["HandlingFee"].ToString()) < 0)
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Invalid Handling Fee on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["ReferenceNo"].ToString()) || !entity.DtUploadEntry.AsEnumerable().Any(b => b["ReferenceNo"].ToString() == a["ReferenceNo"].ToString()))
                .Select(a => (entity.DtUploadHeader.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Header Reference No has no entry / Invalid on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadEntry.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["ReferenceNo"].ToString()) || !entity.DtUploadHeader.AsEnumerable().Any(b => b["ReferenceNo"].ToString() == a["ReferenceNo"].ToString()))
                .Select(a => (entity.DtUploadEntry.Rows.IndexOf(a) + 1).ToString() + " - " + a["ReferenceNo"].ToString()).ToList(), "Entry Reference No has no header / Invalid on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadEntry.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["AccountCode"].ToString()) || !entity.ListCOA.Any(b => b.AccountCode == a["AccountCode"].ToString()))
                .Select(a => (entity.DtUploadEntry.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Account Code on rows :");

            Utility.ConcatExceptionMessage(entity.DtUploadEntry.AsEnumerable().Where(a => Convert.ToDecimal(a["Debit"].ToString()) == 0 && Convert.ToDecimal(a["Credit"].ToString()) == 0)
                .Select(a => (entity.DtUploadEntry.Rows.IndexOf(a) + 1).ToString()).ToList(), "Debit and Credit equals to 0 on rows :");

            _invalid = new List<string>();

            foreach (String _refno in entity.DtUploadHeader.AsEnumerable().Select(a => a["ReferenceNo"].ToString()))
            {
                foreach (String _branch in entity.DtUploadEntry.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _refno).Select(a => a["BranchCode"].ToString()).Distinct())
                {
                    if (entity.DtUploadEntry.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _refno && a["BranchCode"].ToString() == _branch).Sum(a => Convert.ToDecimal(a["Debit"].ToString())) !=
                        entity.DtUploadEntry.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _refno && a["BranchCode"].ToString() == _branch).Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
                    {
                        _invalid.Add(_refno + " - " + entity.ListBranchAcc.Where(a => a.DeptAcc == _branch).Select(a => a.DeptCode).FirstOrDefault());
                    }
                }
            }

            Utility.ConcatExceptionMessage(_invalid, "Total Debit and Credit should be equal. Reference :");

            foreach (String _refno in entity.DtUploadHeader.AsEnumerable().Select(a => a["ReferenceNo"].ToString()))
            {
                if (entity.DtUploadEntry.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _refno).Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtUploadHeader.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _refno).Select(a => Convert.ToDecimal(a["Amount"].ToString())).FirstOrDefault() &&
                    entity.DtUploadEntry.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _refno).Sum(a => Convert.ToDecimal(a["Credit"].ToString())) != entity.DtUploadHeader.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _refno).Select(a => Convert.ToDecimal(a["Amount"].ToString())).FirstOrDefault())
                {
                    _invalid.Add(_refno);
                }
            }

            Utility.ConcatExceptionMessage(_invalid, "Total Debit and Credit should be equal to Amount. Reference :");

            return true;
        }
    }
}
