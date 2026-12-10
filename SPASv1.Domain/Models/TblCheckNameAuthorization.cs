using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblCheckNameAuthorization
    {

        public string AuthNo { get; set; }

        public string RefNo { get; set; }

        public string SourceDoc { get; set; }

        public string OldChequeName { get; set; }

        public string NewChequeName { get; set; }

        public string AuthorizationUser { get; set; }

        public DateTime AuthorizationDate { get; set; }

    }
}
