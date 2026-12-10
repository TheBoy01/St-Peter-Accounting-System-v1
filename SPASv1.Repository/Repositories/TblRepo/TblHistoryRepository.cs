using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;
using System.Data.Entity.Infrastructure;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblHistoryRepository : IRepository<TblHistory>
    {
        private StringBuilder _sb;
        private AbstractRepository<TblHistory> _AbstractRepository;

        public TblHistoryRepository()
        {
            _AbstractRepository = new AbstractRepository<TblHistory>();
        }

        public IList<vw_JVHistory> GetJVHistory(String JVNo)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM vw_JVHistory WHERE JVNo = '" + JVNo + "' ORDER BY AuditDate");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<vw_JVHistory>(_sb.ToString()).ToList();
            }
        }

        public IList<vw_CMDMHistory> GetCMDMHistory(String CMDMNo)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM vw_CMDMHistory WHERE CMDMNo = '" +CMDMNo+"' ORDER BY EditDate");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<vw_CMDMHistory>(_sb.ToString()).ToList();
            }
        }

        public void Create(TblHistory entity)
        {
            using (DBContext db = new DBContext())
            {
                _sb = new StringBuilder();
                _sb.Append("sp_CreateHistory '" + entity.ReferenceNo + "', '" + entity.ReferenceType + "', '" + entity.Status + "', '" + entity.AuditUser + "'");

                var objectContext = (db as IObjectContextAdapter).ObjectContext;
                objectContext.CommandTimeout = 0;
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        public void CreateHistoryUsingSP(string IdNo, string TrxType, string Status, string EmpCode)
        {
              bool _Created = false;

              while (!_Created)
              {
                  try
                  {
                      _sb = new StringBuilder();
                      _sb.Append("exec sp_CreateHistory '" + IdNo + "','" + TrxType + "','" + Status + "','" + EmpCode + "'");
                      using (var _context = new DBContext())
                      {
                          var objectContext = (_context as IObjectContextAdapter).ObjectContext;
                          objectContext.CommandTimeout = 0;
                          _context.Database.ExecuteSqlCommand(_sb.ToString());
                      }
                      _Created = true;
                  }
                  catch (Exception ex)
                  {
                      if (ex.Message.Contains("Violation of PRIMARY KEY"))
                      {
                          continue;
                      }
                      if (ex.InnerException.InnerException.Message.Contains("Violation of PRIMARY KEY") || ex.Message.Contains("Violation of PRIMARY KEY"))
                      {
                          continue;
                      }
                      throw new Exception("History Error: " + ex.ToString());
                  }
              }
        }

        public TblHistory Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblHistory entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
