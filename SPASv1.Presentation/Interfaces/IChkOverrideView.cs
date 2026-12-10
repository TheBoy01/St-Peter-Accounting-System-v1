using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Data;
namespace SPASv1.Presentation.Interfaces
{
    public interface IChkOverrideView
    {
        void GetMessage(object sender, ChangeEventArgs e);
        qryChkOverrideCriteria qryChkOverrideCriteria { get; }
        TblChkHistory TblChkHistory { get; }
        string LoadingMessage { set; }
        int LoadingValue { get; set; }
        bool CanCreate {  set; }
    }
}
