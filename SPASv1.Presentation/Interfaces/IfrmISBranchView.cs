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
    public interface IfrmISBranchView
    {
        void GetMessage(object sender, ChangeEventArgs e);

        IList<qryISBranch> qryISBranch_List { set; }
        IList<qryISBranch_Division> qryISBranch_Division_List { set; }
        IList<qryISBranch_Territory> qryISBranch_Territory_List { set; }
        bool CanSelect { get; set; }
        List<qryISBranch> SelectedBranchList { get; }
    }
}
