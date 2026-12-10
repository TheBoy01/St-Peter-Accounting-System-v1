using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPopPRAuthInfo
    {
        public string PRNo { get; set; }
        public DateTime PRDate { get; set; }
        public decimal PRAmount { get; set; }
        public string RequestedBy { get; set; }
        public string AuthBy { get; set; }
        public DateTime AuthDate { get; set; }
    }
}
