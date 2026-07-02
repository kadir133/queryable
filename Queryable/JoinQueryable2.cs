using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Enums;

namespace Enovis.ELiteORM.Queryable
{
    class JoinQueryable<T, TJoin1, TJoin2> : BaseJoinedQueryable<T>, IJoinQueryable<T, TJoin1, TJoin2> where T : class, IEntityObject, new() where TJoin1 : class, IEntityObject, new() where TJoin2 : class, IEntityObject, new()
    {
        public JoinQueryable(DbSet<T> set) : base(set) { }

        public IJoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TJoin2, TSelect>> selector)
        {
            set.SelectQuery.SelectExpression = selector;
            return new JoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect>(set);
        }

        public IWhereQueryable<T, TJoin1, TJoin2> Where(Expression<Func<T, TJoin1, TJoin2, bool>> predicate)
        {
            set.SelectQuery.WhereExpression = predicate;
            return new JoinedWhereQueryable<T, TJoin1, TJoin2>(set);
        }

        public IJoinQueryable<T, TJoin1, TJoin2, TJoin3> Join<TJoin3>(Expression<Func<T, TJoin1, TJoin2, TJoin3, bool>> matcher, JoinType joinType = JoinType.Inner) where TJoin3 : class, IEntityObject, new()
        {
            set.SelectQuery.AddJoin<TJoin3>(matcher, joinType, aliasIndex: GetAlias(new Type[] { typeof(T), typeof(TJoin1), typeof(TJoin2) }, typeof(TJoin3)));
            return new JoinQueryable<T, TJoin1, TJoin2, TJoin3>(set);
        }
    }
}
