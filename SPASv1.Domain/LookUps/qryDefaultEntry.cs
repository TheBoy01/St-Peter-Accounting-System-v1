using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.LookUps
{
    public class qryDefaultEntry
    {
        [DisplayName("Default Code")]
        public string DfltCode { get; set; }

        [DisplayName("CMDM Type")]
        public string CMDMType { get; set; }

        [DisplayName("Description")]
        public string DfltDesc { get; set; }
    }
}
