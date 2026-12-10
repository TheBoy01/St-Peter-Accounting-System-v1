using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Model
{
    public class DBConnectionString
    {
        public string DBDataProvider { get; set; }
        
        public string ServerName { get; set; }
        
        public string DataSource { get; set; }
        
        public string UserID { get; set; }
        
        public string Password { get; set; }
    }
}
