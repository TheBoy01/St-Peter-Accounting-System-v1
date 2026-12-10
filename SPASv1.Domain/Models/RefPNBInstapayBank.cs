using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefPNBInstapayBank
    {
        public int BankValue { get; set; }

        public string BankCode { get; set; }

        public string BankDesc { get; set; }

        public string ChannelType { get; set; }

        public bool Active { get; set; }
    }
}
