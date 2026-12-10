using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.LookUps
{
    public class qryDeptSegment
    {
        [DisplayName("Department Code")]
        public string DeptCode { get; set; }

        [DisplayName("Department Description")]
        public string DeptDesc { get; set; }

        [DisplayName("Division Code")]
        public string DivCode { get; set; }

        [DisplayName("Division Description")]
        public string DivDesc { get; set; }

        [DisplayName("Territory Code")]
        public string TerCode { get; set; }

        [DisplayName("Territory Description")]
        public string TerDesc { get; set; }

    }
}
