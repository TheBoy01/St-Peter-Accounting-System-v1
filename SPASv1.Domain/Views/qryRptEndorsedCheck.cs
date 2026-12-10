using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryRptEndorsedCheck
    {

        public string Remarks { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PayeeName { get; set; }

        public string PaymentNo { get; set; }

        public string CheckNo { get; set; }

        public decimal CheckAmount { get; set; }

        public DateTime DateCleared { get; set; }

        public string APVNo { get; set; }

        public string FOP { get; set; }

        public string Status { get; set; }

        public string AddtlCVName { get; set; }

    }
}
