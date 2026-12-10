using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefGroupAccountRepository
    {
        private AbstractRepository<RefGroupAccount> _AbstractRepository;

        public RefGroupAccountRepository()
        {
            _AbstractRepository = new AbstractRepository<RefGroupAccount>();
        }

        public IList<RefGroupAccountType> GetRefGroupAccountType()
        {
            using (DBContext db = new DBContext())
            {
                return db.RefGroupAccountType.ToList();
            }
        }

        public IList<vw_GroupAccount> GetListViewGroupAccount()
        {
            using (DBContext db = new DBContext())
            {
                return db.vw_GroupAccount.ToList();
            }
        }

        public IList<RefGroupAccount> ListRefGroupAccount()
        {
            using (DBContext db = new DBContext())
            {
                return _AbstractRepository.GetTEntity();
            }
        }

        public RefGroupAccount GetRefGroupAccount(RefGroupAccount entity)
        {
            using (DBContext db = new DBContext())
            {
                return _AbstractRepository.GetByCompositeID(entity.GrpCode, entity.GrpType);
            }
        }

        public void InsertGroupAccount(RefGroupAccount entity)
        {
            using (DBContext db = new DBContext())
            {
                _AbstractRepository.Insert(entity);
            }
        }

        public void UpdateGroupAccount(RefGroupAccount entity)
        {
            using (DBContext db = new DBContext())
            {
                _AbstractRepository.Update(entity);
            }
        }

        public void DeleteGroupAccount(RefGroupAccount entity)
        {
            using (DBContext db = new DBContext())
            {
                db.RefGroupAccount.Remove(db.RefGroupAccount.Where(a => a.GrpCode == entity.GrpCode && a.GrpType == entity.GrpType).FirstOrDefault());
                db.SaveChanges();
            }
        }
    }
}
