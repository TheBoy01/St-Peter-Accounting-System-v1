using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;


namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefCompanyMainRepository
    {
        private SPASDbContext _compContext;
        StringBuilder sb;

        public RefCompanyMainRepository()
        { 
            
        }

        public string GetDeptCodeByCompanyCode(string CompanyCode)
        {
            sb = new StringBuilder();
            sb.Append("Select MainDeptCode  from RefCompanyMain where CompanyCode='" + CompanyCode + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetCompanyCodeByName(string _VendorName)
        {
            sb = new StringBuilder();
            sb.Append("Select CompanyCode  from RefCompanyMain where CompanyName='" + _VendorName + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
