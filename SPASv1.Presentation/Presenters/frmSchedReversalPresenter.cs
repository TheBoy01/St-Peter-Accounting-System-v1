using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;

namespace SPASv1.Presentation.Presenters
{
    public class frmSchedReversalPresenter : Notification
    {
        private IfrmSchedReversal _view;
        private ServiceUnit _serviceUnit;

        public frmSchedReversalPresenter(IfrmSchedReversal view)
        {
            _view = view;
            _serviceUnit = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public void LoadScheduleReversal()
        {
            try
            {
                _view.TblJVReversal = _serviceUnit.JVService.LoadJVReversal(_view.TblJVReversal.JVNo);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void SetScheduleReversal()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Scheduling date of reversal ...";

                _serviceUnit.JVService.SetScheduleReversal(_view.TblJVReversal);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Scheduling date of reversal " + _view.LoadingValue.ToString() + " %";

                //_serviceUnit.JVService.CheckReversalSchedule(_view.TblJVReversal.JVNo);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Scheduling date of reversal " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface("Reversing of entries was successfully scheduled!", true);
            }
            catch(Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void UpdateScheduleReversal()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating date of reversal ...";

                _serviceUnit.JVService.UpdateScheduleReversal(_view.TblJVReversal);

                _view.LoadingValue = 50;
                _view.LoadingMessage = "Updating date of reversal " + _view.LoadingValue.ToString() + " %";

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating date of reversal " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface("Reversing of entries was successfully scheduled!", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "ERROR";

                this.NotifyInterface(ex.Message, false);
            }
        }
    }
}
