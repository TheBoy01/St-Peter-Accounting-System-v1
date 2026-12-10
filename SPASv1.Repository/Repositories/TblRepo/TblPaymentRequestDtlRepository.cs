using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models; 
using SPASv1.Repository.Context;
using System.Data.Entity.Validation; 
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;

namespace SPASv1.Repository.Repository
{
    public class TblPaymentRequestDtlRepository : IRepository<TblPaymentRequestDtl>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblPaymentRequestDtl> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public TblPaymentRequestDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPaymentRequestDtl>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(TblPaymentRequestDtl entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(TblPaymentRequestDtl entityNewVal)
        {
            var oldEntity = this.Read(entityNewVal.RequestDtlNo);

            if (oldEntity.EditDate < entityNewVal.EditDate)
            {
                entityNewVal.AuditUser = oldEntity.AuditUser;
                entityNewVal.AuditDate = oldEntity.AuditDate;

                _AbstractRepository.Update(entityNewVal);
            }

            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public void DeleteDtl(string DtlNo)
        {
            sb = new StringBuilder();
            sb.Append("Delete from TblPaymentRequestDtl where RequestDtlNo = '" + DtlNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        //public void Delete(object PrimaryKey, object PrimaryKey2)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2);
        //}

        //public void Delete(object PrimaryKey, object PrimaryKey2, object PrimaryKey3)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2, PrimaryKey3);
        //}

        #endregion

        #region Public Functions

        public TblPaymentRequestDtl Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<TblPaymentRequestDtl> PaymentRequestDtlList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from TblPaymentRequestDtl");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblPaymentRequestDtl>(sb.ToString()).ToList();
            }
        }

        #endregion


        public string GetLatestDtlNo()
        {
            string YearMonth = DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(RequestDtlNo,6) as NewDtlNo from TblPaymentRequestDtl where left(RequestDtlNo,5)= '" + YearMonth + "' order by NewDtlNo desc;");

            var latestDtlNo = GenerateDtlNo(sb);

            if (latestDtlNo != null) //meron data
            {
                int NewDtlNo = int.Parse(latestDtlNo) + 1;
                return YearMonth + "-" + NewDtlNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        public string GenerateDtlNo(StringBuilder sb)
        {
            //StringBuilder sb = new StringBuilder();

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public IList<TblPaymentRequestDtl> LookUpPaymentRequestDtl(string RequestNo)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblPaymentRequestDtl where RequestNo='" + RequestNo + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblPaymentRequestDtl>(sb.ToString()).ToList();
            }
        }

        public string GetTopOneReasonByRequestNo(string RequestNo)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select TOP 1 Reason from TblPaymentRequestDtl where RequestNo='" + RequestNo + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetTopOneDtlByRequestNo(string RequestNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 DeptCode  from TblPaymentRequestDtl where RequestNo='" + RequestNo + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


    }
}

