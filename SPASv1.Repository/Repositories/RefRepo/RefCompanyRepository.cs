using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories
{
    public class RefCompanyRepository
    {
        private SPASDbContext _compContext;
        StringBuilder sb;

        public RefCompanyRepository()
        {
        }   

        public IList<RefCompany> readRefCompanyList()
        {
            using (_compContext = new SPASDbContext())
            {
                var qry = _compContext.RefCompany.Where(a => a.Active == true).ToList();
                return qry;
            }
        }

        public TblPerson readTblPersonList()
        {
            using (_compContext = new SPASDbContext())
            {
                var qry = _compContext.TblPerson.Where(a => a.PersonName == _compContext.Database.Connection.Database).SingleOrDefault();
                return qry;
            }
        }


        public string GetCompanyCodeByName(string _VendorName)
        {
            //sb = new StringBuilder();
            //sb.Append("Select CompanyCode  from RefCompany where UPPER(CompanyName)=UPPER('" + _VendorName + "') and CompanyClass='CH'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.RefCompany.Where(a => a.CompanyName.ToUpper().Equals(_VendorName.ToUpper()) && a.CompanyClass.ToUpper().Equals("CH")).Select(a => a.CompanyCode).FirstOrDefault();
            }
        }

        public string CheckChapelCompany(string CompanyCode)
        {
            sb = new StringBuilder();
            sb.Append("select CompanyName From RefCompany where CompanyClass='CH' and Active=1 and CompanyCode='" + CompanyCode + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
