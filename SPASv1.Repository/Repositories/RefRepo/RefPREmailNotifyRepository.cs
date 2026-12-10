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

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefPREmailNotifyRepository : IRepository<RefPREmailNotify>
    {
         #region Private Member Variables

        private SPASDbContext _compContext;
        private AbstractRepository<RefPREmailNotify> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public RefPREmailNotifyRepository()
        {
            _AbstractRepository = new AbstractRepository<RefPREmailNotify>();
        }

        #endregion

        public string CheckPREmailNotif(string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("Select EmpCode from RefPREmailNotify where EmpCode ='" + EmpCode + "'");
            using (var _compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Create(RefPREmailNotify entity)
        {
            throw new NotImplementedException();
        }

        public RefPREmailNotify Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefPREmailNotify entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
