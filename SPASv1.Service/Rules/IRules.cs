using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Service.Rules
{
    public interface IRules<TEntity> where TEntity : class
    {
        bool CanCreate(TEntity entity);

        bool CanRead(TEntity entity);

        bool CanUpdate(TEntity entity);

        bool CanDelete(TEntity entity);

    }
}
