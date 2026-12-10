using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryTotalBatches
    {
        public string BatchName { get; set; }
        public int TotalBatch { get; set; }
        public DateTime EndorsedDate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
