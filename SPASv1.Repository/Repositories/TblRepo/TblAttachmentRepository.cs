using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblAttachmentRepository : IRepository<TblAttachment>
    {
        private StringBuilder sb;
        private AbstractRepository<TblAttachment> _AbstractRepository;

        public TblAttachmentRepository()
        {
            _AbstractRepository= new AbstractRepository<TblAttachment>();
        }

        public IList<TblAttachment> GetAttachments()
        {
            using (DBContext db = new DBContext())
            {
                return db.TblAttachment.ToList();
            }
        }

        public void RemoveAttachment(String Reference)
        {
            sb = new StringBuilder();
            sb.Append("DELETE FROM TblAttachment WHERE Reference = '" + Reference + "'");

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        #region IRepository

        public void Create(TblAttachment entity)
        {
            if (this.Read(entity.Filename) != null)
            {
                this.Delete(entity.Filename);
            }

            _AbstractRepository.Insert(entity);
        }

        public TblAttachment Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblAttachment entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        #endregion

    }
}
