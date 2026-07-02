using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Enums;

namespace Enovis.ELiteORM.Queryable
{
    class JoinQueryable<T, TJoin1> : BaseJoinedQueryable<T>, IJoinQueryable<T, TJoin1> where T : class, IEntityObject, new() where TJoin1 : class, IEntityObject, new()
    {
        public JoinQueryable(DbSet<T> set) : base(set) { }

        public IJoinedSelectedQueryable<T, TJoin1, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TSelect>> selector)
        {
            set.SelectQuery.SelectExpression = selector;
            return new JoinedSelectedQueryable<T, TJoin1, TSelect>(set);
        }

        public IWhereQueryable<T, TJoin1> Where(Expression<Func<T, TJoin1, bool>> predicate)
        {
            set.SelectQuery.WhereExpression = predicate;
            return new JoinedWhereQueryable<T, TJoin1>(set);
        }

        public IJoinQueryable<T, TJoin1, TJoin2> Join<TJoin2>(Expression<Func<T, TJoin1, TJoin2, bool>> matcher, JoinType joinType = JoinType.Inner) where TJoin2 : class, IEntityObject, new()
        {
            set.SelectQuery.AddJoin<TJoin2>(matcher, joinType, aliasIndex: GetAlias(new Type[] { typeof(T), typeof(TJoin1) }, typeof(TJoin2)));
            return new JoinQueryable<T, TJoin1, TJoin2>(set);
        }
    }
}
