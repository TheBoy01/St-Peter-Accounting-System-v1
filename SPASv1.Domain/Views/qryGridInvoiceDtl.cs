using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryGridInvoiceDtl
    {

        public  qryGridInvoiceDtl()
        {
            AccountCode = string.Empty;
            AccountDesc = string.Empty;
            Note = string.Empty;
            DepartmentCode = string.Empty;
            DivisionCode = string.Empty;
            TerritoryCode = string.Empty;
            Debit = 0.00M;
            Credit = 0.00M;
        }

        //[Required]
        public string AccountCode { get; set; }

        //[Required]
        public string AccountDesc { get; set; }

        //[Required]
        public string DepartmentCode { get; set; }

        //[Required]
        public string DivisionCode { get; set; }

        //[Required]
        public string TerritoryCode { get; set; }

        //[Required]
        [DataType(DataType.Currency)]
        public decimal Debit { get; set; }

        //[Required]
        [DataType(DataType.Currency)]
        public decimal Credit { get; set; }

        public string Note { get; set; }

    }
}
