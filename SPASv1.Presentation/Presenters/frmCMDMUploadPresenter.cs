using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.LookUps;
using System.Data;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Presenters
{
    public class frmCMDMUploadPresenter : Notification
    {
        private IfrmCMDMUpload _view;
        private ServiceUnit _serviceUnit;
        private TblCMDM _TblCMDM;
        private qryAccountCodes _AccCode;
        private TblEntry _TblEntry;

        public frmCMDMUploadPresenter(IfrmCMDMUpload view)
        {
            _view = view;
            _serviceUnit = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public void LoadReferences()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                //_view.ListRefType = _serviceUnit.CMDMService.getCMDMType().Where(a => a.CMDMTypeID != "BNK").ToList();

                _view.LoadingValue = 20;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                _view.ListRefBranchAcc = _serviceUnit.CMDMService.getAccountCodes();
                _view.ListRefCustomer = _serviceUnit.CMDMService.getCustomerLookUp();

                _view.LoadingValue = 40;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                _view.ListRefAdvances = _serviceUnit.CMDMService.getAdvancesType();

                _view.LoadingValue = 60;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                _view.ListRefSettlement = _serviceUnit.CMDMService.getSettlementOptions();

                _view.LoadingValue = 80;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                _view.ListRefMatch = _serviceUnit.CMDMService.getMatchSource();

                _view.LoadingValue = 90;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                _view.ListRefCOA = _serviceUnit.CMDMService.getChartOfAccounts();

                _view.LoadingValue = 99;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
        }

        public void UploadExcel()
        {
            try
            {
                this.LoadReferences();
                
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Opening file " + _view.LoadingValue.ToString() + " %";

                _view.ListHeader = _serviceUnit.CMDMService.UploadCMDM(_view.Filename);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Opening file " + _view.LoadingValue.ToString() + " %";

                _view.ListEntry = _serviceUnit.CMDMService.getUploadEntry(_view.Filename, _view.ListHeader);
                 
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Opening file " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
        }

        public void SaveUpload()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Saving CMDM ...";

                foreach (DataRow _hdr in _view.DtHeader.Rows)
                {
                    _TblCMDM = new TblCMDM
                    {
                        CMDMType = _hdr["CMDMType"].ToString(),
                        TransactionDate = Convert.ToDateTime(_hdr["TransactionDate"].ToString()),
                        Reference = _hdr["ReferenceNo"].ToString(),
                        Remarks = _hdr["Remarks"].ToString(),
                        EmpID = _hdr["CustomerID"].ToString(),
                        EmpName = _serviceUnit.CMDMService.getCustomerLookUp().Where(a => a.CustomerID == _hdr["CustomerID"].ToString()).Select(a => a.FullName).FirstOrDefault(),
                        TerritoryCode = _hdr["TerritoryCode"].ToString(),
                        RegionCode = _hdr["RegionCode"].ToString(),
                        BranchCode = _hdr["BranchCode"].ToString(),
                        AdvancesType = _hdr["AdvancesType"].ToString(),
                        Settlement = _hdr["Settlement"].ToString(),
                        Amount = Convert.ToDecimal(_hdr["Amount"].ToString()),
                        HandlingFee = Convert.ToDecimal(_hdr["HandlingFee"].ToString()),
                        AuditDate = DateTime.Now,
                        AuditUser = _view.AuditUser,
                        EditDate = DateTime.Now,
                        EditUser = _view.AuditUser
                    };

                    _TblCMDM = _serviceUnit.CMDMService.CreateNewCMDM(_TblCMDM);
                    _hdr["CMDMNo"] = _TblCMDM.CMDMNo;

                    _view.DtEntry.AsEnumerable().Where(a => a["ReferenceNo"].ToString() == _hdr["ReferenceNo"].ToString()).ToList().ForEach(b => { b["CMDMNo"] = _hdr["CMDMNo"]; });

                    foreach (DataRow _entry in _view.DtEntry.AsEnumerable().Where(a => a["CMDMNo"].ToString() == _TblCMDM.CMDMNo))
                    {
                        _AccCode = new qryAccountCodes();
                        _AccCode = _serviceUnit.CMDMService.getAccountCodes().Where(a => a.DeptAcc == _entry["BranchCode"].ToString()).FirstOrDefault();

                        _TblEntry = new TblEntry
                        {
                            Reference = _entry["CMDMNo"].ToString(),
                            AccountCode = _entry["AccountCode"].ToString(),
                            AccountDesc = _serviceUnit.CMDMService.getChartOfAccounts().Where(a => a.AccountCode == _entry["AccountCode"].ToString()).Select(a => a.AccountDesc).FirstOrDefault(),
                            BranchCode = _entry["BranchCode"].ToString(),
                            RegionCode = _AccCode.DivisionAcc,
                            TerritoryCode = _AccCode.TerritoryAcc,
                            Debit = Convert.ToDecimal(_entry["Debit"].ToString()),
                            Credit = Convert.ToDecimal(_entry["Credit"].ToString()),
                            AuditUser = _view.AuditUser,
                            AuditDate = DateTime.Now,
                            EditUser = _view.AuditUser,
                            EditDate = DateTime.Now
                        };

                        _serviceUnit.CMDMService.SaveCMDMEntry(_TblEntry);
                    }

                    _view.LoadingValue = (((_view.DtHeader.Rows.IndexOf(_hdr) + 1) * 100) / _view.DtHeader.Rows.Count);
                    _view.LoadingMessage = "Saving CMDM " + _view.LoadingValue.ToString() + " %";
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Saving CMDM" + _view.LoadingValue.ToString() + " %";
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message.ToString(), false);
            }
        }

        #region Rules

        public void CanDoTask(String Task)
        {
            try
            {
                switch (Task.ToUpper())
                {
                    case "UPLOAD": _view.CanDoTask = _serviceUnit.CMDMService.CanUploadExcel(_view.Filename); break;

                    case "SAVE":

                        _view.DtHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Amount"].ToString())).ToList().ForEach(b => { b["Amount"] = 0; });
                        _view.DtHeader.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["HandlingFee"].ToString())).ToList().ForEach(b => { b["HandlingFee"] = 0; });
                        _view.DtEntry.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Debit"].ToString())).ToList().ForEach(b => { b["Debit"] = 0; });
                        _view.DtEntry.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Credit"].ToString())).ToList().ForEach(b => { b["Credit"] = 0; });

                        _view.CanDoTask = _serviceUnit.CMDMService.CanSaveUpload(_view.DtHeader, _view.DtEntry); break;
                }
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message.ToString(), false);
            }
        }

        #endregion
    }
}
