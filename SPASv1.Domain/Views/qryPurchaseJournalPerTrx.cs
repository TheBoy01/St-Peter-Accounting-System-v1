using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPurchaseJournalPerTrx
    { 

        public string Date { get; set; }

        [DisplayName("PV No")]
        public string PVNo { get; set; }
        public string Supplier { get; set; }
        public string TIN { get; set; }
        public string Particulars { get; set; }

        [DisplayName("Invoice Amount")]
        public decimal InvoiceAmount { get; set; }
        public decimal NetPurchase { get; set; }
        public decimal VAT { get; set; }
        public decimal EWT { get; set; }
        public decimal Discount { get; set; }

        [DisplayName("Check Amount")]
        public decimal CheckAmount { get; set; } 
    }
}
