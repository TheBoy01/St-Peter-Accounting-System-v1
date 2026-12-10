using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Repositories;
using System.Data.Entity;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repository
{
    public class RefATCRepository : IRepository<RefATC>
    {

        #region Private Member Variables

        private AbstractRepository<RefATC> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefATCRepository()
        {
            _AbstractRepository = new AbstractRepository<RefATC>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefATC entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(RefATC entityNewVal)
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

        public RefATC Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<RefATC> ATCList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefATC");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefATC>(sb.ToString()).ToList();
            }
        }

        public IList<RefATC> GetATC(string ATCType)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from RefATC where ATC LIKE '%" + ATCType + "%'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<RefATC>(sb.ToString()).ToList();
            }
        }

        public RefATC GetTaxInfo(qryTaxInfo qryTaxInfo)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from RefATC where ATC=left('" + qryTaxInfo.ATCInfo.ToString() + "',6)");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<RefATC>(sb.ToString()).FirstOrDefault();
            }
        }

        public RefATC ReadATCDesc(string ATC)
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefATC where ATC='" + ATC + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefATC>(sb.ToString()).FirstOrDefault();
            }
        }


        #endregion

    }
}

