using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class vw_CMDMHistory
    {
        public String CMDMNo { get; set; }
        public String CMDMTypeID { get; set; }
        public String CMDMType { get; set; }
        public DateTime TransactionDate { get; set; }
        public String Reference { get; set; }
        public String Remarks { get; set; }
        public String AccountNo { get; set; }
        public String EmpID { get; set; }
        public String EmpName { get; set; }
        public String TerritoryCode { get; set; }
        public String RegionCode { get; set; }
        public String BranchCode { get; set; }
        public String AdvancesType { get; set; }
        public String Settlement { get; set; }
        public String Match { get; set; }
        public Decimal Amount { get; set; }
        public Decimal HandlingFee { get; set; }
        public String Author { get; set; }
        public String AuthorName { get; set; }
        public DateTime AuditDate { get; set; }
        public String HistoryID { get; set; }
        public String Status { get; set; }
        public int Sort { get; set; }
        public String Editor { get; set; }
        public String EditorName { get; set; }
        public DateTime EditDate { get; set; }
    }
}
