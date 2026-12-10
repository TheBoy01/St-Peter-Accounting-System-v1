using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using System.Data.Entity;
using System.Data;
using System.Data.Objects;
using System.Data.Entity.Validation;

namespace SPASv1.Repository.Repository
{
    public class AbstractRepository<TEntity> where TEntity:class
    {
        internal DBContext context;
        internal DbSet<TEntity> dbset;

        //public AbstractRepository(SPASDbContext context)
        //{
        //    this.context = context;
        //    this.dbset = context.Set<TEntity>();
        //}

        //public AbstractRepository()
        //{
        //    this.dbset = context.Set<TEntity>();
        //}

        public virtual TEntity Read(object id)
        {
            using (context = new DBContext())
            {
                return context.Set<TEntity>().Find(id);
            }
        } 

        public virtual void Insert(TEntity entity)
        {
            StringBuilder sb = new StringBuilder();

            using (context = new DBContext())
            {
                //try
                //{
                    context.Set<TEntity>().Add(entity);
                    context.SaveChanges();
                //}
                //catch (DbEntityValidationException e)
                //{
                //    foreach (var eve in e.EntityValidationErrors)
                //    {
                        
                //        sb.AppendLine(string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                //            eve.Entry.Entity.GetType().Name, eve.Entry.State));
                //        foreach (var ve in eve.ValidationErrors)
                //        {
                //             sb.AppendLine(string.Format("- Property: \"{0}\", Error: \"{1}\"",
                //                ve.PropertyName, ve.ErrorMessage));
                //        }
                //    }
                //    throw;
                //}
            }
        }

        public virtual void Delete(object id)
        {
            using (var context = new DBContext())
            {
                var Entity = this.Read(id);
                if (Entity != null)
                {
                    if (context.Entry(Entity).State == EntityState.Detached)
                    {
                        context.Set<TEntity>().Attach(Entity);
                    }
                    context.Set<TEntity>().Remove(Entity);
                    context.SaveChanges();
                }
            }
        }
         

        public virtual void Update(TEntity entity)
        {
            using (var _context = new DBContext())
            {
                try
                {
                    if (_context.Entry(entity).State == EntityState.Detached)
                    { _context.Set<TEntity>().Attach(entity); }

                    _context.Entry(entity).State = EntityState.Modified;
                    _context.SaveChanges();
                }
                catch (OptimisticConcurrencyException ex)
                {
                    ObjectStateEntry entry = ex.StateEntries[0];
                    throw new Exception("Failed to update record because it was changed in the database");
                }
            }

        }



        #region Public Function

        public virtual TEntity GetByID(object id)
        {
            using (var context = new DBContext())
            {
                return context.Set<TEntity>().Find(id);
            }

        }

        public virtual TEntity GetByCompositeID(object id1, object id2)
        {
            using (var context = new DBContext())
            {
                return context.Set<TEntity>().Find(id1, id2);
            }
        }

        public virtual TEntity GetByCompositeID(object id1, object id2, object id3)
        {
            using (var context = new DBContext())
            {
                return context.Set<TEntity>().Find(id1, id2, id3);
            }
        }

        public virtual TEntity GetByCompositeID(object id1, object id2, object id3, object id4)
        {
            using (var context = new DBContext())
            {
                return context.Set<TEntity>().Find(id1, id2, id3, id4);
            }
        }

        public virtual IList<TEntity> GetTEntity()
        {
            using (var context = new DBContext())
            {
                return context.Set<TEntity>().ToList();
            }
        }

        #endregion

    }
}
