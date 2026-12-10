using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using Microsoft.VisualBasic;
using System.IO;

namespace SPASv1.Presentation.Presenters
{
    public class ChkOverridePresenter
    {
        IChkOverrideView _IChkOverrideView;
        private ServiceUnit _ServiceUnit;

        public ChkOverridePresenter(IChkOverrideView IChkOverrideView)
        {
            this._IChkOverrideView = IChkOverrideView;
            _ServiceUnit = new ServiceUnit();
            Change += IChkOverrideView.GetMessage;
        }

        private event EventHandler<ChangeEventArgs> Change;

        private void OnChange(ChangeEventArgs e)
        {
            if (Change != null)
            {
                Change(this, e);
            }
        }

        private void NotifyInterface(string message, bool success)
        {
            OnChange(new ChangeEventArgs { Message = message, Success = success });
        }

        public void CanSaveChkHistory()
        {
            try
            {
                _IChkOverrideView.CanCreate = _ServiceUnit.PaymentService.CanUpdateChk(_IChkOverrideView.TblChkHistory);
            }
            catch (Exception e)
            {
                _IChkOverrideView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }
        
        public void SaveChkHistory()
        {
            _ServiceUnit.PaymentService.CreateChkHistory(_IChkOverrideView.TblChkHistory);
        }

    }
}
