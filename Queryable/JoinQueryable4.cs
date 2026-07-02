using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class JoinQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> : BaseJoinedQueryable<T>, IJoinQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> where T : class, IEntityObject, new() where TJoin1 : class, IEntityObject, new() where TJoin2 : class, IEntityObject, new() where TJoin3 : class, IEntityObject, new() where TJoin4 : class, IEntityObject, new()
    {
        public JoinQueryable(DbSet<T> set) : base(set) { }

        public IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect>> selector)
        {
            set.SelectQuery.SelectExpression = selector;
            return new JoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect>(set);
        }

        public IWhereQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> Where(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, bool>> predicate)
        {
            set.SelectQuery.WhereExpression = predicate;
            return new JoinedWhereQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4>(set);
        }
    }
}
