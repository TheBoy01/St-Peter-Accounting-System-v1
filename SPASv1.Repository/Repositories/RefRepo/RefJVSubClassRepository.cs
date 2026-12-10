using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefJVSubClassRepository :IRepository<RefJVSubClass>
    {
        private StringBuilder _sb;

        public RefJVSubClassRepository()
        {
        }

        #region IRepository

        public void Create(RefJVSubClass entity)
        {
            throw new NotImplementedException();
        }

        public RefJVSubClass Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefJVSubClass entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

        public IList<RefJVSubClass> getJVSubClass()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM [RefJVSubClass]");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<RefJVSubClass>(_sb.ToString()).ToList();
            }
        }
    }
}
