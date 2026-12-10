using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.TblRepo 
{
    public class TblDefaultEntryRepository : IRepository<TblDefaultEntry>
    {
        private StringBuilder _sb;
        private AbstractRepository<TblDefaultEntry> _AbstractRepository;

        public TblDefaultEntryRepository()
        {
            _AbstractRepository = new AbstractRepository<TblDefaultEntry>();
        }

        public IList<qryDefaultEntry> getLookUpEntry()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT DISTINCT A.DfltCode, B.CMDMType, A.DfltDesc FROM TblDefaultEntry AS A LEFT JOIN RefCMDMType AS B ON A.CMDMType = B.CMDMTypeID");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryDefaultEntry>(_sb.ToString()).ToList();
            }
        }

        public IList<TblDefaultEntry> getDefaultEntry()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM TblDefaultEntry");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblDefaultEntry>(_sb.ToString()).ToList();
            }
        }

        public IList<TblDefaultEntry> getSelectedDefaultEntry(String DfltCode)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM TblDefaultEntry WHERE DfltCode = '" + DfltCode + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblDefaultEntry>(_sb.ToString()).ToList();
            }
        }

        public String GenerateEntryCode(String CMDMType)
        {
            String _latestcount;

            _sb = new StringBuilder();
            _sb.Append("SELECT TOP 1 RIGHT(DfltCode, 4) AS 'LATEST' FROM TblDefaultEntry WHERE CMDMType = '" + CMDMType + "' ORDER BY DfltCode DESC");

            using (DBContext db = new DBContext())
            {
                _latestcount = db.Database.SqlQuery<String>(_sb.ToString()).FirstOrDefault();
            }

            switch (_latestcount)
            {
                case null: return CMDMType + "DFLT-0001";

                default: return CMDMType + "DFLT-" + (int.Parse(_latestcount) + 1).ToString().PadLeft(4, '0');
            }
        }

        public void RemoveHandlingFee(String DfltCode)
        {
            _sb = new StringBuilder();
            _sb.Append("DELETE FROM TblDefaultEntry WHERE DfltCode = '" + DfltCode + "' AND DCMarker = 'HF'");

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        public IList<qryDefaultCMDM> CreateDefaultEntry_CMDM(String CMDMType, Decimal Amount, Decimal HF, String BankAccount, String BranchCode)
        {
            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryDefaultCMDM>("sp_CreateDefaultEntry '" + CMDMType + "', " + Amount + ", " + HF + ", '" + BankAccount + "', '" + BranchCode + "'").ToList();
            }
        }

        #region IRepository

        public void Create(TblDefaultEntry entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblDefaultEntry Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblDefaultEntry entityNewVal)
        {
            TblDefaultEntry _oldEntity = this.getDefaultEntry().Where(a => a.DfltCode == entityNewVal.DfltCode && a.DCMarker == entityNewVal.DCMarker).FirstOrDefault();

            entityNewVal.AuditDate = _oldEntity.AuditDate;
            entityNewVal.AuditUser = _oldEntity.AuditUser;

            _sb = new StringBuilder();
            _sb.Append("DELETE FROM TblDefaultEntry WHERE DfltCode = '" + entityNewVal.DfltCode + "' AND DCMarker = '" + entityNewVal.DCMarker + "'");

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }

            _AbstractRepository.Insert(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _sb = new StringBuilder();
            _sb.Append("DELETE FROM TblDefaultEntry WHERE DfltCode = '" + PrimaryKey + "'");

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        #endregion

    }
}
