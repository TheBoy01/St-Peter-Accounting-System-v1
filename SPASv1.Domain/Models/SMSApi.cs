using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class SMSApi
    {
        public string username { get; set; }
        public string stpeter { get; set; }
        public string password { get; set; }
        public string msisdn { get; set; }
        public string content { get; set; }
        public string shortcode_mask { get; set; }
        public string rcvd_transid { get; set; }
        public bool is_intl { get; set; }
    }
}
