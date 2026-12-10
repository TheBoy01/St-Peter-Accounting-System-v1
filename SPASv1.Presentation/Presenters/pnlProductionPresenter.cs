using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Presenters
{
    public class pnlProductionPresenter : Notification
    {
        private IProductionView _view;
        private ServiceUnit _mainService;
        private IList<TblProductionDtl> _ListProductionDtl;
        private TblProductionDtl _TblProductionDtl;
        private IList<TblProdCollectionDtl> _ListCollectionDtl;
        private TblProdCollectionDtl _TblProdCollectionDtl;
        private IList<TblEntry> _ListTblEntry;

        public pnlProductionPresenter(IProductionView view)
        {
            _view = view;
            _mainService = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public void LoadReferences()
        {
            try
            {
                _view.RefProdDocType = new List<RefProdDocType>();
                _view.RefProdDocType = _mainService.ProductionService.GetRefProdDocType();

                _view.RefProductionType = new List<RefProductionType>();
                _view.RefProductionType = _mainService.ProductionService.GetRefProductionType();

                _view.ListTblChartOfAccounts = new List<TblChartOfAccounts>();
                _view.ListTblChartOfAccounts = _mainService.ProductionService.GetChartOfAccounts();

                _view.ListqryAccountCodes = new List<qryAccountCodes>();
                _view.ListqryAccountCodes = _mainService.ProductionService.getAccountCodes();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpCustormer()
        {
            try
            {
                _view.ListTblCustomer = new List<TblCustomer>();
                _view.ListTblCustomer = _mainService.ProductionService.GetAllCustomer();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        #region Production

        public void NewProductionEntrySource()
        {
            try
            {
                _view.DtProductionDtl = new DataTable();
                _view.DtProductionDtl.Columns.Add(new DataColumn("IntegrationID"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("EntryID"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("AccountCode"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("AccountDesc"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("TerritoryCode"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("RegionCode"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("DepartmentAcc"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("DepartmentCode"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("Debit"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("Credit"));
                _view.DtProductionDtl.Columns.Add(new DataColumn("Note"));
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpProduction()
        {
            try
            {
                _view.ListvwProduction = new List<vw_Production>();
                _view.ListvwProduction = _mainService.ProductionService.GetProductionHdrList();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadSelectedProduction()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                _view.vw_Production = _mainService.ProductionService.GetProductionHdr(_view.TblProductionHdr.ReferenceNo);

                switch (_view.vw_Production == null)
                {
                    case true: this.NotifyInterface("Production cannot be found.", false); break;

                    case false: _ListProductionDtl = new List<TblProductionDtl>();
                                _ListProductionDtl = _mainService.ProductionService.GetProductionDtl(_view.vw_Production.IntegrationID);

                                this.NewProductionEntrySource();
                                foreach (TblProductionDtl _dtl in _ListProductionDtl.OrderByDescending(a => a.Debit))
                                {
                                    _view.DtProductionDtl.Rows.Add(_dtl.IntegrationID, _dtl.EntryID, _dtl.AccountCode, _dtl.AccountDesc, _dtl.TerritoryCode, _dtl.RegionCode, _dtl.DepartmentCode,
                                        _mainService.ProductionService.getAccountCodes().Where(a => a.DeptAcc == _dtl.DepartmentCode).Select(a => a.DeptCode).FirstOrDefault().ToUpper(),
                                        _dtl.Debit.ToString("N2"), _dtl.Credit.ToString("N2"), _dtl.Note);

                                    _view.LoadingValue = 50 + (((_ListProductionDtl.IndexOf(_dtl) + 1) * 50) / _ListProductionDtl.Count);
                                    _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";
                                }
                                this.NotifyInterface(string.Empty, true);
                                break;
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void UpdateProduction()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating Production " + _view.LoadingValue.ToString() + " %";

                _mainService.ProductionService.UpdateTblProductionHdr(_view.TblProductionHdr);

                _view.LoadingValue = 40;
                _view.LoadingMessage = "Updating Production " + _view.LoadingValue.ToString() + " %";

                _mainService.ProductionService.DeleteProdEntry(_view.TblProductionHdr.IntegrationID, String.Join(",", _view.DtProductionDtl.Rows.Cast<DataRow>().Where(a => !String.IsNullOrWhiteSpace(a["EntryID"].ToString())).Select(a => a["EntryID"].ToString())));

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Updating Production " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _row in _view.DtProductionDtl.Rows)
                {
                    _TblProductionDtl = new TblProductionDtl
                    {
                        IntegrationID = _view.TblProductionHdr.IntegrationID,
                        EntryID = String.IsNullOrWhiteSpace(_row["EntryID"].ToString()) ? 0 : Convert.ToInt32(_row["EntryID"].ToString()),
                        AccountCode = _row["AccountCode"].ToString(),
                        AccountDesc = _row["AccountDesc"].ToString(),
                        DepartmentCode = _row["DepartmentAcc"].ToString(),
                        RegionCode = _row["RegionCode"].ToString(),
                        TerritoryCode = _row["TerritoryCode"].ToString(),
                        Debit = Convert.ToDecimal(_row["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_row["Credit"].ToString()),
                        Note = _row["Note"].ToString(),
                        AuditUser = String.IsNullOrWhiteSpace(_row["EntryID"].ToString()) ? _view.TblProductionHdr.EditUser : _view.TblProductionHdr.AuditUser,
                        AuditDate = String.IsNullOrWhiteSpace(_row["EntryID"].ToString()) ? DateTime.Now : _view.TblProductionHdr.AuditDate,
                        EditUser = _view.TblProductionHdr.EditUser
                    };

                    _mainService.ProductionService.UpdateTblProductionDtl(_TblProductionDtl);

                    _view.LoadingValue = 50 + (((_view.DtProductionDtl.Rows.IndexOf(_row) + 1) * 50) / _view.DtProductionDtl.Rows.Count);
                    _view.LoadingMessage = "Updating Production " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating Production " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblProductionHdr.ReferenceNo + " was successfully updated.", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region Collection

        public void NewCollectionEntrySource()
        {
            try
            {
                _view.DtCollectionDtl = new DataTable();
                _view.DtCollectionDtl.Columns.Add(new DataColumn("IntegrationID"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("EntryID"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("AccountCode"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("AccountDesc"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("TerritoryCode"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("RegionCode"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("DepartmentAcc"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("DepartmentCode"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("Debit"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("Credit"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("Note"));
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpCollection()
        {
            try
            {
                _view.ListVwProdCollection = new List<vw_ProdCollection>();
                _view.ListVwProdCollection = _mainService.ProductionService.GetVwProdCollectionList();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadSelectedCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";

                _view.vw_ProdCollection = _mainService.ProductionService.GetCollectionHdr(_view.TblProdCollectionHdr.ReferenceNo);

                switch (_view.vw_ProdCollection == null)
                {
                    case true: this.NotifyInterface("Collection cannot be found.", false); break;

                    case false: _ListCollectionDtl = new List<TblProdCollectionDtl>();
                                _ListCollectionDtl = _mainService.ProductionService.GetCollectionDtl(_view.vw_ProdCollection.IntegrationID);

                                this.NewCollectionEntrySource();
                                foreach (TblProdCollectionDtl _dtl in _ListCollectionDtl.OrderByDescending(a => a.Debit))
                                {
                                    _view.DtCollectionDtl.Rows.Add(_dtl.IntegrationID, _dtl.EntryID, _dtl.AccountCode, _dtl.AccountDesc, _dtl.TerritoryCode, _dtl.RegionCode, _dtl.DepartmentCode,
                                        _mainService.ProductionService.getAccountCodes().Where(a => a.DeptAcc == _dtl.DepartmentCode).Select(a => a.DeptCode).FirstOrDefault().ToUpper(),
                                        _dtl.Debit.ToString("N2"), _dtl.Credit.ToString("N2"), _dtl.Note);

                                    _view.LoadingValue = 50 + (((_ListCollectionDtl.IndexOf(_dtl) + 1) * 50) / _ListCollectionDtl.Count);
                                    _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";
                                }
                                this.NotifyInterface(string.Empty, true); 
                                break;
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading " + _view.LoadingValue.ToString() + " %";
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CreateCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Creating Collection " + _view.LoadingValue.ToString() + " %";

                _view.TblProdCollectionHdr = _mainService.ProductionService.CreateCollection(_view.TblProdCollectionHdr, _view.TblEmployee.FirstName.Substring(0, 1).ToUpper() + _view.TblEmployee.LastName.Substring(0, 1).ToUpper());
                
                _view.LoadingValue = 50;
                _view.LoadingMessage = "Creating Collection " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _row in _view.DtCollectionDtl.Rows)
                {
                    _TblProdCollectionDtl = new TblProdCollectionDtl
                    {
                        IntegrationID = _view.TblProdCollectionHdr.IntegrationID,
                        AccountCode = _row["AccountCode"].ToString(),
                        AccountDesc = _row["AccountDesc"].ToString(),
                        DepartmentCode = _row["DepartmentAcc"].ToString(),
                        RegionCode = _row["RegionCode"].ToString(),
                        TerritoryCode = _row["TerritoryCode"].ToString(),
                        Debit = Convert.ToDecimal(_row["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_row["Credit"].ToString()),
                        Note = _row["Note"].ToString(),
                        AuditUser = _view.TblProdCollectionHdr.AuditUser,
                        EditUser = _view.TblProdCollectionHdr.EditUser
                    };

                    _mainService.ProductionService.UpdateTblProdCollectionDtl(_TblProdCollectionDtl);

                    _view.LoadingValue = 50 + (((_view.DtCollectionDtl.Rows.IndexOf(_row) + 1) * 50) / _view.DtCollectionDtl.Rows.Count);
                    _view.LoadingMessage = "Updating Collection " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Creating Collection " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblProdCollectionHdr.ReferenceNo + " was successfully updated.", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void UpdateCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating Collection " + _view.LoadingValue.ToString() + " %";

                _mainService.ProductionService.UpdateTblProdCollectionHdr(_view.TblProdCollectionHdr);

                _view.LoadingValue = 40;
                _view.LoadingMessage = "Updating Collection " + _view.LoadingValue.ToString() + " %";

                _mainService.ProductionService.DeleteEntry(_view.TblProdCollectionHdr.IntegrationID, String.Join(",", _view.DtCollectionDtl.Rows.Cast<DataRow>().Where(a => !String.IsNullOrWhiteSpace(a["EntryID"].ToString())).Select(a => a["EntryID"].ToString())));

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Updating Collection " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _row in _view.DtCollectionDtl.Rows)
                {
                    _TblProdCollectionDtl = new TblProdCollectionDtl
                    {
                        IntegrationID = _view.TblProdCollectionHdr.IntegrationID,
                        EntryID = String.IsNullOrWhiteSpace(_row["EntryID"].ToString()) ? 0 : Convert.ToInt32(_row["EntryID"]),
                        AccountCode = _row["AccountCode"].ToString(),
                        AccountDesc = _row["AccountDesc"].ToString(),
                        DepartmentCode = _row["DepartmentAcc"].ToString(),
                        RegionCode = _row["RegionCode"].ToString(),
                        TerritoryCode = _row["TerritoryCode"].ToString(),
                        Debit = Convert.ToDecimal(_row["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_row["Credit"].ToString()),
                        Note = _row["Note"].ToString(),
                        AuditUser = String.IsNullOrWhiteSpace(_row["EntryID"].ToString()) ? _view.TblProdCollectionHdr.EditUser : _view.TblProdCollectionHdr.AuditUser,
                        AuditDate = String.IsNullOrWhiteSpace(_row["EntryID"].ToString()) ? DateTime.Now : _view.TblProdCollectionHdr.AuditDate,
                        EditUser = _view.TblProdCollectionHdr.EditUser
                    };

                    _mainService.ProductionService.UpdateTblProdCollectionDtl(_TblProdCollectionDtl);

                    _view.LoadingValue = 50 + (((_view.DtCollectionDtl.Rows.IndexOf(_row) + 1) * 50) / _view.DtCollectionDtl.Rows.Count);
                    _view.LoadingMessage = "Updating Collection " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating Collection " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblProdCollectionHdr.ReferenceNo + " was successfully updated.", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region Posting

        public void LoadBatchForPosting()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading ...";

                DataColumn _dtCol = new DataColumn("isChecked", typeof(bool));
                _dtCol.DefaultValue = false;

                _view.DtProdBatch = _mainService.ProductionService.LoadBatchForPosting();
                _view.DtProdBatch.Columns.Add(_dtCol);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpBatchDetails()
        {
            try
            {
                switch (_view.TblProductionBatch.GroupType.ToUpper())
                {
                    case "PRODUCTION": _view.ListvwProduction = new List<vw_Production>();
                                       _view.ListvwProduction = _mainService.ProductionService.GetProductionBatchDetails(_view.TblProductionBatch.BatchID); 
                                       break;

                    case "COLLECTION": _view.ListVwProdCollection = new List<vw_ProdCollection>();
                                       _view.ListVwProdCollection = _mainService.ProductionService.GetCollectionBatchDetails(_view.TblProductionBatch.BatchID); 
                                       break;
                }
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void PostSelectedBatch()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Posting ...";

                foreach (DataRow _row in _view.DtProdBatch.Rows.Cast<DataRow>().Where(a => Convert.ToBoolean(a["isChecked"]) == true))
                {
                    _mainService.ProductionService.PostBatch(_row["BatchID"].ToString(), _row["GroupType"].ToString(), _view.TblUser.EmpCode);

                    _view.LoadingValue = (((_view.DtProdBatch.Rows.IndexOf(_row) + 1) * 100) / _view.DtProdBatch.Rows.Count);
                    _view.LoadingMessage = "Posting " + _row["BatchID"].ToString() + " " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Posting " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void VoidSelectedBatch()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Voiding ...";

                foreach (DataRow _row in _view.DtProdBatch.Rows.Cast<DataRow>().Where(a => Convert.ToBoolean(a["isChecked"]) == true))
                {
                    _mainService.ProductionService.VoidBatch(_row["BatchID"].ToString(), _row["GroupType"].ToString(), _view.TblUser.EmpCode);

                    _view.LoadingValue = (((_view.DtProdBatch.Rows.IndexOf(_row) + 1) * 100) / _view.DtProdBatch.Rows.Count);
                    _view.LoadingMessage = "Voiding " + _row["BatchID"].ToString() + " " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Voiding " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        #region Rules

        public void CanEditProduction()
        {
            try
            {
                _view.CanDoTask = _mainService.ProductionService.CanEditProduction(_view.TblProductionHdr);
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void canSaveProduction()
        {
            try
            {
                _view.CanDoTask = _mainService.ProductionService.CanSaveProduction(_view.TblProductionHdr, _view.DtProductionDtl);
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CanEditCollection()
        {
            try
            {
                _view.CanDoTask = _mainService.ProductionService.CanEditCollection(_view.vw_ProdCollection);
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CanSaveCollection()
        {
            try
            {
                _view.CanDoTask = _mainService.ProductionService.CanSaveCollection(_view.TblProdCollectionHdr, _view.DtCollectionDtl);
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CanPost()
        {
            try
            {
                _view.CanDoTask = _mainService.ProductionService.CanPostBatch(_view.DtProdBatch, _view.TblUser, _view.CompanyCode);
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CanVoid()
        {
            try
            {
                _view.CanDoTask = _mainService.ProductionService.CanVoidBatch(_view.DtProdBatch, _view.TblUser.EmpCode, _view.CompanyCode);
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion

        public void UploadExcelFile()
        {
            try
            {
                _ListTblEntry = new List<TblEntry>();
                _ListTblEntry = _mainService.JVService.UploadExcelFile(_view.ExcelFile);

                foreach (TblEntry _Entry in _ListTblEntry)
                {
                    _view.DtCollectionDtl.Rows.Add("", "", _Entry.AccountCode, _Entry.AccountDesc, _Entry.TerritoryCode, _Entry.RegionCode,
                        _mainService.JVService.getAccountCodes().Where(a => a.DeptCode == _Entry.BranchCode).Select(a => a.DeptAcc).FirstOrDefault(),
                        _Entry.BranchCode,
                        _Entry.Debit.ToString("N2"), _Entry.Credit.ToString("N2"), _Entry.Note);
                }

                this.NotifyInterface("Excel file has been uploaded!", true);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }
    }
}
