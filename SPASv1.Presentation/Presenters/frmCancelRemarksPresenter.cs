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
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Runtime.InteropServices;

namespace SPASv1.Presentation.Presenters
{
    public class frmCancelRemarksPresenter
    {
        IfrmCancelRemarksView _IfrmCancelRemarksView;
        private ServiceUnit _ServiceUnit;

        public frmCancelRemarksPresenter(IfrmCancelRemarksView IfrmCancelRemarksView)
        {
            this._IfrmCancelRemarksView = IfrmCancelRemarksView;
            _ServiceUnit = new ServiceUnit();
            Change += IfrmCancelRemarksView.GetMessage;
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


        public void CreateCancellationRemarks()
        {
            _ServiceUnit.PaymentService.CreateCancellationRemarks(_IfrmCancelRemarksView.TblCancellationRemarks);
        }

        public void CanCreate()
        {
            try
            {
                _IfrmCancelRemarksView.CanCreate = _ServiceUnit.PaymentService.CanCreateRemarks(_IfrmCancelRemarksView.Remarks);
            }
            catch (Exception e)
            {
                _IfrmCancelRemarksView.CanCreate = false;
                this.NotifyInterface(e.Message, false);
            }
        }
    }
}
