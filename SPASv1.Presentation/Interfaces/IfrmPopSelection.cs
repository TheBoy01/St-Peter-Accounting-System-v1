using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public interface IfrmPopSelection
    {
        void GetMessage(object sender, ChangeEventArgs e);
        DataTable DtGLOutput { get; set; }
        DataTable DtCOA { set; }
        DataTable DtJournalType { set; }
        DataTable DtTerritoryCode { set; }
        DataTable DtDivisionCode { set; }
        DataTable DtDepartmentCode { set; }

        IList<String> TerritoryFilter { get; }
        IList<String> DivisionFilter { get; }
    }
}
