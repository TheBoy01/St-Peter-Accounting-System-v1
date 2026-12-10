using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using System.Data.SqlClient;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;

namespace SPASv1.Presentation.Presenters
{
    public class LogInPresenter : Notification
    {
        private ILogInView _view;
        private ServiceUnit _service;
        private ICompanyView _viewComp;

        public LogInPresenter(ILogInView View)
        {
            _view = View;
            _service = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public LogInPresenter(ICompanyView View)
        {
            _viewComp = View;
            _service = new ServiceUnit();
            Change += _viewComp.GetMessage;
        }

        public void LogInAccount()
        {
            try
            {
                _view.TblUser = _service.LogInService.LogInAccount(_view.TblUser);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);    
            }
        }

        public void readRefCompanyList()
        {
            try
            {
                _viewComp.RefCompanyList = _service.LogInService.readRefCompanyList();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void readTblPersonList()
        {
            try
            {
                _viewComp.TblPerson = _service.LogInService.readTblPersonList();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void getTblUserPerClient()
        {
            try
            {
                _view.TblUserList = _service.LogInService.getTblUserPerClient();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void setTblUserRemember()
        {
            try
            {
                _service.LogInService.setTblUserRemember(_view.TblUser);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void readTblEmployee()
        {
            try
            {
                _view.TblEmployee = _service.LogInService.readTblEmployee(_view.TblEmployee);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }
    }
}
