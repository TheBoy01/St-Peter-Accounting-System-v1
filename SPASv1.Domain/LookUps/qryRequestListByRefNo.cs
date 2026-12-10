using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.LookUps
{
    public class qryRequestListByRefNo
    {
        [DisplayName("Reference")]
        public string Reference { get; set; }

        [DisplayName("Reference No")]
        public string RefNo { get; set; }

        [DisplayName("Class ID")]
        public string RequestDesc { get; set; }

        [DisplayName("APV Type")]
        public string SourceDoc { get; set; }

        [DisplayName("Username")]
        public string FirstName { get; set; }

        [DisplayName("Authorize")]
        public bool IsAuthorized { get; set; }

        [DisplayName("Authorize Date")]
        public DateTime AuthorizedDate { get; set; }

        [DisplayName("Authorize By")]
        public string AuthorizedBy { get; set; }

        [DisplayName("Reason")]
        public string Reason { get; set; }

        [DisplayName("Total Amount")]
        public decimal AmountDue { get; set; }
    }
}
