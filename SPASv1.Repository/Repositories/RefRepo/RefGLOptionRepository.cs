using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefGLOptionRepository
    {
        private StringBuilder _sb;
        private AbstractRepository<RefGLOption> _AbstractGLOption;

        public RefGLOptionRepository()
        {
            _AbstractGLOption = new AbstractRepository<RefGLOption>();
        }

        public IList<RefGLOption> GetRefGLOption()
        {
            using (DBContext db = new DBContext())
            {
                return db.RefGLOption.Where(a => a.Active == true).ToList();
            }
        }

        public RefGLOption GetRefGLOption(String TemplateCode)
        {
            using (DBContext db = new DBContext())
            {
                return db.RefGLOption.Where(a => a.TemplateCode.ToUpper() == TemplateCode.ToUpper()).FirstOrDefault();
            }
        }

        public RefGLOption NewRefGLOption(RefGLOption entity)
        {
            using (DBContext db = new DBContext())
            {
                entity.TemplateCode = db.Database.SqlQuery<String>("SELECT dbo.GenerateTemplateCode()").FirstOrDefault();
                _AbstractGLOption.Insert(entity);
                return entity;
            }
        }

        public void UpdateRefGLOption(RefGLOption entity)
        {
            using (DBContext db = new DBContext())
            {
                _AbstractGLOption.Update(entity);
            }
        }

        public void DeleteGroupAccount(String TemplateCode)
        {
            _sb = new StringBuilder();
            _sb.Append("exec DeleteGroupAccount " + TemplateCode);

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        public IList<RefGLOption_SourceType> GetRefGLOptionSourceTypePerTemplate(String TemplateCode)
        {
            using (DBContext db = new DBContext())
            {
                return db.RefGLOption_SourceType.Where(a => a.TemplateCode == TemplateCode).ToList();
            }
        }

        public void InsertGLOptionCOA(RefGLOption_COA entity)
        {
            using(DBContext db = new DBContext())
            {
                db.RefGLOption_COA.Add(entity);
                db.SaveChanges();
            }
        }

        public void DeleteGLOptionCOAByTemplate(String TemplateCode)
        {
            _sb = new StringBuilder();
            _sb.Append("DELETE FROM RefGLOption_COA WHERE TemplateCode = '" + TemplateCode + "'");

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        public void DeleteGLOptionCOA(String AccountCode)
        {
            _sb = new StringBuilder();
            _sb.Append("DELETE FROM RefGLOption_COA WHERE AccountCode = '" + AccountCode + "'");

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        public IList<RefGLOption_COA> GetRefGLOptionCOAPerTemplate(String TemplateCode)
        {
            using (DBContext db = new DBContext())
            {
                return db.RefGLOption_COA.Where(a => a.TemplateCode == TemplateCode).ToList();
            }
        }

        public IList<RefGLOption_Output> GetRefGLOptionOutputPerTemplate(String TemplateCode)
        {
            using (DBContext db = new DBContext())
            {
                return db.RefGLOption_Output.Where(a => a.TemplateCode == TemplateCode).ToList();
            }
        }
    }
}
