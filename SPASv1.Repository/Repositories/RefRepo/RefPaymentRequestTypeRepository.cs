using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefPaymentRequestTypeRepository : IRepository<RefPaymentRequestType>
    {
        #region Private Member Variables

        private AbstractRepository<RefCategory> _AbstractRepository;
        StringBuilder sb;

        #endregion

        public IList<RefPaymentRequestType> ReadRefRequestType()
        {
            using (var _compContext = new DBContext())
            {
                var qry = _compContext.Database.SqlQuery<RefPaymentRequestType>("select * from RefPaymentRequestType").ToList();
                return qry;
            }
        }

        public string GetRequestDesc(int classID)
        {
            sb = new StringBuilder();
            sb.Append("Select RequestDesc from RefPaymentRequestType where RequestType='" + classID + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Create(RefPaymentRequestType entity)
        {
            throw new NotImplementedException();
        }

        public RefPaymentRequestType Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefPaymentRequestType entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string CheckClassIDByClassIDDesc(string ClassIDDesc)
        {
            sb = new StringBuilder();
            sb.Append("Select RequestDesc from RefPaymentRequestType where RequestDesc='" + ClassIDDesc + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public int GetRequestTypeByReqDesc(string ClassIDDesc)
        {
            sb = new StringBuilder();
            sb.Append("Select RequestType from RefPaymentRequestType where RequestDesc='" + ClassIDDesc + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public string Check_ClassIDDesc(string ClassIDDesc)
        {
            sb = new StringBuilder();
            sb.Append("Select RequestDesc from RefPaymentRequestType where RequestDesc='" + ClassIDDesc + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<RefPaymentRequestType> GetSummaryRptType()
        {
            sb = new StringBuilder();
            sb.Append("SELECT * FROM RefPaymentRequestType WHERE RequestType IN (1, 2, 3, 4, 13, 16)");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefPaymentRequestType>(sb.ToString()).ToList();
            }
        }

        public bool IsUserInputByClassIDDesc(string ClassID)
        {
            sb = new StringBuilder();
            sb.Append("Select IsUserInput from RefPaymentRequestType where UPPER(RequestDesc)='" + ClassID +"'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<RefPaymentRequestType> GetClassIDList()
        {
            sb = new StringBuilder();
            sb.Append("select * from refpaymentrequesttype a ");
            sb.Append("inner join refreconclassid b on a.RequestType=b.RequestType");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefPaymentRequestType>(sb.ToString()).ToList();
            }
        }
    }
}
