using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;
using SPASv1.Domain.LookUps;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblJournalVoucherRepository : IRepository<TblJournalVoucher>
    {
        private StringBuilder _sb;
        private AbstractRepository<TblJournalVoucher> _AbstractRepository;
        private TblJournalVoucher _TblJournalVoucher;

        public TblJournalVoucherRepository()
        {
            _AbstractRepository = new AbstractRepository<TblJournalVoucher>();
        }

        public IList<qryUserFilter> GetJVUsers()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT DISTINCT A.AuditUser AS 'EmpCode', CONCAT(B.FirstName, ' ', SUBSTRING(B.LastName, 1, 1), '.') AS 'DisplayName' ");
            _sb.Append("FROM TblJournalVoucher A ");
            _sb.Append("INNER JOIN SPAS.dbo.TblEmployee B ");
            _sb.Append("ON A.AuditUser = B.EmpCode ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryUserFilter>(_sb.ToString()).OrderBy(a => a.DisplayName).ToList();
            }
        }

        private String GenerateJVNo()
        {
            String LatestJVNo = String.Empty;

            _sb = new StringBuilder();
            //_sb.Append("SELECT TOP 1 JVNo FROM [TblJournalVoucher] ORDER BY JVNo DESC");
            _sb.Append("SELECT TOP 1 FORMAT(CONVERT(INT, ISNULL(JVNo, 0)) + 1, '0000000000') FROM [TblJournalVoucher] ORDER BY JVNo DESC");

            using (DBContext db = new DBContext())
            {
                LatestJVNo = db.Database.SqlQuery<String>(_sb.ToString()).FirstOrDefault();
                //return db.Database.SqlQuery<String>(_sb.ToString()).FirstOrDefault();
            }

            //return LatestJVNo = LatestJVNo == null ? "0000000001" : (int.Parse(LatestJVNo) + 1).ToString().PadLeft(10, '0');
            return LatestJVNo = LatestJVNo == null ? "0000000001" : LatestJVNo;
        }

        public TblJournalVoucher CreateNewJV(TblJournalVoucher entity)
        {
            entity.Status = "PENDING";
            entity.JVNo = this.GenerateJVNo();

            this.Create(entity);
            return this.Read(entity.JVNo);
        }

        public IList<TblJournalVoucher> GetJV()
        {
            return _AbstractRepository.GetTEntity();
        }

        public void UpdateJVStatus(TblJournalVoucher entity)
        {
            _TblJournalVoucher = new TblJournalVoucher();
            _TblJournalVoucher = this.Read(entity.JVNo);
            _TblJournalVoucher.Status = entity.Status;
            _TblJournalVoucher.EditUser = entity.EditUser;
            _TblJournalVoucher.EditDate = entity.EditDate;
            _AbstractRepository.Update(_TblJournalVoucher);
        }

        #region IRepository

        public void Create(TblJournalVoucher entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblJournalVoucher Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblJournalVoucher entityNewVal)
        {
            _TblJournalVoucher = this.Read(entityNewVal.JVNo);

            if (_TblJournalVoucher != null)
            {
                entityNewVal.Status = _TblJournalVoucher.Status;
                entityNewVal.AuditUser = _TblJournalVoucher.AuditUser;
                entityNewVal.AuditDate = _TblJournalVoucher.AuditDate;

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
