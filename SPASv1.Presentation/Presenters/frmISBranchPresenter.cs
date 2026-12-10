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
    public class frmISBranchPresenter
    {
        IfrmISBranchView _IfrmISBranchView;
        private ServiceUnit _ServiceUnit;

        public frmISBranchPresenter(IfrmISBranchView IfrmISBranchView)
        {
            this._IfrmISBranchView = IfrmISBranchView;
            _ServiceUnit = new ServiceUnit();
            Change += IfrmISBranchView.GetMessage;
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
          
        public void GetBranchesList()
        {
            _IfrmISBranchView.qryISBranch_List = _ServiceUnit.GLService.GetISBranchesList();
            _IfrmISBranchView.qryISBranch_Division_List = _ServiceUnit.GLService.GetISDivList();
            _IfrmISBranchView.qryISBranch_Territory_List = _ServiceUnit.GLService.GetISTerritoryList();
        }

        public void CanSelect()
        {
            try
            {
                _IfrmISBranchView.CanSelect = _ServiceUnit.GLService.CanSelectBranch(_IfrmISBranchView.SelectedBranchList);
            }
            catch (Exception e)
            {
                _IfrmISBranchView.CanSelect = false;
                this.NotifyInterface(e.Message, false); 
            }
        }
    }
}
