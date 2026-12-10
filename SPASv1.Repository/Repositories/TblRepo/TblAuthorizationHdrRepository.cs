using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.Views;
using SPASv1.Repository.Repository;
using SPASv1.Domain.LookUps;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblAuthorizationHdrRepository:IRepository<TblAuthorizationHdr>
    {
        StringBuilder sb;
        private AbstractRepository<TblAuthorizationHdr> _AbstractRepository;

        public TblAuthorizationHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblAuthorizationHdr>();
        }

        public void Create(TblAuthorizationHdr entity,ref bool success)
        {
            using (DBContext db = new DBContext())
            {
                db.TblAuthorizationHdr.Add(entity);
                db.SaveChanges();
                success = true;
            }
        }

        public IList<TblAuthorizationHdr> getForAuthorizations(string sourceDoc)
        {
            using (DBContext db = new DBContext())
            {
                var qry = db.TblAuthorizationHdr.Where(a => a.SourceDoc == sourceDoc && a.IsAuthorized == false).ToList();                 
                return qry;
            }
        }

        public void Update(TblAuthorizationHdr entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }
        
        public TblAuthorizationHdr Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }


        public void Create(TblAuthorizationHdr entity)
        {
            using (DBContext db = new DBContext())
            {
                db.TblAuthorizationHdr.Add(entity);
                db.SaveChanges();
            }
        }

        public IList<qryRequestListByRefNo> readToGetRef(qryGetRequestInfoCriteria qryGetRequestInfoCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetAuthorizedRequestByRefNo '" + qryGetRequestInfoCriteria.RefNo + "','" + qryGetRequestInfoCriteria .VendorName + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryRequestListByRefNo>(sb.ToString()).ToList();
            }
        }

        public DateTime GetAuthorizeDate(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("Select AuthorizedDate from TblAuthorizationHdr where RefNo='" + RequestNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
