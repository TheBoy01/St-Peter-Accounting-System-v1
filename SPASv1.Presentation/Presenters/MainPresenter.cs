using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Presenters
{
    public class MainPresenter : Notification
    {
        private ICompanyView _view;
        private ServiceUnit _service;

        public MainPresenter(ICompanyView view)
        {
            _view = view;
            _service = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public void readRefCompanyList()
        {
            try
            {
                _view.RefCompanyList = _service.LogInService.readRefCompanyList();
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
                _view.TblPerson = _service.LogInService.readTblPersonList();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadDashboard()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading Dashboard 0 %";

                _view.ListDashboardToday = new List<qryDashboard>();
                _view.ListDashboardToday = _service.LogInService.getTransactionsToday(_view.TblUser.EmpCode);
                _view.LoadingValue = 25;
                _view.LoadingMessage = "Loading Dashboard 25 %";

                _view.ListDashboardForPosting = new List<qryDashboard>();
                _view.ListDashboardForPosting = _service.LogInService.getForPosting(_view.TblUser.EmpCode);
                _view.LoadingValue = 50;
                _view.LoadingMessage = "Loading Dashboard 50 %";

                _view.ListForProcess = new List<qryDashboard>();
                _view.ListForProcess = _service.LogInService.getForProcess(_view.TblUser.EmpCode);
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading Dashboard 100 %";
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading Dashboard 100 %";
            }
        }

        public void LoadTransactions()
        {
            try
            {
                _view.ListTransactions = new List<vwDashboard>();
                _view.ListTransactions = _service.LogInService.getTransactions(_view.TransactionRefType);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GetUserAccessByEmpCode()
        {
            _view.UserListModules = _service.LogInService.GetUserAccessByEmpCode(_view.TblUser.EmpCode,_view.RefSelectedCompany.CompanyCode);
        }

        public void UpdatePassword()
        {
            try
            {
                _service.LogInService.UpdateUserPass(_view.TblUser, _view.DesiredPass);
                this.NotifyInterface("Password was successfully updated!", true);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void readCompanyAccessByEmpCode()
        {
            _view.TblCompanyAccess = _service.LogInService.readCompanyAccessByEmpCode(_view.TblUser.EmpCode);
        }

        public void readDashboardAccess()
        {
            _view.TblDashboardAccess = _service.LogInService.readDashboardAccess();
        }
    }
}
