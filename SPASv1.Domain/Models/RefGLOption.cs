using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefGLOption
    {
        public string TemplateCode { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public string AuditUser { get; set; }
        public DateTime AuditDate { get; set; }
        public string EditUser { get; set; }
        public DateTime EditDate { get; set; }
    }
}
