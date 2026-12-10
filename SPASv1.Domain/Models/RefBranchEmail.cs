using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefBranchEmail
    {
        public string BranchCode { get; set; }

        public string Email { get; set; }

        public string BM { get; set; }

        public string RM { get; set; }

        public string TVP { get; set; }

        public string EVP { get; set; }

        public string Name { get; set; }

        public string RMName { get; set; }

        public string TVPName { get; set; }

        public bool Active { get; set; }

    }
}
