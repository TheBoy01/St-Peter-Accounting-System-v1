using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefCMDMTypeRepository : IRepository<RefCMDMType>
    {
        private StringBuilder _sb;

        public RefCMDMTypeRepository()
        {
        }

        #region IRepository

        public void Create(RefCMDMType entity)
        {
            throw new NotImplementedException();
        }

        public RefCMDMType Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefCMDMType entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

        public IList<RefCMDMType> getCMDMType()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM [RefCMDMType] ORDER BY CMDMType ASC");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<RefCMDMType>(_sb.ToString()).ToList();
            }
        }

        public IList<String> getTagType()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT TagType FROM [RefTagType]");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<String>(_sb.ToString()).ToList();
            }
        }

        public IList<String> getBatchID(String TagType)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT DISTINCT BatchNo FROM [vw_GetSPAS_CMDMCLI_View] WHERE TagType = '" + TagType + "'");

            using (SPLPIS2DbContext db = new SPLPIS2DbContext())
            {
                return db.Database.SqlQuery<String>(_sb.ToString()).ToList();
            }
        }
    }
}
