using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryBIR_InputTaxReport
    {
        public string PaymentNumber { get; set; }
        public string Purpose { get; set; }
        public DateTime OPDATE { get; set; }
        public string NAMESTR { get; set; }
        public string TIN { get; set; }
        public string ADDR { get; set; }
        public decimal TOTALAMT { get; set; }
        public decimal INPUT { get; set; }
        //public decimal RENT { get; set; }
        public decimal AP { get; set; }
        public decimal WTAX { get; set; }
        public string OPNO { get; set; }
        public string TRANSREF { get; set; }
        public string CVNAME { get; set; }
    }
}
