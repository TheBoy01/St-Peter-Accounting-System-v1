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
    public class TblDashboardAccessRepository
    {

        #region Private Member Variables

        private SPASDbContext _compContext;
        private AbstractRepository<TblDashboardAccess> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblDashboardAccessRepository()
        {
            _AbstractRepository = new AbstractRepository<TblDashboardAccess>();
        }

        #endregion 


        public IList<TblDashboardAccess> readDashboardAccessList()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select * from TblDashboardAccess");
            using (_compContext = new SPASDbContext())
            {
                return _compContext.Database.SqlQuery<TblDashboardAccess>(sb.ToString()).ToList();
            }
        }
    }
}
