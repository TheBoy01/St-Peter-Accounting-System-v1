using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class PayOutAccountVerificationDto
    {
        public string ReferenceNo { get; set; }
        public string LPANo { get; set; }
        public string RequestCode { get; set; }
        public string ForwarderState { get; set; }
    }
}
