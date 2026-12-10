using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefGLSourceTypeRepository
    {
        private StringBuilder _sb;

        public RefGLSourceTypeRepository()
        {
        }

        public IList<RefGLSourceType> GetRefGLSourceType()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM [RefGLSourceType] ORDER BY Description ASC");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<RefGLSourceType>(_sb.ToString()).ToList();
            }
        }
    }
}
