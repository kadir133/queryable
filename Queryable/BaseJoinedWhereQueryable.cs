using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Utilities;

namespace Enovis.ELiteORM.Queryable
{
    abstract class BaseJoinedWhereQueryable<T> : BaseJoinedQueryable<T> where T : class, IEntityObject, new()
    {
        public BaseJoinedWhereQueryable(DbSet<T> set) : base(set) { }

        public bool Any()
        {
            Expression<Func<int>> selector2 = () => Methods.Count();
            set.SelectQuery.SelectExpression = selector2;
            return set.GetValue<int>(set.SelectQuery).Item2 > 0;
        }
    }
}
