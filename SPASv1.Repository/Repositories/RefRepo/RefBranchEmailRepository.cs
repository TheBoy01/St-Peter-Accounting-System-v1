using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefBranchEmailRepository : IRepository<RefBranchEmail>
    {

         #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<RefBranchEmail> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public RefBranchEmailRepository()
        {
            _AbstractRepository = new AbstractRepository<RefBranchEmail>();
        }

        #endregion
         
        public void Create(RefBranchEmail entity)
        {
            throw new NotImplementedException();
        }

        public RefBranchEmail Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefBranchEmail entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public List<string> GetEmailListByBranchCode(string BranchCode)
        {
            sb = new StringBuilder();
            sb.Append("select Email from RefBranchEmail where BranchCode='" + BranchCode + "' and Active=1");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public string GetEmailByBranchCode(string BranchCode)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 Email from RefBranchEmail where BranchCode='" + BranchCode + "' and Active=1");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetBMNameByBranchCode(string BranchCode)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 Name from RefBranchEmail where BranchCode='" + BranchCode + "' and Active=1");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

      
    }
}
