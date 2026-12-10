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
    public class RefPaymentTypeRepository : IRepository<RefPaymentType>
    {

        #region Private Member Variables

        private AbstractRepository<RefPaymentType> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefPaymentTypeRepository()
        {
            _AbstractRepository = new AbstractRepository<RefPaymentType>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefPaymentType entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(RefPaymentType entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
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

        public RefPaymentType Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<RefPaymentType> PaymentTypeList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefPaymentType");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefPaymentType>(sb.ToString()).ToList();
            }
        }

        #endregion



        public string GetCheckNo(string VendorID, int FOP)
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefPaymentType");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<string> GetBankPaymentType()
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentDesc  from RefPaymentType");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public string GetPaymentTypeDescByPayID(int PaymentType)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentDesc from RefPaymentType where PaymentID='" + PaymentType +"'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<RefModulePayType> GetPayTypeModule()
        {
            sb = new StringBuilder();
            sb.Append("Select * from RefModulePayType");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefModulePayType>(sb.ToString()).ToList();
            }
        }

        public int GetPayTypeByDesc(string PaymentTypeDesc)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentID from RefPaymentType where PaymentDesc='" + PaymentTypeDesc.TrimStart().TrimEnd() + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}

