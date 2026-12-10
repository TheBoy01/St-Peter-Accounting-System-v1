using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Presenters
{
    public class pnlCustomerPresenter : Notification
    {
        private IpnlCustomer _view;
        private ServiceUnit _service;

        public pnlCustomerPresenter(IpnlCustomer view)
        {
            _view = view;
            _service = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public void LoadAllCustomer()
        {
            try
            {
                _view.ListTblCustomer = new List<TblCustomer>();
                _view.ListTblCustomer = _service.CustomerService.getCustomer();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadVendorEmployee()
        {
            try
            {
                _view.ListTblCustomer = new List<TblCustomer>();
                _view.ListTblCustomer = _service.CustomerService.getVendorEmployee();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadBranch()
        {
            try
            {
                _view.ListRefBranch = new List<RefBranch>();
                _view.ListRefBranch = _service.CustomerService.getBranch();

                _view.ListDepartment = new List<qryAccountCodes>();
                _view.ListDepartment = _service.CustomerService.getDepartment();
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void LoadCustomer()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Loading ...";

                _view.TblCustomer = _service.CustomerService.ReadCustomer(_view.TblCustomer.CustomerID);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Loading ...";

                this.NotifyInterface(String.Empty, true);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void InsertCustomer()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Saving " + _view.LoadingValue.ToString() + " %";

                _view.TblCustomer = _service.CustomerService.InsertNewCustomer(_view.TblCustomer);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Saving " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblCustomer.CustomerID + " was successfully saved!", true);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void EditCustomer()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Updating " + _view.LoadingValue.ToString() + " %";

                _service.CustomerService.UpdateCustomer(_view.TblCustomer);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Updating " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblCustomer.CustomerID + " was successfully updated!", true);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void DeleteCustomer()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Deleting " + _view.LoadingValue.ToString() + " %";

                _service.CustomerService.DeleteCustomer(_view.TblCustomer);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Deleting " + _view.LoadingValue.ToString() + " %";

                this.NotifyInterface(_view.TblCustomer.CustomerID + " was successfully deleted!", true);
            }
            catch (Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        #region Rules

        public void CanDoTask(String Task)
        {
            try
            {
                switch (Task.ToUpper())
                {
                    case "SAVE": _view.CanDoTask = _service.CustomerService.CanSave(_view.TblCustomer); break;

                    case "EDIT": _view.CanDoTask = _service.CustomerService.CanEdit(_view.TblCustomer); break;

                    case "DELETE": _view.CanDoTask = _service.CustomerService.CanDelete(_view.TblCustomer); break;
                }
            }
            catch (Exception ex)
            {
                _view.CanDoTask = false;
                this.NotifyInterface(ex.Message, false);
            }
        }

        #endregion
    }
}
