using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public class Report
    {
        public string WindowName { get; set; }
        public string ReportName { get; set; }
        public string SelectionFormula { get; set; }
        public DataTable FormulaFields { get; set; }
        public DataTable ParameterFields { get; set; }
    }
}
