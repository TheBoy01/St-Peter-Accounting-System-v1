using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using System.Data;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class CollectionRules : IRules<CollectionParams>
    {
        private String _ExceptionMessage;
        private List<String> _invalid;

        public CollectionRules()
        {
        }

        public bool CanRead(CollectionParams entity)
        {
            if (entity.TblCollectionHdr == null)
            {
                throw new Exception("Batch cannot be found.");
            }

            if (entity.ListTblCollectionDtl == null || entity.ListTblCollectionDtl.Count <= 0)
            {
                throw new Exception("Details cannot be found.");
            }

            return true;
        }

        public bool CanCreate(CollectionParams entity)
        {
            _invalid = new List<string>();

            if (String.IsNullOrWhiteSpace(entity.TblCollectionHdr.TrxWeek.ToString()) || entity.TblCollectionHdr.TrxWeek == 0)
            {
                throw new Exception("Collection has no trx week.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblCollectionHdr.TrxMonth))
            {
                throw new Exception("Collection has no trx month");
            }

            if (entity.DtCollectionDtl == null || entity.DtCollectionDtl.Rows.Count <= 0)
            {
                throw new Exception("No collection entries detected.\nPlease add collection entries.");
            }
            else if (entity.DtCollectionDtl.AsEnumerable().Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtCollectionDtl.AsEnumerable().Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
            {
                throw new Exception("Collection entries Debit and Credit should be equal.");
            }

            DateTime result = new DateTime();

            this.LoopMessage(_invalid = entity.DtCollectionDtl.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["TrxDate"].ToString()) || DateTime.TryParse(a["TrxDate"].ToString(), out result) != true ||
                result.Year == DateTime.Now.AddYears(1).Year || result.Year <= DateTime.Now.AddYears(-2).Year).Select(a => (entity.DtCollectionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid or Empty transaction date on rows :");

            //this.LoopMessage(_invalid = entity.DtCollectionDtl.Rows.Cast<DataRow>().Where(a => DateTime.TryParse(a["TrxDate"].ToString(), out result) != true).Select(a => (entity.DtCollectionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid or Empty transaction date on rows :"); // || result != entity.TrxDate

            foreach (DataRow _item in entity.DtCollectionDtl.Rows)
            {
                switch (entity.TrxWeek)
                {
                    case 1:
                        if (Convert.ToDateTime(_item["TrxDate"].ToString()).Date.Day < 1 || Convert.ToDateTime(_item["TrxDate"].ToString()).Date.Day > 5)
                        {
                            _invalid.Add((entity.DtCollectionDtl.Rows.IndexOf(_item) + 1).ToString());
                        }
                        break;

                    case 2:
                        if (Convert.ToDateTime(_item["TrxDate"].ToString()).Date.Day < 6 || Convert.ToDateTime(_item["TrxDate"].ToString()).Date.Day > 12)
                        {
                            _invalid.Add((entity.DtCollectionDtl.Rows.IndexOf(_item) + 1).ToString());
                        }
                        break;

                    case 3:
                        if (Convert.ToDateTime(_item["TrxDate"].ToString()).Date.Day < 13 || Convert.ToDateTime(_item["TrxDate"].ToString()).Date.Day > 21)
                        {
                            _invalid.Add((entity.DtCollectionDtl.Rows.IndexOf(_item) + 1).ToString());
                        }
                        break;

                    case 4:
                        if (Convert.ToDateTime(_item["TrxDate"].ToString()).Date.Day < 22)
                        {
                            _invalid.Add((entity.DtCollectionDtl.Rows.IndexOf(_item) + 1).ToString());
                        }
                        break;
                }
            }

            this.LoopMessage(_invalid, "Transaction Date is out of range on rows :");

            //check empty cell per column
            //this.LoopMessage(_invalid = entity.DtCollectionDtl.Rows.Cast<DataRow>().Where(a => a.ItemArray.Any(column => String.IsNullOrWhiteSpace(column.ToString()))).Select(a => (entity.DtCollectionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Row that has empty cell :");

            //Check if tally
            //foreach (String _Branch in entity.DtCollectionDtl.Rows.Cast<DataRow>().Select(a => a["BranchCode"].ToString()).Distinct().ToList())
            //{
            //    if (entity.DtCollectionDtl.AsEnumerable().Where(a => a["BranchCode"].ToString() == _Branch).Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtCollectionDtl.AsEnumerable().Where(a => a["BranchCode"].ToString() == _Branch).Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
            //    {
            //        _invalid.Add(entity.ListBrancAcc.Where(a => a.DeptAcc == _Branch).Select(a => a.DeptCode).FirstOrDefault());
            //    }
            //}

            //this.LoopMessage(_invalid, "Branches in the list don't have equal debit and credit :");

            return true;
        }

        public bool CanUpdate(CollectionParams entity)
        {
            if (entity.TblCollectionHdr == null)
            {
                throw new Exception("Nothing to edit.");
            }

            if (entity.TblCollectionHdr.AuditUser != entity.TblUser.EmpCode)
            {
                throw new Exception(entity.TblCollectionHdr.RefNo + " cannot be edited.\nAudit user can only edit.");
            }

            switch (entity.TblCollectionHdr.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblCollectionHdr.RefNo + " was already voided and cannot be edited.");

                case "POSTED": throw new Exception(entity.TblCollectionHdr.RefNo + " was already posted and cannot be edited.");
            }

            return true;
        }

        public bool CanDelete(CollectionParams entity)
        {
            if (entity.TblCollectionHdr == null)
            {
                throw new Exception("Nothing to void.");
            }

            switch (entity.TblCollectionHdr.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblCollectionHdr.RefNo + " was already voided.");

                case "POSTED": if (entity.CanVoid)
                               {
                                   if (entity.AuditUserCanVoid && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblCollectionHdr.AuditUser))
                                   {
                                       throw new Exception("Invalid action!\nImmediate superior can only void " + entity.TblCollectionHdr.RefNo);
                                   }
                               }
                               else { throw new Exception("You don't have voiding access in this module."); }
                               break;

                default: if (entity.TblCollectionHdr.AuditUser != entity.TblUser.EmpCode)
                         {
                             if (entity.CanVoid)
                             {
                                 if (entity.AuditUserCanPost && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblCollectionHdr.AuditUser))
                                 {
                                     throw new Exception(entity.TblCollectionHdr.RefNo + " cannot be voided.\nAudit user and Immediate superior can only void.");
                                 }
                             }
                             else { throw new Exception("You don't have voiding access in this module."); }
                         }
                         break;
            }

            return true;
        }

        public bool CanPost(CollectionParams entity)
        {
            if (entity.TblCollectionHdr == null) { throw new Exception("Nothing to post."); }

            else if (!entity.CanPost) { throw new Exception("User account does not have access to post."); }

            switch (entity.TblCollectionHdr.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblCollectionHdr.RefNo + " was already voided.");

                case "POSTED": throw new Exception(entity.TblCollectionHdr.RefNo + " was already posted.");

                default: if (entity.AuditUserCanPost && !entity.ListAsignatory.Any(a => a.EmpCode == entity.TblCollectionHdr.AuditUser))
                         {
                            throw new Exception(entity.TblCollectionHdr.RefNo + " cannot be posted.\nImmediate superior can only post.");
                         }
                         break;
            }

            return true;
        }

        public bool CanUploadExcel(CollectionParams entity)
        {
            _invalid = new List<String>();

            DateTime result = new DateTime();

            this.LoopMessage(_invalid = entity.ListFilename.ToList(), "Filename was already used/uploaded :");

            this.LoopMessage(_invalid = entity.ListTblCollectionDtl.Where(a => String.IsNullOrWhiteSpace(a.TrxDate.ToString()) || DateTime.TryParse(a.TrxDate.ToString(), out result) != true || 
                result.Year == DateTime.Now.AddYears(1).Year || result.Year <= DateTime.Now.AddYears(-2).Year).Select(a => (entity.ListTblCollectionDtl.IndexOf(a) + 2).ToString()).ToList(), "Invalid or Empty transaction date on rows :");

            //this.LoopMessage(_invalid = entity.ListTblCollectionDtl.Where(a => DateTime.TryParse(a.TrxDate.ToString(), out result) != true).Select(a => (entity.ListTblCollectionDtl.IndexOf(a) + 2).ToString()).ToList(), "Invalid or Empty transaction date on rows :"); // || result != entity.TrxDate

            foreach (TblCollectionDtl _item in entity.ListTblCollectionDtl)
            {
                switch (entity.TrxWeek)
                {
                    case 1: 
                        if (_item.TrxDate.Date.Day < 1 || _item.TrxDate.Date.Day > 5)
                        {
                            _invalid.Add((entity.ListTblCollectionDtl.IndexOf(_item) + 2).ToString());
                        }
                        break;

                    case 2:
                        if (_item.TrxDate.Date.Day < 6 || _item.TrxDate.Date.Day > 12)
                        {
                            _invalid.Add((entity.ListTblCollectionDtl.IndexOf(_item) + 2).ToString());
                        }
                        break;

                    case 3:
                        if (_item.TrxDate.Date.Day < 13 || _item.TrxDate.Date.Day > 21)
                        {
                            _invalid.Add((entity.ListTblCollectionDtl.IndexOf(_item) + 2).ToString());
                        }
                        break;

                    case 4:
                        if (_item.TrxDate.Date.Day < 22)
                        {
                            _invalid.Add((entity.ListTblCollectionDtl.IndexOf(_item) + 2).ToString());
                        }
                        break;
                }
            }

            this.LoopMessage(_invalid, "Transaction Date is out of range on rows :");

            this.LoopMessage(_invalid = entity.ListTblCollectionDtl.Where(a => String.IsNullOrWhiteSpace(a.Remarks)).Select(a => (entity.ListTblCollectionDtl.IndexOf(a) + 2).ToString()).ToList(), "Invalid or Empty remarks on rows :");

            this.LoopMessage(_invalid = entity.ListTblCollectionDtl.Where(a => !entity.ListCOA.Any(b => a.AccountCode == b.AccountCode)).Select(a => (entity.ListTblCollectionDtl.IndexOf(a) + 2).ToString()).ToList(), "Invalid or Empty COA detected on rows :");

            this.LoopMessage(_invalid = entity.ListTblCollectionDtl.Where(a => !entity.ListBrancAcc.Any(b => a.BranchCode == b.DeptCode)).Select(a => (entity.ListTblCollectionDtl.IndexOf(a) + 2).ToString() + " " + a.BranchCode).ToList(), "Invalid or Empty Branch code detected on rows :");

            this.LoopMessage(_invalid = entity.ListTblCollectionDtl.Where(a => a.Debit == 0 && a.Credit == 0).Select(a => (entity.ListTblCollectionDtl.IndexOf(a) + 2).ToString()).ToList(), "Debit and Credit detected empty or equals to 0 on rows :");

            return true;
        }

        private void LoopMessage(List<String> Compilation, String Message)
        {
            _ExceptionMessage = String.Empty;
            _ExceptionMessage = Message;

            if (Compilation.Count() > 0)
            {
                foreach (String _row in Compilation)
                {
                    _ExceptionMessage = _ExceptionMessage + "\n" + _row;
                }

                throw new Exception(_ExceptionMessage);
            }
        }
    }
}
