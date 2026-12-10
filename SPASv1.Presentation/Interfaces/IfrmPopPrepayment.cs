using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Interfaces
{
    public interface IfrmPopPrepayment
    { 
        void GetMessage(object sender, ChangeEventArgs e);


        IList<TblChartOfAccountsDepartment> qryDepartmentCOALookUpList { get; set; }
        IList<qryCOALookUp> qryCOALookUpList { get; set; }
        TblPrepaymentExpense TblPrepaymentExpense { set; }

        string SelectedAPVNo { get; }

    }
}
