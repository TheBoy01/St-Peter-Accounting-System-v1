using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using System.Data;
using System.IO;

namespace SPASv1.Service.Rules
{
    public class JVRules : IRules<JVParams>
    {
        private String _exceptionMessage;
        private List<String> _invalid;

        public JVRules()
        {
        }

        public bool CanCreate(JVParams entity)
        {
            _invalid = new List<String>();

            //JV Details
            if (entity.TblJournalVoucher == null)
            {
                throw new Exception("Missing journal voucher.");
            }
            //else if (entity.TblJournalVoucher.JVDate.Date > DateTime.Now)
            //{
            //    throw new Exception("JV date should not be out of date.");
            //}
            else if (String.IsNullOrWhiteSpace(entity.TblJournalVoucher.SubClass))
            {
                throw new Exception("Please select journal voucher sub-class.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblJournalVoucher.Reference))
            {
                throw new Exception("Journal voucher should have a reference.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblJournalVoucher.Remarks))
            {
                throw new Exception("Journal voucher should have remarks.");
            }

            //Entry
            if (entity.DtTblJournalVoucherDetails == null || entity.DtTblJournalVoucherDetails.Rows.Count <= 0)
            {
                throw new Exception("There are no row(s).\nPlease add entries of the journal voucher.");
            }

            foreach (DataRow _row in entity.DtTblJournalVoucherDetails.Rows)
            {
                foreach (DataColumn _col in entity.DtTblJournalVoucherDetails.Columns)
                {
                    if (_col.ColumnName.ToUpper() != "NOTE" && String.IsNullOrWhiteSpace(_row[_col].ToString()))
                    {
                        _invalid.Add("ROW : " + (entity.DtTblJournalVoucherDetails.Rows.IndexOf(_row) + 1).ToString() + " COL : " + _col.ColumnName);
                    }
                }
            }

            this.LoopMessage(_invalid, "Row that has empty cell :");

            //this.LoopMessage(_invalid = entity.DtTblJournalVoucherDetails.Rows.Cast<DataRow>().Where(a => a.ItemArray.Any(column =>String.IsNullOrWhiteSpace(column.ToString()))).Select(a => (entity.DtTblJournalVoucherDetails.Rows.IndexOf(a) + 1).ToString()).ToList(), "Row that has empty cell :");

            this.LoopMessage(_invalid = entity.DtTblJournalVoucherDetails.Rows.Cast<DataRow>().Where(a => !entity.ListBranchAcc.Any(b => a["BranchCode"].ToString() == b.DeptCode)).Select(a => (entity.DtTblJournalVoucherDetails.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Branch Code on rows :");

            this.LoopMessage(_invalid = entity.DtTblJournalVoucherDetails.Rows.Cast<DataRow>().Where(a => !entity.ListCOA.Any(b => b.AccountCode == a["AccountCode"].ToString() || b.AccountDesc == a["AccountDesc"].ToString())).Select(a => (entity.DtTblJournalVoucherDetails.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid COA detected on rows :");

            this.LoopMessage(_invalid = entity.DtTblJournalVoucherDetails.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["Debit"].ToString()) && String.IsNullOrWhiteSpace(a["Credit"].ToString()) ||
               Convert.ToDecimal(a["Debit"].ToString()) == 0 && Convert.ToDecimal(a["Credit"].ToString()) == 0).Select(a => (entity.DtTblJournalVoucherDetails.Rows.IndexOf(a) + 1).ToString()).ToList(), "Debit and Credit equals to 0 detected on rows :");

            if (entity.DtTblJournalVoucherDetails.AsEnumerable().Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtTblJournalVoucherDetails.AsEnumerable().Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
            {
                throw new Exception("Debit and Credit should be equal.");
            }

            //foreach (String _Branch in entity.DtTblJournalVoucherDetails.Rows.Cast<DataRow>().Select(a => a["BranchCode"].ToString()).Distinct().ToList())
            //{
            //    if (entity.DtTblJournalVoucherDetails.AsEnumerable().Where(a => a["BranchCode"].ToString() == _Branch).Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtTblJournalVoucherDetails.AsEnumerable().Where(a => a["BranchCode"].ToString() == _Branch).Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
            //    {
            //        _invalid.Add(entity.ListBranchAcc.Where(a => a.DeptAcc == _Branch).Select(a => a.DeptCode).FirstOrDefault());
            //    }
            //}

            //this.LoopMessage(_invalid, "Branches in the list don't have equal debit and credit :");

            return true;
        }

        public bool CanRead(JVParams entity)
        {
            if (String.IsNullOrWhiteSpace(entity.PrimaryJVNo))
            {
                throw new Exception("Invalid or missing JV No.");
            }

            return true;
        }

        public bool CanUpdate(JVParams entity)
        {
            if (entity.TblJournalVoucher == null)
            {
                throw new Exception("Missing journal voucher.");
            }

            switch (entity.TblJournalVoucher.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblJournalVoucher.JVNo + " was voided.");

                case "POSTED": throw new Exception(entity.TblJournalVoucher.JVNo + " was posted.");

                default: if (entity.TblJournalVoucher.AuditUser != entity.TblUser.EmpCode && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblJournalVoucher.AuditUser))
                         {
                            throw new Exception("Invalid action!\nAudit user and Immediate superior can only edit " + entity.TblJournalVoucher.JVNo);
                         }
                         break;
            }

            return true;
        }

        public bool CanDelete(JVParams entity)
        {
            if (entity.TblJournalVoucher == null) { throw new Exception("Missing journal voucher."); }

            else if (!entity.CanVoid && entity.TblJournalVoucher.AuditUser != entity.TblUser.EmpCode) { throw new Exception("User account does not have access to void."); }

            switch (entity.TblJournalVoucher.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblJournalVoucher.JVNo + " was already voided.");

                case "POSTED": if (entity.AuditUserCanVoid && entity.ListAsignatory.Where(a => a.EmpCode == entity.TblJournalVoucher.AuditUser).Count() <= 0)
                               {
                                  throw new Exception("Invalid action!\nImmediate superior can only void " + entity.TblJournalVoucher.JVNo);
                               }
                               break;

                default: if (entity.TblJournalVoucher.AuditUser != entity.TblUser.EmpCode && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblJournalVoucher.AuditUser))
                         {
                            throw new Exception("Invalid action!\nAudit user and Immediate superior can only void " + entity.TblJournalVoucher.JVNo);
                         }
                         break;
            }

            return true;
        }

        public bool CanPost(JVParams entity)
        {
            if (entity.TblJournalVoucher == null) { throw new Exception("No Journal voucher to post."); }

            else if (!entity.CanPost) { throw new Exception("User account does not have access to post."); }

            switch (entity.TblJournalVoucher.Status.ToUpper())
            {
                case "POSTED": throw new Exception(entity.TblJournalVoucher.JVNo + " was already posted.");

                case "VOID": throw new Exception(entity.TblJournalVoucher.JVNo + " was voided and cannot be posted.");

                default: 
                    if (entity.AuditUserCanPost && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblJournalVoucher.AuditUser))
                    {
                        throw new Exception("Invalid action!\nImmediate superior can only post " + entity.TblJournalVoucher.JVNo + ".");
                    }
                    else if (entity.ListEntry.Sum(a => a.Debit) != entity.ListEntry.Sum(a => a.Credit))
                    {
                        throw new Exception(entity.TblJournalVoucher.JVNo + " Debit and Credit should be equal.");
                    }
                    else if (entity.ListEntry.Where(a => a.Debit == 0 && a.Credit == 0).Count() > 0)
                    {
                        throw new Exception(entity.TblJournalVoucher.JVNo + " has an entry with both debit and credit equals to zero(0).");
                    }
                    break;
            }

            return true;
        }

        public bool CanUploadExcel(JVParams entity)
        {
            _invalid = new List<String>();

            this.LoopMessage(_invalid = entity.ListEntry.Where(a => !entity.ListCOA.Any(b => b.AccountCode == a.AccountCode)).Select(a => (entity.ListEntry.IndexOf(a) + 2).ToString()).ToList(), "Invalid or Empty COA detected on rows :");

            this.LoopMessage(_invalid = entity.ListEntry.Where(a => !entity.ListBranchAcc.Any(b => b.DeptCode == a.BranchCode)).Select(a => (entity.ListEntry.IndexOf(a) + 2).ToString()).ToList(), "Invalid or Empty Branch code detected on rows :");

            this.LoopMessage(_invalid = entity.ListEntry.Where(a => a.Debit == 0 && a.Credit == 0).Select(a => (entity.ListEntry.IndexOf(a) + 2).ToString()).ToList(), "Amount detected empty or equals to 0 on rows :");

            return true;
        }

        public bool CanAddReversal(JVParams entity)
        {
            if (entity.TblJournalVoucher.Status.ToUpper() == "VOID")
            {
                throw new Exception(entity.TblJournalVoucher.JVNo + " was already voided.");
            }

            if (entity.TblJVReversal != null && !String.IsNullOrWhiteSpace(entity.TblJVReversal.ReverseID))

            //if (!String.IsNullOrWhiteSpace(entity.TblJVReversal.ReverseID))
            {
                throw new Exception(entity.TblJVReversal.JVNo + " was already reversed.");
            }

            if (entity.isReverseEntry)
            {
                throw new Exception(entity.TblJournalVoucher.JVNo + " is already a reversal entry.");
            }

            return true;
        }

        private void LoopMessage(List<String> Compilation, String Message)
        {
            _exceptionMessage = String.Empty;
            _exceptionMessage = Message;

            if (Compilation.Count() > 0)
            {
                foreach (String _row in Compilation)
                {
                    _exceptionMessage = _exceptionMessage + "\n" + _row;
                }

                throw new Exception(_exceptionMessage);
            }
        }
    }
}
