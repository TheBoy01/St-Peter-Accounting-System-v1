using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Presenters
{
    public class frmSetEntryPresenter : Notification
    {
        private IfrmSetEntry _view;
        private ServiceUnit _serviceUnit;

        public frmSetEntryPresenter(IfrmSetEntry view)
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

                _view.ListRefCMDMType = new List<RefCMDMType>();
                _view.ListRefCMDMType = _serviceUnit.CMDMService.getCMDMType();

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                _view.ListRefCOA = new List<TblChartOfAccounts>();
                _view.ListRefCOA = _serviceUnit.CMDMService.getChartOfAccounts();

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading References " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LookUpDefaultEntry()
        {
            try
            {
                _view.ListqryDefaultEntry = new List<qryDefaultEntry>();
                _view.ListqryDefaultEntry = _serviceUnit.CMDMService.getLookUpEntry();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadSelectedEntry()
        {
            _view.LoadingValue = 0;
            _view.LoadingMessage = "Loading Entry " + _view.LoadingValue.ToString() + " %";
            
            IList<TblDefaultEntry> _SelectedEntry = new List<TblDefaultEntry>();
            _SelectedEntry = _serviceUnit.CMDMService.getSelectedDefaultEntry(_view.SelectedEntryCode);

            _view.DebitEntry = new TblDefaultEntry();
            _view.DebitEntry = _SelectedEntry.Where(a => a.DCMarker.ToUpper() == "D").FirstOrDefault();

            _view.LoadingValue = 50;
            _view.LoadingMessage = "Loading Entry " + _view.LoadingValue.ToString() + " %";

            _view.CreditEntry = new TblDefaultEntry();
            _view.CreditEntry = _SelectedEntry.Where(a => a.DCMarker.ToUpper() == "C").FirstOrDefault();

            if (_SelectedEntry.Where(a => a.DCMarker.ToUpper() == "HF").Count() > 0)
            {
                _view.hasHF = true;
                _view.HFEntry = new TblDefaultEntry();
                _view.HFEntry = _SelectedEntry.Where(a => a.DCMarker.ToUpper() == "HF").FirstOrDefault();
            }
            else
            {
                _view.hasHF = false;
            }

            _view.LoadingValue = 100;
            _view.LoadingMessage = "Loading Entry " + _view.LoadingValue.ToString() + " %";
        }

        public void NewDefaultEntry()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Saving Entry " + _view.LoadingValue.ToString() + " %";

                _view.SelectedEntryCode = String.Empty;
                _view.SelectedEntryCode = _serviceUnit.CMDMService.GenerateDefaultEntryCode(_view.DebitEntry.CMDMType);

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Saving Entry " + _view.LoadingValue.ToString() + " %";

                _view.DebitEntry.DfltCode = _view.SelectedEntryCode;
                _serviceUnit.CMDMService.InsertDefaultEntry(_view.DebitEntry);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Saving Entry " + _view.LoadingValue.ToString() + " %";

                _view.CreditEntry.DfltCode = _view.SelectedEntryCode;
                _serviceUnit.CMDMService.InsertDefaultEntry(_view.CreditEntry);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Saving Entry " + _view.LoadingValue.ToString() + " %";

                if (_view.hasHF)
                {
                    _view.HFEntry.DfltCode = _view.SelectedEntryCode;
                    _serviceUnit.CMDMService.InsertDefaultEntry(_view.HFEntry);
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Saving Entry " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.SelectedEntryCode + " was succesfully saved!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void UpdateDefaultEntry()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating Entry " + _view.LoadingValue.ToString() + " %";

                _serviceUnit.CMDMService.UpdateDefaultEntry(_view.DebitEntry);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Updating Entry " + _view.LoadingValue.ToString() + " %";

                _serviceUnit.CMDMService.UpdateDefaultEntry(_view.CreditEntry);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Updating Entry " + _view.LoadingValue.ToString() + " %";

                if (_view.hasHF)
                {
                    _serviceUnit.CMDMService.UpdateDefaultEntry(_view.HFEntry);
                }
                else
                {
                    _serviceUnit.CMDMService.RemoveHFDefaultEntry(_view.SelectedEntryCode);
                }

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating Entry " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.SelectedEntryCode + " was succesfully updated!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void DeleteDefaultEntry()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Deleting Entry " + _view.LoadingValue.ToString() + " %";

                _serviceUnit.CMDMService.DeleteDefaultEntry(_view.SelectedEntryCode);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Deleting Entry " + _view.LoadingValue.ToString() + " %";
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }
    }
}
