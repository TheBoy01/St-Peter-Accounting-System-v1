using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public interface IReport
    {
         string WindowName { get; set; }
         string ReportName { get; set; }
         string SelectionFormula { get; set; }
         DataTable FormulaFields { get; set; }
         DataTable ParameterFields { get; set; }
    }
}
