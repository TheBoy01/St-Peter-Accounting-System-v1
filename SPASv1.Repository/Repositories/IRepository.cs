using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Repository.Repositories
{
    public interface IRepository<TEntity> where TEntity : class
    {
        //Create
        void Create(TEntity entity);

        //Read
        TEntity Read(object PrimaryKey);

        //Update
        void Update(TEntity entityNewVal);

        //Delete
        void Delete(object PrimaryKey);
    }
}
