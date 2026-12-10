using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCMDMAdjustmentRepository : IRepository<TblCMDMAdjustment>
    {
        private AbstractRepository<TblCMDMAdjustment> _AbstractRepository;
        private StringBuilder sb;
        private TblCMDMAdjustment _TblCMDMAdjustment;

        public TblCMDMAdjustmentRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCMDMAdjustment>();
        }

        private String GenerateCMDMNo()
        {
            String YearMonth = DateTime.Now.ToString("'ADJ'yy'-'MM'-'");
            String LatestCMDMNo = String.Empty;

            sb = new StringBuilder();
            sb.Append("SELECT TOP 1 RIGHT(CMDMNo, 6) AS 'NewCMDMNo' FROM [TblCMDMAdjustment] WHERE LEFT(CMDMNo, 9) = '" + YearMonth + "' ORDER BY CMDMNo DESC");

            using (DBContext db = new DBContext())
            {
                LatestCMDMNo = db.Database.SqlQuery<String>(sb.ToString()).FirstOrDefault();
            }

            switch (LatestCMDMNo)
            {
                case null: return YearMonth + "000001";

                default: return YearMonth + (int.Parse(LatestCMDMNo) + 1).ToString().PadLeft(6, '0');
            }
        }

        public TblCMDMAdjustment CreateNewAdj(TblCMDMAdjustment entity)
        {
            entity.CMDMNo = this.GenerateCMDMNo();

            _AbstractRepository.Insert(entity);
            return this.Read(entity.CMDMNo);
        }

        public void SetJVofADJ(TblCMDMAdjustment entity)
        {
            using (DBContext db = new DBContext())
            {
                _TblCMDMAdjustment = db.TblCMDMAdjustment.Where(a => a.CMDMNo == entity.CMDMNo).FirstOrDefault();
                _TblCMDMAdjustment.JVNo = entity.JVNo;

                db.SaveChanges();
            }
        }

        #region IRepository

        public void Create(TblCMDMAdjustment entity)
        {
            throw new NotImplementedException();
        }

        public TblCMDMAdjustment Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblCMDMAdjustment entityNewVal)
        {
            _TblCMDMAdjustment = this.Read(entityNewVal.CMDMNo);

            if (_TblCMDMAdjustment != null)
            {
                entityNewVal.AuditUser = _TblCMDMAdjustment.AuditUser;
                entityNewVal.AuditDate = _TblCMDMAdjustment.AuditDate;

                _AbstractRepository.Update(entityNewVal);
            }
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        #endregion
    }
}
