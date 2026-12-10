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

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefAcctMapSetupRepository : IRepository<RefAcctMapSetupRepository>
    {

        #region Private Member Variables

        private AbstractRepository<RefAcctMapSetupRepository> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public RefAcctMapSetupRepository()
        {
            _AbstractRepository = new AbstractRepository<RefAcctMapSetupRepository>();
        }

        #endregion


        public void Create(RefAcctMapSetupRepository entity)
        {
            throw new NotImplementedException();
        }

        public RefAcctMapSetupRepository Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefAcctMapSetupRepository entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<RefAcctMapSetup> GetAcctMapSetup_List(string ClassID)
        {
            sb = new StringBuilder();
            sb.Append("select * from RefAcctMapSetup where ClassID='"+ClassID+"'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefAcctMapSetup>(sb.ToString()).ToList();
            }
        }

        public List<string> GetDistinctClassIDsForBatchUpload()
        {
            sb = new StringBuilder();
            sb.Append("select distinct ClassID from RefAcctMapSetup");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public string GetCategoryByAcctCodeCLassID(string AccountCode, string Class_ID)
        {
            sb = new StringBuilder();
            sb.Append("select Category from RefAcctMapSetup where AccountCode='" + AccountCode + "' and ClassID='"  + Class_ID +"'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
