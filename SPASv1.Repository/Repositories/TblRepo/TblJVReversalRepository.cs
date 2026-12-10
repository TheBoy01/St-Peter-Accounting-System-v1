using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblJVReversalRepository : IRepository<TblJVReversal>
    {
        private AbstractRepository<TblJVReversal> _AbstractRepository;
        private TblJVReversal _TblJVReversal;
        private StringBuilder _sb;

        public TblJVReversalRepository()
        {
            _AbstractRepository = new AbstractRepository<TblJVReversal>();
        }

        public Boolean isReverseEntry(String JVNo)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM TblJVReversal WHERE ReverseID = '" + JVNo + "'");

            using (DBContext db = new DBContext())
            {
                if (db.Database.SqlQuery<TblJVReversal>(_sb.ToString()).ToList().Count() > 0)
                {
                    return true;
                }
            }

            return false;
        }

        public void CreateReversalEntry(String JVNo)
        {
            _TblJVReversal = new TblJVReversal();

            using (DBContext db = new DBContext())
            {
                _TblJVReversal = this.Read(JVNo);

                if (_TblJVReversal != null && _TblJVReversal.Schedule.Date == DateTime.Now.Date)
                {
                    _sb = new StringBuilder();
                    _sb.Append("sp_CreateReversalEntry '" + JVNo + "'");

                    db.Database.ExecuteSqlCommand(_sb.ToString());
                }
            }
        }

        public void Create(TblJVReversal entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblJVReversal Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblJVReversal entityNewVal)
        {
            _TblJVReversal = this.Read(entityNewVal.JVNo);

            if (_TblJVReversal != null)
            {
                _AbstractRepository.Update(entityNewVal);
            }
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }
    }
}
