using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repositories;
using System.Data;
using SPASv1.Domain.Views;

namespace SPASv1.Service.Rules
{
    public class ARRules : IRules<ARParams>
    {
        private RepositoryUnit _repo;
        private TblProductionBatch _TblProductionBatch;
        private TblProductionHdr _TblProductionHdr;
        private TblProdCollectionHdr _TblProdCollectionHdr;
        private String _ExceptionMessage;
        private List<String> _invalid;
        private IList<vw_ProdCollection> _ListProdCollectionHdr;
        private IList<TblProdCollectionDtl> _ListProdCollectionDtl;
        private IList<vw_Production> _ListProductionHdr;
        private IList<TblProductionDtl> _ListProductionDtl;

        public ARRules()
        {
            _repo = new RepositoryUnit();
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

        public bool CanCreate(ARParams entity)
        {
            if (entity.TblProductionHdr == null)
            {
                throw new Exception("Nothing to save!");
            }
            else if (entity.TblProductionHdr.TransactionDate > DateTime.Now)
            {
                throw new Exception("Date should not be greater than the date today.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblProductionHdr.DocType))
            {
                throw new Exception("Please select document type.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblProductionHdr.ProdType))
            {
                throw new Exception("Please select production type.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblProductionHdr.CustomerID))
            {
                throw new Exception("Please specify customer for the transaction.");
            }
            else if (entity.TblProductionHdr.TradeDiscount > entity.TblProductionHdr.Sales)
            {
                throw new Exception("Trade discount cannot be more than the sales.");
            }
            //else if (entity.TblProductionHdr.Sales != entity.TblProductionHdr.TradeDiscount + entity.TblProductionHdr.OnAccount)
            //{
            //    throw new Exception("On account and trade discount does not match sales.");
            //}
            else if (!String.IsNullOrWhiteSpace(entity.TblProductionHdr.BatchID))
            {
                _TblProductionBatch = _repo.TblProductionBatchRepository.Read(entity.TblProductionHdr.BatchID);
                _TblProductionHdr = _repo.TblProductionHdrRepository.Read(entity.TblProductionHdr.ReferenceNo);

                if (_TblProductionBatch != null)
                {
                    decimal _Sales = _TblProductionBatch.TotalSales - _TblProductionHdr.Sales;
                    decimal _Trade = _TblProductionBatch.TotalTrade - _TblProductionHdr.TradeDiscount;

                    if ((_Sales + entity.TblProductionHdr.Sales) != _TblProductionBatch.TotalSales)
                    {
                        throw new Exception("You cannot modify sales endorsed from iCIS.\nTotal sales from endorsed batch and details are not equal.");
                    }
                    else if ((_Trade + entity.TblProductionHdr.TradeDiscount) != _TblProductionBatch.TotalTrade)
                    {
                        throw new Exception("You cannot modify trade discount endorsed from iCIS.\nTotal trade discount from endorsed batch and details are not equal.");
                    }
                }
                else
                {
                    throw new Exception("Production has no Batch ID, incomplete details.\nPlease contact IT Administrator");
                }
            }
            else if (entity.DtProductionDtl == null || entity.DtProductionDtl.Rows.Count <= 0)
            {
                throw new Exception("Production entry missing.");
            }

            _invalid = new List<string>();
            decimal _entrydc;

            this.LoopMessage(_invalid = entity.DtProductionDtl.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["DepartmentCode"].ToString()) ||
                !entity.ListqryAccountCodes.Any(b => a["DepartmentCode"].ToString() == b.DeptCode)).Select(a => (entity.DtProductionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Department Code on rows :");

            this.LoopMessage(_invalid = entity.DtProductionDtl.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["AccountCode"].ToString()) ||
                !entity.ListTblChartOfAccounts.Any(b => a["AccountCode"].ToString() == b.AccountCode)).Select(a => (entity.DtProductionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Account Code on rows :");

            this.LoopMessage(_invalid = entity.DtProductionDtl.Rows.Cast<DataRow>().Where(a => !Decimal.TryParse(a["Debit"].ToString(), out _entrydc) || !Decimal.TryParse(a["Credit"].ToString(), out _entrydc))
                .Select(a => (entity.DtProductionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Debit or Credit input on rows :");

            this.LoopMessage(_invalid = entity.DtProductionDtl.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["Debit"].ToString()) && String.IsNullOrWhiteSpace(a["Credit"].ToString()) ||
                 Convert.ToDecimal(a["Debit"].ToString()) == 0 && Convert.ToDecimal(a["Credit"].ToString()) == 0).Select(a => (entity.DtProductionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Debit and Credit equals to 0 detected on rows :");

            if (entity.DtProductionDtl.AsEnumerable().Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtProductionDtl.AsEnumerable().Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
            {
                throw new Exception("Total Debit and Credit should be equal.");
            }
            else if (entity.TblProductionHdr.Total != entity.DtProductionDtl.AsEnumerable().Sum(a => Convert.ToDecimal(a["Debit"].ToString())))
            {
                throw new Exception("Total entry does not match sales.");
            }

            return true;
        }

        public bool CanDelete(ARParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanRead(ARParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(ARParams entity)
        {
            if (entity.TblProductionHdr == null)
            {
                throw new Exception("There's no Production to be updated.");
            }

            switch (entity.TblProductionHdr.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.TblProductionHdr.ReferenceNo + " was voided.");

                case "POSTED": throw new Exception(entity.TblProductionHdr.ReferenceNo + " was posted.");
            }

            return true;
        }

        public bool CanEditCollection(ARParams entity)
        {
            if (entity.vw_ProdCollection == null)
            {
                throw new Exception("There's no Production to be updated.");
            }

            switch (entity.vw_ProdCollection.Status.ToUpper())
            {
                case "VOID": throw new Exception(entity.vw_ProdCollection.ReferenceNo + " was voided.");

                case "POSTED": throw new Exception(entity.vw_ProdCollection.ReferenceNo + " was posted.");
            }

            return true;
        }

        public bool CanSaveCollection(ARParams entity)
        {
            if (entity.TblProdCollectionHdr == null)
            {
                throw new Exception("Nothing to save!");
            }
            else if (entity.TblProdCollectionHdr.TransactionDate > DateTime.Now)
            {
                throw new Exception("Transaction date should not be greater than today.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblProdCollectionHdr.CustomerID))
            {
                throw new Exception("Please specify Customer ID.");
            }
            else if (entity.TblProdCollectionHdr.Amount == 0)
            {
                throw new Exception("Please specify amount.");
            }
            else if (!String.IsNullOrWhiteSpace(entity.TblProdCollectionHdr.BatchID))
            {
                _TblProductionBatch = _repo.TblProductionBatchRepository.Read(entity.TblProdCollectionHdr.BatchID);
                _TblProdCollectionHdr = _repo.TblProdCollectionHdrRepository.Read(entity.TblProdCollectionHdr.ReferenceNo);

                if (_TblProductionBatch != null)
                {
                    decimal _Sales = _TblProductionBatch.TotalSales - _TblProdCollectionHdr.Amount;

                    if ((_Sales + entity.TblProdCollectionHdr.Amount) != _TblProductionBatch.TotalSales)
                    {
                        throw new Exception("You cannot modify sales endorsed from iCIS.\nTotal sales from endorsed batch and details are not equal.");
                    }
                }
                else
                {
                    throw new Exception("Collection has no Batch ID, incomplete details.\nPlease contact IT Administrator");
                }
            }

            _invalid = new List<string>();
            decimal _entrydc;
            
            this.LoopMessage(_invalid = entity.DtCollectionDtl.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["DepartmentCode"].ToString()) ||
                !entity.ListqryAccountCodes.Any(b => a["DepartmentCode"].ToString() == b.DeptCode)).Select(a => (entity.DtCollectionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Department Code on rows :");

            this.LoopMessage(_invalid = entity.DtCollectionDtl.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["AccountCode"].ToString()) ||
                !entity.ListTblChartOfAccounts.Any(b => a["AccountCode"].ToString() == b.AccountCode)).Select(a => (entity.DtCollectionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Account Code on rows :");

            this.LoopMessage(_invalid = entity.DtCollectionDtl.Rows.Cast<DataRow>().Where(a => !Decimal.TryParse(a["Debit"].ToString(), out _entrydc) || !Decimal.TryParse(a["Credit"].ToString(), out _entrydc))
                .Select(a => (entity.DtCollectionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Invalid Debit or Credit input on rows :");

            this.LoopMessage(_invalid = entity.DtCollectionDtl.Rows.Cast<DataRow>().Where(a => String.IsNullOrWhiteSpace(a["Debit"].ToString()) && String.IsNullOrWhiteSpace(a["Credit"].ToString()) ||
                 Convert.ToDecimal(a["Debit"].ToString()) == 0 && Convert.ToDecimal(a["Credit"].ToString()) == 0).Select(a => (entity.DtCollectionDtl.Rows.IndexOf(a) + 1).ToString()).ToList(), "Debit and Credit equals to 0 detected on rows :");

            if (entity.DtCollectionDtl.AsEnumerable().Sum(a => Convert.ToDecimal(a["Debit"].ToString())) != entity.DtCollectionDtl.AsEnumerable().Sum(a => Convert.ToDecimal(a["Credit"].ToString())))
            {
                throw new Exception("Total Debit and Credit should be equal.");
            }
            else if (entity.TblProdCollectionHdr.Amount != entity.DtCollectionDtl.AsEnumerable().Sum(a => Convert.ToDecimal(a["Debit"].ToString())))
            {
                throw new Exception("Total entry does not match amount.");
            }

            return true;
        }

        public bool CanPost(ARParams entity)
        {
            if (!entity.CanProceed) { throw new Exception("User account does not have access to post."); }

            else if (entity.DtBatch == null || entity.DtBatch.Rows.Count <= 0) { throw new Exception("No batch was selected."); }

            else if (entity.DtBatch.AsEnumerable().Where(a => Convert.ToBoolean(a["isChecked"]) == true).Count() <= 0) { throw new Exception("Please select batch you want to post."); }

            else
            {
                foreach (DataRow _row in entity.DtBatch.Rows.Cast<DataRow>().Where(a => Convert.ToBoolean(a["isChecked"]) == true))
                {
                    _TblProductionBatch = _repo.TblProductionBatchRepository.Read(_row["BatchID"].ToString());

                    switch (_TblProductionBatch.Status.ToUpper())
                    {
                        case "POSTED": throw new Exception(_TblProductionBatch.BatchID + " was already posted.");

                        case "VOID": throw new Exception(_TblProductionBatch.BatchID + " was voided and cannot be posted.");

                        default: 
                            if (_repo.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("AR", _TblProductionBatch.AuditUser, entity.CompanyCode) && !entity.ListAsignatory.Any(a => a.EmpCode == _TblProductionBatch.AuditUser))
                            {
                                throw new Exception("Invalid action!\nImmediate superior can only post " + _TblProductionBatch.BatchID + ".");
                            }
                            else
                            {
                                switch (_TblProductionBatch.GroupType.ToUpper())
                                {
                                    case "COLLECTION": 
                                        _ListProdCollectionHdr = new List<vw_ProdCollection>();
                                        _ListProdCollectionHdr = _repo.TblProdCollectionHdrRepository.getCollectionByBatchID(_TblProductionBatch.BatchID);

                                        foreach (vw_ProdCollection _hdr in _ListProdCollectionHdr)
                                        {
                                            _ListProdCollectionDtl = new List<TblProdCollectionDtl>();
                                            _ListProdCollectionDtl = _repo.TblProdCollectionDtlRepository.getCollectionDtl(_hdr.IntegrationID);

                                            if (_ListProdCollectionDtl.Sum(a => a.Debit) != _ListProdCollectionDtl.Sum(a => a.Credit)) 
                                            { 
                                                throw new Exception("Reference " + _hdr.ReferenceNo + " Debit and Credit should be equal."); 
                                            }
                                            else if (_ListProdCollectionDtl.Where(a => a.Debit == 0 && a.Credit == 0).Count() > 0) 
                                            {
                                                throw new Exception("Reference " + _hdr.ReferenceNo + " has an entry with both debit and credit equals to zero(0)."); 
                                            }
                                        }
                                        break;

                                    case "PRODUCTION":
                                        _ListProductionHdr = new List<vw_Production>();
                                        _ListProductionHdr = _repo.TblProductionHdrRepository.getProductionByBatchID(_TblProductionBatch.BatchID);

                                        foreach(vw_Production _hdr in _ListProductionHdr)
                                        {
                                            _ListProductionDtl = new List<TblProductionDtl>();
                                            _ListProductionDtl = _repo.TblProductionDtlRepository.getProductionDtl(_hdr.IntegrationID);

                                            if (_ListProductionDtl.Sum(a => a.Debit) != _ListProductionDtl.Sum(a => a.Credit))
                                            {
                                                throw new Exception("Reference " + _hdr.ReferenceNo + " Debit and Credit should be equal.");
                                            }
                                            else if (_ListProductionDtl.Where(a => a.Debit == 0 && a.Credit == 0).Count() > 0)
                                            {
                                                throw new Exception("Reference " + _hdr.ReferenceNo + " has an entry with both debit and credit equals to zero(0).");
                                            }
                                        }
                                        break;
                                }
                            }
                                 break;
                    }
                }
            }

            return true;
        }

        public bool CanVoid(ARParams entity)
        {
            if (!entity.CanProceed) { throw new Exception("User account does not have access to void."); }

            else if (entity.DtBatch == null || entity.DtBatch.Rows.Count <= 0) { throw new Exception("No batch was selected."); }

            else if (entity.DtBatch.AsEnumerable().Where(a => Convert.ToBoolean(a["isChecked"].ToString())).Count() <= 0) { throw new Exception("Please select batch you want to void."); }

            else
            {
                foreach (DataRow _row in entity.DtBatch.Rows)
                {
                    _TblProductionBatch = _repo.TblProductionBatchRepository.Read(_row["BatchID"].ToString());

                    switch (_TblProductionBatch.Status.ToUpper())
                    {
                        case "POSTED": throw new Exception(_TblProductionBatch.BatchID + " was already posted.");

                        case "VOID": throw new Exception(_TblProductionBatch.BatchID + " was already voided.");

                        default: if (_repo.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("AR", _TblProductionBatch.AuditUser, entity.CompanyCode) && !entity.ListAsignatory.Any(a => a.EmpCode == _TblProductionBatch.AuditUser))
                            {
                                throw new Exception("Invalid action!\nImmediate superior can only void " + _TblProductionBatch.BatchID + ".");
                            }
                            break;
                    }
                }
            }

            return true;
        }
    }
}
