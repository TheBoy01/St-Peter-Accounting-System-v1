using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPopPRAPVInfo
    {
        [DisplayName("APV No")]
        public string APVNo { get; set; }

        [DisplayName("APV Date")]
        public DateTime APVDate { get; set; }

        [DisplayName("APV Amount")]
        public decimal APVAmount { get; set; }

        [DisplayName("APV Status")]
        public string APVStatus { get; set; }

        [DisplayName("APV Created By")]
        public string APVAuditUser { get; set; }

        [DisplayName("APV Created on")]
        public DateTime APVAuditDate { get; set; }
    }
}
