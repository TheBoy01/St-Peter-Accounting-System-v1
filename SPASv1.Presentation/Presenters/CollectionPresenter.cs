using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using System.Data;
using System.IO;

namespace SPASv1.Presentation.Presenters
{
    public class CollectionPresenter : Notification
    {
        private ICollectionView _view;
        private ServiceUnit _service;
        private TblCollectionDtl _TblCollectionDtl;
        private IList<TblCollectionDtl> _ListTblCollectionDtl;

        public CollectionPresenter(ICollectionView view)
        {
            _view = view;
            _service = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public void NewDgvCollection()
        {
            try
            {
                _view.DtCollectionDtl = new DataTable();
                _view.DtCollectionDtl.Columns.Add(new DataColumn("TrxDate"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("Remarks"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("AccountCode"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("AccountDesc"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("TerritoryCode"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("DivisionCode"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("BranchCode"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("Debit"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("Credit"));
                _view.DtCollectionDtl.Columns.Add(new DataColumn("Note"));
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadDgvReference()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                _view.ListTblChartOfAccounts = new List<TblChartOfAccounts>();
                _view.ListTblChartOfAccounts = _service.CollectionService.getChartOfAccounts();

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                _view.ListqryAccountCodes = new List<qryAccountCodes>();
                _view.ListqryAccountCodes = _service.CollectionService.getAccountCodes();

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface("Unable to load references.", false);
            }
        }

        public void UploadCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Viewing excel " + Path.GetFileName(_view.ExcelFile);

                this.NewDgvCollection();

                _ListTblCollectionDtl = new List<TblCollectionDtl>();
                _ListTblCollectionDtl = _service.CollectionService.UploadExcelFile(_view.ExcelFile);

                foreach (TblCollectionDtl _row in _ListTblCollectionDtl)
                {
                    _view.DtCollectionDtl.Rows.Add(_row.TrxDate.Date, _row.Remarks, _row.AccountCode, _row.AccountCode, _row.TerritoryCode, _row.DivisionCode, _row.BranchCode, _row.Debit.ToString("N2"), _row.Credit.ToString("N2"), _row.Note); //.ToString("N2")

                    _view.LoadingValue = 0 + (((_ListTblCollectionDtl.IndexOf(_row) + 1) * 100) / _ListTblCollectionDtl.Count);
                    _view.LoadingMessage = "Opening file " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Opening file " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void SaveCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Saving Collection " + _view.LoadingValue.ToString() + " %";

                _view.TblCollectionHdr = _service.CollectionService.CreateNewCollection(_view.TblCollectionHdr);

                _view.LoadingValue = 20;
                _view.LoadingMessage = "Saving Collection " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _row in _view.DtCollectionDtl.Rows)
                {
                    _TblCollectionDtl = new TblCollectionDtl
                    {
                        Reference = _view.TblCollectionHdr.RefNo,
                        TrxDate = Convert.ToDateTime(_row["TrxDate"].ToString()).Date,
                        Remarks = _row["Remarks"].ToString(),
                        AccountCode = _row["AccountCode"].ToString(),
                        AccountDesc = _service.CollectionService.getChartOfAccounts().Where(a => a.AccountCode == _row["AccountCode"].ToString()).Select(a => a.AccountDesc).FirstOrDefault(),
                        BranchCode = _row["BranchCode"].ToString(),
                        DivisionCode = _row["DivisionCode"].ToString(),
                        TerritoryCode = _row["TerritoryCode"].ToString(),
                        Debit = Convert.ToDecimal(_row["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_row["Credit"].ToString()),
                        Note = _row["Note"].ToString(),
                        AuditUser = _view.TblCollectionHdr.AuditUser
                    };

                    _service.CollectionService.SaveCollectionDtl(_TblCollectionDtl);

                    _view.LoadingValue = 20 + (((_view.DtCollectionDtl.Rows.IndexOf(_row) + 1) * 80) / _view.DtCollectionDtl.Rows.Count);
                    _view.LoadingMessage = "Saving Collection " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Saving Collection " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblCollectionHdr.RefNo + " was successfully saved!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void EditCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating " + _view.TblCollectionHdr.RefNo + " " + _view.LoadingValue.ToString() + " %";

                _service.CollectionService.UpdateCollection(_view.TblCollectionHdr);

                _view.LoadingValue = 20;
                _view.LoadingMessage = "Updating " + _view.TblCollectionHdr.RefNo + " " + _view.LoadingValue.ToString() + " %";

                foreach (DataRow _row in _view.DtCollectionDtl.Rows)
                {
                    _TblCollectionDtl = new TblCollectionDtl
                    {
                        Reference = _view.TblCollectionHdr.RefNo,
                        TrxDate = Convert.ToDateTime(_row["TrxDate"].ToString()).Date,
                        Remarks = _row["Remarks"].ToString(),
                        AccountCode = _row["AccountCode"].ToString(),
                        AccountDesc = _service.CollectionService.getChartOfAccounts().Where(a => a.AccountCode == _row["AccountCode"].ToString()).Select(a => a.AccountDesc).FirstOrDefault(),
                        BranchCode = _row["BranchCode"].ToString(),
                        DivisionCode = _row["DivisionCode"].ToString(),
                        TerritoryCode = _row["TerritoryCode"].ToString(),
                        Debit = Convert.ToDecimal(_row["Debit"].ToString()),
                        Credit = Convert.ToDecimal(_row["Credit"].ToString()),
                        Note = _row["Note"].ToString(),
                        AuditUser = _view.TblCollectionHdr.AuditUser
                    };

                    _service.CollectionService.SaveCollectionDtl(_TblCollectionDtl);

                    _view.LoadingValue = 20 + (((_view.DtCollectionDtl.Rows.IndexOf(_row) + 1) * 80) / _view.DtCollectionDtl.Rows.Count);
                    _view.LoadingMessage = "Updating " + _view.TblCollectionHdr.RefNo + " " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating " + _view.TblCollectionHdr.RefNo + " " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblCollectionHdr.RefNo + " was successfully updated!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void ViewCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading " + _view.TblCollectionHdr.RefNo + " " + _view.LoadingValue.ToString() + " %";

                _view.TblCollectionHdr = _service.CollectionService.ViewCollectionHdr(_view.TblCollectionHdr.RefNo);

                _view.LoadingValue = 20;
                _view.LoadingMessage = "Loading " + _view.TblCollectionHdr.RefNo + " " + _view.LoadingValue.ToString() + " %";

                _ListTblCollectionDtl = new List<TblCollectionDtl>();
                _ListTblCollectionDtl = _service.CollectionService.ViewCollectionDtl(_view.TblCollectionHdr.RefNo);

                this.NewDgvCollection();

                foreach (TblCollectionDtl _row in _ListTblCollectionDtl)
                {
                    _view.DtCollectionDtl.Rows.Add(_row.TrxDate.Date, _row.Remarks, _row.AccountCode, _row.AccountCode, _row.TerritoryCode, _row.DivisionCode, _row.BranchCode, _row.Debit.ToString("N2"), _row.Credit.ToString("N2"), _row.Note);

                    _view.LoadingValue = 20 + (((_ListTblCollectionDtl.IndexOf(_row) + 1) * 80) / _ListTblCollectionDtl.Count);
                    _view.LoadingMessage = "Loading " + _view.TblCollectionHdr.RefNo + " " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading " + _view.TblCollectionHdr.RefNo + " " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpCollection()
        {
            try
            {
                _view.ListqryCollectionView = new List<qryCollectionView>();
                _view.ListqryCollectionView = _service.CollectionService.getCollection();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void ListCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading collection ...";

                _view.ListqryCollectionView = new List<qryCollectionView>();
                _view.ListqryCollectionView = _service.CollectionService.getCollection();

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading collection ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void VoidCollection()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating " + _view.TblCollectionHdr.RefNo + " ...";

                _service.CollectionService.VoidPostedCollection(_view.TblCollectionHdr);

                //if (_view.TblCollectionHdr.Status == "POSTED")
                //{
                //    _service.CollectionService.VoidPostedCollection(_view.TblCollectionHdr.RefNo, _view.TblCollectionHdr.EditUser);
                //}

                //_view.TblCollectionHdr.Status = "VOID";
                //_service.CollectionService.UpdateCollectionStatus(_view.TblCollectionHdr);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating " + _view.TblCollectionHdr.RefNo + " ...";

                this.NotifyInterface(_view.TblCollectionHdr.RefNo + " was successfully voided!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void VoidBatch()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Voiding " + _view.LoadingValue.ToString() + " %";

                foreach (TblCollectionHdr _batch in _view.ListCollectionToBeApprovePost)
                {
                    _service.CollectionService.VoidPostedCollection(_batch);

                    //_batch.Status = "VOID";
                    //_service.CollectionService.UpdateCollectionStatus(_batch);

                    _view.LoadingValue = ((_view.ListCollectionToBeApprovePost.IndexOf(_batch) + 1) * 100) / _view.ListCollectionToBeApprovePost.Count;
                    _view.LoadingMessage = "Voiding " + _batch.RefNo + " " + _view.LoadingValue.ToString() + " %";
                }

                this.NotifyInterface("Void success!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void PostBatch()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Posting " + _view.LoadingValue.ToString() + " %";

                foreach (TblCollectionHdr _batch in _view.ListCollectionToBeApprovePost)
                {
                    _service.CollectionService.PostBatchToGL(_batch);

                    _batch.Status = "POSTED";
                    _service.CollectionService.UpdateCollectionStatus(_batch);

                    _view.LoadingValue = ((_view.ListCollectionToBeApprovePost.IndexOf(_batch) + 1) * 100) / _view.ListCollectionToBeApprovePost.Count;
                    _view.LoadingMessage = "Posting " + _batch.RefNo + " " + _view.LoadingValue.ToString() + " %";
                }

                this.NotifyInterface("Posting success!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void CanDoTask(String Todo)
        {
            try
            {
                switch (Todo.ToUpper())
                {
                    case "VIEW": _view.CanDoTask = _service.CollectionService.CanRead(_view.SelectedRefNo); break;

                    case "EXCEL": _view.CanDoTask = _service.CollectionService.CanUploadExcel(_view.ExcelFile, _view.SelectedTrxWeek); break;

                    case "NEW":
                    case "UPDATE": _view.CanDoTask = _service.CollectionService.CanSave(_view.TblCollectionHdr, _view.DtCollectionDtl, _view.SelectedTrxDate); break;

                    case "EDIT": _view.CanDoTask = _service.CollectionService.CanEdit(_view.SelectedRefNo, _view.TblUser); break;

                    case "VOID": _view.CanDoTask = _service.CollectionService.CanVoid(_view.SelectedRefNo, _view.TblUser, _view.RefCompany.CompanyCode); break;

                    case "POST": _view.CanDoTask = _service.CollectionService.CanPost(_view.TblCollectionHdr.RefNo, _view.TblUser, _view.RefCompany.CompanyCode); break;
                }
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }
    }
}
