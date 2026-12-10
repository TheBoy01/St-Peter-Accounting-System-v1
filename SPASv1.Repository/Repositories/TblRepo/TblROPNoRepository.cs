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
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblROPNoRepository : IRepository<TblROPNo>
    {
        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblROPNo> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblROPNoRepository()
        {
            _AbstractRepository = new AbstractRepository<TblROPNo>();
        }

        #endregion

        public string GetROPNoByReferenceNo (string ROPRefNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select ROPNo from TblROPNo where ROPReferenceNo='" + ROPRefNo + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Create(TblROPNo entity)
        {
            throw new NotImplementedException();
        }

        public TblROPNo Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblROPNo entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string GetROPSchedByRefNo(string ROPRefNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select Schedule from TblROPNo where ROPReferenceNo='" + ROPRefNo + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public DateTime GetReleaseDateByRefNo(string ROPRefNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select isnull(ReleaseDate,'1900-01-01 00:00:00.000') from TblROPNo where ROPReferenceNo='" + ROPRefNo + "'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}
