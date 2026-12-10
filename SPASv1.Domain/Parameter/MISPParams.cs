using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Parameter
{
    public class MISPParams
    {

        public string CheckName { get; set; }
        public DateTime CheckDate { get; set; }
        public int CheckedRows { get; set; }
        public bool InvalidClassIDAndFOP { get; set; }
        public bool InvalidFOPinGrid { get; set; }
    }
}
