using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCheckNameAuthorizationRepository : IRepository<TblCheckNameAuthorization>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblCheckNameAuthorization> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblCheckNameAuthorizationRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCheckNameAuthorization>();
        }

        #endregion

        public string CreateLatestAuthNo()
        {
            string YearMonth = "CN" + DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(AuthNo,6) as NewAuthNo from TblCheckNameAuthorization where left(AuthNo,7)= '" + YearMonth + "' order by NewAuthNo desc;");

            var latestAuthNo = GenerateAuthNo(sb);

            if (latestAuthNo != null) //meron data
            {
                int NewAuthNo = int.Parse(latestAuthNo) + 1;
                return YearMonth + "-" + NewAuthNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        public string GenerateAuthNo(StringBuilder sb)
        {
            //StringBuilder sb = new StringBuilder();

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public void Create(TblCheckNameAuthorization entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblCheckNameAuthorization Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblCheckNameAuthorization entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void CreateAuthorization(ref TblCheckNameAuthorization _TblCheckNameAuthorization)
        {
            _TblCheckNameAuthorization.AuthNo = CreateLatestAuthNo();
            _TblCheckNameAuthorization.AuthorizationDate = DateTime.Now;

            Create(_TblCheckNameAuthorization);

            //sb = new StringBuilder();
            //sb.Append("Insert into ");
            //using (_compContext = new DBContext())
            //{
            //    _compContext.Database.ExecuteSqlCommand(sb.ToString());
            //}
        }
    }
}
