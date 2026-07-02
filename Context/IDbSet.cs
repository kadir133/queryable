using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Context
{
    public interface IDbSet<T> : IBaseSet, Queryable.IQueryable<T> where T : class, IEntityObject, new()
    {
        void Create(T entity);
        void CreateList(List<T> entityList);
        void Delete(T entity);
        void DeleteList(List<T> entityList);
        void Delete(Expression<Func<T, bool>> deletePredicate);
        void Update(T entity);
        void Update(params Expression<Func<T>>[] updateExpression);
        [Obsolete]
        void Update(Expression<Func<T, bool>> idSelector, params (string property, object value)[] values);
        [Obsolete]
        void Update(Expression<Func<T, bool>> idSelector, string property, object value);
        void Update<P>(Expression<Func<T, bool>> idSelector, Expression<Func<T, P>> property, P value);
        [Obsolete]
        void Update<P>(Expression<Func<T, bool>> idSelector, Expression<Func<T, P?>> property, object value) where P : struct;
        void UpdateList(List<T> entityList);
        Action<List<T>> OnCreateCallBack { get; set; }
        Action OnDeleteCallBack { get; set; }
        Action<Expression<Func<T, bool>>> OnDeleteCallBackWithExpression { get; set; }
        Action<Func<T, bool>, List<Tuple<MemberInfo, object>>> OnUpdateCallBack { get; set; }
    }
}
